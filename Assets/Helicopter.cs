using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal sealed partial class Seojin4 {
    Transform gear,airframe,mainRotor,tailRotor,shoulders,port,starboard,headShell;
    static Material gun,coat,alloy,redLamp,whiteLamp,blackRubber;
    static Mesh nose;
    readonly Transform[] growth=new Transform[5],upgrades=new Transform[5];
    static AudioClip pulse;
    AudioSource engine;
    CapsuleCollider space;

    static Transform Axis(Transform parent,string name,Vector3 at){
        var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=at;return t;
    }
    static Transform Part(Transform parent,string name,PrimitiveType type,Vector3 at,Vector3 size,Material material){
        var o=GameObject.CreatePrimitive(type);o.name=name;
        var c=o.GetComponent<Collider>();c.enabled=false;Object.Destroy(c);
        var t=o.transform;t.SetParent(parent,false);t.localPosition=at;t.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=material;return t;
    }
    static Transform Oval(Transform t,Vector3 p,Vector3 s,Material m)=>Part(t,"동체",PrimitiveType.Sphere,p,s,m);
    static Transform Bar(Transform t,Vector3 a,Vector3 b,float r,Material m){
        var p=Part(t,"강관",PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(r,(a-b).magnitude*.5f,r),m);
        p.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);return p;
    }
    static Material Finish(Color c,float metal,float gloss,bool lit=false){
        var m=new Material(Shader.Find("Standard")){color=c};
        m.SetFloat("_Metallic",metal);m.SetFloat("_Glossiness",gloss);
        if(lit){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*2.2f);}
        return m;
    }
    static void Parts(){
        if(nose!=null)return;
        nose=Object.Instantiate(apparition);nose.name="서진 기수";
        var v=nose.vertices;var indices=nose.triangles;var keep=new List<int>();
        for(int j=0;j<indices.Length;j+=3){
            if(Mathf.Min(v[indices[j]].y,v[indices[j+1]].y,v[indices[j+2]].y)<1.363f)continue;
            keep.Add(indices[j]);keep.Add(indices[j+1]);keep.Add(indices[j+2]);
        }
        for(int i=0;i<v.Length;i++){
            float neck=Mathf.InverseLerp(1.396f,1.365f,v[i].y);
            if(v[i].y<1.417f&&Mathf.Abs(v[i].x)>.081f){v[i].x=Mathf.Sign(v[i].x)*.051f;v[i].z=Mathf.Min(.008f,v[i].z);}
            v[i].x*=1-.83f*neck;v[i].z-=neck*.119f;
        }
        nose.vertices=v;nose.triangles=keep.ToArray();
        gun=Finish(new Color(.23f,.25f,.275f),.62f,.56f);
        coat=Finish(new Color(.177f,.208f,.26f),.12f,.35f);
        alloy=Finish(new Color(.62f,.61f,.55f),.69f,.55f);
        blackRubber=Finish(new Color(.055f,.06f,.07f),.05f,.27f);
        redLamp=Finish(new Color(1,.032f,.008f),0,.36f,true);
        whiteLamp=Finish(new Color(1,.81f,.48f),0,.44f,true);
        int rate=22050;var pcm=new float[rate*2];var rng=new System.Random(222);
        float noise=0;
        for(int i=0;i<pcm.Length;i++){
            float t=2*Mathf.PI*i/rate;
            noise=.88f*noise+.12f*((float)rng.NextDouble()*2-1);
            float beat=Mathf.Pow(.5f+.5f*Mathf.Cos(13*t),4);
            pcm[i]=(.32f+.68f*beat)*(.33f*Mathf.Sin(65*t)+.16f*Mathf.Sin(130*t)+noise*.65f)+.048f*Mathf.Sin(344*t+.65f*Mathf.Sin(13*t));
        }
        pulse=AudioClip.Create("회전날개",pcm.Length,1,rate,false);pulse.SetData(pcm,0);
    }
    static Transform Blades(Transform hub,float radius,int n){
        var spin=Axis(hub,"회전날개",Vector3.zero);
        Oval(spin,Vector3.zero,new Vector3(.19f,.11f,.19f),gun);
        for(int j=0;j<n;j++){
            var arm=Axis(spin,"피치 링크",Vector3.zero);
            arm.localRotation=Quaternion.Euler(0,360f*j/n,0);
            Bar(arm,Vector3.zero,Vector3.right*radius*.27f,.044f,alloy);
            var blade=Part(arm,"블레이드",PrimitiveType.Cube,new Vector3(radius*.585f,0,0),new Vector3(radius*.83f,.018f,.112f*radius),gun);
            blade.localRotation=Quaternion.Euler(11,0,0);
            Part(arm,"끝단",PrimitiveType.Cube,Vector3.right*radius*.967f,new Vector3(radius*.052f,.021f,.114f*radius),alloy).localRotation=blade.localRotation;
        }
        return spin;
    }
    void Assemble(){
        if(gear!=null){gear.gameObject.SetActive(true);return;}
        Parts();space=root.parent.GetComponent<CapsuleCollider>();
        gear=Axis(root.parent,"헬맘",Vector3.zero);
        engine=gear.gameObject.AddComponent<AudioSource>();engine.clip=pulse;engine.loop=true;engine.spatialBlend=1;engine.minDistance=3;engine.maxDistance=22;engine.rolloffMode=AudioRolloffMode.Linear;engine.dopplerLevel=.27f;engine.playOnAwake=false;
        shoulders=Axis(gear,"어깨 변이",Vector3.zero);
        airframe=Axis(gear,"비행체",Vector3.zero);
        headShell=Axis(airframe,"한서진",new Vector3(0,-5.718f,.741f));
        headShell.localScale=Vector3.one*3.84f;
        headShell.gameObject.AddComponent<MeshFilter>().sharedMesh=nose;
        headShell.gameObject.AddComponent<MeshRenderer>().sharedMaterial=dusk;
        Oval(airframe,new Vector3(0,0,-.1f),new Vector3(1.19f,1.22f,1.66f),blackRubber);
        for(int i=0;i<9;i++){
            float z=-1.06f+i*.187f,r=Mathf.Sqrt(1-Mathf.Pow((z+.11f)/1.26f,2));
            Oval(airframe,new Vector3(0,0,z),new Vector3(1.32f*r,1.35f*r,.695f),coat);
        }
        for(int i=0;i<growth.Length;i++)growth[i]=Axis(shoulders,"변이 "+(i+1),Vector3.zero);
        for(int i=0;i<5;i++)upgrades[i]=Axis(airframe,"기체 변이 "+(i+1),Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            Bar(upgrades[0],new Vector3(.27f*s,.35f,.36f),new Vector3(.53f*s,.56f,.52f),.028f,gun);
            Oval(upgrades[0],new Vector3(.53f*s,.56f,.52f),Vector3.one*.048f,redLamp);
            Oval(upgrades[1],new Vector3(.235f*s,.33f,-1.795f),new Vector3(.63f,.062f,.22f),gun);
            Oval(upgrades[2],new Vector3(.557f*s,-.216f,-.06f),new Vector3(.34f,.32f,.976f),gun);
            Bar(upgrades[2],new Vector3(.557f*s,-.216f,.3f),new Vector3(.557f*s,-.216f,.395f),.208f,blackRubber);
            Oval(upgrades[2],new Vector3(.557f*s,-.216f,.397f),Vector3.one*.067f,redLamp);
            Bar(upgrades[3],new Vector3(.36f*s,-.37f,.446f),new Vector3(.432f*s,-.56f,.691f),.058f,alloy);
            Bar(upgrades[3],new Vector3(.432f*s,-.56f,.691f),new Vector3(.334f*s,-.69f,.912f),.038f,gun);
            Oval(upgrades[4],new Vector3(.32f*s,.48f,.025f),new Vector3(.249f,.28f,.664f),gun);
            Oval(upgrades[4],new Vector3(.32f*s,.48f,.333f),new Vector3(.09f,.086f,.028f),redLamp);
            Bar(growth[0],new Vector3(s*.25f,.06f,0),new Vector3(s*.3f,.06f,0),.096f,blackRubber);
            Bar(growth[1],new Vector3(s*.24f,.008f,-.048f),new Vector3(s*.14f,-.21f,-.155f),.06f,gun);
            Bar(growth[2],new Vector3(s*.41f,-.025f,-.11f),new Vector3(s*.41f,-.05f,-.253f),.118f,gun);
            Oval(growth[2],new Vector3(s*.41f,-.05f,-.257f),new Vector3(.08f,.08f,.013f),redLamp);
            Bar(growth[3],new Vector3(s*.22f,-.041f,0),new Vector3(s*.31f,-.23f,.084f),.049f,alloy);
            Bar(growth[3],new Vector3(s*.31f,-.23f,.084f),new Vector3(s*.262f,-.41f,.191f),.023f,gun);
            Bar(growth[4],new Vector3(s*.12f,-.14f,-.141f),new Vector3(s*.211f,.134f,-.246f),.106f,gun);
            Oval(growth[4],new Vector3(s*.211f,.14f,-.245f),new Vector3(.085f,.061f,.085f),redLamp);
            Bar(shoulders,new Vector3(s*.121f,-.028f,-.046f),new Vector3(s*.395f,.005f,0),.112f,gun);
            for(int i=0;i<3;i++)Bar(shoulders,new Vector3(s*(.216f+i*.047f),0,0),new Vector3(s*(.239f+i*.047f),0,0),.127f,alloy);
            var shoulder=Axis(shoulders,"견갑 회전축",new Vector3(s*.415f,0,0));
            Oval(shoulder,Vector3.zero,new Vector3(.24f,.212f,.245f),gun);
            Bar(shoulder,Vector3.zero,Vector3.up*.159f,.098f,alloy);
            var rotor=Blades(Axis(shoulder,"축",Vector3.up*.165f),.31f,2);
            if(s<0)port=rotor;else starboard=rotor;
            Oval(shoulder,new Vector3(0,0,.105f),Vector3.one*.045f,redLamp);
            var shoe=new Vector3(.49f*s,-.88f,0);
            Bar(airframe,shoe+Vector3.back*.87f,shoe+Vector3.forward*.72f,.061f,gun);
            Bar(airframe,shoe+Vector3.forward*.72f,shoe+new Vector3(0,.107f,.9f),.06f,gun);
            foreach(float z in new[]{-.53f,.46f})
                Bar(airframe,shoe+Vector3.forward*z,new Vector3(.32f*s,-.325f,z),.055f,alloy);
            Oval(airframe,new Vector3(.284f*s,-.456f,.772f),new Vector3(.127f,.108f,.139f),whiteLamp);
            Oval(airframe,new Vector3(.31f*s,.47f,-.45f),new Vector3(.33f,.39f,1.14f),gun);
            Bar(airframe,new Vector3(.31f*s,.47f,-.81f),new Vector3(.31f*s,.49f,-1.085f),.214f,blackRubber);
            for(int i=0;i<12;i++){
                float z=-.83f+.12f*i;
                float x=.655f*Mathf.Sqrt(1-Mathf.Pow((z+.11f)/1.26f,2));
                Oval(airframe,new Vector3(s*x,.022f,z),Vector3.one*.032f,alloy);
                if(i!=11)Bar(airframe,new Vector3(s*x,0,z),new Vector3(s*.655f*Mathf.Sqrt(1-Mathf.Pow((z+.23f)/1.26f,2)),0,z+.12f),.032f,blackRubber);
            }
            Oval(airframe,new Vector3(s*.28f,-.46f,.693f),new Vector3(.176f,.173f,.231f),gun);
        }
        for(int j=0;j<36;j++){
            float a=j*Mathf.PI/18;
            var p=new Vector3(.382f*Mathf.Cos(a),.478f*Mathf.Sin(a),.733f);
            Oval(airframe,p,new Vector3(.165f,.168f,.358f),coat);
            if(j%2==0)Oval(airframe,p+Vector3.forward*.174f,Vector3.one*.027f,alloy);
        }
        Bar(airframe,new Vector3(0,.08f,-.68f),new Vector3(0,.38f,-2.35f),.214f,gun);
        Oval(airframe,new Vector3(0,.52f,-2.31f),new Vector3(.106f,.831f,.317f),coat).localRotation=Quaternion.Euler(-24,0,0);
        Oval(airframe,new Vector3(0,.885f,-2.48f),Vector3.one*.089f,redLamp);
        var shaft=Axis(airframe,"꼬리",new Vector3(.128f,.46f,-2.31f));
        shaft.localRotation=Quaternion.Euler(0,0,-90);tailRotor=Blades(shaft,.465f,3);
        Bar(airframe,Vector3.up*.59f,Vector3.up*.982f,.122f,alloy);
        for(int i=0;i<3;i++)Bar(airframe,Vector3.up*(.67f+.075f*i),Vector3.up*(.705f+.075f*i),.33f-i*.05f,gun);
        mainRotor=Blades(Axis(airframe,"주 회전축",Vector3.up*.982f),1.9f,4);
        Fly(1.12f,0,1);
    }
    internal void Fly(float h,float spread,float clearance){
        if(terror<0||gear==null)return;

        float k=terror*.2f;
        for(int i=0;i<growth.Length;i++){growth[i].gameObject.SetActive(i<terror);upgrades[i].gameObject.SetActive(i<terror);}
        gear.localPosition=Vector3.up*h;
        bool plane=spread>.49f;
        airframe.gameObject.SetActive(plane);shoulders.gameObject.SetActive(!plane);
        body.enabled=!plane;
        float size=(.72f+.32f*k)*Mathf.Lerp(.54f,1,spread)*Mathf.Lerp(.71f,1,clearance);
        airframe.localScale=Vector3.one*size;
        airframe.localRotation=Quaternion.Euler(4+2*Mathf.Sin(Time.time*2),0,4*Mathf.Sin(Time.time*1.4f));
        root.localPosition=Vector3.up*(h-.856f-.063f*k);
        root.localScale=new Vector3(1.03f+.14f*k,1.04f+.105f*k,1.04f)*Mathf.Lerp(1,.8f,spread);
        shoulders.localPosition=Vector3.up*(.388f+.049f*k);
        shoulders.localScale=new Vector3((.86f+.23f*k)*Mathf.Lerp(.73f,1,clearance),1,1);
        float reach=Mathf.Lerp(.18f,.68f+.25f*k,clearance);
        port.localScale=starboard.localScale=new Vector3(reach,1,reach);
        if(space!=null){space.center=Vector3.up*h;space.height=plane?1.42f*size:1.65f;space.radius=plane?.52f*size:.27f;}
        engine.volume=(.21f+.085f*k)*PauseMenu.EffectsVolume;
        engine.pitch=.84f+.34f*k+.08f*spread;
        if(!Application.isBatchMode&&!engine.isPlaying&&engine.isActiveAndEnabled&&!AudioListener.pause)engine.Play();
        Spin();
    }
    void Spin(){
        float a=Time.time*(1275+terror*135);
        port.localRotation=Quaternion.Euler(0,a,0);starboard.localRotation=Quaternion.Euler(0,-a,0);
        mainRotor.localRotation=Quaternion.Euler(0,a*.69f,0);tailRotor.localRotation=Quaternion.Euler(0,a*1.93f,0);
    }
    void HoverPose(){
        if(gear==null)return;
        Spin();
        for(int j=0;j<2;j++){
            int arm=5+6*j;float sign=j==0?-1:1;
            bones[arm].localRotation=Quaternion.Euler(6,0,sign*(7+terror*2));
            bones[arm+1].localRotation=Quaternion.Euler(-9,0,0);
            bones[arm+3].localRotation=Quaternion.Euler(4+sign*3,0,0);
            bones[arm+4].localRotation=Quaternion.Euler(9+4*sign,0,0);
            bones[arm+5].localRotation=Quaternion.Euler(18,0,0);
        }
    }
    void Land(){
        if(gear==null)return;
        engine.Stop();gear.gameObject.SetActive(false);body.enabled=true;root.localPosition=Vector3.zero;
        if(space!=null){space.height=1.62f;space.radius=.27f;space.center=Vector3.up*.81f;}
    }
}
}