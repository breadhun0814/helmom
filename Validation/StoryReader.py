from pathlib import Path
from html import escape
import re
root=Path(__file__).resolve().parents[1]
parts={}
for row in (root/'Assets/StreamingAssets/Scenario/Story.txt').read_text(encoding='utf-8-sig').splitlines():
    if row.startswith('['):
        curr=row.strip('[]')
        parts[curr]=[]
    elif '|' in row: parts[curr].append(row.split('|',1)[1])
follow=(root/'Assets/FollowupFlow.cs').read_text(encoding='utf-8-sig').split('string[][] FollowLines=',1)[1].split('};',1)[0]
for i,block in enumerate(re.findall(r'new\[\]\{([^}]+)\}',follow)):
    parts[str(i)]=re.findall('"([^"]+)"',block)
assert len(parts['4'])==6
chapters=[
('School','01　마지막 칸에서만 자는 아이',''),
('Car','02　초대장에 그은 줄',''),
('Home','03　망원경이 있는 집',''),
('WalkTalk','04　열린 가방','학원으로 가던 도윤은 놀이터 계단 옆에서 민재를 만난다.'),
('Briefing','05　내가 하지 않은 말',''),
('Desk','06　전화를 빌리러 간 아이','쉬는 시간, 도윤은 학원 데스크까지 걸어간다.'),
('FirstBreak','07　처음으로 허락 없이',''),
('PhoneLeave','08　주머니 속의 휴대폰','분필 소리가 이어질 때마다 조금씩 움직인다. 선생님이 분필을 내려놓자 도윤은 얼른 몸을 낮춘다. 뒤돌아본 선생님이 다시 칠판을 향한다. 도윤은 뒷문을 빠져나간다.'),
('Confront','09　학원 앞에서',''),
('Reunion','10　은하분식의 빈 의자','도윤이 달리기 시작한다. 15초마다 휴대폰이 위치를 보낸다. 골목과 놀이터, 여러 건물을 오가며 열쇠 다섯 개를 모으는 사이 엄마가 한 명씩 늘어난다. 세 번째에는 불과 5m 앞에 또 한 명이 나타나고, 네 번째에는 거대한 모습으로 길을 막는다. 도윤은 스케치로 우회로를 확인하고 엄마가 지키지 않는 쪽으로 돌아 분식집에 닿는다.'),
('ReturnEnding','선택 1　오후 4시 10분','도윤은 엄마 차에 탄다.'),
('UncleEnding','선택 2　삼촌에게 전화한다','도윤은 사장님이 내어 준 전화기를 집어 든다.'),
('0','삼촌 집에서',''),
('1','수요일 아침, 다시 학교','도윤은 위치 공유가 연결되지 않은 새 휴대폰을 받아 들고 삼촌 집에서 하룻밤을 보낸다.'),
('2','교무실에서 걸려 온 전화','엄마가 교실까지 들어온다. 도윤은 네 층의 복도와 세 계단을 오가며 열쇠 다섯 개를 모은다. 화장실 칸을 안에서 잠그고 발소리가 멀어지기를 기다린다. 마침내 1층 교무실에 도착해 보관함을 열고 삼촌에게 전화를 건다.'),
('3','운동장으로 나간 어른들',''),
('4','헬맘','경찰이 서진을 데리고 나간다. 그 모습을 아이 둘이 지켜본다.'),
('TalkEnding','선택 3　유리문 앞에서','다시 은하분식. 이번에는 도윤이 사장님 곁에서 엄마와 직접 이야기하기로 한다.'),
('AfterClass','목요일의 활동지',''),
('Pencil','첫 번째 칸부터 끝까지','')]
page=['''<!doctype html><html lang="ko"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>헬맘 · 내가 한 말</title><style>body{margin:0 auto;max-width:720px;padding:6vh 6vw 15vh;background:#f6f4ed;color:#232a27;font:18px/1.92 "Malgun Gothic",sans-serif;word-break:keep-all}h1{font-size:2.6em;line-height:1.25}h2{margin:3em 0 .9em;font-size:1.4em;border-top:1px solid #c9cec3;padding-top:1em}b,a,small{color:#256455}b{display:inline-block;min-width:4em}p{margin:.8em 0}aside{border-left:3px solid #ad814a;padding-left:1em;margin:1em 0;color:#674823}nav{display:flex;flex-wrap:wrap;gap:1em}a{padding:.2em .4em}footer{margin-top:3em}strong{display:block;padding:1em;background:#e2e9df}@media print{nav{display:none}h2{break-after:avoid}p{break-inside:avoid}}</style><body id="top"><small>헬맘　/　전체 이야기와 세 가지 결말</small><h1>내가 한 말</h1><p>중학교 3학년 이도윤과 엄마 한서진의 이야기. 대사와 장면 설명은 게임 원문을 따랐고, 갈색 단락은 플레이 구간을 연결해 쓴 설명이다. 은하분식에 도착한 뒤 세 갈래로 나뉜다.</p>''']
nav='<nav><a href="#ReturnEnding">1　엄마 차</a><a href="#UncleEnding">2　삼촌과 학교 추격</a><a href="#TalkEnding">3　직접 대화</a></nav>'
page.append(nav)
for k,title,bridge in chapters:
    if k=='ReturnEnding':page.append('<h2>도윤은 누구에게 먼저 말할까?</h2>'+nav)
    page.append(f'<h2 id="{k}">{title}</h2>')
    if bridge:page.append('<aside>'+bridge+'</aside>')
    for row in parts[k]:
        a,sep,b=row.partition('  ')
        page.append('<p>'+('<b>'+escape(a)+'</b>'+escape(b) if sep else escape(row))+'</p>')
    if k in ('ReturnEnding','4','Pencil'):
        page.append('<strong>'+{'ReturnEnding':'아무 일 없었어.','4':'도윤은 선생님과 삼촌 옆에서 자신의 말을 끝까지 했다. 누군가 대신 고른 대답이 아니었다.','Pencil':'상담 안내문은 여전히 엄마 앞에 놓여 있다.'}[k]+'</strong>'+nav)
page.append('<footer><a href="#top">처음으로 ↑</a></footer></body></html>')
(root.parent/'헬맘-전체스토리-수정판.html').write_text(''.join(page),encoding='utf-8')
print(len(chapters),sum(len(parts[k]) for k,_,_ in chapters))