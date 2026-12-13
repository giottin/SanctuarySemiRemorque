"""Modèles originaux. Blender 5.3 : --background --python ce_fichier.
Le gabarit est celui du BoxCollider mesuré dans SemiTruck.unity3d.
"""
import bpy
import json
import math
import sys
from pathlib import Path
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
W, L, H = 2.14, 5.10, 2.02
OUT = ROOT / 'AssetsSource'
for path in ('Blender', 'Exports', 'Previews'):
    (OUT / path).mkdir(parents=True, exist_ok=True)


def material(name, color, metallic=.45):
    result = bpy.data.materials.new(name)
    result.diffuse_color = (*color, 1)
    result.use_nodes = True
    shader = result.node_tree.nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value = (*color, 1)
    shader.inputs['Metallic'].default_value = metallic
    shader.inputs['Roughness'].default_value = .5
    return result


def box(name, pos, size, mat):
    bpy.ops.mesh.primitive_cube_add(size=1, location=pos)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    return obj


def cylinder(name, pos, radius, depth, mat, axis='Z', vertices=16):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=pos)
    obj = bpy.context.object
    obj.name = name
    if axis == 'Y':
        obj.rotation_euler.x = math.pi / 2
    elif axis == 'X':
        obj.rotation_euler.y = math.pi / 2
    obj.data.materials.append(mat)
    return obj


