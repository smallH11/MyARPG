from pathlib import Path
from html import escape
import re
from docx import Document

root = Path(__file__).resolve().parent
def sections(path):
    result = {}
    key = None
    for p in Document(path).paragraphs:
        if p.style.name == 'Heading 1':
            key = p.text
            result[key] = []
        elif key:
            result[key].append(p.text)
    return result
before = sections(root / 'voice_before_server_flow.docx')
after = sections(root / 'DarkGod作品视频口播稿.docx')
assert list(before) == list(after)
assert all(before[k] == after[k] for k in list(before)[1:])
assert before[next(iter(before))] != after[next(iter(after))]
source = (root / 'DarkGod_求职视频讲解词_按指定顺序版.txt').read_text(encoding='utf-8')
target = root / 'DarkGod_求职视频讲解词_按指定顺序版.html'
style = re.search(r'<style>.*?</style>', target.read_text(encoding='utf-8'), re.S)[0]
shots = re.findall(r'^镜头 (\d{2})　(\d{2}:\d{2})～(\d{2}:\d{2})　(.+)', source, re.M)
assert len(shots) == 28 and shots[0][1] == '00:00' and shots[-1][2] == '24:40'
assert all(shots[i][2] == shots[i+1][1] for i in range(27))
nav = ''.join(f'<a href="#shot{n}">{n} {escape(title)}</a>' for n, start, end, title in shots)
content = []
for line in source.splitlines():
    match = re.match(r'^镜头 (\d{2})　', line)
    safe = escape(line)
    if match:
        content.append(f'<h2 id="shot{match[1]}">{safe}</h2>')
    elif line.startswith(('==========', '【')):
        content.append(f'<h2>{safe}</h2>')
    elif line.startswith(('代码定位：', '录制备注：', '事实边界', '精确配置')):
        content.append(f'<p class="note">{safe}</p>')
    elif line.startswith('['):
        content.append(f'<p class="voice">{safe}</p>')
    elif line.strip():
        content.append(f'<p>{safe}</p>')
html = '<!doctype html><html lang="zh-CN"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>DarkGod 按指定顺序版</title>' + style + '</head><body><main><h1>DarkGod 求职视频讲解词</h1><p>28 个镜头，约 24 分 40 秒。已补充服务端启动、会话收包、NetSvc 排队与分发、业务校验、存档、回包及定时推送流程。</p><details open><summary>点击跳转到镜头</summary><nav>' + nav + '</nav></details>' + ''.join(content) + '</main></body></html>'
target.write_text(html, encoding='utf-8')
print('Verified: only shot 01 changed in Word; 28 shots; timeline continuous to 24:40; HTML updated.')
