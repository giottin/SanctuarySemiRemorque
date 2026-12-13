"""Export de contrÃ´le du bundle intÃ©grÃ© ; ne modifie aucun fichier du jeu."""
import json
import sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
import UnityPy
from UnityPy.classes.PPtr import PPtr
from UnityPy.helpers.MeshHelper import MeshHandler
env=UnityPy.load(str(ROOT/'Build/Integration/SanctuaryModularTruck.unity3d'))
f=next(f for b in env.files.values() for f in b.files.values() if hasattr(f,'objects') and 104 in f.objects and f.objects[104].type.name=='GameObject')
for builtin in ('unity default resources','unity_builtin_extra'):
    env.load_file(str((Path(__import__('os').environ['ECO_CLIENT_DIR'])/'Eco_Data/Resources')/builtin))
out=ROOT/'Build/ReviewGeometry';out.mkdir(exist_ok=True)
def tree(i):return f.objects[i].read_typetree()
def resolve(p):return PPtr(**p,assetsfile=f).deref()
transforms={o.path_id:tree(o.path_id) for o in f.objects.values() if o.type.name=='Transform'}
bygo={t['m_GameObject']['m_PathID']:i for i,t in transforms.items()}
materials={}
meshes=[]
for o in f.objects.values():
    if o.type.name not in ('MeshRenderer','SkinnedMeshRenderer'):continue
    d=tree(o.path_id);go=d['m_GameObject']['m_PathID'];g=tree(go)
    if go not in bygo:continue
    chain=[];t=bygo[go]
    while t:
        chain.append(t);t=transforms[t]['m_Father']['m_PathID']
    root=tree(transforms[chain[-1]]['m_GameObject']['m_PathID'])['m_Name']
    if root!='SemiTruckObject' and not root.startswith('Sanctuary'):continue
    names=[tree(transforms[t]['m_GameObject']['m_PathID'])['m_Name'] for t in chain]
    if any(not tree(transforms[t]['m_GameObject']['m_PathID'])['m_IsActive'] for t in chain):continue
    if not d['m_Enabled'] and not any(n.startswith('Mounted') for n in names):continue
    if o.type.name=='SkinnedMeshRenderer':p=d['m_Mesh']
    else:
        mf=next((tree(c['component']['m_PathID']) for c in g['m_Component'] if f.objects[c['component']['m_PathID']].type.name=='MeshFilter'),None)
        if not mf:continue
        p=mf['m_Mesh']
    if not p['m_PathID']:continue
    mesh=resolve(p).read();h=MeshHandler(mesh);h.process()
    mats=[]
    for p in d['m_Materials']:
        m=resolve(p);key=str(m.path_id);mats.append(key)
        if key in materials:continue
        md=m.read_typetree();props=md['m_SavedProperties'];color=dict(props['m_Colors']).get('_Color',{'r':.35,'g':.38,'b':.40,'a':1})
        tex=dict(props['m_TexEnvs']).get('_MainTex',{}).get('m_Texture',{})
        path=None
        if tex.get('m_PathID'):
            picture=PPtr(**tex,assetsfile=m.assets_file).deref().read().image
            if picture.width>4 and picture.height>4:
                path=str(out/(key+'.png'));picture.save(path)
        materials[key]={'name':md['m_Name'],'color':color,'texture':path}
    meshdata=resolve(d['m_Mesh']).read_typetree() if o.type.name=='SkinnedMeshRenderer' else {}
    meshes.append({'name':g['m_Name'],'root':root,'names':names,'chain':chain,'vertices':h.m_Vertices,'uv':h.m_UV0,
        'triangles':h.get_triangles(),'materials':mats,'bones':[p['m_PathID'] for p in d.get('m_Bones',[])],
        'bind':meshdata.get('m_BindPose',[]),'indices':h.m_BoneIndices,'weights':h.m_BoneWeights})
(out/'geometry.json').write_text(json.dumps({'transforms':transforms,'meshes':meshes,'materials':materials}),encoding='utf8')
print('GÃ©omÃ©tries de contrÃ´le exportÃ©es :',len(meshes))
