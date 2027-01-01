using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SoloWG.PoisonRiver
{
    /// <summary>
    /// Experimental Unity port of Poison River Stage 1.
    /// Builds a playable vertical slice at runtime; it never touches the Babylon.js game.
    /// </summary>
    public sealed class PoisonRiverBootstrap : MonoBehaviour
    {
        const float MapWidth = 150f, MapLength = 300f, RiverHalfWidth = 4.6f;
        static readonly Color Ground = new Color(.19f,.22f,.17f);
        static readonly Color WetGround = new Color(.105f,.13f,.12f);
        static readonly Color Water = new Color(.055f,.34f,.34f);
        static readonly Color Spruce = new Color(.10f,.17f,.13f);
        static readonly Color Autumn = new Color(.43f,.22f,.12f);
        Material groundMat, wetMat, waterMat, rockMat, barkMat, leafMat, autumnMat, concreteMat, metalMat, warmMat;
        Transform world;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            if (FindObjectOfType<PoisonRiverBootstrap>() != null) return;
            var root = new GameObject("Poison River — Unity Experimental");
            root.AddComponent<PoisonRiverBootstrap>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.25f,.31f,.34f);
            RenderSettings.ambientEquatorColor = new Color(.16f,.19f,.17f);
            RenderSettings.ambientGroundColor = new Color(.055f,.06f,.055f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.22f,.28f,.29f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .0028f;
            world = new GameObject("World").transform;
            world.SetParent(transform,false);
            CreateMaterials();
            BuildTerrain();
            BuildRiverAndWaterfall();
            BuildMountainAndTunnel();
            BuildCrossings();
            BuildBuildingsAndSites();
            BuildPerimeter();
            BuildForest();
            BuildLighting();
            BuildPlayer();
            BuildAudio();
            BuildHUD();
        }

        Material Mat(string name, Color color, float smooth = .18f, float metallic = 0f)
        {
            var m = new Material(Shader.Find("Standard"));
            m.name = name; m.color = color; m.SetFloat("_Glossiness", smooth); m.SetFloat("_Metallic", metallic);
            return m;
        }
        void CreateMaterials()
        {
            groundMat=Mat("Wet forest earth",Ground,.12f);
            wetMat=Mat("Wet trail soil",WetGround,.28f);
            waterMat=Mat("Blue green river",Water,.82f,.12f);
            waterMat.EnableKeyword("_EMISSION"); waterMat.SetColor("_EmissionColor",Water*.13f);
            rockMat=Mat("Dark mountain rock",new Color(.19f,.22f,.22f),.25f);
            barkMat=Mat("Tree bark",new Color(.20f,.14f,.095f));
            leafMat=Mat("Spruce foliage",Spruce);
            autumnMat=Mat("Autumn foliage",Autumn);
            concreteMat=Mat("Weathered concrete",new Color(.31f,.33f,.31f));
            metalMat=Mat("Old galvanized steel",new Color(.32f,.38f,.37f),.58f,.65f);
            warmMat=Mat("Warm industrial lights",new Color(1f,.57f,.23f),.6f);
        }
        void AddMesh(string name, Vector3[] v, int[] t, Material mat, bool collider)
        {
            var mesh=new Mesh { name=name };
            mesh.indexFormat=v.Length>65000?IndexFormat.UInt32:IndexFormat.UInt16;
            mesh.vertices=v; mesh.triangles=t; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var go=new GameObject(name); go.transform.SetParent(world,false);
            var mf=go.AddComponent<MeshFilter>(); mf.sharedMesh=mesh;
            var mr=go.AddComponent<MeshRenderer>(); mr.sharedMaterial=mat;
            if(collider) go.AddComponent<MeshCollider>().sharedMesh=mesh;
        }
        float TerrainHeight(float x,float z)
        {
            float broad=Mathf.Sin(x*.047f+z*.019f)*.8f+Mathf.Sin(z*.035f-x*.022f)*.55f;
            float mountain=Mathf.Exp(-Mathf.Pow((x-53f)/22f,2f))*Mathf.Exp(-Mathf.Pow(z/95f,2f))*34f;
            float ridge=Mathf.Exp(-Mathf.Pow((x-34f)/19f,2f))*Mathf.Exp(-Mathf.Pow(z/145f,2f))*7f;
            float slope=Mathf.Lerp(-10f,10f,Mathf.InverseLerp(-75f,75f,x));
            float height=slope*.55f+broad+ridge+mountain;
            if(Mathf.Abs(z)<11f && x<43f) height=Mathf.Lerp(height,0f,.7f);
            // Cut the approved dry north/south tunnel through the eastern mountain ridge.
            if(Mathf.Abs(x-53f)<4.15f && Mathf.Abs(z)<22f) height=Mathf.Min(height,1.35f);
            return height;
        }
        void BuildTerrain()
        {
            const int nx=100,nz=200;
            var v=new Vector3[(nx+1)*(nz+1)]; var uv=new Vector2[v.Length]; var tri=new int[nx*nz*6];
            for(int z=0;z<=nz;z++) for(int x=0;x<=nx;x++)
            {
                float wx=-75f+150f*x/nx, wz=-150f+300f*z/nz;
                int i=z*(nx+1)+x; v[i]=new Vector3(wx,TerrainHeight(wx,wz),wz); uv[i]=new Vector2(x/(float)nx*12,z/(float)nz*24);
            }
            int k=0;
            for(int z=0;z<nz;z++) for(int x=0;x<nx;x++)
            { int a=z*(nx+1)+x,b=a+1,c=a+nx+1,d=c+1; tri[k++]=a;tri[k++]=c;tri[k++]=b;tri[k++]=b;tri[k++]=c;tri[k++]=d; }
            AddMesh("Poison River terrain 150x300m",v,tri,groundMat,true);
            // Narrow damp trails follow the actual north/south approaches, never erase the forest.
            Trail(new Vector2(-48,128),new Vector2(-49,-118),3.2f);
            Trail(new Vector2(3,120),new Vector2(3,-118),3.5f);
            Trail(new Vector2(53,125),new Vector2(53,-118),3.0f);
            Trail(new Vector2(-23,116),new Vector2(-49,128),3f);
            Trail(new Vector2(22,-105),new Vector2(3,-118),3f);
        }
        void Trail(Vector2 a,Vector2 b,float width)
        {
            int steps=100; var v=new Vector3[(steps+1)*2]; var t=new int[steps*6];
            Vector2 d=(b-a).normalized, n=new Vector2(-d.y,d.x);
            for(int i=0;i<=steps;i++){Vector2 p=Vector2.Lerp(a,b,i/(float)steps);float y=TerrainHeight(p.x,p.y)+.035f;v[i*2]=new Vector3(p.x+n.x*width*.5f,y,p.y+n.y*width*.5f);v[i*2+1]=new Vector3(p.x-n.x*width*.5f,y,p.y-n.y*width*.5f);}
            int q=0;for(int i=0;i<steps;i++){int j=i*2;t[q++]=j;t[q++]=j+2;t[q++]=j+1;t[q++]=j+1;t[q++]=j+2;t[q++]=j+3;}
            AddMesh("Forest footpath",v,t,wetMat,false);
        }
        void BuildRiverAndWaterfall()
        {
            // Water flows west-to-east across the map; the eastern mountain spring feeds the channel.
            var v=new Vector3[4]; var t=new[]{0,2,1,1,2,3};
            v[0]=new Vector3(-75,.12f,-4.6f);v[1]=new Vector3(75,.12f,-4.6f);
            v[2]=new Vector3(-75,.12f,4.6f);v[3]=new Vector3(75,.12f,4.6f);
            AddMesh("Blue green river surface",v,t,waterMat,false);
            var bank=Mat("River stones",new Color(.22f,.24f,.22f));
            for(int i=0;i<100;i++)
            {
                float x=-74+i*1.48f;
                for(int side=-1;side<=1;side+=2)
                {
                    float z=side*(5.2f+(i%4)*.35f),s=.3f+(i%5)*.11f;
                    var rock=GameObject.CreatePrimitive(PrimitiveType.Sphere);rock.name="Wet river rock";rock.transform.SetParent(world,false);
                    rock.transform.position=new Vector3(x,TerrainHeight(x,z)+.12f,z);rock.transform.localScale=new Vector3(s*1.7f,s,s*1.1f);rock.GetComponent<Renderer>().sharedMaterial=bank;Destroy(rock.GetComponent<Collider>());
                }
            }
            // Mountain cascade on the east face.
            var falls=Mat("Waterfall",new Color(.25f,.65f,.68f,.78f));
            var sheet=GameObject.CreatePrimitive(PrimitiveType.Quad);sheet.name="Mountain waterfall";sheet.transform.SetParent(world,false);
            sheet.transform.position=new Vector3(65,13,0);sheet.transform.rotation=Quaternion.Euler(0,90,0);sheet.transform.localScale=new Vector3(5,25,1);
            sheet.GetComponent<Renderer>().sharedMaterial=falls;Destroy(sheet.GetComponent<Collider>());
            var source=GameObject.CreatePrimitive(PrimitiveType.Sphere);source.name="Mountain spring";source.transform.SetParent(world,false);
            source.transform.position=new Vector3(64,27,0);source.transform.localScale=new Vector3(2.5f,.8f,3.5f);source.GetComponent<Renderer>().sharedMaterial=waterMat;Destroy(source.GetComponent<Collider>());
        }
        void BuildMountainAndTunnel()
        {
            // Rock mass is a real terrain feature; the dry tunnel is a separate traversable route.
            for(int i=0;i<8;i++)
            {
                float z=-76+i*22f,x=53+Mathf.Sin(i*.8f)*7;
                var b=GameObject.CreatePrimitive(PrimitiveType.Sphere);b.name="Mountain rock outcrop";b.transform.SetParent(world,false);
                b.transform.position=new Vector3(x,TerrainHeight(x,z)+4,z);b.transform.localScale=new Vector3(22,17,29);b.GetComponent<Renderer>().sharedMaterial=rockMat;Destroy(b.GetComponent<Collider>());
            }
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Dry mountain tunnel floor";floor.transform.SetParent(world,false);
            floor.transform.position=new Vector3(53,2,0);floor.transform.localScale=new Vector3(7,1,42);floor.GetComponent<Renderer>().sharedMaterial=concreteMat;
            floor.AddComponent<BoxCollider>();
            for(int side=-1;side<=1;side+=2)
            {
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="Tunnel wall";wall.transform.SetParent(world,false);
                wall.transform.position=new Vector3(53+side*3.4f,5,0);wall.transform.localScale=new Vector3(.8f,7,42);wall.GetComponent<Renderer>().sharedMaterial=rockMat;
            }
            var roof=GameObject.CreatePrimitive(PrimitiveType.Cube);roof.name="Tunnel vault";roof.transform.SetParent(world,false);
            roof.transform.position=new Vector3(53,8.5f,0);roof.transform.localScale=new Vector3(7.5f,.8f,42);roof.GetComponent<Renderer>().sharedMaterial=rockMat;
            for(int z=-17;z<=17;z+=8){var lamp=GameObject.CreatePrimitive(PrimitiveType.Sphere);lamp.name="Tunnel amber lamp";lamp.transform.SetParent(world,false);lamp.transform.position=new Vector3(53,7.8f,z);lamp.transform.localScale=Vector3.one*.25f;lamp.GetComponent<Renderer>().sharedMaterial=warmMat;Destroy(lamp.GetComponent<Collider>());}
        }
        void BuildCrossings()
        {
            // Exactly three authored crossings: timber bridge, four chemical cubes, dry tunnel.
            Bridge(-48);
            for(int i=0;i<4;i++)
            {
                float z=-6+i*4f;var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);cube.name="MID chemical cube "+(i+1);
                cube.transform.SetParent(world,false);cube.transform.position=new Vector3(3,TerrainHeight(3,z)+.8f,z);
                cube.transform.localScale=new Vector3(3.2f,1.6f,3.2f);cube.GetComponent<Renderer>().sharedMaterial=Mat("Chemical cube plastic "+i,new Color(.43f,.48f,.42f));
            }
        }
        void Bridge(float x)
        {
            var wood=Mat("Old wet bridge timber",new Color(.27f,.20f,.13f));
            for(int i=0;i<12;i++){var p=GameObject.CreatePrimitive(PrimitiveType.Cube);p.name="West wooden bridge plank";p.transform.SetParent(world,false);p.transform.position=new Vector3(x,.45f,-5.5f+i);p.transform.localScale=new Vector3(4,.25f,.9f);p.GetComponent<Renderer>().sharedMaterial=wood;}
            foreach(int side in new[]{-1,1}){var rail=GameObject.CreatePrimitive(PrimitiveType.Cube);rail.name="Bridge handrail";rail.transform.SetParent(world,false);rail.transform.position=new Vector3(x+side*2,1.4f,0);rail.transform.localScale=new Vector3(.18f,1.7f,12);rail.GetComponent<Renderer>().sharedMaterial=wood;}
        }
        void Site(string name,Vector3 center,Material wall)
        {
            var baseObj=GameObject.CreatePrimitive(PrimitiveType.Cube);baseObj.name=name+" compound";baseObj.transform.SetParent(world,false);
            baseObj.transform.position=center; baseObj.transform.localScale=new Vector3(27,.5f,29);baseObj.GetComponent<Renderer>().sharedMaterial=concreteMat;
            for(int i=0;i<4;i++){float x=(i%2==0?-1:1)*12,z=(i<2?-1:1)*13;var b=GameObject.CreatePrimitive(PrimitiveType.Cube);b.name=name+" facility building";b.transform.SetParent(world,false);b.transform.position=center+new Vector3(x,2.1f,z);b.transform.localScale=new Vector3(9,4.2f,10);b.GetComponent<Renderer>().sharedMaterial=wall;}
            var light=new GameObject(name+" security light");light.transform.SetParent(world,false);light.transform.position=center+new Vector3(0,6,0);
            var l=light.AddComponent<Light>();l.type=LightType.Point;l.range=18;l.intensity=2.2f;l.color=new Color(1,.65f,.36f);
        }
        void BuildBuildingsAndSites()
        {
            Site("A — Laboratory",new Vector3(13,TerrainHeight(13,-100),-100),concreteMat);
            Site("B — Server facility",new Vector3(-20,TerrainHeight(-20,113),113),rockMat);
            var ruin=GameObject.CreatePrimitive(PrimitiveType.Cube);ruin.name="Forest residential ruin";ruin.transform.SetParent(world,false);ruin.transform.position=new Vector3(-4,TerrainHeight(-4,28)+1.4f,28);ruin.transform.localScale=new Vector3(15,2.8f,10);ruin.GetComponent<Renderer>().sharedMaterial=rockMat;
        }
        void BuildPerimeter()
        {
            // Chain-link perimeter with three logical gate openings.
            float hx=76,hz=151.5f;var postMat=metalMat;
            FenceSide(new Vector3(-hx,0,-hz),new Vector3(hx,0,-hz),-62,9);
            FenceSide(new Vector3(-hx,0,hz),new Vector3(hx,0,hz),63,9);
            FenceSide(new Vector3(-hx,0,-hz),new Vector3(-hx,0,hz),62,9);
            FenceSide(new Vector3(hx,0,-hz),new Vector3(hx,0,hz),999,0);
        }
        void FenceSide(Vector3 a,Vector3 b,float opening,float width)
        {
            int count=64;for(int i=0;i<count;i++){float t=i/(float)count,mid=(i+.5f)/count;float along=Vector3.Distance(a,b)*mid;
                if(width>0&&Mathf.Abs(along-opening)<width*.5f)continue;
                Vector3 p=Vector3.Lerp(a,b,mid);float y=TerrainHeight(p.x,p.z);
                var post=GameObject.CreatePrimitive(PrimitiveType.Cylinder);post.name="Perimeter fence post";post.transform.SetParent(world,false);post.transform.position=new Vector3(p.x,y+1.15f,p.z);post.transform.localScale=new Vector3(.09f,1.15f,.09f);post.GetComponent<Renderer>().sharedMaterial=metalMat;Destroy(post.GetComponent<Collider>());
            }
        }
        void BuildForest()
        {
            // Mixed autumn woodland, dense but with deliberately clear playable trails and crossings.
            var rng=new System.Random(24017);var trunkCombine=new List<CombineInstance>();var crownCombine=new List<CombineInstance>();
            var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var trunkMesh=trunk.GetComponent<MeshFilter>().sharedMesh;var crownMesh=crown.GetComponent<MeshFilter>().sharedMesh;
            Destroy(trunk);Destroy(crown);
            for(int i=0;i<620;i++)
            {
                float x=-86+(float)rng.NextDouble()*172,z=-164+(float)rng.NextDouble()*328;
                if(Mathf.Abs(z)<10 || (Mathf.Abs(x+48)<7&&Mathf.Abs(z)<18) || (Mathf.Abs(x-3)<7&&Mathf.Abs(z)<18) || (Mathf.Abs(x-53)<8&&Mathf.Abs(z)<25))continue;
                if(Mathf.Abs(x+48)<5&&z>90 || Mathf.Abs(x-3)<5&&z>90)continue;
                if(Mathf.Abs(x+48)<5&&z< -90 || Mathf.Abs(x-3)<5&&z< -90)continue;
                if((x> -38&&x<34&&z> -125&&z< -76)||(x> -38&&x<3&&z>90&&z<140))continue;
                float y=TerrainHeight(x,z),scale=.7f+(float)rng.NextDouble()*.8f;
                var tm=Matrix4x4.TRS(new Vector3(x,y+2.2f*scale,z),Quaternion.Euler(0,(float)rng.NextDouble()*360,0),new Vector3(.45f*scale,2.2f*scale,.45f*scale));
                trunkCombine.Add(new CombineInstance{mesh=trunkMesh,transform=tm});
                var cm=Matrix4x4.TRS(new Vector3(x,y+4.4f*scale,z),Quaternion.identity,new Vector3(3.1f*scale,4.1f*scale,3.1f*scale));
                crownCombine.Add(new CombineInstance{mesh=crownMesh,transform=cm});
            }
            var trunks=new Mesh();trunks.indexFormat=IndexFormat.UInt32;trunks.CombineMeshes(trunkCombine.ToArray());var tg=new GameObject("Instanced woodland trunks");tg.transform.SetParent(world,false);tg.AddComponent<MeshFilter>().sharedMesh=trunks;tg.AddComponent<MeshRenderer>().sharedMaterial=barkMat;
            var crowns=new Mesh();crowns.indexFormat=IndexFormat.UInt32;crowns.CombineMeshes(crownCombine.ToArray());var cg=new GameObject("Mixed spruce birch aspen autumn canopy");cg.transform.SetParent(world,false);cg.AddComponent<MeshFilter>().sharedMesh=crowns;cg.AddComponent<MeshRenderer>().sharedMaterial=leafMat;
        }
        void BuildLighting()
        {
            var sun=new GameObject("Overcast autumn sunset");sun.transform.SetParent(world,false);sun.transform.rotation=Quaternion.Euler(28,-35,0);
            var l=sun.AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.05f;l.color=new Color(1f,.82f,.67f);l.shadows=LightShadows.Soft;
            var moon=new GameObject("Cold forest fill");moon.transform.SetParent(world,false);moon.transform.rotation=Quaternion.Euler(18,135,0);
            var f=moon.AddComponent<Light>();f.type=LightType.Directional;f.intensity=.22f;f.color=new Color(.48f,.66f,.78f);
        }
        void BuildPlayer()
        {
            var p=new GameObject("First person player");p.transform.position=new Vector3(51,TerrainHeight(51,126)+1.7f,126);
            var cc=p.AddComponent<CharacterController>();cc.height=1.75f;cc.radius=.34f;cc.center=new Vector3(0,.88f,0);
            var camera=new GameObject("Player camera");camera.transform.SetParent(p.transform,false);camera.transform.localPosition=new Vector3(0,1.52f,0);
            var cam=camera.AddComponent<Camera>();cam.fieldOfView=78;cam.nearClipPlane=.06f;cam.farClipPlane=260;cam.allowHDR=true;
            camera.AddComponent<AudioListener>();
            p.AddComponent<PoisonRiverPlayer>();
            var flashlight=new GameObject("Player flashlight");flashlight.transform.SetParent(camera.transform,false);flashlight.transform.localPosition=new Vector3(.18f,-.12f,.25f);
            var spot=flashlight.AddComponent<Light>();spot.type=LightType.Spot;spot.range=46;spot.spotAngle=62;spot.intensity=5.5f;spot.color=new Color(.78f,.88f,1f);spot.shadows=LightShadows.Soft;
        }
        void BuildAudio()
        {
            var go=new GameObject("Forest ambience");go.transform.SetParent(world,false);go.transform.position=new Vector3(0,1,0);
            var source=go.AddComponent<AudioSource>();source.loop=true;source.spatialBlend=0;source.volume=.12f;
            // Procedural low-level wind bed; spatial water/insect layers can be added as licensed samples arrive.
            int rate=22050,len=rate*4;var data=new float[len];for(int i=0;i<len;i++){float env=.5f+.5f*Mathf.Sin(i*2*Mathf.PI/(rate*3f));data[i]=Mathf.Sin(i*2*Mathf.PI*67/rate)*.012f*env;}
            var clip=AudioClip.Create("Soft forest wind",len,1,rate,false);clip.SetData(data,0);source.clip=clip;source.Play();
        }
        void BuildHUD()
        {
            var canvasGo=new GameObject("Unity experimental HUD");var c=canvasGo.AddComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            var textGo=new GameObject("Controls");textGo.transform.SetParent(canvasGo.transform,false);
            var t=textGo.AddComponent<UnityEngine.UI.Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=16;t.color=Color.white;
            t.text="POISON RIVER · UNITY EXPERIMENT\nWASD move  ·  Mouse look  ·  Shift run  ·  F flashlight  ·  Esc cursor";
            var rt=t.rectTransform;rt.anchorMin=new Vector2(0,1);rt.anchorMax=new Vector2(1,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=new Vector2(18,-18);rt.sizeDelta=new Vector2(-36,60);
        }
    }
}
