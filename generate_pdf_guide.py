import os
from reportlab.lib.pagesizes import A4
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, HRFlowable
from reportlab.pdfgen import canvas

pdf_path = r"d:\repos\Wikipedia - EuroLeague25-26 - Api\Wikipedia - EuroLeague25-26.Console\Kullanim_Kilavuzu.pdf"

class NumberedCanvas(canvas.Canvas):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, **kwargs)
        self._saved_page_states = []

    def showPage(self):
        self._saved_page_states.append(dict(self.__dict__))
        self._startPage()

    def save(self):
        num_pages = len(self._saved_page_states)
        for state in self._saved_page_states:
            self.__dict__.update(state)
            self.draw_page_decorations(num_pages)
            super().showPage()
        super().save()

    def draw_page_decorations(self, page_count):
        self.saveState()
        self.setFont("Helvetica", 9)
        self.setFillColor(colors.HexColor("#666666"))
        
        if self._pageNumber > 1:
            self.drawString(54, 800, "Wikipedia Basketbol Fikstur Olusturucu - Kullanım Kılavuzu")
            self.setStrokeColor(colors.HexColor("#E0E0E0"))
            self.setLineWidth(0.5)
            self.line(54, 792, 541, 792)
        
        footer_text = f"Sayfa {self._pageNumber} / {page_count}"
        self.drawRightString(541, 36, footer_text)
        self.drawString(54, 36, "EuroLeague & EuroCup Fikstur Otomasyonu")
        self.setStrokeColor(colors.HexColor("#E0E0E0"))
        self.setLineWidth(0.5)
        self.line(54, 48, 541, 48)
        
        self.restoreState()

doc = SimpleDocTemplate(
    pdf_path,
    pagesize=A4,
    leftMargin=54,
    rightMargin=54,
    topMargin=54,
    bottomMargin=54
)

styles = getSampleStyleSheet()

primary_color = colors.HexColor("#1A365D")
secondary_color = colors.HexColor("#2B6CB0")
dark_neutral = colors.HexColor("#2D3748")

title_style = ParagraphStyle(
    'DocTitle',
    parent=styles['Heading1'],
    fontName='Helvetica-Bold',
    fontSize=22,
    leading=26,
    textColor=primary_color,
    spaceAfter=6
)

subtitle_style = ParagraphStyle(
    'DocSubtitle',
    parent=styles['Normal'],
    fontName='Helvetica',
    fontSize=12,
    leading=16,
    textColor=secondary_color,
    spaceAfter=15
)

h1_style = ParagraphStyle(
    'H1Style',
    parent=styles['Heading2'],
    fontName='Helvetica-Bold',
    fontSize=14,
    leading=18,
    textColor=primary_color,
    spaceBefore=14,
    spaceAfter=8,
    keepWithNext=True
)

body_style = ParagraphStyle(
    'BodyTextCustom',
    parent=styles['BodyText'],
    fontName='Helvetica',
    fontSize=10,
    leading=14,
    textColor=dark_neutral,
    spaceAfter=6
)

bullet_style = ParagraphStyle(
    'BulletCustom',
    parent=body_style,
    leftIndent=15,
    bulletIndent=5,
    spaceAfter=4
)

box_style = ParagraphStyle(
    'BoxText',
    parent=body_style,
    fontName='Helvetica',
    fontSize=9.5,
    leading=13.5,
    textColor=colors.HexColor("#1A202C")
)

story = []

story.append(Paragraph("Wikipedia Basketbol Fikstur Olusturucu", title_style))
story.append(Paragraph("Adım Adım Kolay Kullanım Kılavuzu (Yazılım Bilgisi Gerektirmez)", subtitle_style))
story.append(HRFlowable(width="100%", thickness=2, color=primary_color, spaceAfter=15))

