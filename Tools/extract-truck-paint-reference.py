"""Read the installed vanilla truck's surface labels, without importing client code."""
import sys,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
sys.path[:0]=[str(ROOT/'Build/python-libs'),str(ROOT/'Tools')]
import UnityPy
from UnityPy.helpers.MeshHelper import MeshHandler
from native_unityfs_resources import UnityFSResources
folder=Path(__import__('os').environ['ECO_CLIENT_DIR'])/'Eco_Data/StreamingAssets/aa/StandaloneWindows64'
resources=UnityFSResources(next(folder.glob('objects-worldobjects_assets_all*.bundle')))
node=next(n for n in resources.nodes if not n.endswith('resS'))
file=UnityPy.load(resources.read(node,0,resources.nodes[node][1])).assets[0]
mesh=file.objects[2023485788308393548].read()
stream=mesh.m_StreamData
if stream.path:
 mesh.m_VertexData.m_DataSize=resources.read(stream.path,stream.offset,stream.size)
 stream.path='';stream.size=0;stream.offset=0
h=MeshHandler(mesh);h.process()
native={'vertices':h.m_Vertices,'colors':h.m_Colors,'triangles':[t for group in h.get_triangles() for t in group]}
e=UnityPy.load(str(next((ROOT/'References').glob('semitruck-*/Mods/UserCode/SemiTruck/SemiTruck.unity3d'))))
file=next(o.assets_file for o in e.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SemiTruckObject')
legacy={}
for name,mid in [('cab',37),('trailer',36)]:
 h=MeshHandler(file.objects[mid].read());h.process()
 legacy[name]={'vertices':h.m_Vertices,'uv':h.m_UV0,'groups':h.get_triangles()}
(ROOT/'Build/truck-paint-reference.json').write_text(json.dumps({'native':native,'legacy':legacy}),encoding='utf-8')
resources.close()
print('Native truck surface labels and original semi UVs extracted.')
