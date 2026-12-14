"""Assemble les géométries compilées par Unity avec le bundle Semi Truck autorisé.

La sérialisation des composants natifs de conduite/RCC n'est pas reconstruite à
partir de stubs vides : leurs données et schémas sont conservés dans le bundle.
Seuls les états visuels du véhicule et l'enregistrement des prefabs sont étendus.
"""
import copy
import hashlib
import json
from pathlib import Path
import sys

ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
import UnityPy
from UnityPy.classes.PPtr import PPtr

KINDS=['Universal','Mining','Logging','Refrigerated','Tanker']
basepath=next((ROOT/'References').glob('semitruck-*/Mods/UserCode/SemiTruck/SemiTruck.unity3d'))
base=UnityPy.load(str(basepath))
preview=UnityPy.load(str(ROOT/'Build/VisualPreview/sanctuarycargomodels.preview.unity3d'))
bundle=next(iter(base.files.values()))
target=next(f for f in bundle.files.values() if hasattr(f,'objects') and any(o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SemiTruckObject' for o in f.objects.values()))
scene=next(f for f in bundle.files.values() if hasattr(f,'objects') and any(o.type.name=='MonoBehaviour' and 'Prefabs' in o.read_typetree() for o in f.objects.values()))
original_physics={o.path_id:hashlib.sha256(o.get_raw_data()).hexdigest() for o in target.objects.values() if o.type.name in ('Rigidbody','WheelCollider')}
original_rcc={o.path_id:o.get_raw_data() for o in target.objects.values() if o.type.name=='MonoBehaviour' and o.read_typetree().get('m_Script',{}).get('m_PathID') and PPtr(**o.read_typetree()['m_Script'],assetsfile=target).deref().read_typetree().get('m_ClassName','').startswith('RCC')}
nextid=max(target.objects)+1000
trees={}

def ptr(i): return {'m_FileID':0,'m_PathID':i}
def data(i): return copy.deepcopy(trees[i] if i in trees else target.objects[i].read_typetree())
def save(i,t):
    target.objects[i].save_typetree(t)
    trees[i]=copy.deepcopy(t)
def allocate(reader,tree=None):
    global nextid
    nextid+=1
    obj=copy.copy(reader); obj.path_id=nextid; obj.assets_file=target
    obj.set_raw_data(reader.data if reader.data is not None else reader.get_raw_data())
    target.objects[nextid]=obj
    if tree is not None: save(nextid,tree)
    return nextid

lift_path=ROOT/'Build/LiftRig/sanctuarylift.preview.unity3d'
lift_preview=UnityPy.load(str(lift_path)) if lift_path.exists() and '--prepare-lift' not in sys.argv else None
color_path=ROOT/'Build/CargoColors/sanctuarycolors.preview.unity3d'
color_preview=UnityPy.load(str(color_path)) if color_path.exists() and '--prepare-colors' not in sys.argv else None
plate_path=ROOT/'Build/RearPlate/sanctuaryplate.preview.unity3d'
plate_preview=UnityPy.load(str(plate_path)) if plate_path.exists() else None
source_objects=[o for env in ([preview]+([lift_preview] if lift_preview else [])+([color_preview] if color_preview else [])+([plate_preview] if plate_preview else [])) for o in env.objects if o.type.name not in ('AssetBundle','MonoBehaviour','MonoScript')]
# Imported geometry never introduces a managed client Behaviour. Keep the
# original working truck's MonoScript/type tables for every native component.
mapping={}
type_mapping={}
external_mapping={}
for source in source_objects:
    # Schémas Unity conservés, sans émission de nouveau code client.
    key=(source.assets_file.name,source.type_id)
    if key not in type_mapping:
        type_mapping[key]=len(target.types)
        target.types.append(copy.copy(source.serialized_type))
    i=allocate(source)
    obj=target.objects[i]
    obj.type_id=type_mapping[key]; obj.serialized_type=target.types[obj.type_id]
    mapping[(source.assets_file.name,source.path_id)]=i

def remap_import(value,source_file):
    if isinstance(value,tuple): return tuple(remap_import(v,source_file) for v in value)
    if isinstance(value,list): return [remap_import(v,source_file) for v in value]
    if not isinstance(value,dict): return value
    if set(value)=={'m_FileID','m_PathID'}:
        if value['m_PathID']==0: return ptr(0)
        if value['m_FileID']==0: return ptr(mapping.get((source_file.name,value['m_PathID']),0))
        try:
            ref=PPtr(**value,assetsfile=source_file).deref()
            key=(ref.assets_file.name,ref.path_id)
            if key in mapping: return ptr(mapping[key])
        except (FileNotFoundError,KeyError): pass
        external=source_file.externals[value['m_FileID']-1]
        key=external.path
        if key not in external_mapping:
            existing=next((i for i,e in enumerate(target.externals) if e.path==key),None)
            if existing is None:
                target.externals.append(copy.copy(external)); existing=len(target.externals)-1
            external_mapping[key]=existing+1
        return {'m_FileID':external_mapping[key],'m_PathID':value['m_PathID']}
    return {k:remap_import(v,source_file) for k,v in value.items()}

# Remap script type table entries as well as object PPtrs. Unity uses both when resolving a Behaviour.
for key,type_id in type_mapping.items():
    source=next(o for o in source_objects if (o.assets_file.name,o.type_id)==key)
    compiled=target.types[type_id]
    if compiled.class_id==114 and compiled.script_type_index>=0:
        identifier=source.assets_file.script_types[compiled.script_type_index]
        ref=remap_import({'m_FileID':identifier.local_serialized_file_index,'m_PathID':identifier.local_identifier_in_file},source.assets_file)
        entry=copy.copy(identifier);entry.local_serialized_file_index=ref['m_FileID'];entry.local_identifier_in_file=ref['m_PathID']
        compiled.script_type_index=len(target.script_types);target.script_types.append(entry)

from UnityPy.helpers.ResourceReader import get_resource_data
inlined_resources=[]
for source in source_objects:
    tree=source.read_typetree();stream=tree.get('m_StreamData')
    if stream and stream.get('path') and stream.get('size'):
        payload=get_resource_data(stream['path'],source.assets_file,stream['offset'],stream['size'])
        if source.type.name=='Texture2D':tree['image data']=payload
        elif source.type.name=='Mesh':tree['m_VertexData']['m_DataSize']=payload
        else:raise RuntimeError('Unsupported streamed resource '+source.type.name)
        inlined_resources.append({'type':source.type.name,'name':tree.get('m_Name'),'bytes':len(payload)})
        tree['m_StreamData']={'offset':0,'size':0,'path':''}
    tree=remap_import(tree,source.assets_file)
    if source.type.name=='GameObject':tree['m_Component']=[c for c in tree['m_Component'] if c['component']['m_PathID']]
    save(mapping[(source.assets_file.name,source.path_id)],tree)
# Imported resource bytes live inline: no archive:/CAB-from-the-preview dependencies remain.


def components(go): return [c['component']['m_PathID'] for c in data(go)['m_Component']]
def transform(go): return next(i for i in components(go) if target.objects[i].type.name in ('Transform','RectTransform'))
def root_named(name): return next(i for i,o in target.objects.items() if o.type.name=='GameObject' and data(i)['m_Name']==name)
def rewrite_refs(value,ids):
    if isinstance(value,tuple): return tuple(rewrite_refs(v,ids) for v in value)
    if isinstance(value,list): return [rewrite_refs(v,ids) for v in value]
    if not isinstance(value,dict): return value
    if set(value)=={'m_FileID','m_PathID'}:
        return ptr(ids.get(value['m_PathID'],value['m_PathID'])) if value['m_FileID']==0 else value
    return {k:rewrite_refs(v,ids) for k,v in value.items()}

def clone_hierarchy(root):
    ids={}
    def collect(go):
        for i in [go]+components(go): ids[i]=None
        for child in data(transform(go))['m_Children']:
            collect(data(child['m_PathID'])['m_GameObject']['m_PathID'])
    collect(root)
    for old in ids: ids[old]=allocate(target.objects[old])
    for old,new in ids.items(): save(new,rewrite_refs(data(old),ids))
    return ids[root]

def parent(go,parent_transform,position=(0,0,0),scale=(1,1,1)):
    t=transform(go); tree=data(t)
    tree['m_Father']=ptr(parent_transform)
    tree['m_LocalPosition']=dict(zip('xyz',position)); tree['m_LocalScale']=dict(zip('xyz',scale))
    tree['m_LocalRotation']={'x':0,'y':0,'z':0,'w':1}
    save(t,tree)
    if parent_transform:
        p=data(parent_transform); p['m_Children'].append(ptr(t)); save(parent_transform,p)

def add_component(go,template,updates):
    tree=data(template); tree.update(updates); tree['m_GameObject']=ptr(go)
    i=allocate(target.objects[template],tree)
    g=data(go); g['m_Component'].append({'component':ptr(i)}); save(go,g)
    return i

def make_contents(go,ground=False):
    g=copy.deepcopy(data(109)); g['m_Name']='Contents'; g['m_IsActive']=True; g['m_Component']=[]
    newgo=allocate(target.objects[109],g)
    t=copy.deepcopy(data(225)); t['m_GameObject']=ptr(newgo); t['m_Children']=[]
    newt=allocate(target.objects[225],t)
    g=data(newgo); g['m_Component']=[{'component':ptr(newt)}]; save(newgo,g)
    scale=1. if 'Logging' in data(go)['m_Name'] else .8
    # Keep full-size crates clear of the projecting evaporator, within the room.
    z=-.34 if 'Refrigerated' in data(go)['m_Name'] else 0
    parent(newgo,transform(go),(0,.32+scale,z),(scale,scale,scale))
    add_component(newgo,343,{'m_Enabled':1,'contentDimensions':{'x':2,'y':2,'z':5}})
    add_component(newgo,292,{})
    if data(go)['m_Name'].startswith('Mounted'):
        ng=data(newgo);ng['m_IsActive']=False;save(newgo,ng)

def state_events(go,on):
    targets=go if isinstance(go,list) else [go]
    if len(targets)==1 and data(targets[0]).get('m_Name','').startswith('Mounted'):
        calls=[]
        def call(target_id,method):
            return {'m_Target':ptr(target_id),'m_TargetAssemblyTypeName':('UnityEngine.GameObject, UnityEngine.CoreModule' if method=='SetActive' else 'UnityEngine.'+target.objects[target_id].type.name+(', UnityEngine.PhysicsModule' if target.objects[target_id].type.name=='BoxCollider' else ', UnityEngine.CoreModule')),'m_MethodName':method,'m_Mode':6,
                'm_Arguments':{'m_ObjectArgument':ptr(0),'m_ObjectArgumentAssemblyTypeName':'','m_IntArgument':0,'m_FloatArgument':0.,'m_StringArgument':'','m_BoolArgument':int(on)},'m_CallState':2}
        for child in descendants(targets[0]):
            name=data(child)['m_Name']
            if name=='Contents':calls.append(call(child,'SetActive'));continue
            if name in ('SanctuaryTank25','SanctuaryTank50','SanctuaryTank75','SanctuaryTank100') or not data(child)['m_IsActive']:continue
            for c in components(child):
                if target.objects[c].type.name in ('MeshRenderer','SkinnedMeshRenderer'):calls.append(call(c,'set_enabled'))
        return {'m_PersistentCalls':{'m_Calls':calls}}
    return {'m_PersistentCalls':{'m_Calls':[{'m_Target':ptr(target),'m_TargetAssemblyTypeName':'UnityEngine.GameObject, UnityEngine',
        'm_MethodName':'SetActive','m_Mode':6,'m_Arguments':{'m_ObjectArgument':ptr(0),'m_ObjectArgumentAssemblyTypeName':'',
        'm_IntArgument':0,'m_FloatArgument':0.0,'m_StringArgument':'','m_BoolArgument':int(on)},'m_CallState':2} for target in targets]}}

def add_states(component,states):
    tree=data(component)
    for name,go in states:
        if name in tree['States']: raise RuntimeError('État dupliqué : '+name)
        tree['States'].append(name)
        tree['OnStateEnabledEvents'].append(state_events(go,True))
        tree['OnStateDisabledEvents'].append(state_events(go,False))
        tree['OnStateChangedEvents'].append({'m_PersistentCalls':{'m_Calls':[]}})
    save(component,tree)

truck=root_named('SemiTruckObject'); truckt=transform(truck)
from PIL import Image
from UnityPy.enums import TextureFormat
# Retain the Standard BRDF and compile its curved RGB paint variant in Unity.
# Never transplant a compiled Shader Graph into materials with incompatible properties.
paint_shader=next(i for i,o in target.objects.items() if o.type.name=='Shader' and data(i).get('m_ParsedForm',{}).get('m_Name')=='Curved/Standard 4 Channel Colored')
def texture_from_image(template,picture,name):
    tex_id=allocate(target.objects[template]);tex=target.objects[tex_id].read()
    tex.m_Name=name;tex.set_image(picture,target_format=TextureFormat.RGBA32);tex.save()
    return tex_id
def tex_env(i):return {'m_Texture':ptr(i),'m_Scale':{'x':1.,'y':1.},'m_Offset':{'x':0.,'y':0.}}
texture_template=next(i for i,o in target.objects.items() if o.type.name=='Texture2D' and i>1000)
# New materials already have the correct RGB masks and opaque, low-smoothness Standard surface.
for material_id in list(target.objects):
    if target.objects[material_id].type.name!='Material' or material_id<1000:continue
    m=data(material_id)
    if '_Area' in m['m_Name'] or m['m_Name'].startswith('Pipe_'):
        m['m_Shader']=ptr(paint_shader)
        m['m_SavedProperties']['m_Floats']=list(dict(m['m_SavedProperties']['m_Floats'],_Metallic=0.,_Glossiness=.15,_PaintedAmount=0.).items())
        save(material_id,m)
# Surface labels are projected from the installed vanilla truck in 3D.
# Only mask textures change; original meshes, renderers and native material layout stay intact.
for material_id in (7,8,9,10):
    m=data(material_id);m['m_Shader']=ptr(paint_shader);m['m_ValidKeywords']=[]
    envs=dict(m['m_SavedProperties']['m_TexEnvs']);base=envs['_MainTex']['m_Texture']['m_PathID']
    original=target.objects[base].read().image.convert('RGBA')
    name={7:'trailer-0.png',9:'trailer-1.png',8:'cab-0.png',10:'cab-0.png'}[material_id]
    mask=Image.open(ROOT/'AssetsSource/TruckPaint'/name).convert('RGBA')
    if mask.size!=original.size:mask=mask.resize(original.size,Image.Resampling.NEAREST)
    envs['_PaintMask']=tex_env(texture_from_image(texture_template,mask,m['m_Name']+'_Areas'))
    m['m_SavedProperties']['m_TexEnvs']=list(envs.items())
    m['m_SavedProperties']['m_Floats']=list(dict(m['m_SavedProperties']['m_Floats'],_Metallic=0.,_Glossiness=.15,_PaintedAmount=0.).items())
    colors=dict(m['m_SavedProperties']['m_Colors'])
    for channel,color in [('Red',(.10,.14,.17)),('Green',(.72,.12,.10)),('Blue',(.29,.33,.36))]:colors['_Channel'+channel+'Color']=dict(zip('rgba',(*color,1)))
    m['m_SavedProperties']['m_Colors']=list(colors.items());save(material_id,m)
vehicle=data(348)
for field,color in [('defaultRedColor',(.10,.14,.17)),('defaultGreenColor',(.72,.12,.10)),('defaultBlueColor',(.29,.33,.36))]:vehicle[field]=dict(zip('rgba',(*color,1)))
save(348,vehicle)
# Native lights still toggle their GameObject. Do not replace the painted cab
# material on driver entry / light activation. Keep native meshes/submesh layout.
cab=data(318);cab['m_Materials'][0]=ptr(10);save(318,cab)
for component_id in (348,360):
    tree=data(component_id)
    for event in tree.values():
        if isinstance(event,dict) and 'm_PersistentCalls' in event:
            calls=event['m_PersistentCalls']['m_Calls']
            event['m_PersistentCalls']['m_Calls']=[c for c in calls if not (c['m_MethodName']=='set_material' and c['m_Target']['m_PathID']==318)]
    save(component_id,tree)

highlight_template=next(o.path_id for o in target.objects.values() if o.type.name=='MonoBehaviour' and 'seeThrough' in data(o.path_id) and 'forceOpaque' in data(o.path_id))
ground_template=186
native_components=[i for i in components(ground_template) if target.objects[i].type.name=='MonoBehaviour']
registrations=[]; mounted_states=[]; report=[]; mounted_mass={}
def descendants(go):
    yield go
    for child in data(transform(go))['m_Children']:
        yield from descendants(data(child['m_PathID'])['m_GameObject']['m_PathID'])
# Retirer les anciens afficheurs stockpile : les cellules 3D suivent désormais la masse.
for builder in (343,379):
    tree=data(builder);go=tree['m_GameObject']['m_PathID'];g=data(go)
    g['m_Component']=[c for c in g['m_Component'] if c['component']['m_PathID']!=builder]
    g['m_IsActive']=False;save(go,g)
    tree['m_Enabled']=0;save(builder,tree)
gauge_material=next(i for i,o in target.objects.items() if o.type.name=='Material' and data(i)['m_Name']=='Pipe_InputBlue')
embedded_native_assets=[]

def embed_native_pipe_assets():
    from native_unityfs_resources import UnityFSResources
    core_path=Path(__import__('os').environ['ECO_CLIENT_DIR'])/'Eco_Data/StreamingAssets/aa/StandaloneWindows64'
    core_bundle=next(core_path.glob('objects-worldobjects_assets_all*.bundle'))
    resources=UnityFSResources(core_bundle)
    # Metadata and .resS must come from the SAME installed bundle. Asset IDs
    # can survive a client update while their streamed byte offsets change.
    metadata_path=ROOT/'Build/NativeClientWorldObjects.assets'
    stamp_path=metadata_path.with_suffix('.source.json')
    stamp={'name':core_bundle.name,'bytes':core_bundle.stat().st_size,'mtime':core_bundle.stat().st_mtime_ns}
    if not metadata_path.exists() or not stamp_path.exists() or json.loads(stamp_path.read_text())!=stamp:
        entry=next(n for n in resources.nodes if not n.endswith('.resS'))
        length=resources.nodes[entry][1]
        with metadata_path.open('wb') as output:
            for offset in range(0,length,8*1024*1024):
                output.write(resources.read(entry,offset,min(8*1024*1024,length-offset)))
        stamp_path.write_text(json.dumps(stamp),encoding='utf8')
    imported={};native_types={}
    with metadata_path.open('rb') as metadata:
        native_file=UnityPy.load(metadata).assets[0]
        def asset(old):
            if old in imported:return imported[old]
            reader=native_file.objects[old];tree=reader.read_typetree()
            if reader.type.name not in ('Mesh','Texture2D'):raise RuntimeError('Unexpected native dependency '+reader.type.name)
            stream=tree.get('m_StreamData',{})
            if stream.get('path') and stream.get('size'):
                payload=resources.read(stream['path'],stream['offset'],stream['size'])
                if reader.type.name=='Mesh':tree['m_VertexData']['m_DataSize']=payload
                else:tree['image data']=payload
                tree['m_StreamData']={'offset':0,'size':0,'path':''}
            if reader.type_id not in native_types:
                native_types[reader.type_id]=len(target.types);target.types.append(copy.copy(reader.serialized_type))
            new=allocate(reader);obj=target.objects[new];obj.type_id=native_types[reader.type_id];obj.serialized_type=target.types[obj.type_id]
            save(new,tree);imported[old]=new
            embedded_native_assets.append({'sourcePathID':old,'targetPathID':new,'type':reader.type.name,'name':tree.get('m_Name')})
            return new
        for mesh in (5906298389164589737,-742996508056901527,-5907597288757727165):asset(mesh)
        # Preserve vanilla UVs and atlas; use the mod's matte curved Standard shader.
        material=data(next(i for i,o in target.objects.items() if o.type.name=='Material' and data(i)['m_Name']=='Pipe_Flange'))
        original=native_file.objects[-6562809083777449086].read_typetree()
        envs=dict(material['m_SavedProperties']['m_TexEnvs'])
        for key,value in original['m_SavedProperties']['m_TexEnvs']:
            if key not in ('_MainTex','_BumpMap'):continue
            source=value['m_Texture'];entry=copy.deepcopy(value)
            entry['m_Texture']=ptr(asset(source['m_PathID'])) if source['m_PathID'] else ptr(0)
            envs[key]=entry
        material['m_Name']='NativePipes_Embedded';material['m_Shader']=ptr(paint_shader)
        material['m_SavedProperties']['m_TexEnvs']=list(envs.items())
        material['m_SavedProperties']['m_Colors']=list(dict(material['m_SavedProperties']['m_Colors'],_Color={'r':1.,'g':1.,'b':1.,'a':1.}).items())
        imported['material']=allocate(target.objects[next(i for i,o in target.objects.items() if o.type.name=='Material' and data(i)['m_Name']=='Pipe_Flange')],material)
    resources.close()
    return imported

native_pipes=embed_native_pipe_assets()

def use_native_tanker_ports(ground):
    # Exact Eco 14.3 meshes/atlas: blue inlet from WaterFilter, red outlet and
    # operating handle from BlastFurnace, embedded with their atlas and matte shader.
    def geometry(go,mesh):
        for c in components(go):
            if target.objects[c].type.name=='MeshFilter':
                t=data(c);t['m_Mesh']=ptr(native_pipes[mesh]);save(c,t)
            elif target.objects[c].type.name=='MeshRenderer':
                t=data(c);t['m_Materials']=[ptr(native_pipes['material'])];save(c,t)
    for child in list(descendants(ground)):
        name=data(child)['m_Name']
        if name in ('PipeSocket','SocketOpening','ArrowShaft','ArrowHead'):
            t=data(child);t['m_IsActive']=False;save(child,t)
        if name not in ('LiquidInputFlange','LiquidOutputFlange'):continue
        t=data(transform(child));t['m_LocalRotation']={'x':0,'y':0,'z':0,'w':1}
        t['m_LocalScale']={'x':1,'y':1,'z':1}
        # Match vanilla ports: pivot on the pipe-slot cell, with the native
        # opening 0.28125 m below that pivot. Do not recenter the mesh itself.
        t['m_LocalPosition']['y']=.5
        t['m_LocalPosition']['z']=2.
        save(transform(child),t)
        geometry(child,5906298389164589737 if name=='LiquidInputFlange' else -742996508056901527)
        if name=='LiquidOutputFlange':
            handle=clone_hierarchy(child);h=data(handle);h['m_Name']='NativePortHandle';save(handle,h)
            parent(handle,transform(child),(0,-.281332761,.365550518));geometry(handle,-5907597288757727165)

# Mounted cargo ignores truck paint properties. Nine native Animator parameters
# control its RGB values without importing any managed client component.
independent_shader=next(i for i,o in target.objects.items() if o.type.name=='Shader' and data(i).get('m_ParsedForm',{}).get('m_Name')=='Sanctuary/Independent Cargo')
cargo_color_paths=[]
independent_materials={}
independent_paintable={}
for kind in KINDS:
    name='Sanctuary'+kind+'ContainerObject'
    ground=root_named(name)
    if kind=='Tanker':use_native_tanker_ports(ground)
    # L'axe avant du FBX importé est inversé par rapport au camion Eco.
    # Tourner le visuel seulement : portes à l'arrière, protection forestière côté cabine.
    for child in data(transform(ground))['m_Children']:
        t=data(child['m_PathID']);t['m_LocalRotation']={'x':0,'y':1,'z':0,'w':0};save(child['m_PathID'],t)
    if kind=='Tanker':
        for cell in descendants(ground):
            if data(cell)['m_Name'] not in ('SanctuaryTank25','SanctuaryTank50','SanctuaryTank75','SanctuaryTank100'):continue
            for c in components(cell):
                if target.objects[c].type.name=='MeshRenderer':
                    renderer=data(c);renderer['m_Materials']=[ptr(gauge_material)];save(c,renderer)
    mounted=clone_hierarchy(ground)
    g=data(mounted); g['m_Name']='Mounted'+kind; g['m_IsActive']=True
    # Native vehicle painting sees the same mounted renderers as standard truck modules.
    # Visibility toggles Renderer.enabled; only the generated stockpile anchor toggles SetActive.
    for child in descendants(mounted):
        if data(child)['m_Name'] in ('SanctuaryTank25','SanctuaryTank50','SanctuaryTank75','SanctuaryTank100'):continue
        for c in components(child):
            if target.objects[c].type.name in ('MeshRenderer','SkinnedMeshRenderer','BoxCollider'):
                ct=data(c);ct['m_Enabled']=False;save(c,ct)
    # Le collider embarqué suit le module ; ceux du châssis restent inchangés.
    for child in descendants(mounted):
        for c in list(components(child)):
            if target.objects[c].type.name!='MeshRenderer':continue
            renderer=data(c);refs=[];paintable=False
            for ref in renderer['m_Materials']:
                old=ref['m_PathID']
                if old not in independent_materials:
                    mat=data(old);mat['m_Shader']=ptr(independent_shader);mat['m_Name']='Independent_'+mat['m_Name']
                    independent_materials[old]=allocate(target.objects[old],mat)
                    mask_id=dict(mat['m_SavedProperties']['m_TexEnvs'])['_PaintMask']['m_Texture']['m_PathID']
                    independent_paintable[old]=bool(mask_id and target.objects[mask_id].read().image.convert('RGB').getbbox())
                refs.append(ptr(independent_materials[old]));paintable=paintable or independent_paintable[old]
            renderer['m_Materials']=refs;save(c,renderer)
            if not paintable:continue  # inactive gauge parts need no color receiver (Awake has not run)
            parts=[];current=child
            while current!=mounted:
                parts.insert(0,data(current)['m_Name']);father=data(transform(current))['m_Father']['m_PathID'];current=data(father)['m_GameObject']['m_PathID']
            parts.insert(0,g['m_Name']);cargo_color_paths.append('/'.join(parts))
    save(mounted,g); parent(mounted,truckt,(.5,.48,2.06))
    mounted_states.append(('SanctuaryCargo'+kind,mounted))
    if kind!='Tanker':
        for cell in descendants(mounted):
            name=data(cell)['m_Name']
            if name.startswith('SemiCargoCell'):mounted_mass.setdefault(name,[]).append(cell)
    if kind!='Tanker':
        make_contents(ground);make_contents(mounted)
    # Racine au sol, même repère que le conteneur original.
    g=data(ground); g['m_Tag']=data(ground_template)['m_Tag']; save(ground,g)
    for child in list(data(transform(ground))['m_Children']):
        childt=data(child['m_PathID']); childt['m_LocalPosition']['x']-=.5; childt['m_LocalPosition']['y']-=.5
        save(child['m_PathID'],childt)
    for i in components(ground):
        if target.objects[i].type.name=='BoxCollider':
            collider=data(i); collider['m_Center']['x']-=.5; collider['m_Center']['y']-=.5; save(i,collider)
    new_native=[]
    for template in native_components:
        new_native.append(add_component(ground,template,{}))
    for comp in new_native:
        tree=data(comp)
        if 'hasOccupancy' in tree:
            tree['size']={'x':2,'y':2,'z':5}; tree['occupancyOffset']={'x':-1,'y':0,'z':-2}
            paint={'Universal':(.16,.36,.46),'Mining':(.60,.31,.08),'Logging':(.20,.29,.20),'Refrigerated':(.78,.83,.80),'Tanker':(.55,.61,.64)}[kind]
            for field,color in [('defaultRedColor',paint),('defaultGreenColor',(.10,.14,.17)),('defaultBlueColor',(.29,.33,.36))]:tree[field]=dict(zip('rgba',(*color,1)))
        save(comp,tree)
    add_component(ground,highlight_template,{'seeThrough':0,'forceOpaque':0})
    if kind!='Tanker':
        world=next(i for i in new_native if 'States' in data(i))
        add_states(world,[(data(cell)['m_Name'],cell) for cell in descendants(ground) if data(cell)['m_Name'].startswith('SemiCargoCell')])
    else:
        def find_descendants(go):
            yield go
            for c in data(transform(go))['m_Children']:
                yield from find_descendants(data(c['m_PathID'])['m_GameObject']['m_PathID'])
        gauge_ground=[(data(i)['m_Name'],i) for i in find_descendants(ground) if data(i)['m_Name'] in ('SanctuaryTank25','SanctuaryTank50','SanctuaryTank75','SanctuaryTank100')]
        gauge_mounted=[(data(i)['m_Name'],i) for i in find_descendants(mounted) if data(i)['m_Name'] in ('SanctuaryTank25','SanctuaryTank50','SanctuaryTank75','SanctuaryTank100')]
        if len(gauge_ground)!=4 or len(gauge_mounted)!=4: raise RuntimeError('Jauge citerne incomplète')
        world=next(i for i in new_native if 'States' in data(i))
        add_states(world,gauge_ground); mounted_states.extend(gauge_mounted)
        for _,i in gauge_ground+gauge_mounted:
            g=data(i); g['m_IsActive']=False; save(i,g)
    registrations.append(ground)
    report.append({'kind':kind,'ground':ground,'mounted':mounted})
add_states(348,mounted_states+list(sorted(mounted_mass.items())))
# Solid colliders are restored only at the seated rest pose, never while lifting.
vehicle=data(348)
for kind in KINDS:
    ids=[c for go in descendants(root_named('Mounted'+kind)) for c in components(go) if target.objects[c].type.name=='BoxCollider']
    vehicle['States'].append('SanctuaryCargoCollision'+kind)
    for key,on in [('OnStateEnabledEvents',True),('OnStateDisabledEvents',False)]:
        vehicle[key].append({'m_PersistentCalls':{'m_Calls':[{'m_Target':ptr(c),'m_TargetAssemblyTypeName':'UnityEngine.BoxCollider, UnityEngine.PhysicsModule','m_MethodName':'set_enabled','m_Mode':6,'m_Arguments':{'m_ObjectArgument':ptr(0),'m_ObjectArgumentAssemblyTypeName':'','m_IntArgument':0,'m_FloatArgument':0.,'m_StringArgument':'','m_BoolArgument':int(on)},'m_CallState':2} for c in ids]}})
    vehicle['OnStateChangedEvents'].append({'m_PersistentCalls':{'m_Calls':[]}})
save(348,vehicle)

# Remplacement de l'inscription de l'ancien conteneur ; camion et chargeur restent inchangés.
for obj in scene.objects.values():
    if obj.type.name=='MonoBehaviour':
        tree=obj.read_typetree()
        if 'Prefabs' in tree:
            tree['Prefabs']=[p for p in tree['Prefabs'] if p['m_PathID']!=ground_template]
            tree['Prefabs'] += [{'m_FileID':1,'m_PathID':i} for i in registrations]
            obj.save_typetree(tree)
# L'icône universelle existante est renommée avec la classe correspondante.
for obj in scene.objects.values():
    if obj.type.name=='GameObject':
        tree=obj.read_typetree()
        if tree['m_Name']=='SemiContainerItem': tree['m_Name']='SanctuaryUniversalContainerItem'; obj.save_typetree(tree)
# Icônes UI : conserver le composant natif et substituer le sprite du modèle propre.
scene_cache={}
def sd(i): return copy.deepcopy(scene_cache[i] if i in scene_cache else scene.objects[i].read_typetree())
def ss(i,t): scene.objects[i].save_typetree(t);scene_cache[i]=copy.deepcopy(t)
def st(go): return next(c['component']['m_PathID'] for c in sd(go)['m_Component'] if scene.objects[c['component']['m_PathID']].type.name in ('Transform','RectTransform'))
scene_next=max(scene.objects)+1000
def clone_icon(root):
    global scene_next
    ids={}
    def collect(go):
        ids[go]=None
        for c in sd(go)['m_Component']:ids[c['component']['m_PathID']]=None
        for child in sd(st(go))['m_Children']:collect(sd(child['m_PathID'])['m_GameObject']['m_PathID'])
    collect(root)
    for old in ids:
        scene_next+=1;ids[old]=scene_next
        reader=scene.objects[old];new=copy.copy(reader);new.path_id=scene_next;new.assets_file=scene
        new.set_raw_data(reader.data if reader.data is not None else reader.get_raw_data());scene.objects[scene_next]=new
    for old,new in ids.items():ss(new,rewrite_refs(sd(old),ids))
    newroot=ids[root];t=sd(st(newroot));father=t['m_Father']['m_PathID']
    if father:
        p=sd(father);p['m_Children'].append(ptr(st(newroot)));ss(father,p)
    return newroot
truck_icon_go=next(o.path_id for o in scene.objects.values() if o.type.name=='GameObject' and sd(o.path_id)['m_Name']=='SemiTruckItem')
truck_icon=next(c['component']['m_PathID'] for c in sd(truck_icon_go)['m_Component'] if 'background' in sd(c['component']['m_PathID']))
truck_background=sd(sd(truck_icon)['background']['m_PathID'])['m_Sprite']
truck_background_image=PPtr(**truck_background,assetsfile=scene).deref().read().image.convert('RGBA').resize((256,256))
inventory_textures={}
inventory_sprites={}
icon_root=next(o.path_id for o in scene.objects.values() if o.type.name=='GameObject' and sd(o.path_id)['m_Name'] in ('SemiContainerItem','SanctuaryUniversalContainerItem'))
for kind in KINDS:
    go=icon_root if kind=='Universal' else clone_icon(icon_root)
    g=sd(go);g['m_Name']='Sanctuary'+kind+'ContainerItem';ss(go,g)
    icon=next(c['component']['m_PathID'] for c in g['m_Component'] if scene.objects[c['component']['m_PathID']].type.name=='MonoBehaviour' and 'foreground' in sd(c['component']['m_PathID']))
    image_id=sd(icon)['foreground']['m_PathID'];ui=sd(image_id)
    sprite=next(o.path_id for o in target.objects.values() if o.type.name=='Sprite' and data(o.path_id)['m_Name']=='Icon_'+kind.lower())
    ui['m_Sprite']={'m_FileID':1,'m_PathID':sprite};ss(image_id,ui)
    # Replace the pre-baked FullImage as well as Foreground; it was hiding the new icon.
    def scene_descendants(root):
        yield root
        for child in sd(st(root))['m_Children']:
            yield from scene_descendants(sd(child['m_PathID'])['m_GameObject']['m_PathID'])
    full_go=next(child for child in scene_descendants(go) if sd(child)['m_Name']=='FullImage')
    full_id=next(c['component']['m_PathID'] for c in sd(full_go)['m_Component'] if 'm_Sprite' in sd(c['component']['m_PathID']))
    background_id=sd(icon)['background']['m_PathID']
    background_ui=sd(background_id);background_ui['m_Sprite']=copy.deepcopy(truck_background);ss(background_id,background_ui)
    # Both native runtime baking and pre-baked images use the exact truck background.
    bg=truck_background_image.copy()
    fg=Image.open(ROOT/'AssetsSource/Icons'/('Icon_'+kind.lower()+'.png')).convert('RGBA').resize((256,256))
    composite=Image.alpha_composite(bg,fg)
    texture_id=data(sprite)['m_RD']['texture']['m_PathID']
    # Native full-card geometry has no trimmed textureRect or transparent-model padding.
    sprite_tree=data(85);sprite_tree['m_RenderDataKey']=data(sprite)['m_RenderDataKey']
    sprite_tree['m_RenderDataKey'][0]['data[0]'] ^= 0x03800000
    full_texture=texture_from_image(texture_id,composite,'Inventory_'+kind)
    inventory_textures[kind]=full_texture
    sprite_tree['m_Name']='Inventory_'+kind;sprite_tree['m_RD']['texture']=ptr(full_texture)
    # Icon textures are individual sprites with the same 256-pixel rect.
    full_sprite=allocate(target.objects[sprite],sprite_tree);inventory_sprites[kind]=full_sprite
    full=sd(full_id);full['m_Sprite']={'m_FileID':1,'m_PathID':full_sprite};ss(full_id,full)
    item=sd(icon);item['fullImage']=ptr(full_id);ss(icon,item)

    # Les références explicites du baker doivent suivre la nouvelle image, pas le gabarit d'origine.
    it=sd(icon);template_id=it['IconTemplate']['m_PathID'];template=sd(template_id)
    template['Background']=it['background'];template['Foreground']=it['foreground']
    template['FullImage']=it['fullImage']
    fg_go=sd(image_id)['m_GameObject']['m_PathID'];father=sd(st(fg_go))['m_Father']['m_PathID']
    template['Icon']=ptr(sd(father)['m_GameObject']['m_PathID']) if father else ptr(fg_go);ss(template_id,template)
# FullImage icons are already baked. Their legacy name labels must never ask TMP
# to load a default font while mod scenes are being torn down and reloaded.
disabled_icon_labels=[]
for i,obj in list(scene.objects.items()):
    if obj.type.name!='MonoBehaviour':continue
    tree=sd(i)
    script=tree.get('m_Script',{})
    if script.get('m_FileID')==1 and script.get('m_PathID') and data(script['m_PathID']).get('m_ClassName')=='ItemNameDisplayer':
        tree['m_Enabled']=0;ss(i,tree)
    if 'm_fontAsset' not in tree:continue
    tree['m_Enabled']=0;tree['m_text']='';ss(i,tree)
    go=tree['m_GameObject']['m_PathID'];gd=sd(go);gd['m_IsActive']=False;ss(go,gd)
    disabled_icon_labels.append({'gameObject':gd['m_Name'],'pathID':i})
for i,sha in original_physics.items():
    obj=target.objects[i]
    if hashlib.sha256(obj.data if obj.data is not None else obj.get_raw_data()).hexdigest()!=sha: raise RuntimeError('Physique native altérée')
for i,raw in original_rcc.items():
    obj=target.objects[i]
    if (obj.data if obj.data is not None else obj.get_raw_data())!=raw: raise RuntimeError('RCC natif altéré')
if plate_preview:
    # Measured from the skinned rear beam, not its simplified collider: the
    # plate's back face at -.5625 meets the beam around y=.30..40.
    parent(root_named('SanctuaryRearPlate'),truckt,(.5,.37,-.58))
    from native_lift_input import install_lift_lock, install_native_input
    install_lift_lock(globals())
    install_native_input(globals())
if lift_preview:
    rig=root_named('SanctuaryLiftRig');parent(rig,truckt)
    anchor=root_named('SanctuaryCargoGrip')
    for kind in KINDS:
        mounted=root_named('Mounted'+kind)
        t=transform(mounted);old=data(t)['m_Father']['m_PathID'];p=data(old)
        p['m_Children']=[v for v in p['m_Children'] if v['m_PathID']!=t];save(old,p)
        parent(mounted,transform(anchor))
    if color_preview:
        driver=root_named('SanctuaryCargoColors');parent(driver,transform(anchor))
        for kind in KINDS:
            mounted=root_named('Mounted'+kind);mt=transform(mounted);old=data(transform(anchor));old['m_Children']=[v for v in old['m_Children'] if v['m_PathID']!=mt];save(transform(anchor),old);parent(mounted,transform(driver))
    animator=next(c for c in components(rig) if target.objects[c].type.name=='Animator')
    vehicle=data(348)
    for state,clip in [('SanctuaryLiftIdle','Idle'),('SanctuaryLiftLoaded','Loaded'),('SanctuaryLiftPickup','Pickup'),('SanctuaryLiftUnload','Unload')]:
        vehicle['States'].append(state)
        vehicle['OnStateEnabledEvents'].append({'m_PersistentCalls':{'m_Calls':[{
            'm_Target':ptr(animator),'m_TargetAssemblyTypeName':'UnityEngine.Animator, UnityEngine.AnimationModule',
            'm_MethodName':'Play','m_Mode':5,'m_Arguments':{'m_ObjectArgument':ptr(0),'m_ObjectArgumentAssemblyTypeName':'','m_IntArgument':0,'m_FloatArgument':0.,'m_StringArgument':clip,'m_BoolArgument':0},'m_CallState':2}]}})
        for key in ('OnStateDisabledEvents','OnStateChangedEvents'):vehicle[key].append({'m_PersistentCalls':{'m_Calls':[]}})
    save(348,vehicle)
else:
    from native_lift_rig import import_lift
    lift=import_lift(globals())
    (ROOT/'Build/lift-rig-map.json').write_text(json.dumps(lift,indent=2))
(ROOT/'Build/cargo-color-paths.json').write_text(json.dumps(sorted(set(cargo_color_paths))))
for obj in list(target.objects.values()):
    if obj.type.name=='WheelCollider':
        wheel=data(obj.path_id);wheel['m_Radius']=.361;save(obj.path_id,wheel)
# Eco's initial snapshot is bound separately from AnimatedStates deltas.
# Replay the snapshot through the existing native WorldObject implementation.
# Override only initial enabled events (empty on the source truck); regular
# enabled/driving behavior and all animation trajectories remain unchanged.
vehicle=data(348)
vehicle['OverrideInitEnabled']=1
vehicle['OnInitialState']['m_PersistentCalls']['m_Calls'].append({
    'm_Target':ptr(348),'m_TargetAssemblyTypeName':'Vehicle, Eco.Client',
    'm_MethodName':'UpdateAnimatedStates','m_Mode':1,
    'm_Arguments':{'m_ObjectArgument':ptr(0),'m_ObjectArgumentAssemblyTypeName':'',
        'm_IntArgument':0,'m_FloatArgument':0.,'m_StringArgument':'','m_BoolArgument':False},'m_CallState':2})
save(348,vehicle)
output=ROOT/'Build/Integration/SanctuaryModularTruck.unity3d'; output.parent.mkdir(parents=True,exist_ok=True)
for i,o in target.objects.items():
    if o.type.name!='Material':continue
    m=data(i)
    m['m_SavedProperties']['m_Floats']=[(k,v) for k,v in m['m_SavedProperties']['m_Floats'] if k not in ('_IndependentPaint','_CargoColor1','_CargoColor2','_CargoColor3')]
    save(i,m)
output.write_bytes(bundle.save(packer='lz4'))
check=UnityPy.load(str(output))
report={'bundle':str(output),'sha256':hashlib.sha256(output.read_bytes()).hexdigest(),'cargo':report,
        'physicsDataUnchanged':True,'rccDataUnchanged':True,'objectsAfterReload':len(check.objects),
        'method':'Original native managed schemas retained; cargo geometry and adapted vanilla lift compiled in Unity; merged with UnityPy',
        'liftRig':{'source':'Eco 14.3 TruckDumpsterLoaderItem','animationSeconds':6.266667,'independentCargoAnchor':True,'newClientScripts':False,'nativeInput':'installed external MonoScripts, no embedded duplicates'},
        'gameValidation':'PENDING','resourcesInlined':inlined_resources,
        'clientBehaviourPolicy':'Original truck schemas with explicit initial snapshot replay; independent colors use Animator floats; no custom client code or MaterialEvents',
        'nativeClientDependencies':[e.path for e in target.externals if 'archive:/' in e.path],
        'embeddedNativeAssets':embedded_native_assets,'disabledLegacyIconLabels':disabled_icon_labels,
        'nativeClientVersion':'Eco 0.14.3.0 beta release-1129'}
(output.parent/'assembly-report.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print(output)

# Geometry-only full truck review: no substitute managed scripts can hide a
# serialization error here. Native managed schemas are checked independently.
validation=data(2)
truck=root_named('SemiTruckObject')
for go in descendants(truck):
    gd=data(go);gd['m_Component']=[c for c in gd['m_Component'] if target.objects[c['component']['m_PathID']].type.name!='MonoBehaviour'];save(go,gd)
validation['m_Name']='TruckPreviewValidation';validation['m_AssetBundleName']='TruckPreview.validation.unity3d'
validation['m_PreloadTable']=[ptr(truck)]
validation['m_Container']=[('truck-preview-review',{'preloadIndex':0,'preloadSize':1,'asset':ptr(truck)})]
validation['m_MainAsset']={'preloadIndex':0,'preloadSize':1,'asset':ptr(truck)}
for kind in KINDS:
    texture=inventory_textures[kind]
    index=len(validation['m_PreloadTable']);validation['m_PreloadTable'].append(ptr(texture))
    validation['m_Container'].append(('icon-'+kind.lower(),{'preloadIndex':index,'preloadSize':1,'asset':ptr(texture)}))
for kind in KINDS:
    ground=root_named('Sanctuary'+kind+'ContainerObject')
    for go in descendants(ground):
        gd=data(go);gd['m_Component']=[c for c in gd['m_Component'] if target.objects[c['component']['m_PathID']].type.name!='MonoBehaviour'];save(go,gd)
    index=len(validation['m_PreloadTable']);validation['m_PreloadTable'].append(ptr(ground))
    validation['m_Container'].append(('ground-'+kind.lower(),{'preloadIndex':index,'preloadSize':1,'asset':ptr(ground)}))
for kind,sprite in list(inventory_sprites.items())+[('Truck',85)]:
    index=len(validation['m_PreloadTable']);validation['m_PreloadTable'].append(ptr(sprite))
    validation['m_Container'].append(('sprite-'+kind.lower(),{'preloadIndex':index,'preloadSize':1,'asset':ptr(sprite)}))
tanker=root_named('SanctuaryTankerContainerObject')
for go in descendants(tanker):
    gd=data(go);gd['m_Component']=[c for c in gd['m_Component'] if target.objects[c['component']['m_PathID']].type.name!='MonoBehaviour'];save(go,gd)
index=len(validation['m_PreloadTable']);validation['m_PreloadTable'].append(ptr(tanker))
validation['m_Container'].append(('native-ports-review',{'preloadIndex':index,'preloadSize':1,'asset':ptr(tanker)}))
validation['m_IsStreamedSceneAssetBundle']=False;validation['m_PathFlags']=0;validation['m_SceneHashes']=[];validation['m_Dependencies']=[]
save(2,validation)
bundle.files={name:f for name,f in bundle.files.items() if f is not scene}
(ROOT/'Build/Integration/TruckPreview.validation.unity3d').write_bytes(bundle.save(packer='lz4'))

if '--prepare-lift' in sys.argv:
    import shutil
    (ROOT/'Build/LiftRig').mkdir(exist_ok=True)
    shutil.copyfile(ROOT/'Build/Integration/TruckPreview.validation.unity3d', ROOT/'Build/LiftRig/native-input.validation.unity3d')
