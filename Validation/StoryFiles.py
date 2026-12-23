from StoryReader import chapters,parts,root
from reportlab.pdfgen.canvas import Canvas
from reportlab.pdfbase import pdfmetrics as fm
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.colors import HexColor
from docx import Document
from docx.shared import Pt,RGBColor
from docx.oxml.ns import qn
from pypdf import PdfReader
import re
path=str(root.parent/'헬맘-전체스토리-수정판')
for f,n in [('M','malgun'),('B','malgunbd')]:fm.registerFont(TTFont(f,'C:/Windows/Fonts/'+n+'.ttf'))
groups=[[0],[1,2],[3,4],[5,6],[7,8],[9],[10],[11],[12],[13],[14],[15,16],[17],[18,19]]
c=Canvas(path+'.pdf',pagesize=(480,730));c.setTitle('헬맘 | 내가 한 말 · 전체 스토리');c.setAuthor('헬맘')
doc=Document()
for s in ('Normal','Heading 1','Title'):
    t=doc.styles[s];t.font.name='Malgun Gothic';t._element.rPr.rFonts.set(qn('w:eastAsia'),'맑은 고딕')
    t.font.color.rgb=RGBColor.from_string('173E39')
doc.styles['Normal'].font.size=Pt(11)
doc.add_heading('헬맘  |  내가 한 말',0)
intro='학교에서 시작해 은하분식에서 세 갈래로 나뉩니다. 갈색 문단은 조작 구간을 이어 쓴 설명입니다.'
doc.add_paragraph(intro)
txt=['헬맘  |  내가 한 말',intro]
ink='#1B2A2A';green='#146557';brown='#975624'
def rect(x,y,w,h,color):
    c.setFillColor(HexColor(color));c.rect(x,730-y-h,w,h,fill=1,stroke=0)
def line(x,y,v,sz,color=ink,font='M'):
    c.setFont(font,sz);c.setFillColor(HexColor(color));c.drawString(x,730-y,v)
def wrap(s,width,sz):
    row=''
    for word in s.split(' '):
        if fm.stringWidth(row+' '+word,'M',sz)>width:
            yield row;row=''
        row=(row+' '+word).strip()
    if row:yield row
def entries(i):
    k,title,bridge=chapters[i]
    if bridge:yield '연결',bridge
    for s in parts[k]:
        a,b,v=s.partition('  ')
        yield (a,v) if b else ('',s)
    if k=='4':yield '마지막','도윤은 선생님과 삼촌 옆에서 자신의 말을 끝까지 했다. 누군가 대신 고른 대답이 아니었다.'
def draw(n,group,size,real=False):
    y=64
    for i in group:
        k,title,_=chapters[i];y+=29
        if real:
            c.bookmarkPage(k);c.addOutlineEntry(title,k)
            line(34,y,title,18,green,'B')
            doc.add_heading(title,1);txt.extend(['',title,''])
        y+=31
        for speaker,body in entries(i):
            x=111 if speaker else 35
            if real:
                p=doc.add_paragraph()
                if speaker:
                    line(35,y,speaker,10,brown if speaker=='연결' else green,'B')
                    p.add_run(speaker+'   ').bold=True
                r=p.add_run(body)
                if speaker=='연결':r.font.color.rgb=RGBColor.from_string('975624')
                txt.append((speaker+'  ' if speaker else '')+body)
            for row in wrap(body,445-x,size):
                if real:line(x,y,row,size,brown if speaker=='연결' else ink)
                y+=size*1.58
            y+=size*.62
        y+=5
    return y
for n,g in enumerate(groups,1):
    rect(0,0,480,730,'#FBFAF6');rect(34,48,412,1,'#B8CAC3')
    line(34,34,'헬맘    /    내가 한 말',11,green,'B')
    line(358,34,'전체 이야기    %02d'%n,10,ink)
    size=13.5
    while draw(n,g,size)>(552 if n==1 else 684):size-=.25
    bottom=draw(n,g,size,True)
    print(n,size,int(bottom))
    if n==1:
        line(34,579,'은하분식에서 갈라지는 세 가지 결말',12,green,'B')
        line(34,606,'아래 제목을 누르면 해당 결말로 이동합니다.',10)
        line(34,629,'갈색 문단은 조작 구간을 이어 쓴 설명입니다.',10,brown)
    rect(34,682,412,1,'#B8CAC3')
    for a,b,k in [(34,'처음','School'),(120,'1   엄마 차','ReturnEnding'),(227,'2   삼촌과 학교','UncleEnding'),(363,'3   직접 대화','TalkEnding')]:
        line(a,705,b,10,green,'B');c.linkRect('',k,(a,15,a+80,40),relative=0,thickness=0)
    c.showPage()
c.save();doc.save(path+'.docx')
(root.parent/'헬맘-전체스토리-수정판.txt').write_text('\n\n'.join(txt),encoding='utf-8-sig')
pdf=PdfReader(path+'.pdf')
assert len(pdf.pages)==len(groups)
s=re.sub(r'\s+','',''.join(p.extract_text() for p in pdf.pages))
assert all(re.sub(r'\s+','',row) in s for k,_,_ in chapters for row in parts[k])