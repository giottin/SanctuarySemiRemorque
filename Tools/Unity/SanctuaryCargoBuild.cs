// Outil Editor uniquement. Bundle de contrôle visuel, pas un bundle Eco jouable.
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SanctuaryCargoBuild
{
    public static void ProbeRearMount()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        var lines=new System.Collections.Generic.List<string>();
        var meshes=truck.GetComponentsInChildren<MeshFilter>(true).Select(f=>(mesh:f.sharedMesh,transform:f.transform,name:f.name))
            .Concat(truck.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r=>{var m=new Mesh();r.BakeMesh(m);return(mesh:m,transform:r.transform,name:r.name);})).ToArray();
        foreach(float x in new[]{.2f,.5f,.8f})foreach(float y in new[]{.3f,.4f,.5f,.6f})
        {
            var origin=new Vector3(x,y,-3);float distance=100;string part="";
            foreach(var filter in meshes)
            {
                if(filter.transform.GetComponentInParent<Animator>()?.name=="SanctuaryRearPlate")continue;
                if(filter.transform.GetComponentsInParent<Transform>(true).Any(t=>t.name.StartsWith("Mounted")))continue;
                var mesh=filter.mesh;if(mesh==null)continue;var vs=mesh.vertices;var ts=mesh.triangles;
                for(int i=0;i<ts.Length;i+=3)
                {
                    var a=filter.transform.TransformPoint(vs[ts[i]]);var b=filter.transform.TransformPoint(vs[ts[i+1]]);var c=filter.transform.TransformPoint(vs[ts[i+2]]);
                    var e1=b-a;var e2=c-a;var p=Vector3.Cross(Vector3.forward,e2);float det=Vector3.Dot(e1,p);if(Mathf.Abs(det)<.000001f)continue;
                    var d=origin-a;float u=Vector3.Dot(d,p)/det;if(u<0 || u>1)continue;
                    var q=Vector3.Cross(d,e1);float v=q.z/det;if(v<0 || u+v>1)continue;
                    float t=Vector3.Dot(e2,q)/det;if(t>0 && t<distance){distance=t;part=filter.name;}
                }
            }
            lines.Add(x+","+y+" rear z="+(-3+distance)+" mesh="+part);
        }
        File.WriteAllLines(Path.Combine(root,"Build/plate-mount-probe.txt"),lines);
        UnityEngine.Object.DestroyImmediate(truck);bundle.Unload(true);
    }
    public static void ValidateUpdate045()
    {
        ValidateRearPlate();
        ValidateLiftAnimation();
        ValidateReloadCycles();
    }
    public static void ValidateRearPlate()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));var plate=truck.GetComponentsInChildren<Animator>(true).Single(a=>a.name=="SanctuaryRearPlate");
        foreach(var renderer in truck.GetComponentsInChildren<MeshRenderer>(true))
            if(renderer.GetComponentsInParent<Transform>(true).Any(t=>t.name.StartsWith("Mounted")))renderer.enabled=false;
        var text=plate.transform.Find("PlateText").GetComponent<MeshRenderer>();
        var camera=new GameObject("PlateCamera").AddComponent<Camera>();camera.transform.position=new Vector3(.5f,.37f,-2);camera.orthographic=true;camera.orthographicSize=.21f;camera.nearClipPlane=.01f;camera.farClipPlane=20;
        var rt=new RenderTexture(800,320,24);camera.targetTexture=rt;
        Texture2D Read(){camera.Render();RenderTexture.active=rt;var texture=new Texture2D(800,320,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,800,320),0,0);texture.Apply();RenderTexture.active=null;return texture;}
        plate.SetFloat("SanctuaryPlateLength",0);plate.Update(.05f);var empty=Read();
        string label="ÉCO Sanctuary 043";
        for(int i=0;i<200;i++)plate.SetFloat("SanctuaryPlate"+i,(i<label.Length?label[i]:32)/255f);
        plate.SetFloat("SanctuaryPlateLength",label.Length/200f);plate.Update(.05f);
        var block=new MaterialPropertyBlock();text.GetPropertyBlock(block);
        if(Mathf.Abs(block.GetFloat("_G0")-201/255f)>.0001f || Mathf.Abs(block.GetFloat("_G199")-32/255f)>.0001f)throw new Exception("Rear plate glyph animation mismatch");
        var visible=Read();var a=empty.GetPixels32();var b=visible.GetPixels32();int changed=Enumerable.Range(0,a.Length).Count(i=>Mathf.Abs(a[i].r-b[i].r)+Mathf.Abs(a[i].g-b[i].g)+Mathf.Abs(a[i].b-b[i].b)>80);
        if(changed<200)throw new Exception("Rear plate text not rendered: "+changed);
        File.WriteAllBytes(Path.Combine(root,"Build/rear-plate-043.png"),visible.EncodeToPNG());
        File.WriteAllText(Path.Combine(root,"Build/rear-plate-validation-043.txt"),"PASS: 200 animated glyph slots without client script; first accented glyph and final slot correct; visible custom text changes "+changed+" GPU pixels.");
        UnityEngine.Object.DestroyImmediate(empty);UnityEngine.Object.DestroyImmediate(visible);camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(camera.gameObject);UnityEngine.Object.DestroyImmediate(truck);bundle.Unload(true);
    }
    public static void BuildRearPlate()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        if(AssetDatabase.IsValidFolder("Assets/RearPlate"))AssetDatabase.DeleteAsset("Assets/RearPlate");Directory.CreateDirectory("Assets/RearPlate");
        Directory.CreateDirectory("Assets/Shaders");
        Directory.CreateDirectory("Assets/Materials");
        File.Copy(Path.Combine(root,"AssetsSource/Plate/Glyphs.png"),"Assets/RearPlate/Glyphs.png",true);
        File.Copy(Path.Combine(root,"AssetsSource/Plate/Advances.png"),"Assets/RearPlate/Advances.png",true);
        File.Copy(Path.Combine(root,"AssetsSource/Shaders/RearPlate.shader"),"Assets/Shaders/RearPlate.shader",true);AssetDatabase.Refresh();
        var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/RearPlate/Glyphs.png");importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();
        var advances=(TextureImporter)AssetImporter.GetAtPath("Assets/RearPlate/Advances.png");advances.textureCompression=TextureImporterCompression.Uncompressed;advances.mipmapEnabled=false;advances.sRGBTexture=false;advances.filterMode=FilterMode.Point;advances.SaveAndReimport();
        var plate=new GameObject("SanctuaryRearPlate");
        var frame=GameObject.CreatePrimitive(PrimitiveType.Cube);frame.name="PlateFrame";UnityEngine.Object.DestroyImmediate(frame.GetComponent<Collider>());frame.transform.SetParent(plate.transform,false);frame.transform.localScale=new Vector3(.73f,.29f,.035f);
        var frameMaterial=MakeMaterial("RearPlateFrame",Color.clear,new Color(.035f,.04f,.05f));frame.GetComponent<MeshRenderer>().sharedMaterial=frameMaterial;
        var mesh=new Mesh{name="RearPlateGlyphQuads"};var vertices=new Vector3[800];var uv=new Vector2[800];var slots=new Vector2[800];var triangles=new int[1200];
        for(int i=0;i<200;i++)
        {
            uv[i*4]=Vector2.zero;uv[i*4+1]=Vector2.right;uv[i*4+2]=Vector2.one;uv[i*4+3]=Vector2.up;
            // Highlight passes do not run our layout shader. Keep the underlying
            // quads inside the plate too, rather than a floating one-metre square.
            for(int j=0;j<4;j++){vertices[i*4+j]=new Vector3((uv[i*4+j].x-.5f)*.018f,(uv[i*4+j].y-.5f)*.03f,0);slots[i*4+j]=new Vector2(i,0);}
            var ids=new[]{0,2,1,0,3,2};for(int j=0;j<6;j++)triangles[i*6+j]=i*4+ids[j];
        }
        mesh.vertices=vertices;mesh.uv=uv;mesh.uv2=slots;mesh.triangles=triangles;mesh.bounds=new Bounds(Vector3.zero,new Vector3(.8f,.3f,.05f));AssetDatabase.CreateAsset(mesh,"Assets/RearPlate/Glyphs.asset");
        var text=new GameObject("PlateText");text.transform.SetParent(plate.transform,false);text.transform.localPosition=new Vector3(0,0,-.021f);text.AddComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/RearPlate.shader")){name="RearPlateText"};material.SetTexture("_GlyphAtlas",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RearPlate/Glyphs.png"));AssetDatabase.CreateAsset(material,"Assets/RearPlate/Text.mat");text.AddComponent<MeshRenderer>().sharedMaterial=material;
        material.SetTexture("_AdvanceAtlas",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RearPlate/Advances.png"));
        for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
        {
            var bolt=GameObject.CreatePrimitive(PrimitiveType.Cylinder);bolt.name="PlateBolt";UnityEngine.Object.DestroyImmediate(bolt.GetComponent<Collider>());bolt.transform.SetParent(plate.transform,false);bolt.transform.localPosition=new Vector3(x*.346f,y*.124f,-.023f);bolt.transform.localRotation=Quaternion.Euler(90,0,0);bolt.transform.localScale=new Vector3(.014f,.004f,.014f);bolt.GetComponent<MeshRenderer>().sharedMaterial=frameMaterial;
        }
        var animator=plate.AddComponent<Animator>();animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        var controller=UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath("Assets/RearPlate/RearPlate.controller");animator.runtimeAnimatorController=controller;
        for(int index=0;index<=200;index++)
        {
            string parameter=index==200?"SanctuaryPlateLength":"SanctuaryPlate"+index,property=index==200?"_PlateLength":"_G"+index;
            controller.AddParameter(parameter,AnimatorControllerParameterType.Float);if(index>0)controller.AddLayer(parameter);var layers=controller.layers;layers[index].defaultWeight=1;controller.layers=layers;
            var state=controller.layers[index].stateMachine.AddState(parameter);state.writeDefaultValues=false;controller.layers[index].stateMachine.defaultState=state;
            var blend=new UnityEditor.Animations.BlendTree{name=parameter,blendType=UnityEditor.Animations.BlendTreeType.Simple1D,blendParameter=parameter,useAutomaticThresholds=false};AssetDatabase.AddObjectToAsset(blend,controller);
            for(int value=0;value<=1;value++)
            {
                var clip=new AnimationClip{name=parameter+"_"+value,frameRate=30};AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("PlateText",typeof(MeshRenderer),"material."+property),AnimationCurve.Constant(0,1,value));AssetDatabase.AddObjectToAsset(clip,controller);blend.AddChild(clip,value);
            }
            state.motion=blend;
        }
        PrefabUtility.SaveAsPrefabAsset(plate,"Assets/RearPlate/SanctuaryRearPlate.prefab");AssetDatabase.SaveAssets();Directory.CreateDirectory(Path.Combine(root,"Build/RearPlate"));
        // A separate, invisible sampler lets Eco's native input code calculate
        // free/grid setdown poses without touching the actual lifting animation.
        var sampler=new GameObject("SanctuaryNativeInputSampler");
        var grip=new GameObject("InputGrip");grip.transform.SetParent(sampler.transform,false);grip.transform.localPosition=new Vector3(1,0,-3.2f);
        var inputController=UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath("Assets/RearPlate/Input.controller");
        foreach(string name in new[]{"Idle","Loaded","Pickup","Unload"})
        {
            var clip=new AnimationClip{name=name,frameRate=30};
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("InputGrip",typeof(Transform),"m_LocalPosition.z"),AnimationCurve.Constant(0,6.266667f,-3.2f));
            if(name=="Pickup")AnimationUtility.SetAnimationEvents(clip,new[]{new AnimationEvent{time=3.233333f,functionName="OnGrip"}});
            AssetDatabase.CreateAsset(clip,"Assets/RearPlate/Input"+name+".anim");
            var state=inputController.layers[0].stateMachine.AddState(name);state.motion=clip;
            if(name=="Idle")inputController.layers[0].stateMachine.defaultState=state;
        }
        sampler.AddComponent<Animator>().runtimeAnimatorController=inputController;
        PrefabUtility.SaveAsPrefabAsset(sampler,"Assets/RearPlate/SanctuaryNativeInputSampler.prefab");AssetDatabase.SaveAssets();
        BuildPipeline.BuildAssetBundles(Path.Combine(root,"Build/RearPlate"),new[]{new AssetBundleBuild{assetBundleName="sanctuaryplate.preview.unity3d",assetNames=new[]{"Assets/RearPlate/SanctuaryRearPlate.prefab","Assets/RearPlate/SanctuaryNativeInputSampler.prefab"}}},BuildAssetBundleOptions.ChunkBasedCompression,BuildTarget.StandaloneWindows64);UnityEngine.Object.DestroyImmediate(plate);UnityEngine.Object.DestroyImmediate(sampler);
    }
    public static void BuildCargoColorDriver()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var paths=File.ReadAllText(Path.Combine(root,"Build/cargo-color-paths.json")).Trim().Trim('[',']').Split(',').Select(p=>p.Trim().Trim('"')).Where(p=>p.Length>0).ToArray();
        if(AssetDatabase.IsValidFolder("Assets/CargoColors"))AssetDatabase.DeleteAsset("Assets/CargoColors");
        Directory.CreateDirectory("Assets/CargoColors");
        var driver=new GameObject("SanctuaryCargoColors");
        var animator=driver.AddComponent<Animator>();animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        var controller=UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath("Assets/CargoColors/CargoColors.controller");
        animator.runtimeAnimatorController=controller;
        int layer=0;
        for(int area=1;area<=3;area++)foreach(char channel in "RGB")
        {
            string parameter="SanctuaryCargoPaint"+area+channel,property="material._Cargo"+area+channel;
            controller.AddParameter(parameter,AnimatorControllerParameterType.Float);
            if(layer>0)controller.AddLayer(parameter);
            var layers=controller.layers;layers[layer].defaultWeight=1;controller.layers=layers;
            var state=controller.layers[layer].stateMachine.AddState(parameter);state.writeDefaultValues=false;controller.layers[layer].stateMachine.defaultState=state;
            var blend=new UnityEditor.Animations.BlendTree{name=parameter,blendType=UnityEditor.Animations.BlendTreeType.Simple1D,blendParameter=parameter,useAutomaticThresholds=false};
            AssetDatabase.AddObjectToAsset(blend,controller);
            for(int value=0;value<=1;value++)
            {
                var clip=new AnimationClip{name=parameter+"_"+value,frameRate=30};
                foreach(var path in paths)AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(path,typeof(MeshRenderer),property),AnimationCurve.Constant(0,1,value));
                AssetDatabase.CreateAsset(clip,"Assets/CargoColors/"+clip.name+".anim");blend.AddChild(clip,value);
            }
            state.motion=blend;layer++;
        }
        PrefabUtility.SaveAsPrefabAsset(driver,"Assets/CargoColors/SanctuaryCargoColors.prefab");AssetDatabase.SaveAssets();
        Directory.CreateDirectory(Path.Combine(root,"Build/CargoColors"));
        BuildPipeline.BuildAssetBundles(Path.Combine(root,"Build/CargoColors"),new[]{new AssetBundleBuild{assetBundleName="sanctuarycolors.preview.unity3d",assetNames=new[]{"Assets/CargoColors/SanctuaryCargoColors.prefab"}}},BuildAssetBundleOptions.ChunkBasedCompression,BuildTarget.StandaloneWindows64);
        UnityEngine.Object.DestroyImmediate(driver);
    }
    public static void ValidatePaintAndMountFixes()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        var animator=truck.GetComponentsInChildren<Animator>(true).Single(a=>a.name=="SanctuaryLiftRig");
        var clips=animator.runtimeAnimatorController.animationClips.Distinct().ToArray();
        var wires=truck.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="CraneHooks");
        clips.Single(c=>c.name=="Loaded").SampleAnimation(animator.gameObject,0);
        if(!wires.gameObject.activeInHierarchy)throw new Exception("Loaded cables hidden");
        clips.Single(c=>c.name=="Idle").SampleAnimation(animator.gameObject,0);
        if(wires.gameObject.activeInHierarchy)throw new Exception("Empty cables shown");
        var supports=truck.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("LiftChassis") || t.name.StartsWith("LiftBearing")).ToArray();
        if(supports.Length!=6 || supports.Any(t=>t.parent!=animator.transform))throw new Exception("Supports not fixed to truck");
        var material=new Material(truck.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials).First(m=>m!=null && m.shader.name=="Sanctuary/Independent Cargo" && m.name.Contains("_Area1")));
        for(int a=1;a<=3;a++)foreach(char c in "RGB")material.SetFloat("_Cargo"+a+c,c=='R'?1:0);
        var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);quad.GetComponent<MeshRenderer>().sharedMaterial=material;quad.transform.position=new Vector3(30,0,0);
        var camera=new GameObject("PaintTestCamera").AddComponent<Camera>();camera.transform.position=new Vector3(30,0,-2);camera.orthographic=true;camera.orthographicSize=.4f;
        var light=new GameObject("PaintTestLight").AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.identity;light.intensity=1;
        var rt=new RenderTexture(64,64,24);camera.targetTexture=rt;
        Color Read()
        {
            camera.Render();RenderTexture.active=rt;var tex=new Texture2D(64,64,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,64,64),0,0);tex.Apply();var value=tex.GetPixel(32,32);RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(tex);return value;
        }
        var before=Read();material.SetColor("_ChannelRedColor",Color.green);material.SetColor("_ChannelGreenColor",Color.green);material.SetColor("_ChannelBlueColor",Color.green);material.SetFloat("_PaintedAmount",0);
        var after=Read();
        if(Mathf.Abs(before.r-after.r)+Mathf.Abs(before.g-after.g)+Mathf.Abs(before.b-after.b)>.01f || after.r<after.g+.10f)throw new Exception("Truck paint changed container GPU color "+before+" / "+after);
        for(int a=1;a<=3;a++)foreach(char c in "RGB")material.SetFloat("_Cargo"+a+c,c=='B'?1:0);var blue=Read();
        if(blue.b<blue.r+.10f)throw new Exception("Own color not applied "+blue);
        var colors=truck.GetComponentsInChildren<Animator>(true).Single(a=>a.name=="SanctuaryCargoColors");
        foreach(float value in new[]{0f,1f,41/255f,127/255f,254/255f})
        {
            for(int a=1;a<=3;a++)foreach(char c in "RGB")colors.SetFloat("SanctuaryCargoPaint"+a+c,value);
            colors.Update(.05f);
            foreach(var renderer in colors.GetComponentsInChildren<MeshRenderer>(true))foreach(var m in renderer.sharedMaterials)
                if(m!=null && m.shader.name=="Sanctuary/Independent Cargo" && m.name.Contains("_Area1"))
                {
                    var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);
                    for(int a=1;a<=3;a++)foreach(char c in "RGB")
                    {
                        string property="_Cargo"+a+c;
                        float actual=block.HasFloat(property)?block.GetFloat(property):m.GetFloat(property);
                        if(Mathf.Abs(actual-value)>.0001f)throw new Exception("Animated own color mismatch: "+m.name+" value="+actual+" expected="+value+" emptyPropertyBlock="+block.isEmpty);
                    }
                }
        }
        File.WriteAllText(Path.Combine(root,"Build/paint-mount-fixes-041.txt"),"PASS: loaded cables visible; empty cables hidden; five fixed brackets and native bearing housing attached to truck; independent shader GPU color survives truck recolor and accepts its own color; nine native Animator parameters drive all mounted painted materials.");
        camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(material);UnityEngine.Object.DestroyImmediate(quad);UnityEngine.Object.DestroyImmediate(camera.gameObject);UnityEngine.Object.DestroyImmediate(light.gameObject);UnityEngine.Object.DestroyImmediate(truck);bundle.Unload(true);
    }
    public static void ValidateLiftAnimation()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        var animator=truck.GetComponentsInChildren<Animator>(true).Single(a=>a.name=="SanctuaryLiftRig");
        if(animator==null)throw new Exception("Compiled Animator missing");
        var clips=animator.runtimeAnimatorController.animationClips.Distinct().ToArray();
        if(clips.Length!=4)throw new Exception("Four lifting clips required");
        var anchor=truck.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="SanctuaryCargoGrip");
        var lines=new System.Collections.Generic.List<string>();
        foreach(var clip in clips)
        {
            for(int frame=0;frame<=60;frame++)
            {
                clip.SampleAnimation(animator.gameObject,clip.length*frame/60);
                foreach(var kind in new[]{"Universal","Mining","Logging","Refrigerated","Tanker"})
                {
                    var cargo=anchor.Find("SanctuaryCargoColors/Mounted"+kind);
                    if(cargo==null || (cargo.lossyScale-Vector3.one).sqrMagnitude>.00001f)throw new Exception("Deformed lifting cargo "+kind);
                }
            }
            lines.Add(clip.name+" length="+clip.length+" end="+anchor.position.ToString("F4"));
        }
        File.WriteAllLines(Path.Combine(root,"Build/lift-sampled-poses.txt"),lines);
        var pickup=clips.Single(c=>c.name.EndsWith("Pickup"));
        var boom=animator.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="CraneBase");
        pickup.SampleAnimation(animator.gameObject,.1f);var last=boom.localRotation;float paused=0;
        for(float t=.15f;t<3f;t+=.05f)
        {
            pickup.SampleAnimation(animator.gameObject,t);
            paused=Quaternion.Angle(last,boom.localRotation)<.01f?paused+.05f:0;
            if(paused>.20f)throw new Exception("Unexpected pause in lowered-arm approach at "+t);
            last=boom.localRotation;
        }
        var loaded=clips.Single(c=>c.name.EndsWith("Loaded"));
        loaded.SampleAnimation(animator.gameObject,0);
        var end=anchor.position;
        if(Vector3.Distance(end,new Vector3(.5f,.48f,2.06f))>.06f)throw new Exception("Loaded container not seated on trailer: "+end);
        pickup.SampleAnimation(animator.gameObject,3.233333f);
        var grab=anchor.position;
        if(Vector3.Distance(grab,new Vector3(.5f,-.5f,-3.2f))>.08f)throw new Exception("Grip pose does not fit ground container: "+grab);
        var wire=truck.GetComponentsInChildren<MeshFilter>(true).Single(m=>m.name=="CraneHooks");
        var points=wire.sharedMesh.vertices.Select(v=>anchor.InverseTransformPoint(wire.transform.TransformPoint(v))).ToArray();
        lines.Add("Wire bounds: "+string.Join(";",Enumerable.Range(0,3).Select(i=>points.Min(v=>v[i])+".."+points.Max(v=>v[i]))));
        foreach(float x in new[]{-.95f,.95f})foreach(float z in new[]{-2.38f,2.38f})
            if(points.Min(v=>Vector3.Distance(v,new Vector3(x,2.08f,z)))>.12f)throw new Exception("Cable misses painted eye at "+x+","+z);
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(truck,scene);
        var ground=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("ground-universal"));ground.transform.position=new Vector3(1,0,-3.2f);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(ground,scene);
        var cameraObject=new GameObject("ReviewCamera");var camera=cameraObject.AddComponent<Camera>();cameraObject.transform.position=new Vector3(12,7,-6);cameraObject.transform.LookAt(new Vector3(.5f,1.6f,1));camera.backgroundColor=new Color(.14f,.18f,.24f);camera.clearFlags=CameraClearFlags.SolidColor;
        var light=new GameObject("ReviewLight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=2;light.transform.rotation=Quaternion.Euler(35,-25,0);
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(0,-.6f,0);floor.transform.localScale=new Vector3(24,.1f,24);
        var mounted=anchor.Find("SanctuaryCargoColors/MountedUniversal");
        Directory.CreateDirectory(Path.Combine(root,"AssetsSource/LiftReview"));
        int n=0;
        foreach(float time in new[]{0f,3.233333f,4.7f,6.266667f})
        {
            pickup.SampleAnimation(animator.gameObject,time);
            ground.SetActive(time<3.233333f);
            foreach(var renderer in mounted.GetComponentsInChildren<MeshRenderer>(true))renderer.enabled=time>=3.233333f;
            var texture=new RenderTexture(1200,700,24);camera.targetTexture=texture;camera.Render();RenderTexture.active=texture;
            var png=new Texture2D(1200,700,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,1200,700),0,0);png.Apply();
            File.WriteAllBytes(Path.Combine(root,"AssetsSource/LiftReview/step"+(n++)+".png"),png.EncodeToPNG());
            camera.targetTexture=null;RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(png);UnityEngine.Object.DestroyImmediate(texture);
        }
        File.WriteAllLines(Path.Combine(root,"Build/lift-animation-validation.txt"),lines.Concat(new[]{"PASS: 244 sampled poses; all five cargo roots retain unit scale; four cable/eye joints fit."}));
        UnityEngine.Object.DestroyImmediate(truck);UnityEngine.Object.DestroyImmediate(ground);UnityEngine.Object.DestroyImmediate(cameraObject);UnityEngine.Object.DestroyImmediate(light.gameObject);UnityEngine.Object.DestroyImmediate(floor);bundle.Unload(true);
    }
    public static void BakeLiftRig()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        Directory.CreateDirectory("Assets/LiftRig");Directory.CreateDirectory(Path.Combine(root,"Build/LiftRig"));
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/LiftRig/native-input.validation.unity3d"));
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        var native=truck.GetComponentsInChildren<Animator>(true).Single(a=>a.runtimeAnimatorController.animationClips.Any(c=>c.name=="Empty"));
        var clips=native.runtimeAnimatorController.animationClips.Distinct().ToArray();
        var pickup=clips.Single(c=>c.name=="Pickup");
        var loaded=clips.Single(c=>c.name=="Loaded");
        var empty=clips.Single(c=>c.name=="Empty");
        var rig=native.gameObject;
        var wrapper=new GameObject("SanctuaryLiftRig");rig.transform.SetParent(wrapper.transform,false);
        rig.transform.localPosition=new Vector3(.50164694f,.1476f,3.8733f);
        rig.transform.localRotation=Quaternion.identity;rig.transform.localScale=new Vector3(1,1,1.33333333f);
        var grip=rig.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="GripTransform");
        var gripLocal=grip.localPosition+new Vector3(-.5f,-1.17f,-1.5f);
        var anchor=new GameObject("SanctuaryCargoGrip");anchor.transform.SetParent(wrapper.transform,false);
        var bones=rig.GetComponentsInChildren<Transform>(true).Where(t=>t!=rig.transform).ToArray();
        var wires=bones.Single(t=>t.name=="CraneHooks").gameObject;
        var controller=new UnityEditor.Animations.AnimatorController();
        AssetDatabase.CreateAsset(controller,"Assets/LiftRig/SanctuaryLift.controller");controller.AddLayer("Base Layer");
        // Eco sends these four boolean animated states. The native controller
        // must actually consume them: a default Idle state alone cannot restore
        // a carried container when the client creates a truck after a reboot.
        foreach(var stateName in new[]{"Idle","Loaded","Pickup","Unload"})
            controller.AddParameter("SanctuaryLift"+stateName,AnimatorControllerParameterType.Bool);
        foreach(var stateName in new[]{"Idle","Loaded","Pickup","Unload"})
        {
            var source=stateName=="Idle"?empty:stateName=="Loaded"?loaded:pickup;
            bool action=stateName=="Pickup" || stateName=="Unload";
            float duration=action?pickup.length:1f/30;
            int count=action?Mathf.RoundToInt(duration*30):1;
            var curves=bones.ToDictionary(t=>t,t=>Enumerable.Range(0,10).Select(_=>new AnimationCurve()).ToArray());
            var ac=Enumerable.Range(0,3).Select(_=>new AnimationCurve()).ToArray();
            var wc=new AnimationCurve();
            for(int frame=0;frame<=count;frame++)
            {
                float time=duration*frame/count;
                source.SampleAnimation(rig,action?(stateName=="Unload"?duration-time:time):0);
                // Blend the extra lowered rest angle over the entire approach,
                // rather than finishing it early and pausing before native travel.
                const float approach=3.233333f;
                float stow=stateName=="Idle"?1:stateName=="Pickup"?1-Mathf.SmoothStep(0,1,time/approach):stateName=="Unload"?Mathf.SmoothStep(0,1,(time-(duration-approach))/approach):0;
                var boom=bones.Single(t=>t.name=="CraneBase");
                boom.localRotation=Quaternion.AngleAxis(20*stow,Vector3.right)*boom.localRotation;
                grip.localPosition=gripLocal;
                foreach(var t in bones)
                {
                    var p=t.localPosition;var q=t.localRotation;var s=t.localScale;
                    var values=new[]{p.x,p.y,p.z,q.x,q.y,q.z,q.w,s.x,s.y,s.z};
                    for(int i=0;i<10;i++)curves[t][i].AddKey(time,values[i]);
                }
                var point=wrapper.transform.InverseTransformPoint(grip.position);
                ac[0].AddKey(time,point.x);ac[1].AddKey(time,point.y);ac[2].AddKey(time,point.z);
                bool hooked=stateName=="Loaded" || (stateName=="Pickup"?time>=3.233333f:stateName=="Unload" && time<=duration-3.233333f);
                wc.AddKey(time,hooked?1:0);
            }
            var clip=new AnimationClip{name="SanctuaryLift"+stateName,frameRate=30};
            foreach(var curve in curves.Values.SelectMany(c=>c).Concat(ac))
                for(int i=0;i<curve.length;i++)
                {
                    AnimationUtility.SetKeyLeftTangentMode(curve,i,AnimationUtility.TangentMode.Linear);
                    AnimationUtility.SetKeyRightTangentMode(curve,i,AnimationUtility.TangentMode.Linear);
                }
            var properties=new[]{"m_LocalPosition.x","m_LocalPosition.y","m_LocalPosition.z","m_LocalRotation.x","m_LocalRotation.y","m_LocalRotation.z","m_LocalRotation.w","m_LocalScale.x","m_LocalScale.y","m_LocalScale.z"};
            foreach(var pair in curves)
                for(int i=0;i<10;i++)AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(AnimationUtility.CalculateTransformPath(pair.Key,wrapper.transform),typeof(Transform),properties[i]),pair.Value[i]);
            for(int i=0;i<3;i++)AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("SanctuaryCargoGrip",typeof(Transform),properties[i]),ac[i]);
            for(int i=0;i<wc.length;i++)AnimationUtility.SetKeyRightTangentMode(wc,i,AnimationUtility.TangentMode.Constant);
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(AnimationUtility.CalculateTransformPath(wires.transform,wrapper.transform),typeof(GameObject),"m_IsActive"),wc);
            clip.EnsureQuaternionContinuity();AssetDatabase.CreateAsset(clip,"Assets/LiftRig/"+stateName+".anim");
            var state=controller.layers[0].stateMachine.AddState(stateName);state.motion=clip;
            if(stateName=="Idle")controller.layers[0].stateMachine.defaultState=state;
        }
        // Direct, zero-blend transitions let the first server snapshot select
        // Loaded immediately, without requiring the Pickup animation to run.
        // Guard rest poses while an operation is active so the existing 6.27s
        // pickup/unload animation remains uninterrupted.
        var stateMachine=controller.layers[0].stateMachine;
        foreach(var child in stateMachine.states)
        {
            string name=child.state.name;
            var transition=stateMachine.AddAnyStateTransition(child.state);
            transition.hasExitTime=false;
            transition.hasFixedDuration=true;
            transition.duration=0f;
            transition.canTransitionToSelf=false;
            transition.AddCondition(UnityEditor.Animations.AnimatorConditionMode.If,0f,"SanctuaryLift"+name);
            if(name=="Loaded" || name=="Idle")
            {
                transition.AddCondition(UnityEditor.Animations.AnimatorConditionMode.IfNot,0f,"SanctuaryLiftPickup");
                transition.AddCondition(UnityEditor.Animations.AnimatorConditionMode.IfNot,0f,"SanctuaryLiftUnload");
            }
        }
        UnityEngine.Object.DestroyImmediate(native);
        var animator=wrapper.AddComponent<Animator>();animator.runtimeAnimatorController=controller;
        animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        // Make every imported dependency a real project asset before rebuilding.
        int serial=0;
        var saved=new System.Collections.Generic.Dictionary<UnityEngine.Object,UnityEngine.Object>();
        T Copy<T>(T obj) where T:UnityEngine.Object
        {
            if(obj==null)return null;
            if(saved.TryGetValue(obj,out var existing))return (T)existing;
            var result=UnityEngine.Object.Instantiate(obj);result.name=obj.name;
            AssetDatabase.CreateAsset(result,"Assets/LiftRig/Dependency"+(serial++)+".asset");saved[obj]=result;
            return result;
        }
        foreach(var filter in wrapper.GetComponentsInChildren<MeshFilter>(true))filter.sharedMesh=Copy(filter.sharedMesh);
        foreach(var renderer in wrapper.GetComponentsInChildren<MeshRenderer>(true))
            renderer.sharedMaterials=renderer.sharedMaterials.Select(material=>{
                var result=Copy(material);
                foreach(var property in material.GetTexturePropertyNames())if(material.GetTexture(property) is Texture2D texture)result.SetTexture(property,Copy(texture));
                result.shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/CurvedPaint.shader");
                result.SetFloat("_UseVertexPaintMask",0);
                return result;
            }).ToArray();
        var nativeBaseMesh=wrapper.GetComponentsInChildren<MeshFilter>(true).Single(f=>f.name=="CraneBase").sharedMesh;
        var nativeAtlas=wrapper.GetComponentsInChildren<MeshRenderer>(true).First(r=>r.name=="CraneBase").sharedMaterial.mainTexture;
        // Eco's material compositor consumes texture paint masks. Split the
        // native vertex-labelled triangles into ordinary masked renderers,
        // exactly like the existing container bodies; no special shader flag.
        var rigMaterials=new[]{
            MakeMaterial("LiftFixed",Color.clear,new Color(.12f,.14f,.16f)),
            MakeMaterial("LiftArea1",Color.red,new Color(.10f,.14f,.17f)),
            MakeMaterial("LiftArea2",Color.green,new Color(.72f,.12f,.10f)),
            MakeMaterial("LiftArea3",Color.blue,new Color(.29f,.33f,.36f))};
        foreach(var filter in wrapper.GetComponentsInChildren<MeshFilter>(true).ToArray())
        {
            var renderer=filter.GetComponent<MeshRenderer>();
            if(renderer==null || !renderer.enabled)continue;
            if(filter.name=="CraneHooks") {renderer.sharedMaterial=rigMaterials[0];continue;}
            var mesh=filter.sharedMesh;var colors=mesh.colors;var triangles=mesh.triangles;
            var groups=Enumerable.Range(0,4).Select(_=>new System.Collections.Generic.List<int>()).ToArray();
            for(int i=0;i<triangles.Length;i+=3)
            {
                var c=colors.Length==mesh.vertexCount?(colors[triangles[i]]+colors[triangles[i+1]]+colors[triangles[i+2]])/3:Color.black;
                int area=Mathf.Max(c.r,Mathf.Max(c.g,c.b))<.1f?0:c.r>=c.g && c.r>=c.b?1:c.g>=c.b?2:3;
                groups[area].AddRange(new[]{triangles[i],triangles[i+1],triangles[i+2]});
            }
            for(int area=0;area<4;area++)
            {
                if(groups[area].Count==0)continue;
                var piece=new GameObject("LiftPaint_"+filter.name+"_Area"+area);piece.transform.SetParent(filter.transform,false);
                var part=UnityEngine.Object.Instantiate(mesh);part.name=piece.name;part.subMeshCount=1;part.SetTriangles(groups[area],0);part.RecalculateBounds();
                AssetDatabase.CreateAsset(part,"Assets/LiftRig/"+piece.name+".asset");
                piece.AddComponent<MeshFilter>().sharedMesh=part;piece.AddComponent<MeshRenderer>().sharedMaterial=rigMaterials[area];
            }
            renderer.enabled=false;
        }
        // Fixed crossmember, feet and bearing cheeks attach the mechanism to
        // the truck. They are outside the animated hierarchy and cargo anchor.
        void Support(string name,Vector3 position,Vector3 size,int area)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);obj.name=name;
            UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.transform.SetParent(wrapper.transform,false);obj.transform.localPosition=position;obj.transform.localScale=size;
            obj.GetComponent<MeshRenderer>().sharedMaterial=rigMaterials[area];
        }
        rigMaterials[0].mainTexture=nativeAtlas;rigMaterials[0].SetColor("_Color",Color.white);
        const float pivotZ=1.4306333f;
        Support("LiftChassisCrossmember",new Vector3(.5f,.40f,pivotZ),new Vector3(2.64f,.22f,.48f),1);
        foreach(float side in new[]{-1f,1f})
        {
            float x=.5f+side*1.10f;
            Support("LiftChassisFoot",new Vector3(x,.48f,pivotZ),new Vector3(.38f,.16f,.66f),1);
            Support("LiftBearingCheek",new Vector3(x,.53f,pivotZ),new Vector3(.20f,.38f,.48f),1);

        }
        // Original lower pin and cap geometry, fixed below the moving arms.
        var housingMesh=UnityEngine.Object.Instantiate(nativeBaseMesh);housingMesh.name="NativeLiftBearingHousing";
        var originalVertices=nativeBaseMesh.vertices;var originalTriangles=nativeBaseMesh.triangles;
        var selected=new System.Collections.Generic.List<int>();
        for(int i=0;i<originalTriangles.Length;i+=3)if(Enumerable.Range(0,3).All(k=>originalVertices[originalTriangles[i+k]].z<.30f))selected.AddRange(new[]{originalTriangles[i],originalTriangles[i+1],originalTriangles[i+2]});
        if(selected.Count<30)throw new Exception("Native lower bearing geometry missing");
        housingMesh.subMeshCount=1;housingMesh.SetTriangles(selected,0);housingMesh.RecalculateBounds();AssetDatabase.CreateAsset(housingMesh,"Assets/LiftRig/NativeLiftBearingHousing.asset");
        var housing=new GameObject("LiftBearingNativeHousing");housing.transform.SetParent(wrapper.transform,false);housing.transform.localPosition=new Vector3(.5f,.8185f,pivotZ);
        housing.AddComponent<MeshFilter>().sharedMesh=housingMesh;housing.AddComponent<MeshRenderer>().sharedMaterial=rigMaterials[0];
        var prefab=PrefabUtility.SaveAsPrefabAsset(wrapper,"Assets/LiftRig/SanctuaryLiftRig.prefab");
        AssetDatabase.SaveAssets();
        BuildPipeline.BuildAssetBundles(Path.Combine(root,"Build/LiftRig"),new[]{new AssetBundleBuild{assetBundleName="sanctuarylift.preview.unity3d",assetNames=new[]{"Assets/LiftRig/SanctuaryLiftRig.prefab"}}},BuildAssetBundleOptions.ChunkBasedCompression,BuildTarget.StandaloneWindows64);
        UnityEngine.Object.DestroyImmediate(wrapper);UnityEngine.Object.DestroyImmediate(truck);
    }
    public static void AuditLiftRig()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        if(bundle==null)throw new Exception("Lift review bundle could not load");
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        var animator=truck.GetComponentsInChildren<Animator>(true).Single(a=>a.name=="SanctuaryLiftRig");
        if(animator==null || animator.runtimeAnimatorController==null)throw new Exception("Native lift Animator missing");
        var rig=animator.gameObject;
        var grip=rig.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="GripTransform");
        var lines=new System.Collections.Generic.List<string>();
        foreach(var clip in animator.runtimeAnimatorController.animationClips.Distinct())
        {
            foreach(var time in new[]{0f,3.233333f,6.233333f})
            {
                clip.SampleAnimation(rig,Mathf.Min(time,clip.length));
                lines.Add(clip.name+" "+time+" grip="+grip.position.ToString("F4")+" rot="+grip.rotation.eulerAngles.ToString("F3"));
            }
        }
        foreach(var t in rig.GetComponentsInChildren<Transform>(true))lines.Add("TRANSFORM "+t.name+" local="+t.localPosition.ToString("F4")+" world="+t.position.ToString("F4"));
        foreach(var m in rig.GetComponentsInChildren<MeshFilter>(true))
        {
            lines.Add("MESH "+m.name+" "+m.sharedMesh.bounds);
            if(m.name=="CraneHooks")File.WriteAllLines(Path.Combine(root,"Build/lift-wire-vertices.txt"),m.sharedMesh.vertices.Select(v=>grip.InverseTransformPoint(m.transform.TransformPoint(v)).ToString("F4")));
        }
        File.WriteAllLines(Path.Combine(root,"Build/lift-rig-poses.txt"),lines);
        UnityEngine.Object.DestroyImmediate(truck);bundle.Unload(true);
    }
    static readonly string[] Kinds = { "universal", "mining", "logging", "refrigerated", "tanker" };
    static readonly string[] Names = { "SanctuaryUniversalContainerObject", "SanctuaryMiningContainerObject", "SanctuaryLoggingContainerObject", "SanctuaryRefrigeratedContainerObject", "SanctuaryTankerContainerObject" };
    public static void Build()
    {
        PlayerSettings.colorSpace=ColorSpace.Linear;
        var root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        Directory.CreateDirectory("Assets/CargoModels");
        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        Directory.CreateDirectory("Assets/Shaders");
        File.Copy(Path.Combine(root,"AssetsSource/Shaders/CurvedPaint.shader"),"Assets/Shaders/CurvedPaint.shader",true);
        foreach (var kind in Kinds)
            File.Copy(Path.Combine(root, "AssetsSource/Exports/" + kind + ".fbx"), "Assets/CargoModels/" + kind + ".fbx", true);
        File.Copy(Path.Combine(root,"AssetsSource/Shaders/IndependentCargo.shader"),"Assets/Shaders/IndependentCargo.shader",true);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var prefabPaths = new string[Kinds.Length];
        var measurements = new System.Collections.Generic.List<string>();
        for (int i = 0; i < Kinds.Length; i++)
        {
            var modelPath = "Assets/CargoModels/" + Kinds[i] + ".fbx";
            var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            importer.importCameras = false;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.SaveAndReimport();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null) throw new InvalidOperationException("Modèle absent : " + modelPath);
            var prefab = new GameObject(Names[i]);
            var visual = UnityEngine.Object.Instantiate(model, prefab.transform);
            visual.name = "CargoVisualRoot";
            var renderers = visual.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) throw new InvalidOperationException("Modèle sans mesh : " + modelPath);
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            Color paint= new[] {new Color(.16f,.36f,.46f),new Color(.60f,.31f,.08f),new Color(.20f,.29f,.20f),new Color(.78f,.83f,.80f),new Color(.55f,.61f,.64f)}[i];
            var areas=new[] {MakeMaterial(Kinds[i]+"_Area1",new Color(1,0,0,0),paint),
                MakeMaterial(Kinds[i]+"_Area2",new Color(0,1,0,0),new Color(.10f,.14f,.17f)),
                MakeMaterial(Kinds[i]+"_Area3",new Color(0,0,1,0),new Color(.29f,.33f,.36f))};
            foreach(var renderer in renderers)
                renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>areas[m.name.Contains("Paint")?0:m.name.Contains("Structure")?1:2]).ToArray();
            // Cargo meshes are supplied by Eco StockpileMeshBuilder, never placeholders.
            if(Kinds[i]=="tanker")
            {
                AddRearPorts(prefab);
                var panel=MakeMaterial("tanker_FixedPanel",Color.clear,new Color(.45f,.50f,.53f));
                var gauge=MakeMaterial("tanker_FixedGauge",Color.clear,new Color(.10f,.14f,.17f));
                var level=MakeMaterial("tanker_FixedLevel",Color.clear,new Color(.10f,.65f,.40f));
                foreach(var renderer in renderers)
                {
                    if(renderer.name.StartsWith("RearServiceConsole") || renderer.name.StartsWith("RearConsole") || renderer.name.StartsWith("ServicePanelBolt"))renderer.sharedMaterial=panel;
                    if(renderer.name=="LiquidGaugeBacking")renderer.sharedMaterial=gauge;
                    if(renderer.name.StartsWith("SanctuaryTank"))renderer.sharedMaterial=level;
                }
            }
            if (bounds.size.x > 2.141f || bounds.size.y > 2.181f || bounds.size.z > 5.101f)
                throw new InvalidOperationException("Hors gabarit après import Unity : " + Kinds[i] + " " + bounds.size);
            measurements.Add(Kinds[i] + ": size=" + bounds.size.ToString("F4") + ", center=" + bounds.center.ToString("F4"));
            if(Kinds[i]=="refrigerated")
            {
                var mechanical=MakeMaterial("refrigerated_FixedMechanical",Color.clear,new Color(.12f,.15f,.17f));
                var metal=MakeMaterial("refrigerated_FixedMetal",Color.clear,new Color(.42f,.46f,.49f));
                foreach(var renderer in renderers.Where(r=>r.name.StartsWith("ColdFixed")))
                    renderer.sharedMaterial=new[]{"Blade","Rim","Hub","Bolt","Conduit","PipeEntry"}.Any(part=>renderer.name.Contains(part))?metal:mechanical;
                var housing=MakeMaterial("refrigerated_InteriorHousing",Color.clear,new Color(.62f,.67f,.68f));
                foreach(var renderer in renderers.Where(r=>r.name=="CoolingInteriorEvaporator"))renderer.sharedMaterial=housing;
            }
            // Physical colliders follow real pieces; the empty cargo volume stays open.
            foreach(var renderer in renderers)
            {
                if(renderer.name.StartsWith("SanctuaryTank") || renderer.name.StartsWith("ColdFixed"))continue;
                var filter=renderer.GetComponent<MeshFilter>();
                if(filter==null)continue;
                var collider=renderer.gameObject.AddComponent<BoxCollider>();
                collider.center=filter.sharedMesh.bounds.center;collider.size=filter.sharedMesh.bounds.size;
            }
            foreach (var anchor in new[] { "CargoAttachPoint", "CargoGroundPivot" })
                new GameObject(anchor).transform.SetParent(prefab.transform, false);
            if (prefab.GetComponentsInChildren<Transform>(true).Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) != 0)
                throw new InvalidOperationException("Script manquant");
            prefabPaths[i] = "Assets/Prefabs/" + Names[i] + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(prefab, prefabPaths[i]);
            prefab.transform.position = new Vector3(i * 3.2f, 0, 0);
        }
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(45, -35, 0);
        var camera = new GameObject("Camera").AddComponent<Camera>();
        camera.transform.position = new Vector3(6, 9, -15);
        camera.transform.LookAt(new Vector3(6, 0, 0));
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/CargoComparison.unity");
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Assets/CargoIcons");
        var icons = new System.Collections.Generic.List<string>();
        foreach (var kind in Kinds)
        {
            var path="Assets/CargoIcons/Icon_"+kind+".png";
            File.Copy(Path.Combine(root,"AssetsSource/Icons/Icon_"+kind+".png"),path,true);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=100f;
            var spriteSettings=new TextureImporterSettings();importer.ReadTextureSettings(spriteSettings);
            spriteSettings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(spriteSettings);
            importer.alphaIsTransparency=true;
            importer.maxTextureSize=256;
            importer.SaveAndReimport();
            icons.Add(path);
        }
        var output = Path.Combine(root, "Build/VisualPreview");
        Directory.CreateDirectory(output);
        File.WriteAllLines(Path.Combine(output,"import-measurements.txt"), measurements);
        var manifest = BuildPipeline.BuildAssetBundles(output,
            new[] { new AssetBundleBuild { assetBundleName = "sanctuarycargomodels.preview.unity3d", assetNames = prefabPaths.Concat(icons).Concat(new[]{"Assets/Shaders/IndependentCargo.shader"}).ToArray() } },
            BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        if (manifest == null) throw new InvalidOperationException("Compilation du bundle échouée");
        File.WriteAllText(Path.Combine(output,"BUILD-STATUS.txt"),
            "Compiled by Unity " + Application.unityVersion + "\nVISUAL PREVIEW ONLY. No Eco registration, truck, module states or gameplay validation.\n");
        Debug.Log("Sanctuary visual preview bundle built successfully.");
    }

    public static void ValidateReloadCycles()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        for(int cycle=0;cycle<25;cycle++)
        {
            var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
            if(bundle==null)throw new InvalidOperationException("Reload failed at cycle "+cycle);
            var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
            var tanker=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("native-ports-review"));
            foreach(var model in new[]{truck,tanker})
            {
                if(model.GetComponentsInChildren<MonoBehaviour>(true).Length!=0)throw new InvalidOperationException("Geometry harness contains managed stubs");
                foreach(var filter in model.GetComponentsInChildren<MeshFilter>(true))
                    if(filter.sharedMesh==null || filter.sharedMesh.vertexCount==0)throw new InvalidOperationException("Missing mesh after reload");
                foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))
                    // The native license-plate script assigns its material at runtime.
                    if(!(renderer.name=="LicensePlate" && renderer.sharedMaterial==null) && (renderer.sharedMaterial==null || !renderer.sharedMaterial.shader.isSupported))throw new InvalidOperationException("Missing material after reload: "+renderer.name+" / "+(renderer.sharedMaterial==null?"null":renderer.sharedMaterial.name+" / "+renderer.sharedMaterial.shader.name));
            }
            foreach(var kind in Kinds)
            {
                var texture=bundle.LoadAsset<Texture2D>("icon-"+kind);
                if(texture==null || texture.width!=256 || texture.height!=256)throw new InvalidOperationException("Missing icon after reload");
                var rt=RenderTexture.GetTemporary(256,256,0);Graphics.Blit(texture,rt);RenderTexture.active=rt;
                var readback=new Texture2D(256,256,TextureFormat.RGBA32,false);readback.ReadPixels(new Rect(0,0,256,256),0,0);readback.Apply();
                if(readback.GetPixels32().Select(c=>c.GetHashCode()).Distinct().Count()<100)throw new InvalidOperationException("Corrupt icon after reload");
                RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(readback);
            }
            UnityEngine.Object.DestroyImmediate(truck);UnityEngine.Object.DestroyImmediate(tanker);bundle.Unload(true);
            EditorUtility.UnloadUnusedAssetsImmediate();GC.Collect();GC.WaitForPendingFinalizers();
            Debug.Log("RELOAD CYCLE PASS "+(cycle+1)+"/25");
        }
        Debug.Log("RELOAD VALIDATION PASS: 25 full truck geometry and tanker load/instantiate/GPU-readback/destroy/unload cycles; no managed stubs.");
        EditorApplication.Exit(0);
    }

    public static void ValidateCargoGeometry()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        foreach(var kind in new[]{"logging","mining","universal","refrigerated","tanker"})
        {
            var model=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("ground-"+kind));
            Physics.SyncTransforms();var colliders=model.GetComponentsInChildren<Collider>();
            if(colliders.Length<8 || model.GetComponent<BoxCollider>()!=null)throw new InvalidOperationException("Invalid compound hull "+kind);
            if(kind=="logging" || kind=="mining")
            {
                var ray=new Ray(new Vector3(-.5f,3,0),Vector3.down);float nearest=100;
                foreach(var collider in colliders)if(collider.Raycast(ray,out var hit,10))nearest=Math.Min(nearest,hit.distance);
                if(nearest==100 || Math.Abs((3-nearest)-(-.18f))>.03f)throw new InvalidOperationException("Empty bed blocked above floor "+kind+" y="+(3-nearest));
                if(kind=="logging")
                {
                    var sideRay=new Ray(new Vector3(-3,.7f,0),Vector3.right);
                    if(colliders.Any(c=>c.Raycast(sideRay,out var hit,5)))throw new InvalidOperationException("Logging bed blocked between stakes");
                }
            }
            if(kind=="tanker")
                foreach(var x in new[]{0f,-1f})
                {
                    var ray=new Ray(new Vector3(x,-.28125f,-4),Vector3.forward);float nearest=100;string part="";
                    foreach(var collider in colliders)if(collider.Raycast(ray,out var hit,10) && hit.distance<nearest){nearest=hit.distance;part=collider.name;}
                    if(part=="Floor" || nearest==100 || -4+nearest< -2.38f)throw new InvalidOperationException("Floor obstructs native pipe opening");
                }
            if(kind=="refrigerated")
            {
                var renderers=model.GetComponentsInChildren<Renderer>(true);
                var housing=renderers.Single(r=>r.name=="CoolingInteriorEvaporator");
                if(housing.bounds.size.z<.29f || housing.bounds.min.z>1.72f)
                    throw new InvalidOperationException("Interior cold housing hidden behind bulkhead");
                var contents=model.transform.Find("Contents");
                float cargoFront=contents.position.z+2.5f*contents.lossyScale.z;
                if(cargoFront>housing.bounds.min.z-.03f)throw new InvalidOperationException("Full crates overlap cold housing");
                foreach(var guard in renderers.Where(r=>r.name.Contains("InteriorGuard") || r.name.Contains("CondenserGuard")))
                {
                    bool interior=guard.name.Contains("Interior");
                    var rim=renderers.Where(r=>r.name.Contains(interior?"InteriorRim":"CondenserRim"))
                        .OrderBy(r=>Math.Abs(r.bounds.center.x-guard.bounds.center.x)).First();
                    float gap=interior?rim.bounds.min.z-guard.bounds.max.z:guard.bounds.min.z-rim.bounds.max.z;
                    if(gap>.003f)throw new InvalidOperationException("Floating fan grille: "+guard.name+" gap="+gap);
                }
                Debug.Log("COLD HOUSING PASS: visible 30cm box, full crates clear, interior/exterior grilles touch their rims.");
            }
            Debug.Log("CARGO COLLISION PASS: "+kind+" physical parts only; empty interior is not a solid box.");
            UnityEngine.Object.DestroyImmediate(model);
        }
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        foreach(var renderer in truck.GetComponentsInChildren<Renderer>(true))
            foreach(var material in renderer.materials)
                if(material.HasProperty("_PaintMask"))
                {material.SetColor("_ChannelRedColor",Color.red);material.SetColor("_ChannelGreenColor",Color.green);material.SetColor("_ChannelBlueColor",Color.blue);}
        var camera=new GameObject("PaintReviewCamera").AddComponent<Camera>();camera.transform.position=new Vector3(7,4,10);
        camera.transform.LookAt(new Vector3(.5f,1,3));camera.orthographic=true;camera.orthographicSize=3.1f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.14f,.18f,.22f);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=Color.gray;
        var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.5f;light.transform.rotation=Quaternion.Euler(40,-30,0);
        Shader.SetGlobalFloat("_WorldRadius",0);
        var rt=new RenderTexture(1100,700,24);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var picture=new Texture2D(1100,700,TextureFormat.RGB24,false);picture.ReadPixels(new Rect(0,0,1100,700),0,0);picture.Apply();
        File.WriteAllBytes(Path.Combine(root,"Build/truck-paint-037.png"),picture.EncodeToPNG());
        Debug.Log("CARGO GEOMETRY VALIDATION PASS: four compound hulls ray-tested; painted truck rendered from final bundle.");
        EditorApplication.Exit(0);
    }

    public static void ValidateInventorySprites()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var reference=bundle.LoadAsset<Sprite>("sprite-truck");
        var all=Kinds.Concat(new[]{"truck"}).ToArray();
        for(int i=0;i<all.Length;i++)
        {
            var sprite=bundle.LoadAsset<Sprite>("sprite-"+all[i]);
            if((sprite.bounds.size-reference.bounds.size).sqrMagnitude>.0001f || sprite.pixelsPerUnit!=reference.pixelsPerUnit || sprite.textureRect.size!=reference.textureRect.size)
                throw new InvalidOperationException("Inventory card size differs from truck: "+all[i]+" "+sprite.bounds.size+" "+sprite.textureRect);
            var renderer=new GameObject(all[i]).AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.transform.position=new Vector3(i*3-7.5f,0,0);
        }
        var camera=new GameObject("InventoryCamera").AddComponent<Camera>();camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=1.9f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.14f,.16f,.20f);
        var rt=new RenderTexture(1200,240,24);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var image=new Texture2D(1200,240,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1200,240),0,0);image.Apply();
        File.WriteAllBytes(Path.Combine(root,"Build/inventory-sprites-038.png"),image.EncodeToPNG());
        Debug.Log("INVENTORY SPRITE PASS: five actual sprites match native truck bounds, pixel density and full texture rect; rendered with SpriteRenderer.");
        EditorApplication.Exit(0);
    }

    static Material MakeMaterial(string name,Color mask,Color color)
    {
        var shader=Shader.Find("Curved/Standard 4 Channel Colored");
        if(shader==null)throw new InvalidOperationException("Shader courbe peignable absent");
        string path="Assets/Materials/"+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null) { material=new Material(shader); AssetDatabase.CreateAsset(material,path); }
        material.shader=shader;
        string texturePath="Assets/Materials/"+name+"_Mask.asset";
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if(texture==null){texture=new Texture2D(1,1,TextureFormat.RGBA32,false,true);AssetDatabase.CreateAsset(texture,texturePath);}
        texture.SetPixel(0,0,mask);texture.Apply();material.SetTexture("_PaintMask",texture);
        material.SetTexture("_MainTex",Texture2D.whiteTexture);
        material.SetFloat("_Metallic",0f);material.SetFloat("_Glossiness",.15f);
        material.SetColor("_Color",color);
        foreach(var channel in new[]{"_ChannelRedColor","_ChannelGreenColor","_ChannelBlueColor"})material.SetColor(channel,color);
        EditorUtility.SetDirty(texture);EditorUtility.SetDirty(material);
        return material;
    }

    public static void RenderRevisionReview()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var truck=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("truck-preview-review"));
        foreach(var renderer in truck.GetComponentsInChildren<Renderer>(true))
            foreach(var material in renderer.materials)
                if(material.HasProperty("_PaintMask"))
                {material.SetColor("_ChannelRedColor",Color.red);material.SetColor("_ChannelGreenColor",Color.green);material.SetColor("_ChannelBlueColor",Color.blue);}
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.65f,.65f);
        Shader.SetGlobalFloat("_WorldRadius",0);
        var light=new GameObject("ReviewSun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.5f;light.transform.rotation=Quaternion.Euler(40,-30,0);
        var camera=new GameObject("ReviewCamera").AddComponent<Camera>();camera.orthographic=true;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.14f,.18f,.22f);
        void Capture(string name,Vector3 position,Vector3 target,float size)
        {
            camera.transform.position=position;camera.transform.LookAt(target);camera.orthographicSize=size;
            var rt=new RenderTexture(1200,750,24);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
            var picture=new Texture2D(1200,750,TextureFormat.RGB24,false);picture.ReadPixels(new Rect(0,0,1200,750),0,0);picture.Apply();
            File.WriteAllBytes(Path.Combine(root,"Build/"+name+".png"),picture.EncodeToPNG());
            camera.targetTexture=null;RenderTexture.active=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(picture);
        }
        var truckBounds=new Bounds();bool first=true;
        foreach(var renderer in truck.GetComponentsInChildren<Renderer>().Where(r=>r.gameObject.activeInHierarchy))
        {if(first){truckBounds=renderer.bounds;first=false;}else truckBounds.Encapsulate(renderer.bounds);}
        Capture("truck-areas-0310",truckBounds.center+new Vector3(10,4,-3),truckBounds.center,truckBounds.size.magnitude*.38f);
        Capture("truck-front-0312",truckBounds.center+new Vector3(0,1.3f,12),truckBounds.center+new Vector3(0,0,2.4f),1.65f);
        UnityEngine.Object.DestroyImmediate(truck);
        var cold=UnityEngine.Object.Instantiate(bundle.LoadAsset<GameObject>("ground-refrigerated"));
        Capture("cold-exterior-0310",new Vector3(5,3,7),new Vector3(-.5f,.5f,0),2.6f);
        Capture("cold-interior-0310",new Vector3(-.5f,.8f,-4),new Vector3(-.5f,1.1f,1.8f),1.3f);
        Capture("cold-interior-oblique-0312",new Vector3(.3f,1.1f,-.5f),new Vector3(-.5f,1.22f,1.86f),.65f);
        Debug.Log("REVISION REVIEW rendered truck paint roles and refrigerated exterior/interior from delivery geometry. No Eco server started.");
        EditorApplication.Exit(0);
    }

    public static void RenderNativePorts()
    {
        var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
        var bundle=AssetBundle.LoadFromFile(Path.Combine(root,"Build/Integration/TruckPreview.validation.unity3d"));
        var template=bundle.LoadAsset<GameObject>("native-ports-review");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var model=UnityEngine.Object.Instantiate(template);
        foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))
            if(renderer.gameObject.activeInHierarchy && (renderer.sharedMaterial==null || !renderer.sharedMaterial.shader.isSupported))
                throw new InvalidOperationException("Unsupported native port material");
        Shader.SetGlobalFloat("_WorldRadius",100);Shader.SetGlobalVector("_WorldCenter",Vector4.zero);Shader.SetGlobalVector("_CurveAxisMask",Vector4.zero);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.65f,.65f);
        var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.5f;
        light.transform.rotation=Quaternion.Euler(35,-25,0);
        var camera=new GameObject("Camera").AddComponent<Camera>();camera.transform.position=new Vector3(-3,2,-6);
        camera.transform.LookAt(new Vector3(-.5f,.5f,-1));camera.orthographic=true;camera.orthographicSize=2.8f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.18f,.22f,.26f);
        var rt=new RenderTexture(960,720,24);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var picture=new Texture2D(960,720,TextureFormat.RGB24,false);picture.ReadPixels(new Rect(0,0,960,720),0,0);picture.Apply();
        File.WriteAllBytes(Path.Combine(root,"Build/tanker-native-ports-review.png"),picture.EncodeToPNG());
        camera.transform.position=new Vector3(-5,3,-7);camera.transform.LookAt(new Vector3(-.5f,.5f,0));
        camera.orthographicSize=3.1f;camera.backgroundColor=Color.clear;
        camera.targetTexture=null;RenderTexture.active=null;rt.Release();
        rt=new RenderTexture(512,512,24,RenderTextureFormat.ARGB32);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var icon=new Texture2D(512,512,TextureFormat.RGBA32,false);icon.ReadPixels(new Rect(0,0,512,512),0,0);icon.Apply();
        File.WriteAllBytes(Path.Combine(root,"AssetsSource/Icons/Icon_tanker.png"),icon.EncodeToPNG());
        Debug.Log("NATIVE PORT REVIEW PASS: embedded vanilla meshes and atlas rendered without loading Eco world-object CAB.");
        EditorApplication.Exit(0);
    }

    static void AddRearPorts(GameObject root)
    {
        var ports=new GameObject("RearPipePorts");ports.transform.SetParent(root.transform,false);
        var blue=MakeMaterial("Pipe_InputBlue",new Color(0,0,0,0),new Color(.06f,.34f,.78f));
        var red=MakeMaterial("Pipe_OutputRed",new Color(0,0,0,0),new Color(.80f,.08f,.055f));
        var metal=MakeMaterial("Pipe_Flange",new Color(0,0,0,0),new Color(.28f,.31f,.34f));
        // Match the imported gauge at +Z; assembly rotates both gauge and ports to the rear (-Z).
        for(int i=0;i<2;i++)
        {
            float x=i==0?-.5f:.5f;var color=i==0?blue:red;
            Part(ports,PrimitiveType.Cylinder,i==0?"LiquidInputFlange":"LiquidOutputFlange",new Vector3(x,.5f,2.36f),new Vector3(.38f,.06f,.38f),metal,Quaternion.Euler(90,0,0));
            Part(ports,PrimitiveType.Cylinder,"PipeSocket",new Vector3(x,.5f,2.44f),new Vector3(.23f,.06f,.23f),color,Quaternion.Euler(90,0,0));
            Part(ports,PrimitiveType.Cylinder,"SocketOpening",new Vector3(x,.5f,2.505f),new Vector3(.15f,.003f,.15f),metal,Quaternion.Euler(90,0,0));
            // Blue arrow points down towards inlet; red points up away from outlet.
            float sign=i==0?-1f:1f;
            Part(ports,PrimitiveType.Cube,"ArrowShaft",new Vector3(x,.97f,2.44f),new Vector3(.055f,.23f,.025f),color,Quaternion.identity);
            foreach(float side in new[]{-1f,1f})
                Part(ports,PrimitiveType.Cube,"ArrowHead",new Vector3(x+side*.045f,.97f+sign*.09f,2.44f),new Vector3(.055f,.15f,.025f),color,Quaternion.Euler(0,0,side*sign*45));
        }
        // Hide obsolete central ornamental outlet: only two functional, labelled rear sockets remain.
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
            if(t.name=="DrainPipe" || t.name=="ValveWheel")t.gameObject.SetActive(false);
    }
    static void Part(GameObject parent,PrimitiveType type,string name,Vector3 position,Vector3 scale,Material material,Quaternion rotation)
    {
        var part=GameObject.CreatePrimitive(type);part.name=name;part.transform.SetParent(parent.transform,false);
        part.transform.localPosition=position;part.transform.localScale=scale;part.transform.localRotation=rotation;
        UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());part.GetComponent<Renderer>().sharedMaterial=material;
    }
}
