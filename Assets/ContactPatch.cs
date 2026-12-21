using UnityEngine;
namespace Sightline {
internal static class ContactPatch {
    static Mesh footprint;
    internal static Transform Create(Transform parent){
        var mat=FloorFinish.Contact();
        if(mat==null)return null;
        if(footprint==null){
            footprint=new Mesh{name="발밑 접지"};
            var p=new Vector3[12];var uv=new Vector2[12];var tri=new int[18];
            void Patch(int index,float x,float z,float w,float d){
                int i=index*4,k=index*6;
                p[i]=new Vector3(x-w,0,z-d);p[i+1]=new Vector3(x-w,0,z+d);
                p[i+2]=new Vector3(x+w,0,z+d);p[i+3]=new Vector3(x+w,0,z-d);
                uv[i]=Vector2.zero;uv[i+1]=Vector2.up;uv[i+2]=Vector2.one;uv[i+3]=Vector2.right;
                tri[k]=i;tri[k+1]=i+1;tri[k+2]=i+2;tri[k+3]=i;tri[k+4]=i+2;tri[k+5]=i+3;
            }
            Patch(0,0,0,.54f,.35f);Patch(1,-.11f,.03f,.15f,.212f);Patch(2,.11f,.03f,.15f,.212f);
            footprint.vertices=p;footprint.uv=uv;footprint.triangles=tri;
        }
        var patch=FamilySedan.Skin(parent,footprint,mat);
        var r=patch.GetComponent<Renderer>();r.receiveShadows=false;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return patch;
    }
    internal static void Align(Transform t,Vector3 position,int stage){
        if(t==null)return;
        if(Physics.Raycast(position+Vector3.up*.23f,Vector3.down,out var hit,.54f,1<<9,QueryTriggerInteraction.Ignore)){
            t.localPosition=Vector3.up*(hit.point.y-position.y+.009f);
            t.localScale=stage>=4?Vector3.one*3:Vector3.one;
            t.rotation=Quaternion.FromToRotation(Vector3.up,hit.normal)*t.parent.rotation;
        }else t.localScale=Vector3.zero;
    }
}
}