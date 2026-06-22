# -*- coding: utf-8 -*-
import os
from reportlab.lib.pagesizes import A4
from reportlab.lib.units import mm
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY
from reportlab.lib.colors import HexColor, black
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, PageBreak, Table, TableStyle
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont

LQ='\u201c'; RQ='\u201d'; DASH='\u2014'
COVER_LINE=f"{DASH}{DASH} AI大模型赋能智慧建筑运维的机遇与实践 {DASH}{DASH}"

FD="C:/Windows/Fonts"
pdfmetrics.registerFont(TTFont('SimSun',os.path.join(FD,'simsun.ttc'),subfontIndex=0))
pdfmetrics.registerFont(TTFont('SimHei',os.path.join(FD,'simhei.ttf')))
pdfmetrics.registerFont(TTFont('SimKai',os.path.join(FD,'simkai.ttf')))
pdfmetrics.registerFont(TTFont('MSYH',os.path.join(FD,'msyh.ttc'),subfontIndex=0))
pdfmetrics.registerFont(TTFont('MSYHBD',os.path.join(FD,'msyhbd.ttc'),subfontIndex=0))
pdfmetrics.registerFont(TTFont('SimSunBold',os.path.join(FD,'simsunb.ttf')))

CP=HexColor('#1a3a5c'); CA=HexColor('#2c7a8c'); CD=HexColor('#1a1a2e'); CG=HexColor('#888888')

s_ct=ParagraphStyle('ct',fontName='SimHei',fontSize=28,leading=38,alignment=TA_CENTER,textColor='white',spaceAfter=10*mm)
s_cs=ParagraphStyle('cs',fontName='SimSun',fontSize=14,leading=22,alignment=TA_CENTER,textColor=HexColor('#d0dde8'),spaceAfter=6*mm)
s_ci=ParagraphStyle('ci',fontName='SimSun',fontSize=11,leading=18,alignment=TA_CENTER,textColor=HexColor('#a0b0c0'))
s_h1=ParagraphStyle('h1',fontName='SimHei',fontSize=18,leading=26,spaceBefore=8*mm,spaceAfter=4*mm,textColor=CP)
s_h2=ParagraphStyle('h2',fontName='SimHei',fontSize=14,leading=20,spaceBefore=6*mm,spaceAfter=3*mm,textColor=CA)
s_h3=ParagraphStyle('h3',fontName='SimHei',fontSize=12,leading=18,spaceBefore=4*mm,spaceAfter=2*mm,textColor=CD)
s_body=ParagraphStyle('body',fontName='SimSun',fontSize=10.5,leading=18,alignment=TA_JUSTIFY,spaceAfter=2*mm,firstLineIndent=21,textColor=black)
s_bni=ParagraphStyle('bni',fontName='SimSun',fontSize=10.5,leading=18,alignment=TA_JUSTIFY,spaceAfter=2*mm,textColor=black)
s_bul=ParagraphStyle('bul',fontName='SimSun',fontSize=10.5,leading=18,leftIndent=8*mm,bulletIndent=4*mm,spaceBefore=1,spaceAfter=1,textColor=black)
s_toc=ParagraphStyle('toc',fontName='SimSun',fontSize=12,leading=24)
s_toc2=ParagraphStyle('toc2',fontName='SimSun',fontSize=11,leading=22,leftIndent=8*mm,textColor=CA)
s_ref=ParagraphStyle('ref',fontName='SimSun',fontSize=9.5,leading=16,spaceAfter=1.5*mm)

class NC:
    def __init__(self,c): self.c=c
    def __getattr__(self,n): return getattr(self.c,n)
    def showPage(self):
        self.c.saveState();self._f();self.c.restoreState();self.c.showPage()
    def save(self):
        self.c.saveState();self._f();self.c.restoreState();self.c.save()
    def _f(self):
        pg=self.c._pageNumber
        if pg<=1: return
        w,h=A4
        self.c.setFont('SimSun',8);self.c.setFillColor(CG)
        self.c.setStrokeColor(HexColor('#d0d0d0'));self.c.setLineWidth(0.5)
        self.c.line(25*mm,18*mm,w-25*mm,18*mm)
        self.c.drawString(25*mm,12*mm,"建筑运维大模型应用场景分析报告")
        self.c.drawRightString(w-25*mm,12*mm,f"第 {pg} 页")

out=r"C:\Users\haigang\Desktop\DeepSeek TUI\建筑运维大模型应用场景分析报告.pdf"
doc=SimpleDocTemplate(out,pagesize=A4,leftMargin=25*mm,rightMargin=25*mm,topMargin=25*mm,bottomMargin=25*mm,title='建筑运维大模型应用场景分析报告')
S=[];W=A4[0]-50*mm

def H1(t): S.append(Paragraph(t,s_h1))
def H2(t): S.append(Paragraph(t,s_h2))
def H3(t): S.append(Paragraph(t,s_h3))
def P(t): S.append(Paragraph(t,s_body))
def PN(t): S.append(Paragraph(t,s_bni))
def BL(t): S.append(Paragraph(f"• {t}",s_bul))
def SP(hh=3): S.append(Spacer(1,hh*mm))
def BR(): S.append(PageBreak())

print("Script base OK, building content...")
