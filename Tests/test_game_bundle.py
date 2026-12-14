"""Contrôles structurels du bundle final assemblé, après relecture indépendante."""
import json
from pathlib import Path
import sys
import unittest
ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'Build/python-libs'))
import UnityPy
from UnityPy.classes.PPtr import PPtr

class BundleTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.original=UnityPy.load(str(next((ROOT/'References').glob('semitruck-*/Mods/UserCode/SemiTruck/SemiTruck.unity3d'))))
        cls.final=UnityPy.load(str(ROOT/'Build/Integration/SanctuaryModularTruck.unity3d'))
        cls.objects=list(cls.final.objects)
        cls.old=list(cls.original.objects)
        cls.shared=next(o.assets_file for o in cls.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SemiTruckObject')

    def test_native_physics_bytes_unchanged_after_save(self):
        for old in self.old:
            if old.type.name=='Rigidbody':
                self.assertEqual(old.get_raw_data(),self.shared.objects[old.path_id].get_raw_data())
            if old.type.name=='WheelCollider':
                expected=old.read_typetree();actual=self.shared.objects[old.path_id].read_typetree()
                self.assertAlmostEqual(actual['m_Radius'],.361,places=5)
                actual['m_Radius']=expected['m_Radius'];self.assertEqual(actual,expected)
            if old.type.name=='MonoBehaviour':
                t=old.read_typetree(); p=t['m_Script']
                if p['m_PathID'] and PPtr(**p,assetsfile=old.assets_file).deref().read_typetree()['m_ClassName'].startswith('RCC'):
                    self.assertEqual(old.get_raw_data(),self.shared.objects[old.path_id].get_raw_data())

    def test_all_five_ground_prefabs_registered(self):
        registry=next(o for o in self.objects if o.type.name=='MonoBehaviour' and 'Prefabs' in o.read_typetree())
        names={PPtr(**p,assetsfile=registry.assets_file).deref().read_typetree()['m_Name'] for p in registry.read_typetree()['Prefabs']}
        self.assertEqual(names,{'SemiTruckObject','SemiContainerLoaderItem'}|{'Sanctuary'+k+'ContainerObject' for k in ('Universal','Mining','Logging','Refrigerated','Tanker')})

    def test_all_visual_states_bound(self):
        vehicle=next(o for o in self.objects if o.type.name=='MonoBehaviour' and 'vehicleControlHintsTemplate' in o.read_typetree())
        tree=vehicle.read_typetree()
        for kind in ('Universal','Mining','Logging','Refrigerated','Tanker'):
            i=tree['States'].index('SanctuaryCargo'+kind)
            for eventname in ('OnStateEnabledEvents','OnStateDisabledEvents'):
                calls=tree[eventname][i]['m_PersistentCalls']['m_Calls']
                self.assertGreater(len(calls),5)
                self.assertTrue(any(c['m_MethodName']=='set_enabled' for c in calls))

    def test_new_references_resolve(self):
        def walk(v,file):
            if isinstance(v,(list,tuple)):
                for child in v: walk(child,file)
            elif isinstance(v,dict):
                if set(v)=={'m_FileID','m_PathID'} and v['m_PathID'] and v['m_FileID']==0:
                    self.assertIn(v['m_PathID'],file.objects)
                else:
                    for child in v.values(): walk(child,file)
        for obj in self.objects:
            if obj.assets_file.name.endswith('.sharedAssets') and obj.path_id>1000: walk(obj.read_typetree(),obj.assets_file)

    def test_ground_and_mounted_colliders_survive_build(self):
        def children(go):
            yield go
            transform=next(PPtr(**c['component'],assetsfile=go.assets_file).deref() for c in go.read_typetree()['m_Component'] if PPtr(**c['component'],assetsfile=go.assets_file).deref().type.name=='Transform')
            for child in transform.read_typetree()['m_Children']:
                tr=PPtr(**child,assetsfile=go.assets_file).deref()
                yield from children(PPtr(**tr.read_typetree()['m_GameObject'],assetsfile=go.assets_file).deref())
        for kind in ('Universal','Mining','Logging','Refrigerated','Tanker'):
            for name in ('Sanctuary'+kind+'ContainerObject','Mounted'+kind):
                go=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree()['m_Name']==name)
                self.assertFalse(any(PPtr(**c['component'],assetsfile=go.assets_file).deref().type.name=='BoxCollider' for c in go.read_typetree()['m_Component']))
                colliders=[PPtr(**c['component'],assetsfile=go.assets_file).deref().read_typetree() for child in children(go) for c in child.read_typetree()['m_Component'] if PPtr(**c['component'],assetsfile=go.assets_file).deref().type.name=='BoxCollider']
                self.assertGreater(len(colliders),8,name)
                self.assertTrue(all(bool(c['m_Enabled'])==name.startswith('Sanctuary') for c in colliders))

    def test_old_stockpile_renderers_removed(self):
        for i in (343,379):
            builder=self.shared.objects[i].read_typetree()
            self.assertFalse(builder['m_Enabled'])
            go=self.shared.objects[builder['m_GameObject']['m_PathID']].read_typetree()
            self.assertNotIn(i,[c['component']['m_PathID'] for c in go['m_Component']])

    def test_native_cargo_builders(self):
        builders=[]
        for obj in self.objects:
            if obj.type.name!='MonoBehaviour':continue
            d=obj.read_typetree()
            if 'contentDimensions' in d and obj.path_id>1000:
                self.assertTrue(d['m_Enabled'])
                self.assertEqual(d['contentDimensions'],{'x':2,'y':2,'z':5})
                go=PPtr(**d['m_GameObject'],assetsfile=obj.assets_file).deref().read_typetree()
                t=next(PPtr(**c['component'],assetsfile=obj.assets_file).deref().read_typetree() for c in go['m_Component'] if PPtr(**c['component'],assetsfile=obj.assets_file).deref().type.name=='Transform')
                # The fridge grid is moved back, clear of its projecting evaporator.
                parent=PPtr(**t['m_Father'],assetsfile=obj.assets_file).deref().read_typetree()
                parent_go=PPtr(**parent['m_GameObject'],assetsfile=obj.assets_file).deref().read_typetree()
                self.assertAlmostEqual(t['m_LocalPosition']['z'],-.34 if 'Refrigerated' in parent_go['m_Name'] else 0)
                self.assertIn(round(t['m_LocalPosition']['x'],2),(0,-.5))
                scale=t['m_LocalScale']['x'];self.assertIn(round(scale,2),(1.,.8))
                self.assertAlmostEqual(t['m_LocalScale']['y'],scale);self.assertAlmostEqual(t['m_LocalScale']['z'],scale)
                self.assertAlmostEqual(t['m_LocalPosition']['y'],.32+scale-(.5 if abs(t['m_LocalPosition']['x']+.5)<.001 else 0),places=3)
                builders.append(obj)
        self.assertEqual(len(builders),8)
        self.assertFalse(any(o.type.name=='GameObject' and o.read_typetree()['m_Name'].startswith('SemiCargoCell') for o in self.objects))

    def test_three_paint_channels_shader(self):
        shaders=[o for o in self.objects if o.type.name=='Shader' and o.read_typetree().get('m_ParsedForm',{}).get('m_Name')=='Curved/Standard 4 Channel Colored']
        self.assertTrue(shaders)
        properties={p['m_Name'] for p in shaders[0].read_typetree()['m_ParsedForm']['m_PropInfo']['m_Props']}
        self.assertTrue({'_ChannelRedColor','_ChannelGreenColor','_ChannelBlueColor','_PaintMask','_PaintCombinedTexture','_PaintedAmount','_EmissionMap','_EmissionColor'}.issubset(properties))

    def test_paint_materials_use_current_native_shader_and_masks(self):
        found=0
        for obj in self.objects:
            if obj.type.name!='Material':continue
            d=obj.read_typetree()
            if '_Area' not in d['m_Name'] or d['m_Name'].startswith(('Carried_','Independent_')):continue
            shader=PPtr(**d['m_Shader'],assetsfile=obj.assets_file).deref().read_typetree()
            self.assertEqual(shader['m_ParsedForm']['m_Name'],'Curved/Standard 4 Channel Colored')
            envs=dict(d['m_SavedProperties']['m_TexEnvs'])
            self.assertIn('_PaintMask',envs)
            self.assertNotEqual(envs['_MainTex']['m_Texture'],envs['_PaintMask']['m_Texture'])
            values=dict(d['m_SavedProperties']['m_Floats'])
            self.assertEqual(values['_Metallic'],0)
            self.assertLessEqual(values['_Glossiness'],.16)
            found+=1
        self.assertEqual(found,15)

    def test_all_cab_variants_painted_and_underframe_protected(self):
        for identifier in (8,10):
            m=self.shared.objects[identifier].read_typetree()
            self.assertEqual(PPtr(**m['m_Shader'],assetsfile=self.shared).deref().read_typetree()['m_ParsedForm']['m_Name'],'Curved/Standard 4 Channel Colored')
            mask=PPtr(**dict(m['m_SavedProperties']['m_TexEnvs'])['_PaintMask']['m_Texture'],assetsfile=self.shared).deref().read().image.convert('RGB')
            self.assertEqual(mask.getpixel((950,100)),(0,255,0))
            # (155,640) is unused UV padding, not a physical surface. Mechanical
            # surfaces are checked here and per triangle in test_paint_zones.py.
            for point in [(335,595),(900,800)]:self.assertEqual(mask.getpixel(point),(0,0,0))
        trailer=self.shared.objects[9].read_typetree()
        mask=PPtr(**dict(trailer['m_SavedProperties']['m_TexEnvs'])['_PaintMask']['m_Texture'],assetsfile=self.shared).deref().read().image.convert('RGB')
        self.assertIn((255,0,0),set(mask.getdata()))

    def test_native_cab_layout_and_lights_never_replace_paint(self):
        original=UnityPy.load(str(next((ROOT/'References').glob('semitruck-*/Mods/UserCode/SemiTruck/SemiTruck.unity3d'))))
        shared=next(o.assets_file for o in original.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SemiTruckObject')
        self.assertEqual(shared.objects[37].get_raw_data(),self.shared.objects[37].get_raw_data())
        renderer=self.shared.objects[318].read_typetree()
        self.assertEqual(renderer['m_Mesh']['m_PathID'],37)
        self.assertEqual(len(renderer['m_Materials']),1)
        self.assertEqual(renderer['m_Materials'][0]['m_PathID'],10)
        toggles=0
        for component in (348,360):
            tree=self.shared.objects[component].read_typetree()
            for event in tree.values():
                if not isinstance(event,dict) or 'm_PersistentCalls' not in event:continue
                for call in event['m_PersistentCalls']['m_Calls']:
                    self.assertFalse(call['m_MethodName']=='set_material' and call['m_Target']['m_PathID']==318)
                    if call['m_MethodName']=='SetActive' and call['m_Target']['m_PathID']==177:toggles+=1
        self.assertGreaterEqual(toggles,2)

    def test_tanker_instrumentation_is_not_paintable(self):
        names=('RearServiceConsole','RearConsoleTopRail','RearConsoleSide','LiquidGaugeBacking','SanctuaryTank')
        found=0
        for obj in self.objects:
            if obj.type.name!='GameObject' or not obj.read_typetree()['m_Name'].startswith(names):continue
            for c in obj.read_typetree()['m_Component']:
                component=PPtr(**c['component'],assetsfile=obj.assets_file).deref()
                if component.type.name!='MeshRenderer':continue
                for ref in component.read_typetree()['m_Materials']:
                    material=PPtr(**ref,assetsfile=obj.assets_file).deref()
                    mask=dict(material.read_typetree()['m_SavedProperties']['m_TexEnvs'])['_PaintMask']['m_Texture']
                    pixels=PPtr(**mask,assetsfile=material.assets_file).deref().read().image.convert('RGB')
                    self.assertEqual(set(pixels.getdata()),{(0,0,0)});found+=1
        self.assertGreater(found,8)

    def test_tanker_ports_match_rear_gauge(self):
        import importlib.util
        spec=importlib.util.spec_from_file_location('rig',ROOT/'Tools/measure-rig.py');rig=importlib.util.module_from_spec(spec);spec.loader.exec_module(rig)
        transforms={o.path_id:o.read_typetree() for o in self.objects if o.type.name=='Transform' and o.assets_file==self.shared}
        def locate(go,point):
            transform=next(c['component']['m_PathID'] for c in go['m_Component'] if self.shared.objects[c['component']['m_PathID']].type.name=='Transform')
            ancestors=[]
            while transform:
                t=transforms[transform];point=rig.transform_point(t,point)
                ancestors.append(self.shared.objects[t['m_GameObject']['m_PathID']].read_typetree()['m_Name'])
                transform=t['m_Father']['m_PathID']
            return point,ancestors
        matches={}
        front={'LiquidInputFlange':.5441,'LiquidOutputFlange':.50015}
        for o in self.objects:
            if o.type.name!='GameObject' or o.assets_file!=self.shared:continue
            d=o.read_typetree();name=d['m_Name']
            if name not in (*front,'LiquidGaugeBacking','RearServiceConsole'):continue
            local=[0,-.28125,front[name]] if name in front else [0,0,0]
            point,ancestors=locate(d,local)
            if 'SanctuaryTankerContainerObject' in ancestors:matches[name]=point
        # Native server cells locate the pivots. The vanilla port mesh opening is 0.28125 below its pivot.
        for name,x in [('LiquidInputFlange',0),('LiquidOutputFlange',-1)]:
            p=matches[name]
            for actual,expected in zip(p,[x,-.28125,-2-front[name]]):self.assertAlmostEqual(actual,expected,places=3)
            self.assertLess(p[1],matches['LiquidGaugeBacking'][1])
            # Both original valve meshes fit inside the 2.02 m service console.
            self.assertLess(abs(p[0]-matches['RearServiceConsole'][0])+.264,1.01)
        self.assertAlmostEqual(matches['LiquidGaugeBacking'][0],-.5,places=3)

    def test_imported_streamed_resources_are_embedded(self):
        found=0
        for obj in self.objects:
            if obj.assets_file!=self.shared or obj.path_id<=1000 or obj.type.name not in ('Texture2D','Mesh'):continue
            d=obj.read_typetree();stream=d.get('m_StreamData',{})
            self.assertFalse(stream.get('path'),d.get('m_Name'))
            self.assertEqual(stream.get('size',0),0)
            if obj.type.name=='Texture2D':self.assertGreater(len(d['image data']),0)
            found+=1
        self.assertGreater(found,10)

    def test_new_behaviours_have_valid_gameobjects_and_script_entries(self):
        found=0
        for obj in self.objects:
            if obj.assets_file!=self.shared or obj.path_id<=1000 or obj.type.name!='MonoBehaviour':continue
            d=obj.read_typetree();self.assertNotEqual(d['m_GameObject']['m_PathID'],0)
            go=PPtr(**d['m_GameObject'],assetsfile=self.shared).deref().read_typetree()
            self.assertIn(obj.path_id,[c['component']['m_PathID'] for c in go['m_Component']])
            index=obj.serialized_type.script_type_index;self.assertGreaterEqual(index,0);self.assertLess(index,len(self.shared.script_types))
            entry=self.shared.script_types[index]
            self.assertEqual((entry.local_serialized_file_index,entry.local_identifier_in_file),(d['m_Script']['m_FileID'],d['m_Script']['m_PathID']))
            found+=1
        self.assertGreater(found,10)

    def test_independent_paint_uses_animator_without_imported_client_scripts(self):
        oldshared=next(o.assets_file for o in self.old if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SemiTruckObject')
        # Regression: 0.4.1 imported MaterialEvents. A schema-only check missed
        # the missing-script/out-of-bounds crash in IL2CPP's prefab clone.
        oldscripts={o.path_id:o.get_raw_data() for o in oldshared.objects.values() if o.type.name=='MonoScript'}
        self.assertEqual(oldscripts,{i:self.shared.objects[i].get_raw_data() for i in oldscripts})
        extra=[o.read_typetree()['m_ClassName'] for o in self.shared.objects.values() if o.type.name=='MonoScript' and o.path_id not in oldscripts]
        self.assertEqual(extra,[])
        self.assertEqual([(t.local_serialized_file_index,t.local_identifier_in_file) for t in oldshared.script_types],[(t.local_serialized_file_index,t.local_identifier_in_file) for t in self.shared.script_types[:len(oldshared.script_types)]])
        oldtypes={t.script_id:t.nodes for t in oldshared.types if t.class_id==114}
        native=UnityPy.load(str(ROOT/'Build/NativeClientWorldObjects.assets')).assets[0]
        for i in (1300130218691531112,3707703798164484280):
            t=native.objects[i].serialized_type;oldtypes[t.script_id]=t.nodes
        for obj in self.shared.objects.values():
            if obj.type.name=='MonoBehaviour':self.assertEqual(obj.serialized_type.nodes,oldtypes[obj.serialized_type.script_id])
        driver=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SanctuaryCargoColors')
        comps=[PPtr(**c['component'],assetsfile=driver.assets_file).deref() for c in driver.read_typetree()['m_Component']]
        self.assertEqual({o.type.name for o in comps},{'Transform','Animator'})
        animator=next(o for o in comps if o.type.name=='Animator')
        self.assertNotEqual(animator.read_typetree()['m_Controller']['m_PathID'],0)
        shader=next(o.read_typetree() for o in self.objects if o.type.name=='Shader' and o.read_typetree().get('m_ParsedForm',{}).get('m_Name')=='Sanctuary/Independent Cargo')
        props={p['m_Name'] for p in shader['m_ParsedForm']['m_PropInfo']['m_Props']}
        self.assertTrue({'_Cargo'+str(a)+c for a in range(1,4) for c in 'RGB'}.issubset(props))
        self.assertFalse({'_ChannelRedColor','_ChannelGreenColor','_ChannelBlueColor'} & props)

    def test_lifting_colliders_have_separate_rest_states(self):
        vehicle=self.shared.objects[348].read_typetree()
        for kind in ('Universal','Mining','Logging','Refrigerated','Tanker'):
            index=vehicle['States'].index('SanctuaryCargoCollision'+kind)
            calls=vehicle['OnStateEnabledEvents'][index]['m_PersistentCalls']['m_Calls']
            self.assertGreater(len(calls),0)
            self.assertTrue(all(self.shared.objects[c['m_Target']['m_PathID']].type.name=='BoxCollider' for c in calls))
            index=vehicle['States'].index('SanctuaryCargo'+kind)
            self.assertTrue(all(self.shared.objects[c['m_Target']['m_PathID']].type.name!='BoxCollider' for c in vehicle['OnStateEnabledEvents'][index]['m_PersistentCalls']['m_Calls']))

    def test_rear_plate_has_geometry_animator_and_no_managed_component(self):
        root=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree()['m_Name']=='SanctuaryRearPlate')
        comps=[PPtr(**c['component'],assetsfile=root.assets_file).deref() for c in root.read_typetree()['m_Component']]
        self.assertEqual({o.type.name for o in comps},{'Transform','Animator'})
        shader=next(o.read_typetree() for o in self.objects if o.type.name=='Shader' and o.read_typetree().get('m_ParsedForm',{}).get('m_Name')=='Sanctuary/Rear Plate')
        props={p['m_Name'] for p in shader['m_ParsedForm']['m_PropInfo']['m_Props']}
        self.assertTrue({'_G'+str(i) for i in range(200)}.issubset(props));self.assertIn('_PlateLength',props)
        material=next(o.read_typetree() for o in self.objects if o.type.name=='Material' and '_AdvanceAtlas' in dict(o.read_typetree()['m_SavedProperties']['m_TexEnvs']))
        advance=dict(material['m_SavedProperties']['m_TexEnvs'])['_AdvanceAtlas']['m_Texture']
        self.assertNotEqual(advance['m_PathID'],0)
        self.assertEqual(PPtr(**advance,assetsfile=self.shared).deref().read_typetree()['m_Width'],256)
        tr=next(o.read_typetree() for o in comps if o.type.name=='Transform')
        self.assertAlmostEqual(tr['m_LocalPosition']['z'],-.58,places=5)
        self.assertAlmostEqual(tr['m_LocalPosition']['y'],.37,places=5)

    def test_engine_lock_uses_original_client_components(self):
        native=[o for o in self.shared.objects.values() if o.type.name=='MonoBehaviour' and 'pickupTriggerName' in o.read_typetree()]
        self.assertEqual(len(native),1)
        vehicle=self.shared.objects[348].read_typetree();index=vehicle['States'].index('SanctuaryLiftLocked')
        self.assertEqual(vehicle['OnStateDisabledEvents'][index]['m_PersistentCalls']['m_Calls'],[])
        for key,on in [('OnStateEnabledEvents',False)]:
            calls=vehicle[key][index]['m_PersistentCalls']['m_Calls']
            self.assertEqual(len(calls),1)
            self.assertEqual(calls[0]['m_Target']['m_PathID'],351)
            self.assertEqual(bool(calls[0]['m_Arguments']['m_BoolArgument']),on)

    def test_native_controls_reference_installed_scripts_without_cloned_definitions(self):
        import os
        folder=Path(os.environ['ECO_CLIENT_DIR'])/'Eco_Data/StreamingAssets/aa/StandaloneWindows64'
        scripts=UnityPy.load(str(next(folder.glob('*_monoscripts_*.bundle'))))
        definitions={o.path_id:o for o in scripts.objects if o.type.name=='MonoScript'}
        found=[]
        for obj in self.shared.objects.values():
            if obj.type.name!='MonoBehaviour':continue
            d=obj.read_typetree();ref=d['m_Script']
            if not ref['m_FileID']:continue
            definition=definitions[ref['m_PathID']].read_typetree()
            self.assertIn(definition['m_ClassName'],('DumpsterTruckController','DumpsterSetdownControl'))
            self.assertIn('archive:/',self.shared.externals[ref['m_FileID']-1].path)
            self.assertEqual(bytes(definition['m_PropertiesHash']['bytes['+str(i)+']'] for i in range(16)),obj.serialized_type.old_type_hash)
            go=PPtr(**d['m_GameObject'],assetsfile=self.shared).deref().read_typetree()
            self.assertEqual(go['m_Name'],'SemiContainerLoaderItem')
            found.append(definition['m_ClassName'])
        self.assertCountEqual(found,['DumpsterTruckController','DumpsterSetdownControl'])

    def test_initial_snapshot_replays_states_before_first_delta(self):
        vehicle=self.shared.objects[348].read_typetree()
        self.assertTrue(vehicle['OverrideInitEnabled'])
        calls=vehicle['OnInitialState']['m_PersistentCalls']['m_Calls']
        self.assertTrue(any(c['m_Target']['m_PathID']==348 and c['m_MethodName']=='UpdateAnimatedStates' and c['m_Mode']==1 for c in calls))

    def test_ground_highlightable_components(self):
        for kind in ('Universal','Mining','Logging','Refrigerated','Tanker'):
            go=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree()['m_Name']=='Sanctuary'+kind+'ContainerObject')
            comps=[PPtr(**c['component'],assetsfile=self.shared).deref().read_typetree() for c in go.read_typetree()['m_Component']]
            self.assertTrue(any('seeThrough' in d and 'forceOpaque' in d for d in comps))

    def test_five_distinct_item_icons(self):
        scene=next(o.assets_file for o in self.objects if o.type.name=='MonoBehaviour' and 'Prefabs' in o.read_typetree())
        for kind in ('Universal','Mining','Logging','Refrigerated','Tanker'):
            go=next(o for o in scene.objects.values() if o.type.name=='GameObject' and o.read_typetree()['m_Name']=='Sanctuary'+kind+'ContainerItem')
            comps=[PPtr(**c['component'],assetsfile=scene).deref() for c in go.read_typetree()['m_Component']]
            icon=next(c.read_typetree() for c in comps if c.type.name=='MonoBehaviour' and 'foreground' in c.read_typetree())
            ui=PPtr(**icon['foreground'],assetsfile=scene).deref()
            sprite=PPtr(**ui.read_typetree()['m_Sprite'],assetsfile=scene).deref()
            template=PPtr(**icon['IconTemplate'],assetsfile=scene).deref().read_typetree()
            self.assertNotEqual(template['Icon']['m_PathID'],0)
            self.assertNotEqual(template['Foreground']['m_PathID'],0)
            self.assertEqual(sprite.type.name,'Sprite')
            self.assertEqual(sprite.read_typetree()['m_Name'],'Icon_'+kind.lower())
            full=PPtr(**icon['fullImage'],assetsfile=scene).deref().read_typetree()
            full_sprite=PPtr(**full['m_Sprite'],assetsfile=scene).deref().read_typetree()
            self.assertEqual(full_sprite['m_Name'],'Inventory_'+kind)
            self.assertEqual(full_sprite['m_PixelsToUnits'],100)
            self.assertEqual(full_sprite['m_RD']['textureRect'],{'x':0.,'y':0.,'width':256.,'height':256.})
            self.assertEqual(full_sprite['m_RD']['textureRectOffset'],{'x':0.,'y':0.})
            texture=PPtr(**full_sprite['m_RD']['texture'],assetsfile=self.shared).deref().read()
            self.assertGreater(len(set(texture.image.getdata())),100)
            truck_go=next(o for o in scene.objects.values() if o.type.name=='GameObject' and o.read_typetree()['m_Name']=='SemiTruckItem')
            truck_icon=next(PPtr(**c['component'],assetsfile=scene).deref().read_typetree() for c in truck_go.read_typetree()['m_Component'] if 'background' in PPtr(**c['component'],assetsfile=scene).deref().read_typetree())
            actual_bg=PPtr(**icon['background'],assetsfile=scene).deref().read_typetree()['m_Sprite']
            expected_bg=PPtr(**truck_icon['background'],assetsfile=scene).deref().read_typetree()['m_Sprite']
            self.assertEqual(actual_bg,expected_bg)
            native_bg=PPtr(**expected_bg,assetsfile=scene).deref().read().image.convert('RGBA').resize((256,256))
            for corner in ((0,0),(255,0),(0,255),(255,255)):
                self.assertEqual(texture.image.convert('RGBA').getpixel(corner),native_bg.getpixel(corner))

    def test_tanker_uses_actual_vanilla_pipe_meshes(self):
        embedded={x['sourcePathID']:x['targetPathID'] for x in json.loads((ROOT/'Build/Integration/assembly-report.json').read_text(encoding='utf-8'))['embeddedNativeAssets']}
        expected={'LiquidInputFlange':5906298389164589737,'LiquidOutputFlange':-742996508056901527,'NativePortHandle':-5907597288757727165}
        for name,mesh in expected.items():
            roots=[o.read_typetree() for o in self.objects if o.type.name=='GameObject' and o.read_typetree()['m_Name']==name]
            self.assertEqual(len(roots),2)
            for go in roots:
                mf=next(self.shared.objects[c['component']['m_PathID']].read_typetree() for c in go['m_Component'] if self.shared.objects[c['component']['m_PathID']].type.name=='MeshFilter')
                self.assertEqual(mf['m_Mesh']['m_FileID'],0)
                self.assertEqual(mf['m_Mesh']['m_PathID'],embedded[mesh])

    def test_icon_name_labels_never_load_fallback_fonts(self):
        count=0
        for obj in self.objects:
            if obj.type.name!='MonoBehaviour':continue
            t=obj.read_typetree()
            if 'm_fontAsset' not in t:continue
            self.assertFalse(t['m_Enabled'])
            go=PPtr(**t['m_GameObject'],assetsfile=obj.assets_file).deref().read_typetree()
            self.assertFalse(go['m_IsActive'])
            self.assertEqual(t['m_text'],'')
            count+=1
        self.assertEqual(count,8)
        self.assertFalse(any(o.type.name=='Font' for o in self.objects))

    def test_bundle_does_not_depend_on_core_world_asset_lifetime(self):
        import os
        folder=Path(os.environ['ECO_CLIENT_DIR'])/'Eco_Data/StreamingAssets/aa/StandaloneWindows64'
        scripts=UnityPy.load(str(next(folder.glob('*_monoscripts_*.bundle'))))
        script_files={o.assets_file.name for o in scripts.objects if o.type.name=='MonoScript'}
        def walk(v):
            if isinstance(v,(list,tuple)):
                for child in v:yield from walk(child)
            elif isinstance(v,dict):
                if set(v)=={'m_FileID','m_PathID'}:yield v
                else:
                    for child in v.values():yield from walk(child)
        for external in self.shared.externals:
            if external.path.startswith('archive:'):
                self.assertIn(external.path.rsplit('/',1)[-1],script_files)
        for obj in self.shared.objects.values():
            d=obj.read_typetree()
            for ref in walk(d):
                if ref['m_FileID'] and ref['m_PathID']:
                    path=self.shared.externals[ref['m_FileID']-1].path
                    if path.startswith('archive:'):
                        self.assertEqual(obj.type.name,'MonoBehaviour')
                        self.assertEqual(ref,d['m_Script'])

    def test_lift_animator_survives_compilation_and_has_all_four_controls(self):
        rig=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SanctuaryLiftRig')
        comps=[PPtr(**p['component'],assetsfile=rig.assets_file).deref() for p in rig.read_typetree()['m_Component']]
        animator=next(o for o in comps if o.type.name=='Animator')
        controller=PPtr(**animator.read_typetree()['m_Controller'],assetsfile=animator.assets_file).deref().read_typetree()
        self.assertEqual(len(controller['m_AnimationClips']),4)
        vehicle=self.shared.objects[348].read_typetree()
        for state in ('Idle','Loaded','Pickup','Unload'):
            calls=vehicle['OnStateEnabledEvents'][vehicle['States'].index('SanctuaryLift'+state)]['m_PersistentCalls']['m_Calls']
            self.assertEqual(calls[0]['m_Target']['m_PathID'],animator.path_id)
            self.assertEqual(calls[0]['m_MethodName'],'Play')
            self.assertEqual(calls[0]['m_Arguments']['m_StringArgument'],state)

    def test_lifting_cargo_anchor_is_outside_the_stretched_native_arm(self):
        anchor=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='SanctuaryCargoGrip')
        anchor_tr=next(PPtr(**c['component'],assetsfile=anchor.assets_file).deref() for c in anchor.read_typetree()['m_Component'] if PPtr(**c['component'],assetsfile=anchor.assets_file).deref().type.name=='Transform')
        children=[PPtr(**p,assetsfile=anchor.assets_file).deref() for p in anchor_tr.read_typetree()['m_Children']]
        self.assertEqual(len(children),1)
        driver_tr=children[0]
        self.assertEqual(driver_tr.read_typetree()['m_LocalScale'],dict(x=1.,y=1.,z=1.))
        children=[PPtr(**p,assetsfile=self.shared).deref() for p in driver_tr.read_typetree()['m_Children']]
        self.assertEqual(len(children),5)
        for tr in children:
            self.assertEqual(tr.read_typetree()['m_LocalScale'],dict(x=1.,y=1.,z=1.))
            self.assertEqual(tr.read_typetree()['m_LocalPosition'],dict(x=0.,y=0.,z=0.))

    def test_four_structure_colored_lifting_eyes_per_container(self):
        for kind in ('Universal','Mining','Logging','Refrigerated','Tanker'):
            root=next(o for o in self.objects if o.type.name=='GameObject' and o.read_typetree().get('m_Name')=='Sanctuary'+kind+'ContainerObject')
            crowns=[]
            def walk(go):
                t=go.read_typetree()
                if t['m_Name'].startswith('LiftEyeCrown'):crowns.append(go)
                tr=next(PPtr(**c['component'],assetsfile=go.assets_file).deref() for c in t['m_Component'] if PPtr(**c['component'],assetsfile=go.assets_file).deref().type.name=='Transform')
                for child in tr.read_typetree()['m_Children']:
                    ct=PPtr(**child,assetsfile=go.assets_file).deref().read_typetree()
                    walk(PPtr(**ct['m_GameObject'],assetsfile=go.assets_file).deref())
            walk(root);self.assertEqual(len(crowns),4)
            for go in crowns:
                renderer=next(PPtr(**c['component'],assetsfile=go.assets_file).deref() for c in go.read_typetree()['m_Component'] if PPtr(**c['component'],assetsfile=go.assets_file).deref().type.name=='MeshRenderer')
                mat=PPtr(**renderer.read_typetree()['m_Materials'][0],assetsfile=go.assets_file).deref().read_typetree()
                self.assertIn('Area2',mat['m_Name'])

if __name__=='__main__': unittest.main(verbosity=2)
