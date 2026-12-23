using System.Collections.Generic;
using UnityEngine;

namespace Sightline
{
    // A visual hull reconstructed from the alpha silhouettes in four orthogonal photographs.
    internal static class FigureVolume
    {
        internal sealed class Pose
        {
            internal Mesh Mesh;
            internal Material Surface;
        }

        sealed class Photo
        {
            internal readonly Texture2D Map;
            internal readonly float Span;
            readonly Color32[] pixels;

            internal Photo(Texture2D texture,float height)
            {
                Map=texture;
                Span=height*texture.width/texture.height;
                pixels=texture.GetPixels32();
            }

            internal float Alpha(float axis,float y)
            {
                float u=axis/Span+.5f;
                if (u<0 || u>1 || y<0 || y>1) return 0;
                float x=u*(Map.width-1), row=y*(Map.height-1);
                int left=Mathf.FloorToInt(x), bottom=Mathf.FloorToInt(row);
                int right=Mathf.Min(left+1,Map.width-1), top=Mathf.Min(bottom+1,Map.height-1);
                float a=Mathf.Lerp(pixels[bottom*Map.width+left].a,pixels[bottom*Map.width+right].a,x-left);
                float b=Mathf.Lerp(pixels[top*Map.width+left].a,pixels[top*Map.width+right].a,x-left);
                return Mathf.InverseLerp(.37f,.82f,Mathf.Lerp(a,b,row-bottom)/255f);
            }
        }

        const float Iso=.48f;
        static readonly Dictionary<Texture2D[],Pose> poses = new Dictionary<Texture2D[],Pose>();
        static readonly int[,] Tetrahedra = {
            {0,5,1,6},{0,1,2,6},{0,2,3,6},{0,3,7,6},{0,7,4,6},{0,4,5,6}
        };
        static readonly Vector3Int[] Offsets={
            new Vector3Int(0,0,0),new Vector3Int(1,0,0),new Vector3Int(1,1,0),new Vector3Int(0,1,0),
            new Vector3Int(0,0,1),new Vector3Int(1,0,1),new Vector3Int(1,1,1),new Vector3Int(0,1,1)
        };

        internal static Pose From(Texture2D[] maps,float height,string model=null)
        {
            if (maps==null || maps.Length<4 || maps[0]==null || maps[1]==null || maps[2]==null || maps[3]==null)
                return null;
            if(poses.TryGetValue(maps,out Pose found)) return found;
            var shader=Resources.Load<Shader>("FigureSurface");
            if(shader==null) return null;

            var photos=new Photo[4];
            for(int i=0;i<4;i++) photos[i]=new Photo(maps[i],height);
            var pose=new Pose();
            pose.Mesh=LoadCast(model,height,photos[0].Span,photos[1].Span) ?? MakeMesh(photos,height);
            pose.Surface=new Material(shader);
            pose.Surface.SetTexture("_Front",maps[0]);
            pose.Surface.SetTexture("_Right",maps[1]);
            pose.Surface.SetTexture("_Back",maps[2]);
            pose.Surface.SetTexture("_Left",maps[3]);
            pose.Surface.SetVector("_Span",new Vector4(photos[0].Span,photos[1].Span,photos[2].Span,photos[3].Span));
            pose.Surface.SetFloat("_Height",height);
            poses.Add(maps,pose);
            return pose;
        }

