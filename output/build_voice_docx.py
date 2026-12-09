from pathlib import Path
import json
import re
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.enum.text import WD_ALIGN_PARAGRAPH

root = Path(__file__).resolve().parent
source = (root / 'DarkGod_求职视频讲解词_按指定顺序版.txt').read_text(encoding='utf-8-sig')
shots = []
for match in re.finditer(r'^镜头 (\d{2})　\d{2}:\d{2}～\d{2}:\d{2}　(.+?)\n(.*?)(?=^镜头 \d{2}　|\Z)', source, re.M | re.S):
    number, title, block = match.groups()
    voice = block.split('照读口播：', 1)[1].split('代码定位：', 1)[0]
    paragraphs = re.findall(r'^\[[^\]]+\]“(.+)”\s*$', voice, re.M)
    assert paragraphs, number
    shots.append({'number': number, 'title': title, 'paragraphs': paragraphs})
assert len(shots) == 28
extras = re.findall(r'^可选补充口播：“(.+)”\s*$', source, re.M)
assert len(extras) == 2
shots[6]['paragraphs'].insert(2, extras[0])
shots[1]['paragraphs'].insert(-1, extras[1])

doc = Document()
section = doc.sections[0]
section.page_width = Inches(8.5)
section.page_height = Inches(11)
section.top_margin = section.bottom_margin = Inches(1)
section.left_margin = section.right_margin = Inches(1)
for style_name, size in [('Normal', 12), ('Title', 18), ('Heading 1', 15), ('Footer', 10)]:
    style = doc.styles[style_name]
    style.font.name = 'Times New Roman'
    style.font.size = Pt(size)
    style.font.color.rgb = RGBColor(0, 0, 0)
    fonts = style.element.get_or_add_rPr().get_or_add_rFonts()
    for attr in list(fonts.attrib):
        if 'Theme' in attr:
            del fonts.attrib[attr]
    fonts.set(qn('w:ascii'), 'Times New Roman')
    fonts.set(qn('w:hAnsi'), 'Times New Roman')
    fonts.set(qn('w:eastAsia'), 'Times New Roman')
normal = doc.styles['Normal'].paragraph_format
normal.line_spacing = 1.1
normal.space_before = Pt(0)
normal.space_after = Pt(6)
normal.widow_control = True
heading = doc.styles['Heading 1'].paragraph_format
heading.space_before = Pt(12)
heading.space_after = Pt(6)
heading.keep_with_next = True
for border in doc.styles['Title'].element.xpath('./w:pPr/w:pBdr/w:bottom'):
    border.set(qn('w:val'), 'nil')

doc.add_paragraph('DarkGod 作品视频口播稿', 'Title')
for shot in shots:
    doc.add_heading(f"镜头 {shot['number']}　{shot['title']}", level=1)
    for text in shot['paragraphs']:
        doc.add_paragraph(text)
footer = section.footer.paragraphs[0]
footer.alignment = WD_ALIGN_PARAGRAPH.CENTER
field = OxmlElement('w:fldSimple')
field.set(qn('w:instr'), 'PAGE')
footer._p.append(field)
doc.core_properties.title = 'DarkGod 作品视频口播稿'
doc.core_properties.subject = '按镜头顺序整理的完整口播'
doc.core_properties.author = ''
doc.core_properties.last_modified_by = ''
output = root / 'DarkGod作品视频口播稿.docx'
doc.save(output)
saved = Document(output)
headings = [p.text for p in saved.paragraphs if p.style.name == 'Heading 1']
body = [p.text for p in saved.paragraphs if p.style.name == 'Normal']
expected = [text for shot in shots for text in shot['paragraphs']]
assert body == expected
assert len(headings) == 28
assert not any('代码定位：' in p or '录制备注：' in p or '照读口播：' in p for p in body)
report = {'file': str(output), 'shots': len(headings), 'voice_paragraphs': len(body), 'voice_characters': sum(map(len, body)), 'extra_voice_paragraphs_merged': len(extras), 'text_verification': 'passed'}
(root / 'voice_docx_check.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(report, ensure_ascii=False))
