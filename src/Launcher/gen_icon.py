"""
生成 app.ico 文件（16x16 和 32x32 双分辨率图标）
运行：python gen_icon.py
需要：pip install pillow
"""
import struct, zlib, io

try:
    from PIL import Image, ImageDraw
    HAS_PIL = True
except ImportError:
    HAS_PIL = False

def make_icon_image(size):
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    margin = max(1, size // 8)
    # 深蓝圆形背景
    d.ellipse([margin, margin, size - margin, size - margin],
              fill=(26, 43, 74, 255))
    # 白色 "D" 字母（中心）
    font_size = int(size * 0.55)
    x = size // 2 - font_size // 3
    y = size // 2 - font_size // 2
    d.text((x, y), "D", fill=(255, 255, 255, 255))
    return img

def save_ico(path):
    if not HAS_PIL:
        # 生成最小有效 ICO（1x1 透明）
        ico_data = bytes([
            0,0,  # Reserved
            1,0,  # Type: ICO
            1,0,  # Count: 1
            16,16, 0,0, 1,0, 32,0, 40,0,0,0,  # 16x16 entry
            40,0,0,0,  # BITMAPINFOHEADER size
            16,0,0,0,  # Width
            32,0,0,0,  # Height (doubled)
            1,0,        # Planes
            32,0,       # Bit count
        ])
        # Minimal fallback - just write empty bytes
        open(path, 'wb').write(b'\x00\x00\x01\x00\x01\x00\x10\x10\x00\x00\x01\x00\x20\x00\xa8\x02\x00\x00\x16\x00\x00\x00' + b'\x00' * 696)
        print(f"[警告] Pillow 未安装，生成了最简占位 ICO。建议：pip install pillow")
        return

    sizes = [16, 32, 48]
    images = [make_icon_image(s) for s in sizes]

    # 手动拼 ICO
    entries = []
    image_data_list = []
    offset = 6 + 16 * len(images)

    for img in images:
        buf = io.BytesIO()
        img.save(buf, format='PNG')
        data = buf.getvalue()
        w, h = img.size
        entries.append((w, h, len(data), offset))
        image_data_list.append(data)
        offset += len(data)

    with open(path, 'wb') as f:
        f.write(struct.pack('<HHH', 0, 1, len(images)))
        for (w, h, sz, off) in entries:
            f.write(struct.pack('<BBBBHHII',
                w if w < 256 else 0,
                h if h < 256 else 0,
                0, 0, 1, 32, sz, off))
        for data in image_data_list:
            f.write(data)

    print(f"✅ 已生成 {path}（{', '.join(str(s)+'px' for s in sizes)}）")

if __name__ == '__main__':
    import os
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'app.ico')
    save_ico(out)