        static Mesh LoadCast(string key,float height,float width,float depth)
        {
            if(string.IsNullOrEmpty(key)) return null;
            string path=System.IO.Path.Combine(Application.streamingAssetsPath,"Cast",key+".bytes");
            if(!System.IO.File.Exists(path))return null;
            using var input=new System.IO.BinaryReader(new System.IO.MemoryStream(System.IO.File.ReadAllBytes(path)));
            int n=input.ReadInt32(), count=input.ReadInt32();
            float sx=width/input.ReadSingle(),sz=depth/input.ReadSingle();
            if(n<=0||n>65535||count<=0||count%3!=0||16L+20L*n+4L*count!=input.BaseStream.Length)return null;
            var v=new Vector3[n];var uv=new Vector2[n];var indices=new int[count];
            for(int i=0;i<n;i++){
                v[i]=new Vector3(input.ReadSingle()*sx,input.ReadSingle()*height,input.ReadSingle()*sz);
                uv[i]=new Vector2(input.ReadSingle(),input.ReadSingle()*sz);
            }
            for(int i=0;i<count;i++) indices[i]=input.ReadInt32();
            var mesh=new Mesh{name="Cast "+key,vertices=v,uv=uv,triangles=indices};
            mesh.RecalculateNormals();
            if(!key.StartsWith("StudentSeated")){
                var normal=mesh.normals;
                var meshOriginal=mesh.normals;
                bool apron=key=="SnackOwner0";
                for(int i=0;i<n;i++){
                    float h=v[i].y/height, x=v[i].x, z=v[i].z-uv[i].y;
                    float ax=Mathf.Abs(x);
                    if(h>.802f){
                        float strength=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.802f,.85f,h));
                        float hair=apron?.017f:key=="StaffTurnaround30"?.008f:.018f;
                        uv[i].y-=strength*hair;
                        uv[i].x+=strength*(apron?.11f:key=="StaffTurnaround30"?-.09f:.07f);
                        continue;
                    }
                    if(h<.085f)continue;
                    // Keep the texture selection stable across seams, folds and the inside leg.
                    float weight=Mathf.InverseLerp(.09f,.17f,h)*Mathf.InverseLerp(.81f,.77f,h);
                    float limb=apron?.207f:width*.407f;
                    float edge=Mathf.InverseLerp(limb*.77f,limb,ax);
                    float front=z;
                    if(apron && h>.32f)front=v[i].z+.026f;
                    if(ax<.059f&&h<.51f){
                        normal[i]=new Vector3(0,0,z<0?-1:1);
                    }else if(h>.398f||apron&&h>.31f){
                        var contour=new Vector3(Mathf.Sign(x)*edge*.082f,0,front).normalized;
                        normal[i]=Vector3.Lerp(normal[i],contour,weight*.86f).normalized;
                    }
                    if(h<.48f&&ax<limb*.89f&&apron)uv[i].x=.85f;
                    if(!apron&&h<.51f&&ax>.09f)
                        normal[i]=meshOriginal[i];
                    if(apron&&x<-.153f&&h>.402f&&h<.72f){
                        float border=h<.56f?.025f:.002f;
                        float side=Mathf.InverseLerp(border-.025f,border+.025f,v[i].z);
                        normal[i]=Vector3.Lerp(Vector3.left,Vector3.forward,side).normalized;
                        if(v[i].z<-.098f)normal[i]=Vector3.back;
                        uv[i].x=.86f;
                    }
                }
                mesh.normals=normal;
                mesh.uv=uv;
            }
            PortraitFit.Apply(mesh,key,height);
            Debug.Log("Cast loaded "+key);
            return mesh;
        }

        static Mesh MakeMesh(Photo[] photos,float height)
        {
            const int nx=40, ny=88, nz=36;
            float width=Mathf.Max(photos[0].Span,photos[2].Span)+.047f;
            float depth=Mathf.Max(photos[1].Span,photos[3].Span)+.047f;
            var origin=new Vector3(-width*.5f,-.026f,-depth*.5f);
            var step=new Vector3(width/nx,(height+.052f)/ny,depth/nz);
            var volume=new float[nx+1,ny+1,nz+1];
            var profile=new Vector2[ny+1];
            for(int y=1;y<ny;y++)
            {
                float py=(origin.y+y*step.y)/height;
                int firstX=nx,lastX=0,firstZ=nz,lastZ=0;
                for(int x=1;x<nx;x++)
                {
                    float px=origin.x+x*step.x;
                    if(Across(px,py)>.43f){firstX=Mathf.Min(firstX,x);lastX=Mathf.Max(lastX,x);}
                }
                for(int z=1;z<nz;z++)
                {
                    float pz=origin.z+z*step.z;
                    if(Along(pz,py)>.43f){firstZ=Mathf.Min(firstZ,z);lastZ=Mathf.Max(lastZ,z);}
                }
                if(firstX>lastX||firstZ>lastZ)continue;
                float centerX=(firstX+lastX)*.5f,centerZ=(firstZ+lastZ)*.5f;
                float radiusX=(lastX-firstX+1)*.5f,radiusZ=(lastZ-firstZ+1)*.5f;
                profile[y]=new Vector2(origin.z+centerZ*step.z,radiusZ*step.z);
                // Head and torso use curved cross sections instead of intersecting rectangular profile strips.
                float turn=py>.78f?2.10f:3.12f;
                for(int x=1;x<nx;x++)
                for(int z=1;z<nz;z++)
                {
                    float px=origin.x+x*step.x,pz=origin.z+z*step.z;
                    float mask=Mathf.Min(Across(px,py),Along(pz,py));
                    if(py>.46f)
                    {
                        float arc=Mathf.Pow(Mathf.Abs((x-centerX)/radiusX),turn)+
                            Mathf.Pow(Mathf.Abs((z-centerZ)/radiusZ),turn);
                        float curve=Mathf.InverseLerp(1.09f,.85f,arc);
                        mask=Mathf.Min(mask,curve);
                    }
                    volume[x,y,z]=mask;
                }
            }

            float Across(float x,float y)
            {
                float front=photos[0].Alpha(-x,y),back=photos[2].Alpha(x,y);
                return Mathf.Lerp(Mathf.Min(front,back),Mathf.Max(front,back),.61f);
            }

            float Along(float z,float y)
            {
                float right=photos[1].Alpha(z,y),left=photos[3].Alpha(-z,y);
                return Mathf.Lerp(Mathf.Min(right,left),Mathf.Max(right,left),.61f);
            }

            var smooth=(float[,,])volume.Clone();
            for(int x=1;x<nx;x++)
            for(int y=1;y<ny;y++)
            for(int z=1;z<nz;z++)
            {
                float adjacent=volume[x-1,y,z]+volume[x+1,y,z]+volume[x,y-1,z]+
                    volume[x,y+1,z]+volume[x,y,z-1]+volume[x,y,z+1];
                smooth[x,y,z]=volume[x,y,z]*.62f+adjacent*(.38f/6f);
            }

            // A second volume pass rounds corners without introducing separate surface layers.
            var rounded=(float[,,])smooth.Clone();
            for(int x=1;x<nx;x++)
            for(int y=1;y<ny;y++)
            for(int z=1;z<nz;z++)
                rounded[x,y,z]=smooth[x,y,z]*.65f+.0583333f*(
                    smooth[x-1,y,z]+smooth[x+1,y,z]+smooth[x,y-1,z]+
                    smooth[x,y+1,z]+smooth[x,y,z-1]+smooth[x,y,z+1]);
            smooth=rounded;

            var points=new List<Vector3>();
            var normals=new List<Vector3>();
            var calibration=new List<Vector2>();
            var tris=new List<int>();
            var p=new Vector3[8];
            var n=new Vector3[8];
            var weight=new float[8];
            var inside=new int[4];
            var outside=new int[4];
            for(int x=0;x<nx;x++)
            for(int y=0;y<ny;y++)
            for(int z=0;z<nz;z++)
            {
                int full=0;
                for(int i=0;i<8;i++)
                {
                    var offset=Offsets[i];
                    int xx=x+offset.x, yy=y+offset.y, zz=z+offset.z;
                    weight[i]=smooth[xx,yy,zz];
                    if(weight[i]>=Iso) full++;
                    p[i]=origin+Vector3.Scale(step,new Vector3(xx,yy,zz));
                    n[i]=new Vector3(
                        (smooth[Mathf.Max(0,xx-1),yy,zz]-smooth[Mathf.Min(nx,xx+1),yy,zz])/step.x,
                        (smooth[xx,Mathf.Max(0,yy-1),zz]-smooth[xx,Mathf.Min(ny,yy+1),zz])/step.y,
                        (smooth[xx,yy,Mathf.Max(0,zz-1)]-smooth[xx,yy,Mathf.Min(nz,zz+1)])/step.z);
                }
                if(full==0 || full==8) continue;

                for(int t=0;t<6;t++)
                {
                    int ic=0,oc=0;
                    for(int corner=0;corner<4;corner++)
                    {
                        int at=Tetrahedra[t,corner];
                        if(weight[at]>=Iso) inside[ic++]=at;
                        else outside[oc++]=at;
                    }
                    if(ic==1)
                        Emit(Edge(inside[0],outside[0]),Edge(inside[0],outside[1]),Edge(inside[0],outside[2]));
                    else if(ic==3)
                        Emit(Edge(outside[0],inside[0]),Edge(outside[0],inside[1]),Edge(outside[0],inside[2]));
                    else if(ic==2)
                    {
                        var a=Edge(inside[0],outside[0]); var b=Edge(inside[0],outside[1]);
                        var c=Edge(inside[1],outside[1]); var d=Edge(inside[1],outside[0]);
                        Emit(a,b,c); Emit(a,c,d);
                    }
                }
            }

            var mesh=new Mesh { name="사진 실루엣 입체 인물",
                indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,calibration);
            mesh.SetTriangles(tris,0,true);
            return mesh;

            (Vector3 point,Vector3 normal) Edge(int a,int b)
            {
                float fraction=Mathf.InverseLerp(weight[a],weight[b],Iso);
                return (Vector3.Lerp(p[a],p[b],fraction),Vector3.Lerp(n[a],n[b],fraction).normalized);
            }

            Vector2 FrontDepth(Vector3 point)
            {
                float row=Mathf.Clamp((point.y-origin.y)/step.y,1f,ny-1f);
                int middle=Mathf.FloorToInt(row);
                var sample=Vector2.Lerp(profile[middle],profile[middle+1],row-middle);
                if(sample.y<.001f) sample=profile[middle];
                float depth=(point.z-sample.x)/Mathf.Max(.018f,sample.y);
                return new Vector2(depth,sample.x);
            }

            void Emit((Vector3 point,Vector3 normal) a,(Vector3 point,Vector3 normal) b,
                (Vector3 point,Vector3 normal) c)
            {
                bool swap=Vector3.Dot(Vector3.Cross(b.point-a.point,c.point-a.point),
                    a.normal+b.normal+c.normal)<0f;
                int start=points.Count;
                points.Add(a.point); points.Add(b.point); points.Add(c.point);
                calibration.Add(FrontDepth(a.point));calibration.Add(FrontDepth(b.point));calibration.Add(FrontDepth(c.point));
                normals.Add(a.normal); normals.Add(b.normal); normals.Add(c.normal);
                tris.Add(start); tris.Add(start+(swap?2:1)); tris.Add(start+(swap?1:2));
            }
        }
    }
}