def generate(kind):
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    for mat in list(bpy.data.materials):
        bpy.data.materials.remove(mat)
    steel = material('Sanctuary_Structure', (.10, .14, .17))
    paint = material('Sanctuary_Paint', {'universal':(.16,.36,.46), 'mining':(.60,.31,.08),
                     'logging':(.20,.29,.20), 'refrigerated':(.78,.83,.80), 'tanker':(.55,.61,.64)}[kind])
    detail = material('Sanctuary_Details', (.29,.33,.36), .7)
    # Cadre inférieur et quatre points d'appui, contenus dans le gabarit commun.
    box('Floor', (0,.25 if kind=='tanker' else 0,.24), (W-.04,L-(.54 if kind=='tanker' else .04),.16), steel)
    for x in (-W/2+.14, W/2-.14):
        box('LongitudinalBeam', (x,0,.13), (.18,L-.12,.20), steel)
        for y in (-L/2+.22, L/2-.22):
            box('SupportFoot', (x,y,.04), (.26,.34,.08), detail)
            box('TwistLock', (x,y,.31), (.18,.18,.06), detail)
    if kind in ('universal', 'refrigerated'):
        for x in (-W/2+.045,W/2-.045):
            box('SidePanel', (x,0,1.12), (.07,L-.12,1.76), paint)
            count=24 if kind=='universal' else 8
            for i in range(count):
                box('PanelRib' if kind=='universal' else 'InsulationSeam',
                    (x, -2.35+i*(4.60/(count-1)),1.12), (.09,.055 if kind=='universal' else .025,1.72), paint if kind=='universal' else detail)
        box('Roof', (0,0,H-.045), (W-.04,L-.04,.09), paint)
        box('FrontBulkhead', (0,L/2-(.50 if kind=='refrigerated' else .06),1.12), (W-.10,.10,1.76), paint)
        for x in (-.51,.51):
            # Portes ouvertes vers l'intérieur : cargaison visible sans dépasser le gabarit.
            door_x=-.95 if x<0 else .95
            box('RearDoorOpen', (door_x,-L/2+.60,1.12), (.08,1.01,1.72), paint)
            cylinder('DoorLockRod', (door_x,-L/2+.10,1.12), .015, 1.52, detail)
            for z in (.48,1.65):
                box('DoorHinge', (x+(.44 if x>0 else -.44),-L/2+.02,z), (.10,.04,.12), steel)
        if kind == 'refrigerated':
            # Condenseur extérieur et évaporateur intérieur fixes, sans animation.
            box('CoolingHousing', (0,2.29,1.16), (1.82,.34,1.52), paint)
            box('CoolingServiceHatch', (0,2.535,1.69), (1.65,.025,.36), paint)
            for x in (-.79,.79):
                box('ColdFixedFrame', (x,2.55,1.10), (.045,.025,1.12), detail)
            def fan(prefix,x,y,z,r,side=1):
                cylinder(prefix+'Recess',(x,y,z),r,.025,steel,'Y',24)
                bpy.ops.mesh.primitive_torus_add(major_radius=r*.94,minor_radius=r*.06,
                    major_segments=24,minor_segments=6,location=(x,y+side*.025,z),rotation=(math.pi/2,0,0))
                bpy.context.object.name=prefix+'Rim';bpy.context.object.data.materials.append(detail)
                for blade in range(6):
                    angle=blade*math.pi/3
                    obj=box(prefix+'Blade',(x+math.sin(angle)*r*.43,y+side*.020,z+math.cos(angle)*r*.43),
                        (r*.27,.02,r*.60),detail)
                    obj.rotation_euler.y=angle+.35
                cylinder(prefix+'Hub',(x,y+side*.038,z),r*.17,.025,detail,'Y',16)
                for wire in (-.65,-.32,0,.32,.65):
                    half=r*math.sqrt(1-wire*wire)
                    grill_depth=.025+r*.06+.005
                    box(prefix+'Guard',(x+wire*r,y+side*grill_depth,z),(.012,.012,half*2),steel)
            fan('ColdFixedCondenser',-.35,2.455,1.13,.37)
            box('ColdFixedControl',( .57,2.545,1.23),(.29,.035,.40),detail)
            box('ColdFixedDisplay',(.57,2.57,1.31),(.20,.015,.10),steel)
            for x in (.51,.57,.63):
                cylinder('ColdFixedButton',(x,2.58,1.15),.018,.015,steel,'Y',10)
            for i in range(11):
                box('ColdFixedRadiator',(.05,2.55,.60+i*.025),(1.35,.025,.012),steel)
            for x in (-.68,.74):
                cylinder('ColdFixedConduit',(x,2.53,.81),.023,.72,detail)
                cylinder('ColdFixedPipeEntry',(x,2.40,.46),.023,.26,detail,'Y')
            for x in (-.73,.73):
                for z in (.48,1.85):cylinder('ColdFixedBolt',(x,2.555,z),.023,.015,steel,'Y',6)
            # The former housing was behind FrontBulkhead (interior face y=2.0).
            # A 30 cm box now projects into the room and contains both fans.
            box('CoolingInteriorEvaporator',(0,1.86,1.72),(1.48,.30,.43),paint)
            fan('ColdFixedInterior',-.36,1.705,1.72,.16,-1)
            fan('ColdFixedInterior', .36,1.705,1.72,.16,-1)
            for x in (-.68,.68):
                for z in (1.55,1.88):cylinder('ColdFixedInteriorBolt',(x,1.695,z),.018,.015,detail,'Y',6)
            for i in range(8):
                box('ColdFixedAirReturn',(0,1.702,1.56+i*.025),(.22,.012,.008),steel)
            for obj in bpy.context.scene.objects:
                if obj.type=='MESH' and (obj.name.startswith('ColdFixed') or obj.name.startswith('CoolingService')) and 'Interior' not in obj.name and 'AirReturn' not in obj.name and 'Condenser' not in obj.name:
                    obj.location.y-=.05
    elif kind == 'mining':
        for x in (-W/2+.075,W/2-.075):
            box('DumpSide', (x,0,1.06), (.12,L-.14,1.50), paint)
            for y in (-2,-1,0,1,2):
                box('Reinforcement', (x,y,1.06), (.14,.10,1.52), steel)
            box('TopRail', (x,0,1.83), (.15,L-.10,.10), steel)
        for y in (-L/2+.07,L/2-.07):
            box('Bulkhead', (0,y,1.06), (W-.14,.12,1.50), paint)
    elif kind == 'logging':
        for x in (-W/2+.08,W/2-.08):
            for y in (-2.25,-.75,.75,2.25):
                box('LoggingStake', (x,y,1.16), (.12,.13,1.70), paint)
                box('StakeGusset', (x,y,.41), (.16,.35,.22), steel)
        box('CabGuard', (0,L/2-.10,1.15), (W-.06,.12,1.72), steel)
    elif kind == 'tanker':
        # Cuve et console arrière dans le même gabarit de deux blocs.
        cylinder('TankShell', (0,0,1.08), .90, L-.54, paint,'Y',40)
        for y in (-1.75,1.75):
            box('TankSaddle', (0,y,.40), (1.94,.34,.30), steel)
            bpy.ops.mesh.primitive_torus_add(major_segments=40, minor_segments=6, location=(0,y,1.08), major_radius=.90, minor_radius=.025, rotation=(math.pi/2,0,0))
            bpy.context.object.name='TankBand'
            bpy.context.object.data.materials.append(detail)
        cylinder('InspectionHatch', (0,0,1.98), .20,.07, detail)
        # Le panneau masque les côtés des valves sans boucher leurs embouchures.
        box('RearServiceConsole', (0,-2.16,.36), (2.02,.35,.72), paint)
        box('RearConsoleTopRail', (0,-2.35,.73), (2.06,.08,.08), detail)
        for x in (-1.0,1.0):
            box('RearConsoleSide', (x,-2.24,.37), (.08,.40,.74), steel)
        # Jauge centrale, au-dessus des deux raccords sur la grille native.
        box('LiquidGaugeBacking', (0,-2.31,1.43), (.25,.10,.72), steel)
        for i in range(4):
            box('SanctuaryTank'+str((i+1)*25), (0,-2.375,1.18+i*.165), (.15,.025,.13), detail)
        for x in (-.88,.88):
            for z in (.09,.64):
                cylinder('ServicePanelBolt', (x,-2.35,z), .035,.025, detail,'Y',8)
        for y in (-2.28,2.28):
            cylinder('TankEndRim', (0,y,1.08), .905,.06, detail,'Y',40)
    # Four native-cable attachment eyes. Shared coordinates keep every body
    # interchangeable; tank eyes have structural uprights, never liquid colliders.
    for x in (-.95,.95):
        for y in (-2.38,2.38):
            if kind=='tanker':
                box('LiftEyeUpright',(x,y,1.14),(.065,.08,1.76),steel)
            elif kind=='logging':
                box('LiftEyeStakeBridge',(x,y/abs(y)*2.31,1.985),(.16,.29,.07),steel)
            elif kind=='mining':
                box('LiftEyeRaisedMount',(x,y,1.95),(.16,.12,.15),steel)
            box('LiftEyeBase',(x,y,2.015),(.21,.12,.045),steel)
            for dx in (-.075,.075):
                box('LiftEyeSide',(x+dx,y,2.08),(.045,.065,.13),steel)
            box('LiftEyeCrown',(x,y,2.145),(.195,.065,.045),steel)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    for obj in meshes:
        obj.select_set(False)
    # Ancres explicites, exportées comme transforms ordinaires.
    for name in ('CargoRoot','CargoGroundPivot','CargoAttachPoint','CargoVisualRoot'):
        anchor=bpy.data.objects.new(name,None)
        bpy.context.collection.objects.link(anchor)
    bpy.context.view_layer.update()
    mesh_bounds = [o.matrix_world @ Vector(v) for o in meshes for v in o.bound_box]
    low=[min(v[i] for v in mesh_bounds) for i in range(3)]
    high=[max(v[i] for v in mesh_bounds) for i in range(3)]
    for i, limit in enumerate((W,L,H+.16)):
        if high[i]-low[i] > limit+.001:
            raise RuntimeError(f'{kind}: hors gabarit axe {i}: {high[i]-low[i]} > {limit}')
    triangles=sum(len(p.vertices)-2 for o in meshes for p in o.data.polygons)
    # Préparation UV déterministe et normales explicites.
    bpy.ops.object.select_all(action='DESELECT')
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active=meshes[0]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(island_margin=.02)
    bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.object.select_all(action='SELECT')
    fbx=OUT/'Exports'/f'{kind}.fbx'
    bpy.ops.export_scene.fbx(filepath=str(fbx), use_selection=True, axis_forward='-Z', axis_up='Y', object_types={'MESH','EMPTY'}, add_leaf_bones=False, bake_anim=False)
    # Aperçu de contrôle, avec un éclairage partagé.
    bpy.ops.object.camera_add(location=(7,-9,6))
    camera=bpy.context.object
    camera.rotation_euler=(Vector((0,0,.9))-camera.location).to_track_quat('-Z','Y').to_euler()
    camera.data.type='ORTHO'; camera.data.ortho_scale=7.8
    scene=bpy.context.scene; scene.camera=camera
    for pos, power, size in (((3,-4,7),1800,5),((-4,1,5),1300,4)):
        bpy.ops.object.light_add(type='AREA',location=pos)
        light=bpy.context.object; light.data.energy=power; light.data.shape='DISK'; light.data.size=size
        light.rotation_euler=(Vector((0,0,1))-light.location).to_track_quat('-Z','Y').to_euler()
    scene.world.color=(.15,.15,.15)
    scene.render.engine='CYCLES'; scene.cycles.samples=24
    scene.render.resolution_x=960; scene.render.resolution_y=720; scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG'; scene.render.filepath=str(OUT/'Previews'/f'{kind}.png')
    bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'Blender'/f'{kind}.blend'))
    bpy.ops.render.render(write_still=True)
    camera.location=(7,9,6)
    camera.rotation_euler=(Vector((0,0,.9))-camera.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(OUT/'Previews'/f'{kind}_front.png')
    bpy.ops.render.render(write_still=True)
    return {'kind':kind,'boundsBlender':{'min':low,'max':high},'triangles':triangles,'materials':len(bpy.data.materials),'provenance':'Original procedural model; Semi Truck collider envelope only','status':'Not validated in Eco'}


kinds=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['universal','mining','logging','refrigerated','tanker']
previous=json.loads((OUT/'models-manifest.json').read_text(encoding='utf8')) if (OUT/'models-manifest.json').exists() else []
updated={kind:generate(kind) for kind in kinds}
report=[updated.get(row['kind'],row) for row in previous] if previous else list(updated.values())
(OUT/'models-manifest.json').write_text(json.dumps(report,indent=2),encoding='utf8')
