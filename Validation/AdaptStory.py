"""Rebuild runtime scenario from the author's numbered revision, keeping save indices."""
from pathlib import Path
import sys,re,json
p=Path("Assets")
s=Path(sys.argv[1]).read_text(encoding='utf-8-sig').splitlines()
assert s[5].startswith('01') and s[354].startswith('도윤은')
s[41]='서진  학원까진 혼자 가도 돼. 근데 생일 파티는 안 돼. 수업 끝나면 바로 나와. 엄마가 앞에서 기다릴게.'
s[44]='도윤은 초대장 뒤에 적어 둔 ‘은하분식’에 줄을 그었다. 그 밑에 작게 썼다. ‘못 가더라도 민재한테는 내가 말하기.’'
s[47]='민재의 문자  내일 네 자리 비워 둔다! 작은 의자 위에 ‘도윤’이라고 적힌 사진이 왔다.'
s[49]='‘미안해. 나 내일…’ 도윤은 답장을 지웠다. 내일 한 번만 더 엄마한테 물어보고, 그래도 안 되면 직접 말할 생각이었다.'
s[93]='민재의 문자  야, 너 나랑 얘기하기 싫다고 했어? 너희 엄마가 우리 엄마한테 전화하셨대. 아까는 아무 말도 안 했잖아.'
s[95]='‘나 그런 말 한 적 없어.’ 도윤은 쓰다 지웠다. 보호자 앱에 이 문자도 뜰까 봐 겁이 났다.'
s[97]='도윤  엄마, 생일에 못 간다는 건 내가 말하려고 했어. 근데 나 민재랑 얘기하기 싫다고 한 적 없잖아.'
s[100]='초대장 뒤에는 ‘은하분식’ 위에 그은 줄과 그 아래 적은 한 문장이 있었다. ‘못 가더라도 민재한테는 내가 말하기.’'
s[110]='도윤  민재한테요. 오늘 생일에 못 간다고 제가 직접 말해 주기로 했거든요.'
s[117]='도윤  저 그런 말 안 했어요. 생일에 못 가는 거랑 민재랑 말도 하기 싫은 건 다르잖아요.'
s[119]='도윤이 초대장 뒷면을 내밀었다. 직원은 ‘내가 말하기’에서 잠시 눈길을 멈추더니 내선 번호를 눌렀다.'
s[121]='직원  어머님, 도윤이가 친구한테 직접 사정을 설명하고 싶대요. 잠깐 전화 한 통만 해도 될까요?'
s[149]='도윤  생일에 가지 말라고 하신 거 알아요. 근데 내가 민재랑 말하기도 싫다고 왜 그렇게 말했어요?'
s[329]='서진  여보세요, 민재 어머님. 아까 제가 잘못 말씀드렸어요. 생일에 못 가게 한 건 저예요. 도윤이는 민재랑 통화하기 싫다고 한 적 없어요. 죄송합니다.'
script={
'School':[7,9,'분필이 툭 떨어졌다. 졸던 민재가 벌떡 깨서 공책을 거꾸로 폈다. 도윤은 그 장면을 네 컷으로 그렸다. 마지막 칸에서만 민재는 계속 잔다.',13,14,15,16,17,21,22,23,25],
'Car':[30,32,33,34,35,36,38,40,41,44,47,49],
'Home':[54,'도윤은 새 샤프와 만화를 작은 종이봉투에 넣었다. 샤프를 산 날 엄마는 카드 결제 문자를 보자마자 전화했다. 공부에 필요한 물건인지부터 물었다.',58,60,63,65],
'WalkTalk':[72,75,79,80,81,'집 쪽을 보니 유리창에 하늘만 비쳤다. 어젯밤 망원경으로 봤을 땐 여기 서 있는 사람의 표정까지 또렷하게 보였는데.'],
'Briefing':[88,90,93,95,97,98,100,101],
'Desk':[108,109,110,112,114,115,116,117,119,121,123,125],
'FirstBreak':[130,132],
'PhoneLeave':[139,'도윤은 휴대폰을 주머니 깊숙이 찔러 넣었다. 잠금 화면의 초록색 위치 공유 아이콘이 깜빡였다.','가방 안에는 초대장과 선물, 진로 활동지가 있었다. 도윤은 계단 손잡이를 놓고 출입구로 달렸다.'],
'Confront':[146,148,149,150,151,152,154],
'Reunion':['녹슨 철문에 손바닥이 긁혔다. 봉투 끝에 피가 배었다. 가게 안에서 민재가 빈 의자 위에 둔 가방을 얼른 치웠다.',163,164,165,166,167,168,'사장님이 도윤의 손을 씻겨 주고 카운터에 밴드와 전화기를 놓았다. 숨이 찬 엄마가 문밖에서 유리창을 두드렸다.',172,174,176],
'ReturnEnding':[183,185,187,189,190,192],
'UncleEnding':[199,200,204,205,209,210,212,214,215,216,220,221,223],
'TalkEnding':[311,315,316,317,318,319,320,322,324,325,329,331],
'AfterClass':[336,338,340],
'Pencil':[345,346,347,349,351,352,354],
}
follow={1:list(range(228,238)),4:[244,245,246,250,251,255,258,262,263,264],6:[271,272,273,274,278],7:list(range(285,291)),8:[*range(297,302),303]}
actions={}
for row in (p/'Resources/Story.txt').read_text(encoding='utf-8-sig').splitlines():
 if row.startswith('['): a=actions[row[1:-1]]=[]
 elif '|' in row:a.append(row.split('|')[0])
actions['Car'][8:11]=['엄마 대답 듣기','초대장에 줄 긋기','민재 문자 읽기']
def line(i):
 v=s[i] if isinstance(i,int) else i
 if i==303:v=v.removeprefix("마지막  ")
 assert v and '|' not in v,i
 return v
data=[]
for key,rows in script.items():
 assert len(rows)==len(actions[key]),key
 data.append('['+key+']')
 data.extend(a+'|'+line(i) for a,i in zip(actions[key],rows))
folder=p/'StreamingAssets/Scenario'
folder.mkdir(exist_ok=True)
(folder/'Story.txt').write_text('\n'.join(data)+'\n',encoding='utf-8')
text=(p/'FollowupFlow.cs').read_text(encoding='utf-8-sig')
out=' static readonly string[][] FollowLines={null,\n'
for k in range(1,9):
 out+=(' new[]{'+',\n    '.join(json.dumps(line(i),ensure_ascii=False) for i in follow[k])+'},\n' if k in follow else ' null,\n')
out+=' };\n'
text=text[:text.index(' static readonly string[][] FollowLines')]+out+text[text.index(' void SaveFollowup'):]
(p/'FollowupFlow.cs').write_text(text,encoding='utf-8')
allrows=[line(i) for rows in [*script.values(),*follow.values()] for i in rows]
for n,v in enumerate(s):
 if '  ' in v and n not in (0,303) and v not in allrows:print('Missing:',n,v)
print('beats',len(allrows),'longest',max(map(len,allrows)))
speech=[v.split('  ',1) for v in allrows if '  ' in v and '문자  ' not in v and v!=s[97]]
(folder/'Lines.tsv').write_text(''.join('r%03d\t%s\t%s\n'%(n,name,words) for n,(name,words) in enumerate(speech)),encoding='utf-8')
print('voices',len(speech))