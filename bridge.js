// bridge.js - CodeWhale HTTP 代理（支持 SSE 流式转发）
const express = require('express');
const http = require('http');
const path = require('path');
const fs = require('fs');
const multer = require('multer');

const app = express();

// ── 文件上传配置 ──────────────────────────────────────────────
const UPLOAD_DIR  = path.join(__dirname, 'uploads');
const OUTPUT_DIR = path.join(__dirname, 'output');
// 确保目录存在
if (!fs.existsSync(UPLOAD_DIR))  fs.mkdirSync(UPLOAD_DIR,  { recursive: true });
if (!fs.existsSync(OUTPUT_DIR)) fs.mkdirSync(OUTPUT_DIR, { recursive: true });

const storage = multer.diskStorage({
    destination: (req, file, cb) => cb(null, UPLOAD_DIR),
    filename: (req, file, cb) => {
        // 保留原始文件名，如果重复则追加时间戳
        const originalName = Buffer.from(file.originalname, 'latin1').toString('utf8');
        const ext = path.extname(originalName);
        const base = path.basename(originalName, ext);
        const safeName = `${base}_${Date.now()}${ext}`;
        cb(null, safeName);
    }
});

const upload = multer({
    storage,
    limits: { fileSize: 50 * 1024 * 1024 } // 50MB 单文件限制
});

// ============================================================
const CODEWHALE_HOST = '127.0.0.1';
const CODEWHALE_PORT = 7878;
const BEARER_TOKEN   = 'dst_039184bf74b840abb725cba2f249e4dcec21e834e68348ce833b7858e8154ab0';
const WEB_PORT       = 3000;
// ============================================================

function makeHeaders(extra = {}) {
    return {
        'Authorization': `Bearer ${BEARER_TOKEN}`,
        'Content-Type':  'application/json',
        'Host':          `${CODEWHALE_HOST}:${CODEWHALE_PORT}`,
        ...extra
    };
}

function cwRequest(method, urlPath, bodyObj) {
    return new Promise((resolve, reject) => {
        const bodyStr = bodyObj ? JSON.stringify(bodyObj) : '';
        const opts = {
            hostname: CODEWHALE_HOST,
            port:     CODEWHALE_PORT,
            path:     urlPath,
            method,
            headers: makeHeaders({ 'Content-Length': Buffer.byteLength(bodyStr) })
        };
        const req = http.request(opts, (res) => {
            let data = '';
            res.on('data', c => data += c);
            res.on('end', () => {
                if (res.statusCode >= 400) {
                    console.error(`[ERR] ${method} ${urlPath} → ${res.statusCode} | body: ${bodyStr} | resp: ${data}`);
                } else {
                    console.log(`[OK]  ${method} ${urlPath} → ${res.statusCode}`);
                }
                try { resolve({ status: res.statusCode, body: JSON.parse(data) }); }
                catch { resolve({ status: res.statusCode, body: data }); }
            });
        });
        req.on('error', reject);
        if (bodyStr) req.write(bodyStr);
        req.end();
    });
}

// SSE 透传：直接 pipe，每收到 chunk 立即 flush
function cwStream(urlPath, clientRes) {
    console.log(`[SSE] 连接: ${urlPath}`);
    const opts = {
        hostname: CODEWHALE_HOST,
        port:     CODEWHALE_PORT,
        path:     urlPath,
        method:   'GET',
        headers:  makeHeaders({ 'Accept': 'text/event-stream', 'Cache-Control': 'no-cache' })
    };
    const req = http.request(opts, (upRes) => {
        console.log(`[SSE] 上游状态: ${upRes.statusCode}`);
        clientRes.writeHead(200, {
            'Content-Type':      'text/event-stream',
            'Cache-Control':     'no-cache',
            'Connection':        'keep-alive',
            'X-Accel-Buffering': 'no',
            'Transfer-Encoding': 'chunked'
        });
        // 立即发一个注释心跳，让浏览器知道连接通了
        clientRes.write(': connected\n\n');

        upRes.on('data', chunk => {
            const str = chunk.toString();
            console.log(`[SSE] chunk(${str.length}):`, str.slice(0, 120).replace(/\n/g, '↵'));
            clientRes.write(chunk);
            // 强制 flush（Node.js http.ServerResponse 会自动 chunk，但显式调用更可靠）
            if (clientRes.flush) clientRes.flush();
        });
        upRes.on('end', () => {
            console.log('[SSE] 上游断开');
            clientRes.end();
        });
    });
    req.on('error', (err) => {
        console.error('[SSE Error]', err.message);
        if (!clientRes.headersSent) clientRes.writeHead(502);
        clientRes.end();
    });
    // 客户端断开时也关上游
    clientRes.req.on('close', () => {
        console.log('[SSE] 客户端断开，关闭上游');
        req.destroy();
    });
    req.end();
}

