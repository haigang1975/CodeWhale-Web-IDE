
# -*- coding: utf-8 -*-
import os
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, HRFlowable
from reportlab.lib import colors
from reportlab.lib.units import mm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY
from reportlab.platypus.flowables import Flowable
from datetime import datetime

# 注册字体
FONT_DIR = "C:/Windows/Fonts/"
pdfmetrics.registerFont(TTFont("MSYH", os.path.join(FONT_DIR, "msyh.ttc"), subfontIndex=0))
pdfmetrics.registerFont(TTFont("MSYHBold", os.path.join(FONT_DIR, "msyhbd.ttc"), subfontIndex=0))
pdfmetrics.registerFont(TTFont("SimHei", os.path.join(FONT_DIR, "simhei.ttf")))
pdfmetrics.registerFont(TTFont("SimSun", os.path.join(FONT_DIR, "simsun.ttc"), subfontIndex=0))

# 样式
s_cover_title = ParagraphStyle("CT", fontName="MSYHBold", fontSize=28, leading=36, alignment=TA_CENTER, textColor=colors.HexColor("#1a237e"), spaceAfter=20)
s_cover_sub = ParagraphStyle("CS", fontName="MSYH", fontSize=16, leading=22, alignment=TA_CENTER, textColor=colors.HexColor("#37474f"), spaceAfter=12)
s_cover_date = ParagraphStyle("CD", fontName="MSYH", fontSize=12, leading=16, alignment=TA_CENTER, textColor=colors.HexColor("#78909c"))
s_h1 = ParagraphStyle("H1", fontName="MSYHBold", fontSize=22, leading=30, textColor=colors.HexColor("#1a237e"), spaceBefore=20, spaceAfter=12)
s_h2 = ParagraphStyle("H2", fontName="MSYHBold", fontSize=16, leading=22, textColor=colors.HexColor("#283593"), spaceBefore=16, spaceAfter=8)
s_h3 = ParagraphStyle("H3", fontName="MSYHBold", fontSize=14, leading=18, textColor=colors.HexColor("#3949ab"), spaceBefore=12, spaceAfter=6)
s_body = ParagraphStyle("B", fontName="MSYH", fontSize=11, leading=18, alignment=TA_JUSTIFY, textColor=colors.HexColor("#212121"), spaceBefore=4, spaceAfter=4, firstLineIndent=22)
s_body_ni = ParagraphStyle("BN", fontName="MSYH", fontSize=11, leading=18, alignment=TA_JUSTIFY, textColor=colors.HexColor("#212121"), spaceBefore=4, spaceAfter=4)
s_label = ParagraphStyle("L", fontName="MSYHBold", fontSize=11, leading=16, textColor=colors.HexColor("#1a237e"))
s_value = ParagraphStyle("V", fontName="MSYH", fontSize=11, leading=16, textColor=colors.HexColor("#37474f"))
s_desc = ParagraphStyle("D", fontName="MSYH", fontSize=10.5, leading=17, alignment=TA_JUSTIFY, textColor=colors.HexColor("#424242"), firstLineIndent=21)
s_end = ParagraphStyle("E", fontName="MSYH", fontSize=12, leading=16, alignment=TA_CENTER, textColor=colors.HexColor("#78909c"))
s_footer = ParagraphStyle("F", fontName="MSYH", fontSize=9, leading=12, alignment=TA_CENTER, textColor=colors.HexColor("#9e9e9e"))

class ColorBar(Flowable):
    def __init__(self, width, height, color):
        Flowable.__init__(self)
        self.width = width
        self.height = height
        self.color = color
    def draw(self):
        self.canv.setFillColor(self.color)
        self.canv.rect(0, 0, self.width, self.height, fill=1, stroke=0)

def on_page(canvas, doc):
    canvas.saveState()
    canvas.setFont("MSYH", 8)
    canvas.setFillColor(colors.HexColor("#9e9e9e"))
    canvas.drawString(20*mm, A4[1]-15*mm, "\u667a\u6167\u517b\u8001\u9879\u76ee\u6848\u4f8b\u6c47\u7f16\uff082023-2025\uff09")
    canvas.drawRightString(A4[0]-20*mm, A4[1]-15*mm, "\u5185\u90e8\u53c2\u8003\u8d44\u6599")
    canvas.setFont("MSYH", 8)
    canvas.drawCentredString(A4[0]/2, 15*mm, f"\u2014 {doc.page} \u2014")
    canvas.setStrokeColor(colors.HexColor("#1a237e"))
    canvas.setLineWidth(0.5)
    canvas.line(20*mm, 20*mm, A4[0]-20*mm, 20*mm)
    canvas.restoreState()

def on_first_page(canvas, doc):
    pass

print("Styles and fonts ready.")
