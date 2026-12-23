using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class SchoolInterior {
 static readonly Color ivory=new Color(.85f,.84f,.78f), steel=new Color(.34f,.38f,.36f), oak=new Color(.62f,.48f,.29f);
 static Transform Part(string n,Vector3 p,Vector3 s,Color c,int material=-1){var t=Box(n,p,s,c);if(material>=0)SchoolMaterials.Apply(t,material==0?2:material==1?1:4);else if(c==steel)SchoolMaterials.Apply(t,3);if(n.Contains("상판")||n.Contains("합판")||n.Contains("테두리")){t.GetComponent<MeshFilter>().sharedMesh=Rounded(s,.008f);t.localScale=Vector3.one;var collider=t.GetComponent<BoxCollider>();if(collider!=null)collider.size=s;}return t;}
 static readonly System.Collections.Generic.Dictionary<(Vector3,float),Mesh> roundedCache=new System.Collections.Generic.Dictionary<(Vector3,float),Mesh>();
 internal static Mesh Rounded(Vector3 size,float radius){
  var key=(size,radius);
  if(roundedCache.TryGetValue(key,out var cached))return cached;
  var vertices=new System.Collections.Generic.List<Vector3>();var normals=new System.Collections.Generic.List<Vector3>();var indices=new System.Collections.Generic.List<int>();var uv=new System.Collections.Generic.List<Vector2>();
  Vector3 h=size*.5f;radius=Mathf.Min(radius,Mathf.Min(h.x,Mathf.Min(h.y,h.z))*.8f);Vector3 core=h-Vector3.one*radius;
  float Coord(int i,float half){float[] values={-half,-half+radius,-half+2*radius,0,half-2*radius,half-radius,half};return values[i];}
  for(int axis=0;axis<3;axis++)foreach(int sign in new[]{-1,1}){
   int start=vertices.Count,a=(axis+1)%3,b=(axis+2)%3;
   for(int y=0;y<7;y++)for(int x=0;x<7;x++){
    Vector3 point=Vector3.zero;point[axis]=h[axis]*sign;point[a]=Coord(x,h[a]);point[b]=Coord(y,h[b]);
    Vector3 center=new Vector3(Mathf.Clamp(point.x,-core.x,core.x),Mathf.Clamp(point.y,-core.y,core.y),Mathf.Clamp(point.z,-core.z,core.z));Vector3 normal=(point-center).normalized;
    vertices.Add(center+normal*radius);normals.Add(normal);uv.Add(new Vector2(x/6f,y/6f));
   }
   for(int y=0;y<6;y++)for(int x=0;x<6;x++){int i=start+y*7+x;if(sign>0)indices.AddRange(new[]{i,i+1,i+8,i,i+8,i+7});else indices.AddRange(new[]{i,i+8,i+1,i,i+7,i+8});}
  }
  var mesh=new Mesh{name="모서리를 둥글린 교실 가구"};mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();roundedCache[key]=mesh;return mesh;
 }
 static void Glass(string name,Vector3 p,Vector3 s){var t=Part(name,p,s,Color.white);var m=new Material(Resources.Load<Shader>("SchoolGlass"));m.color=new Color(.65f,.78f,.82f,.16f);t.GetComponent<Renderer>().sharedMaterial=m;}
 internal static void Build(){
  var reflection=new GameObject("교실 바닥과 가구의 실내 반사").AddComponent<ReflectionProbe>();reflection.transform.SetParent(BuildParent);reflection.transform.position=new Vector3(1200,1.45f,.5f);reflection.mode=UnityEngine.Rendering.ReflectionProbeMode.Realtime;reflection.refreshMode=UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;reflection.timeSlicingMode=UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;reflection.resolution=128;reflection.size=new Vector3(10,3.3f,12);reflection.boxProjection=true;reflection.intensity=.65f;reflection.farClipPlane=22;
  var floor=Part("교실 테라조 바닥",new Vector3(1200,-.13f,0),new Vector3(10,.26f,12),ivory,2);floor.gameObject.layer=9;
  var floorMaterial=new Material(SchoolMaterials.Get(4));floorMaterial.shader=Resources.Load<Shader>("ClassroomContact");floor.GetComponent<Renderer>().sharedMaterial=floorMaterial;
  foreach(float side in new[]{-1f,1f}){
   var wallPanel=Part("복도와 창가 하단 연녹색 보호도장",new Vector3(1200+side*4.86f,.48f,0),new Vector3(.025f,.94f,12),ivory);SchoolMaterials.Apply(wallPanel,3);
  }
  Part("교실 앞벽",new Vector3(1200,1.6f,6),new Vector3(10,3.2f,.18f),ivory,0);
  Part("교실 뒤벽",new Vector3(1200,1.6f,-6),new Vector3(10,3.2f,.18f),ivory,0);
  // Actual window openings: no opaque wall behind the glazing.
  foreach(float y in new[]{.49f,2.99f}) Part("창가 벽체",new Vector3(1195,y,0),new Vector3(.2f,y<1?.98f:.42f,12),ivory,0);
  for(int i=0;i<4;i++) Part("창 사이 구조 기둥",new Vector3(1195,1.85f,-6+i*4),new Vector3(.25f,1.8f,.28f),ivory,0);
  for(int i=0;i<3;i++){
   float z=-4+i*4;
   foreach(float y in new[]{1.02f,2.77f}) Part("알루미늄 창틀",new Vector3(1195.12f,y,z),new Vector3(.15f,.07f,3.76f),ivory);
   for(int bar=0;bar<5;bar++) Part("미닫이창 세로 프레임",new Vector3(1195.13f,1.9f,z-1.86f+bar*.93f),new Vector3(.13f,1.72f,.045f),ivory);
   Glass("교실 투명 유리",new Vector3(1195.09f,1.9f,z),new Vector3(.02f,1.68f,3.7f));
   Part("창턱",new Vector3(1195.25f,.98f,z),new Vector3(.4f,.075f,3.9f),ivory);
  }
  Part("복도 쪽 벽 중앙",new Vector3(1205,1.6f,0),new Vector3(.18f,3.2f,6.5f),ivory,0);
  foreach(float z in new[]{-4.6f,4.6f}){
   Part("출입문 위 인방",new Vector3(1205,2.86f,z),new Vector3(.18f,.68f,2.8f),ivory,0);
   Part("교실 미닫이문 하부",new Vector3(1205,.5f,z),new Vector3(.075f,1f,2.58f),oak,1);
   Part("교실 미닫이문 상부",new Vector3(1205,2.42f,z),new Vector3(.075f,.16f,2.58f),oak,1);
   foreach(float edge in new[]{-1.32f,1.32f})Part("출입문 알루미늄 문설주",new Vector3(1204.91f,1.27f,z+edge),new Vector3(.12f,2.54f,.055f),ivory);
   foreach(float side in new[]{-.67f,.67f}){
    foreach(float edge in new[]{-.56f,.56f})Part("문 유리 테두리",new Vector3(1204.94f,1.67f,z+side+edge),new Vector3(.055f,1.35f,.04f),steel);
    Glass("출입문 망입유리",new Vector3(1204.99f,1.67f,z+side),new Vector3(.025f,1.33f,1.08f));
    Part("미닫이문 손잡이",new Vector3(1204.82f,1.04f,z+side*.3f),new Vector3(.045f,.19f,.035f),steel);
   }
  }
  Part("교실 복도 바닥",new Vector3(1206.6f,-.13f,0),new Vector3(3.1f,.26f,12),ivory,2);
  Part("복도 반대 벽",new Vector3(1208.2f,1.6f,0),new Vector3(.15f,3.2f,12),ivory,0);
  Part("교실 천장",new Vector3(1200,3.23f,0),new Vector3(10,.15f,12),ivory,0);
  for(int a=-2;a<=2;a++) Part("천장 텍스 이음",new Vector3(1200+a*2,3.145f,0),new Vector3(.012f,.008f,12),new Color(.65f,.65f,.62f));
  for(int a=-5;a<=5;a++)Part("천장 텍스 가로 이음",new Vector3(1200,3.145f,a),new Vector3(10,.008f,.012f),new Color(.65f,.65f,.62f));
  foreach(float x in new[]{1197.5f,1200f,1202.5f})foreach(float z in new[]{-2.7f,1.8f}){
   Part("형광등 금속 하우징",new Vector3(x,3.08f,z),new Vector3(.32f,.1f,1.25f),steel);
   Part("형광등 확산 커버",new Vector3(x,3.015f,z),new Vector3(.27f,.035f,1.17f),Color.white);
   var l=new GameObject("교실 천장 조명").AddComponent<Light>();l.transform.SetParent(BuildParent);l.transform.position=new Vector3(x,2.85f,z);l.type=LightType.Point;l.range=5;l.intensity=.65f;l.color=new Color(1,.98f,.93f);
  }
  foreach(float z in new[]{-2f,2.2f}){
   var daylight=new GameObject("창문에서 들어오는 부드러운 자연광").AddComponent<Light>();daylight.transform.SetParent(BuildParent);daylight.transform.position=new Vector3(1195.45f,2.5f,z);daylight.transform.rotation=Quaternion.LookRotation(new Vector3(1,-.28f,.18f));daylight.type=LightType.Spot;daylight.spotAngle=112;daylight.range=13;daylight.intensity=1.7f;daylight.color=new Color(1,.96f,.87f);daylight.shadows=z<0?LightShadows.Soft:LightShadows.None;daylight.shadowStrength=.4f;daylight.shadowBias=.015f;daylight.shadowNormalBias=.05f;daylight.renderMode=LightRenderMode.ForcePixel;
  }
  foreach(float x in new[]{1195.15f,1204.85f})Part("비닐 걸레받이",new Vector3(x,.06f,0),new Vector3(.05f,.12f,12),steel);
  // A real outdoor volume gives the windows depth without a pasted backdrop.
  Part("창밖 운동장",new Vector3(1184,-.3f,0),new Vector3(20,.2f,35),new Color(.52f,.43f,.3f));
  for(int i=0;i<6;i++) Tree(1187,-10+i*4,-.2f,5);
  Part("맞은편 학교 건물",new Vector3(1168,4,0),new Vector3(5,8,32),ivory,0);
  for(int r=0;r<3;r++)for(int c=0;c<9;c++)Part("맞은편 교사동 창문",new Vector3(1170.55f,1.7f+r*2.5f,-13+c*3.2f),new Vector3(.05f,1.4f,2),new Color(.27f,.4f,.43f));
  // Blackboard frame, chalk shelf and teacher's desk.
  foreach(float y in new[]{.98f,2.33f})Part("칠판 알루미늄 테두리",new Vector3(1200,y,5.78f),new Vector3(4.94f,.045f,.08f),steel);
  Part("분필 받침대",new Vector3(1200,.96f,5.66f),new Vector3(4.95f,.035f,.25f),steel);
  Part("칠판 지우개",new Vector3(1201.2f,1,5.64f),new Vector3(.16f,.065f,.07f),oak);
  Desk(1202.75f,4.5f,.78f,1.25f,.65f);
  Part("교탁 서류철",new Vector3(1202.5f,.83f,4.5f),new Vector3(.25f,.045f,.32f),new Color(.18f,.29f,.32f));
  Part("교탁 출석부",new Vector3(1202.8f,.83f,4.5f),new Vector3(.23f,.025f,.31f),new Color(.42f,.22f,.16f));
  Part("후면 게시판 프레임",new Vector3(1200,2.17f,-5.85f),new Vector3(4.7f,.87f,.075f),oak,1);
  Part("후면 코르크 게시판",new Vector3(1200,2.17f,-5.80f),new Vector3(4.57f,.76f,.025f),new Color(.47f,.4f,.28f));
  for(int i=0;i<9;i++){
   float x=1198.05f+i*.48f;
   Part("학급 게시물",new Vector3(x,2.18f,-5.77f),new Vector3(.32f,.45f,.008f),i%3==0?new Color(.78f,.84f,.76f):new Color(.91f,.89f,.8f));
   Part("게시물 압정",new Vector3(x,2.38f,-5.75f),new Vector3(.016f,.016f,.013f),new Color(.4f,.2f,.15f));
   for(int line=0;line<6;line++)Part("게시물 인쇄 줄",new Vector3(x,2.3f-line*.05f,-5.758f),new Vector3(.22f,.005f,.003f),new Color(.35f,.39f,.35f));
  }
  Part("천장형 냉난방기",new Vector3(1200,3.08f,-.5f),new Vector3(.9f,.15f,.9f),ivory);
  for(int i=0;i<10;i++)Part("냉난방기 흡입 그릴",new Vector3(1199.65f+i*.077f,2.995f,-.5f),new Vector3(.025f,.01f,.7f),steel);
  foreach(float z in new[]{-3.9f,.1f,4.1f}){
   Part("창가 온수 난방기",new Vector3(1195.25f,.43f,z),new Vector3(.19f,.55f,2.4f),ivory);
   for(int i=0;i<20;i++)Part("난방기 방열판",new Vector3(1195.37f,.43f,z-1.12f+i*.118f),new Vector3(.075f,.51f,.027f),new Color(.68f,.69f,.65f));
  }
  var clock=GameObject.CreatePrimitive(PrimitiveType.Cylinder);clock.name="교실 벽시계";clock.transform.SetParent(BuildParent);clock.transform.SetPositionAndRotation(new Vector3(1203.4f,2.62f,5.83f),Quaternion.Euler(90,0,0));clock.transform.localScale=new Vector3(.42f,.025f,.42f);clock.GetComponent<Renderer>().sharedMaterial=TexturedMaterial(null,ivory);
  for(int i=0;i<12;i++){
   float angle=i*Mathf.PI/6;var tick=Part("시계 눈금",new Vector3(1203.4f+Mathf.Sin(angle)*.17f,2.62f+Mathf.Cos(angle)*.17f,5.797f),new Vector3(.012f,.027f,.005f),steel);tick.rotation=Quaternion.Euler(0,0,-i*30);
  }
  var hand=Part("시계 분침",new Vector3(1203.4f,2.68f,5.79f),new Vector3(.012f,.13f,.006f),steel);
  Part("시계 시침",new Vector3(1203.45f,2.62f,5.78f),new Vector3(.1f,.017f,.006f),steel);
  for(int i=0;i<8;i++)for(int r=0;r<2;r++){
   float x=1196.25f+i*.77f,y=.4f+r*.74f;
   Part("개인 사물함 몸통",new Vector3(x,y,-5.55f),new Vector3(.74f,.71f,.48f),ivory,1);
   Part("개인 사물함 문짝",new Vector3(x,y,-5.29f),new Vector3(.69f,.66f,.025f),ivory,0);
   Part("사물함 손잡이",new Vector3(x+.23f,y,-5.25f),new Vector3(.025f,.12f,.025f),steel);
   Part("이름표 꽂이",new Vector3(x,y+.17f,-5.265f),new Vector3(.18f,.05f,.02f),steel);
  }
 }
 static void Pipe(string n,Vector3 a,Vector3 b,float diameter){SchoolMaterials.Apply(DetailModels.Tube(n,a,b,diameter,steel),3);}
 internal static void Desk(float x,float z,float h,float w,float d){
  Part("책상 ABS 모서리 테두리",new Vector3(x,h,z),new Vector3(w+.018f,.038f,d+.018f),new Color(.13f,.15f,.14f));
  var top=Part("학교 책상 연녹색 라미네이트 상판",new Vector3(x,h+.006f,z),new Vector3(w,.032f,d),ivory);SchoolMaterials.Apply(top,3);
  if(w>1)SchoolMaterials.Apply(top,1);
  foreach(float side in new[]{-1f,1f}){
   float legX=x+side*(w*.5f-.09f);
   Pipe("높이 조절식 책상 기둥",new Vector3(legX,.07f,z),new Vector3(legX,h-.045f,z),.045f);
   Part("책상 높이 조절 슬리브",new Vector3(legX,.34f,z),new Vector3(.053f,.13f,.053f),steel);
   Pipe("책상 T형 받침",new Vector3(legX,.055f,z-d*.46f),new Vector3(legX,.055f,z+d*.46f),.043f);
   foreach(float front in new[]{-1f,1f})Part("책상 고무 발캡",new Vector3(legX,.035f,z+front*d*.45f),new Vector3(.06f,.055f,.075f),new Color(.1f,.11f,.1f));
   Part("책상 상판 지지대",new Vector3(legX,h-.04f,z),new Vector3(.036f,.036f,d-.04f),steel);
  }
  Part("책상 하부 책받침 바닥",new Vector3(x,h-.127f,z+.112f),new Vector3(w-.15f,.018f,d-.31f),steel);
  Part("책상 책받침 앞판",new Vector3(x,h-.1f,z+d*.5f-.04f),new Vector3(w-.15f,.09f,.018f),steel);
  Pipe("책상 하부 가로 보강대",new Vector3(x-w*.5f+.09f,.29f,z+.12f),new Vector3(x+w*.5f-.09f,.29f,z+.12f),.028f);
  if(z<3 && !(Mathf.Abs(x-1201.75f)<.02f&&Mathf.Abs(z-.8f)<.01f) && !(Mathf.Abs(x-1200.1f)<.02f&&z<-.9f)){
   var book=Part("수업 중 펼쳐둔 교과서",new Vector3(x-.06f,h+.035f,z+.02f),new Vector3(.31f,.013f,.22f),new Color(.83f,.82f,.72f));
   book.rotation=Quaternion.Euler(0,Mathf.Sin(x*5+z)*7,0);
   Part("교과서 제본선",new Vector3(x-.06f,h+.043f,z+.02f),new Vector3(.002f,.002f,.21f),steel);
   for(int line=0;line<7;line++)Part("교과서 인쇄",new Vector3(x-.14f,h+.044f,z-.05f+line*.019f),new Vector3(.09f,.001f,.002f),steel);
   Pipe("책상 위 연필",new Vector3(x+.147f,h+.026f,z-.08f),new Vector3(x+.182f,h+.026f,z+.09f),.006f);
  }
 }
 internal static void Chair(float x,float z){
  var seat=Part("성형 플라스틱 의자 좌판",new Vector3(x,.445f,z-.024f),new Vector3(.445f,.035f,.366f),ivory);seat.GetComponent<MeshFilter>().sharedMesh=Rounded(new Vector3(.445f,.035f,.366f),.014f);seat.localScale=Vector3.one;seat.GetComponent<BoxCollider>().size=new Vector3(.445f,.035f,.366f);SchoolMaterials.Apply(seat,3);
  // Separate slats form real ventilation slots, visible from both sides.
  foreach(float y in new[]{.64f,.87f}){
   var rail=Part("의자 등받이 곡면 테두리",new Vector3(x,y,z-.265f),new Vector3(.44f,.045f,.035f),ivory);SchoolMaterials.Apply(rail,3);
  }
  for(int i=0;i<11;i++){
   float offset=-.2f+i*.04f;var slat=Part("의자 등받이 통풍살",new Vector3(x+offset,.755f,z-.265f+offset*offset*.41f),new Vector3(.025f,.2f,.03f),ivory);SchoolMaterials.Apply(slat,3);
  }
  foreach(float side in new[]{-1f,1f}){
   var foot=new Vector3(x+side*.19f,.035f,z);
   Pipe("의자 T형 받침",foot+Vector3.back*.23f,foot+Vector3.forward*.23f,.035f);
   Pipe("의자 높이 조절 기둥",foot,new Vector3(x+side*.17f,.42f,z),.034f);
   foreach(float front in new[]{-1f,1f})Part("의자 고무 발캡",foot+Vector3.forward*front*.23f,new Vector3(.05f,.05f,.075f),new Color(.1f,.11f,.1f));
   Pipe("의자 등받이 프레임",new Vector3(x+side*.18f,.41f,z-.18f),new Vector3(x+side*.18f,.85f,z-.286f),.025f);
  }
 }
}
}