story.append(Paragraph("1. Program Nedir ve Ne Ise Yarar?", h1_style))
story.append(Paragraph(
    "Bu program, <b>EuroLeague</b> ve <b>EuroCup</b> resmi mac fiksturlerini internetten otomatik olarak ceker. "
    "Cekilen maclardaki takim ve salon isimlerini sizin belirlediginiz Excel dosyalarindaki Turkce ve Ingilizce Wikipedia karsiliklariyla eslestirir. "
    "Sonuc olarak Wikipedia sayfalarinda dogrudan kopyalayip yapistirabileceginiz hazir mac kutulari (.txt) ve detayli veri dosyasi (.json) uretir.",
    body_style
))
story.append(Spacer(1, 8))

story.append(Paragraph("2. Klasordeki Dosyalar Ne Anlama Gelir?", h1_style))
story.append(Paragraph("Program klasorunde kullanacaginiz ana dosyalar sunlardir:", body_style))

table_data = [
    [Paragraph("<b>Dosya Adi</b>", body_style), Paragraph("<b>Aciklama</b>", body_style)],
    [Paragraph("<b>Wikipedia - EuroLeague25-26.Console.exe</b>", body_style), Paragraph("Programi calistiran ana uygulama dosyasi.", body_style)],
    [Paragraph("<b>settings.ini</b>", body_style), Paragraph("Program ayarlarinin (klasor, dosya adlari, hafta sayisi) bulundugu metin dosyasi.", body_style)],
    [Paragraph("<b>euroleagueteams.xlsx</b>", body_style), Paragraph("Takimlarin kodlari, Turkce ve Ingilizce Wikipedia isimlerinin bulundugu Excel dosyasi.", body_style)],
    [Paragraph("<b>euroleaguevenues.xlsx</b>", body_style), Paragraph("Salonlarin orijinal isimleri, Turkce ve Ingilizce Wikipedia karsiliklari ile sehir/ulke bilgilerini iceren Excel dosyasi.", body_style)],
]

t = Table(table_data, colWidths=[200, 287])
t.setStyle(TableStyle([
    ('BACKGROUND', (0,0), (-1,0), colors.HexColor("#EDF2F7")),
    ('TEXTCOLOR', (0,0), (-1,0), primary_color),
    ('GRID', (0,0), (-1,-1), 0.5, colors.HexColor("#CBD5E0")),
    ('PADDING', (0,0), (-1,-1), 6),
    ('VALIGN', (0,0), (-1,-1), 'TOP'),
]))
story.append(t)
story.append(Spacer(1, 10))

story.append(Paragraph("3. Excel Dosyalarini Düzenleme (Takım ve Salon Ekleme)", h1_style))
story.append(Paragraph(
    "Excel dosyalarini Microsoft Excel veya ucretsiz bir ofis programi ile acip kolayca duzenleyebilirsiniz:",
    body_style
))
story.append(Paragraph("• <b>euroleagueteams.xlsx:</b>", bullet_style))
story.append(Paragraph("  - <b>code:</b> Takimin 3 harfli kisa kodu (Ornek: <i>IST</i>, <i>FEN</i>, <i>BES</i>).", bullet_style))
story.append(Paragraph("  - <b>wikiName:</b> Takimin Turkce Wikipedia'daki tam link ismi (Ornek: <i>Fenerbahce (basketbol takimi)|Fenerbahce Beko</i>).", bullet_style))
story.append(Paragraph("  - <b>wikiNameEN:</b> Takimin Ingilizce Wikipedia'daki tam link ismi (Ornek: <i>Fenerbahce Basketball|Fenerbahce Beko</i>).", bullet_style))
story.append(Paragraph("  - <b>countryCode:</b> Ulke kodu (Ornek: <i>TUR</i>, <i>ESP</i>, <i>GRE</i>).", bullet_style))
story.append(Paragraph("• <b>euroleaguevenues.xlsx:</b>", bullet_style))
story.append(Paragraph("  - <b>name:</b> Salonun API'deki orijinal ismi.", bullet_style))
story.append(Paragraph("  - <b>wikiName:</b> Salonun Turkce Wikipedia'daki ismi (Ornek: <i>Ulker Spor ve Etkinlik Salonu</i>).", bullet_style))
story.append(Paragraph("  - <b>wikiNameEN:</b> Salonun Ingilizce Wikipedia'daki ismi (Ornek: <i>Ulker Sports and Event Hall</i>).", bullet_style))
story.append(Paragraph("  - <b>city / country:</b> Salonun bulundugu sehir ve ulke.", bullet_style))
story.append(Spacer(1, 8))

