"""Vues du bundle réel, rendues hors jeu ; aucune cargaison fictive ajoutée."""
import bpy,json,math
from pathlib import Path
from mathutils import Matrix,Vector,Quaternion
ROOT=Path(__file__).resolve().parents[2]
d=json.loads((ROOT/'Build/ReviewGeometry/geometry.json').read_text(encoding='utf8'))
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
conversion=Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1)))
cache={}
def world(i):
    if not i:return Matrix.Identity(4)
    if i in cache:return cache[i]
    t=d['transforms'][str(i)];p=t['m_LocalPosition'];q=t['m_LocalRotation'];s=t['m_LocalScale']
    local=Matrix.LocRotScale(Vector([p[k] for k in 'xyz']),Quaternion([q[k] for k in 'wxyz']),Vector([s[k] for k in 'xyz']))
    cache[i]=world(t['m_Father']['m_PathID'])@local
    return cache[i]
materials={}
for key,m in d['materials'].items():
    mat=bpy.data.materials.new(m['name']);mat.use_nodes=True
    shader=mat.node_tree.nodes.get('Principled BSDF');shader.inputs['Base Color'].default_value=tuple(m['color'][k] for k in 'rgba')
    shader.inputs['Roughness'].default_value=.55
    if m['texture']:
        tex=mat.node_tree.nodes.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(m['texture']);mat.node_tree.links.new(tex.outputs['Color'],shader.inputs['Base Color'])
    materials[key]=mat
objects=[]
for m in d['meshes']:
    if m['name'].startswith('SanctuaryTank'):continue
    transform=conversion@world(m['chain'][0]);verts=[]
    if m['bones'] and m['bind'] and m['indices'] and m['weights']:
        bones=[]
        for i,b in enumerate(m['bones']):
            bp=m['bind'][i];bind=Matrix([[bp[f'e{row}{col}'] for col in range(4)] for row in range(4)])
            bones.append(conversion@world(b)@bind)
        for v,ids,weights in zip(m['vertices'],m['indices'],m['weights']):
            value=Vector((0,0,0))
            for idx,w in zip(ids,weights):
                if w>0:value+=(bones[idx]@Vector(v))*w
            verts.append(value)
    else:verts=[transform@Vector(v) for v in m['vertices']]
    faces=[];indices=[]
    for sub,triangles in enumerate(m['triangles']):
        faces.extend(tuple(reversed(t)) for t in triangles);indices.extend([sub]*len(triangles))
    mesh=bpy.data.meshes.new(m['name']);mesh.from_pydata(verts,[],faces);mesh.update()
    obj=bpy.data.objects.new(m['name'],mesh);bpy.context.collection.objects.link(obj)
    for key in m['materials']:mesh.materials.append(materials[key])
    for polygon,idx in zip(mesh.polygons,indices):polygon.material_index=idx
    if m['uv']:
        layer=mesh.uv_layers.new()
        for polygon in mesh.polygons:
            for li in polygon.loop_indices:layer.data[li].uv=m['uv'][mesh.loops[li].vertex_index][:2]
    obj['root']=m['root'];obj['mounted']=next((n for n in m['names'] if n.startswith('Mounted')),'')
    objects.append(obj)
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.55));floor=bpy.context.object
mat=bpy.data.materials.new('Studio');mat.diffuse_color=(.17,.20,.23,1);floor.data.materials.append(mat)
worldbg=bpy.context.scene.world or bpy.data.worlds.new('World');bpy.context.scene.world=worldbg;worldbg.use_nodes=True;worldbg.node_tree.nodes['Background'].inputs[0].default_value=(.24,.30,.39,1)
worldbg.node_tree.nodes['Background'].inputs[1].default_value=.7
for pos,power,size in [((0,4,12),2200,10),((-8,-5,7),1600,8),((8,0,8),1800,7)]:
    bpy.ops.object.light_add(type='AREA',location=pos);light=bpy.context.object;light.data.energy=power;light.data.shape='DISK';light.data.size=size;light.rotation_euler=(Vector((2,0,1))-light.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(13,16,11));camera=bpy.context.object;camera.rotation_euler=(Vector((2,-1,1))-camera.location).to_track_quat('-Z','Y').to_euler();camera.data.type='ORTHO';camera.data.ortho_scale=17;bpy.context.scene.camera=camera
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=24;scene.render.resolution_x=1440;scene.render.resolution_y=900;scene.render.resolution_percentage=100
scene.view_settings.view_transform='AgX'
out=ROOT/'AssetsSource/IntegratedPreviews';out.mkdir(exist_ok=True)
for kind in ['Universal','Mining','Logging','Refrigerated','Tanker']:
    for obj in objects:
        ground=obj['root']!='SemiTruckObject'
        obj.hide_render=(ground and obj['root']!='Sanctuary'+kind+'ContainerObject') or (bool(obj['mounted']) and obj['mounted']!='Mounted'+kind)
        obj.location.x=5.5 if ground else 0
    scene.render.filepath=str(out/(kind.lower()+'.png'));bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Build/ReviewGeometry/IntegratedReview.blend'))