// ── 中间件 ──────────────────────────────────────────────────
app.use(express.json());

// ── 文件上传端点 ────────────────────────────────────────────
app.post('/api/upload', upload.array('files', 20), (req, res) => {
    if (!req.files || req.files.length === 0) {
        return res.status(400).json({ error: '没有上传文件' });
    }
    const results = req.files.map(f => ({
        originalName: Buffer.from(f.originalname, 'latin1').toString('utf8'),
        savedPath: f.path,
        size: f.size
    }));
    console.log(`[Upload] 收到 ${results.length} 个文件:`, results.map(r => r.savedPath));
    res.json({ success: true, files: results });
});

// ── 获取上传文件列表 ────────────────────────────────────────
app.get('/api/uploads', (req, res) => {
    try {
        const files = fs.readdirSync(UPLOAD_DIR).map(name => ({
            name,
            path: path.join(UPLOAD_DIR, name),
            size: fs.statSync(path.join(UPLOAD_DIR, name)).size,
            time: fs.statSync(path.join(UPLOAD_DIR, name)).mtime
        }));
        res.json({ success: true, files });
    } catch (e) {
        res.status(500).json({ error: e.message });
    }
});

// ── 输出文件：扫描 output/ 目录 ──────────────────────────────
app.get('/api/output-files', (req, res) => {
    try {
        const dirFiles = fs.readdirSync(OUTPUT_DIR);
        const files = dirFiles
            .filter(name => {
                const full = path.join(OUTPUT_DIR, name);
                return fs.statSync(full).isFile();
            })
            .map(name => {
                const full = path.join(OUTPUT_DIR, name);
                const stat = fs.statSync(full);
                return {
                    name,
                    path: full,
                    size: stat.size,
                    mtime: stat.mtime.toISOString(),
                    url: `/api/output/${encodeURIComponent(name)}`
                };
            })
            .sort((a, b) => new Date(b.mtime) - new Date(a.mtime));
        res.json({ success: true, files, outputDir: OUTPUT_DIR });
    } catch (e) {
        res.status(500).json({ error: e.message });
    }
});

// ── 输出文件：下载 output/ 目录下的文件 ──────────────────────
app.get('/api/output/:name', (req, res) => {
    const fileName = decodeURIComponent(req.params.name);
    const filePath = path.join(OUTPUT_DIR, fileName);
    // 安全：确保解析路径在 OUTPUT_DIR 内
    const resolved = path.resolve(filePath);
    if (!resolved.startsWith(path.resolve(OUTPUT_DIR))) {
        return res.status(403).json({ error: '禁止访问' });
    }
    if (!fs.existsSync(resolved)) {
        return res.status(404).json({ error: `文件不存在: ${fileName}` });
    }
    const stat = fs.statSync(resolved);
    if (!stat.isFile()) {
        return res.status(400).json({ error: '不是文件' });
    }
    console.log(`[Output] 下载: ${fileName}  (${(stat.size/1024).toFixed(1)} KB)`);
    res.setHeader('Content-Disposition', `attachment; filename*=UTF-8''${encodeURIComponent(fileName)}`);
    res.setHeader('Content-Length', stat.size);
    // 根据扩展名设置 Content-Type
    const ext = path.extname(fileName).toLowerCase();
    const mimeMap = {
        '.pdf':'application/pdf', '.docx':'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
        '.xlsx':'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
        '.pptx':'application/vnd.openxmlformats-officedocument.presentationml.presentation',
        '.txt':'text/plain', '.md':'text/markdown', '.csv':'text/csv',
        '.json':'application/json', '.html':'text/html', '.js':'text/javascript',
        '.png':'image/png', '.jpg':'image/jpeg', '.jpeg':'image/jpeg', '.gif':'image/gif',
        '.zip':'application/zip'
    };
    if (mimeMap[ext]) res.setHeader('Content-Type', mimeMap[ext]);
    fs.createReadStream(resolved).pipe(res);
});