story.append(Paragraph("4. Program Nasıl Calıstırılır? (Adım Adım)", h1_style))

steps_text = [
    "<b>1. Adim:</b> Klasordeki <b>Wikipedia - EuroLeague25-26.Console.exe</b> dosyasina cift tiklayarak acin.",
    "<b>2. Adim:</b> Konsol ekraninda <i>'Lutfen cekmek istediginiz turnuvayi secin'</i> sorusu gelecektir:<br/>"
    "&nbsp;&nbsp;&nbsp;&nbsp;<b>1</b> yazip Enter'a basarsaniz -> <b>EuroLeague</b> fiksturu cekilir.<br/>"
    "&nbsp;&nbsp;&nbsp;&nbsp;<b>2</b> yazip Enter'a basarsaniz -> <b>EuroCup</b> fiksturu cekilir.",
    "<b>3. Adim:</b> Ardindan <i>'Lutfen cikti dilini secin'</i> sorusu gelecektir:<br/>"
    "&nbsp;&nbsp;&nbsp;&nbsp;<b>1</b> yazip Enter'a basarsaniz -> <b>Turkce Wikipedia</b> sablonu (<i>Kapanabilir basketbol maci kutusu</i>) uretilir.<br/>"
    "&nbsp;&nbsp;&nbsp;&nbsp;<b>2</b> yazip Enter'a basarsaniz -> <b>Ingilizce Wikipedia</b> sablonu (<i>Basketball box</i>) uretilir.",
    "<b>4. Adim:</b> Program maclari haftalik olarak internetten ceker ve otomatik olarak dosyalarina kaydeder."
]

for s in steps_text:
    story.append(Paragraph(s, body_style))
    story.append(Spacer(1, 3))

story.append(Spacer(1, 8))

story.append(Paragraph("5. Uretilen Cikti Dosyalari", h1_style))
story.append(Paragraph("Islem bittiginde klasorde su iki yeni dosya olusur:", body_style))
story.append(Paragraph("• <b>euroleague_fixture.txt (veya eurocup_fixture.txt):</b> Wikipedia sayfalarina dogrudan kopyalayip yapistirabileceginiz metin dosyasidir. Mac kutulari arasinda birer satir bosluk birakilmistir.", bullet_style))
story.append(Paragraph("• <b>euroleague_fixture.json (veya eurocup_fixture.json):</b> Maclarin tum detaylarini iceren veri dosyasidir.", bullet_style))

story.append(Spacer(1, 8))

callout_data = [
    [Paragraph(
        "<b>[ONEMLI IPUCU] Eksik Takim ve Salon Uyarilari:</b><br/>"
        "Program calismayi bitirdiginde, eger internetten cekilen maclarda Excel dosyanizda bulunmayan yeni bir takim veya salon varsa konsol ekraninda sari/kirmizi uyari olarak listelenir (Ornegin: <i>BES (Besiktas Istanbul)</i>).<br/>"
        "Bu durumda yapmaniz gereken tek sey Excel dosyasini acip ilgili takimi veya salonu Turkce ve Ingilizce isimleriyle birlikte listeye eklemektir.",
        box_style
    )]
]

t_box = Table(callout_data, colWidths=[487])
t_box.setStyle(TableStyle([
    ('BACKGROUND', (0,0), (-1,-1), colors.HexColor("#FEFCBF")),
    ('BORDER', (0,0), (-1,-1), 1, colors.HexColor("#D69E2E")),
    ('PADDING', (0,0), (-1,-1), 10),
]))

story.append(t_box)

doc.build(story, canvasmaker=NumberedCanvas)
print(f"Successfully generated PDF guide at: {pdf_path}")
