"""Bind lift locks using only the original client component schema."""
import copy
import os
from pathlib import Path

def install_lift_lock(ns):
    data, save, ptr = (ns[k] for k in ("data", "save", "ptr"))
    # Native locking disables the driving controller rather than Drivable, so
    # the engine/fuel status is preserved throughout the lift.
    vehicle = data(348)
    vehicle['States'].append('SanctuaryLiftLocked')
    for key, enabled in [('OnStateEnabledEvents', False)]:
        vehicle[key].append({'m_PersistentCalls': {'m_Calls': [{
            'm_Target': ptr(351), 'm_TargetAssemblyTypeName': 'UnityEngine.Behaviour, UnityEngine.CoreModule',
            'm_MethodName': 'set_enabled', 'm_Mode': 6,
            'm_Arguments': {'m_ObjectArgument': ptr(0), 'm_ObjectArgumentAssemblyTypeName': '',
                            'm_IntArgument': 0, 'm_FloatArgument': 0., 'm_StringArgument': '', 'm_BoolArgument': enabled},
            'm_CallState': 2,
        }]}})
    vehicle['OnStateChangedEvents'].append({'m_PersistentCalls': {'m_Calls': []}})
    vehicle['OnStateDisabledEvents'].append({'m_PersistentCalls': {'m_Calls': []}})
    vehicle['States'].append('SanctuaryLiftDriving')
    call = copy.deepcopy(vehicle['OnStateEnabledEvents'][-1])
    call['m_PersistentCalls']['m_Calls'][0]['m_Arguments']['m_BoolArgument'] = True
    vehicle['OnStateEnabledEvents'].append(call)
    vehicle['OnStateDisabledEvents'].append(copy.deepcopy(vehicle['OnStateEnabledEvents'][-2]))
    vehicle['OnStateChangedEvents'].append({'m_PersistentCalls': {'m_Calls': []}})
    save(348, vehicle)


def install_native_input(ns):
    import UnityPy
    root, target = ns['ROOT'], ns['target']
    data, save, ptr, allocate = (ns[k] for k in ('data', 'save', 'ptr', 'allocate'))
    native = UnityPy.load(str(root/'Build/NativeClientWorldObjects.assets')).assets[0]
    folder=Path(os.environ['ECO_CLIENT_DIR'])/'Eco_Data/StreamingAssets/aa/StandaloneWindows64'
    scripts=UnityPy.load(str(next(folder.glob('*_monoscripts_*.bundle'))))
    definitions={o.path_id:o for o in scripts.objects if o.type.name=='MonoScript'}
    def component(source_id, owner, expected, updates):
        source = native.objects[source_id]
        tree = source.read_typetree()
        definition=definitions[tree['m_Script']['m_PathID']].read_typetree()
        if definition['m_ClassName']!=expected:
            raise RuntimeError('Installed Eco input schema changed: '+expected)
        properties=bytes(definition['m_PropertiesHash']['bytes['+str(i)+']'] for i in range(16))
        if properties!=source.serialized_type.old_type_hash:
            raise RuntimeError('Installed Eco script hash differs: '+expected)
        # Resolve the original already-loaded native MonoScript, rather than
        # recreating a MonoScript definition inside this mod's legacy bundle.
        external=native.externals[tree['m_Script']['m_FileID']-1]
        existing=next((i for i,e in enumerate(target.externals) if e.path==external.path),None)
        if existing is None:
            target.externals.append(copy.copy(external));existing=len(target.externals)-1
        script_ref={'m_FileID':existing+1,'m_PathID':tree['m_Script']['m_PathID']}
        compiled = copy.copy(source.serialized_type)
        identifier = copy.copy(native.script_types[compiled.script_type_index])
        identifier.local_serialized_file_index = script_ref["m_FileID"]
        identifier.local_identifier_in_file = script_ref["m_PathID"]
        compiled.script_type_index = len(target.script_types)
        target.script_types.append(identifier)
        type_id = len(target.types)
        target.types.append(compiled)
        result = allocate(source)
        target.objects[result].type_id = type_id
        target.objects[result].serialized_type = compiled
        tree.update(m_GameObject=ptr(owner), m_Script=script_ref, **updates)
        save(result, tree)
        go = data(owner)
        go['m_Component'].append({'component': ptr(result)})
        save(owner, go)
        return result

    module = ns['root_named']('SemiContainerLoaderItem')
    sampler = ns['root_named']('SanctuaryNativeInputSampler')
    ns['parent'](sampler, ns['transform'](module))
    animator = next(c for c in ns['components'](sampler) if target.objects[c].type.name == 'Animator')
    grip = ns['transform'](ns['root_named']('InputGrip'))
    component(1300130218691531112, module, 'DumpsterTruckController', {
        'liftAnimator': ptr(animator), 'gripTransform': ptr(grip),
        'pickupZone': ptr(0), 'hookWires': ptr(0),
        'actionSafetyDuration': 8.0,
    })
    component(3707703798164484280, ns['root_named']('SemiContainerLoaderItem'), 'DumpsterSetdownControl', {})