// ── 路由 ────────────────────────────────────────────────────
app.get('/api/health', async (req, res) => {
    try { const r = await cwRequest('GET', '/health', null); res.status(r.status).json(r.body); }
    catch (e) { res.status(502).json({ error: e.message }); }
});

app.post('/api/threads', async (req, res) => {
    try { const r = await cwRequest('POST', '/v1/threads', req.body || {}); res.status(r.status).json(r.body); }
    catch (e) { res.status(502).json({ error: e.message }); }
});

app.post('/api/threads/:id/turns', async (req, res) => {
    try { const r = await cwRequest('POST', `/v1/threads/${req.params.id}/turns`, req.body); res.status(r.status).json(r.body); }
    catch (e) { res.status(502).json({ error: e.message }); }
});

// 审批响应（approval.required 后调用）
app.post('/api/threads/:id/turns/:tid/respond', async (req, res) => {
    try { const r = await cwRequest('POST', `/v1/threads/${req.params.id}/turns/${req.params.tid}/respond`, req.body); res.status(r.status).json(r.body); }
    catch (e) { res.status(502).json({ error: e.message }); }
});

app.post('/api/threads/:id/turns/:tid/interrupt', async (req, res) => {
    try { const r = await cwRequest('POST', `/v1/threads/${req.params.id}/turns/${req.params.tid}/interrupt`, {}); res.status(r.status).json(r.body); }
    catch (e) { res.status(502).json({ error: e.message }); }
});

// SSE 端点
app.get('/api/threads/:id/events', (req, res) => {
    const since = req.query.since_seq || 0;
    cwStream(`/v1/threads/${req.params.id}/events?since_seq=${since}`, res);
});

app.get('/favicon.ico', (req, res) => res.status(204).end());
app.get('/', (req, res) => res.sendFile(path.join(__dirname, 'index.html')));

// ── 文件下载端点 ─────────────────────────────────────────────────
// 前端检测到输出文件路径后，通过此端点下载本机文件
app.get('/api/file', (req, res) => {
    const filePath = req.query.path;
    if (!filePath) return res.status(400).json({ error: '缺少 path 参数' });

    // 安全检查：只允许下载文件，不允许目录遍历
    const resolved = require('path').resolve(filePath);
    console.log(`[File] 下载请求: ${resolved}`);

    if (!fs.existsSync(resolved)) {
        return res.status(404).json({ error: `文件不存在: ${resolved}` });
    }
    const stat = fs.statSync(resolved);
    if (!stat.isFile()) {
        return res.status(400).json({ error: '不是文件' });
    }

    const fileName = require('path').basename(resolved);
    res.setHeader('Content-Disposition', `attachment; filename*=UTF-8''${encodeURIComponent(fileName)}`);
    res.setHeader('Content-Length', stat.size);
    fs.createReadStream(resolved).pipe(res);
});

app.listen(WEB_PORT, () => {
    console.log(`\n🚀 桥接服务: http://localhost:${WEB_PORT}`);
    console.log(`🐳 CodeWhale: http://${CODEWHALE_HOST}:${CODEWHALE_PORT}`);
});

process.on('uncaughtException', (err) => console.error('未捕获异常:', err));
