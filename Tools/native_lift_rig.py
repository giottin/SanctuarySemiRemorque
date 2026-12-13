"""Import the vanilla lifting rig as geometry/Animator only, without client scripts.

Inventory operations remain with Sanctuary's transactional carrier. No native
dumpster inventory or RPC input handler is installed alongside it.
"""
import copy
import json
from pathlib import Path


def import_lift(ns):
    import UnityPy
    from native_unityfs_resources import UnityFSResources
    root = ns['ROOT']
    target, allocate, save, ptr = (ns[k] for k in ('target', 'allocate', 'save', 'ptr'))
    native = UnityPy.load(str(root / 'Build/NativeClientWorldObjects.assets')).assets[0]
    # Same matched metadata/resources as the native tanker ports.
    folder = Path(__import__('os').environ['ECO_CLIENT_DIR'])/'Eco_Data/StreamingAssets/aa/StandaloneWindows64'
    bundle = next(folder.glob('objects-worldobjects_assets_all_*.bundle'))
    mapping, types = {}, {}
    allowed = {'GameObject', 'Transform', 'MeshFilter', 'MeshRenderer', 'Animator',
               'AnimatorController', 'AnimationClip', 'Mesh', 'Material', 'Texture2D'}
    resources = UnityFSResources(bundle)
    try:
        def asset(old):
            if not old: return 0
            if old in mapping: return mapping[old]
            reader = native.objects[old]
            if reader.type.name == 'Texture2DArray':
                # Slice zero is the native unpainted atlas; the remaining slices
                # are runtime paint patterns, composed separately by Eco.
                from UnityPy.enums.GraphicsFormat import GRAPHICS_TO_TEXTURE_MAP, GraphicsFormat
                from UnityPy.export.Texture2DConverter import parse_image_data
                tex=reader.read()
                picture=parse_image_data(tex.image_data[:tex.m_DataSize//tex.m_Depth],tex.m_Width,tex.m_Height,
                    GRAPHICS_TO_TEXTURE_MAP[GraphicsFormat(tex.m_Format)],reader.version,0,None)
                new=ns['texture_from_image'](ns['texture_template'],picture,tex.m_Name+'_NativeBase')
                mapping[old]=new
                return new
            if reader.type.name not in allowed: return 0
            tree = reader.read_typetree()
            if reader.type_id not in types:
                types[reader.type_id] = len(target.types)
                target.types.append(copy.copy(reader.serialized_type))
            new = allocate(reader)
            mapping[old] = new
            obj = target.objects[new]
            obj.type_id = types[reader.type_id]
            obj.serialized_type = target.types[obj.type_id]
            if reader.type.name == 'Material':
                tree['m_Shader'] = ptr(0)  # replaced after remapping below
            stream = tree.get('m_StreamData')
            if stream and stream.get('size'):
                payload = resources.read(stream['path'], stream['offset'], stream['size'])
                if reader.type.name == 'Mesh': tree['m_VertexData']['m_DataSize'] = payload
                elif reader.type.name == 'Texture2D': tree['image data'] = payload
                else: raise RuntimeError('Unsupported native lift stream')
                tree['m_StreamData'] = {'path': '', 'offset': 0, 'size': 0}
            if reader.type.name == 'AnimationClip':
                tree['m_Events'] = []  # server owns the timed grab/release; no missing script callbacks
            def remap(value):
                if isinstance(value, tuple): return tuple(remap(v) for v in value)
                if isinstance(value, list): return [remap(v) for v in value]
                if not isinstance(value, dict): return value
                if set(value) == {'m_FileID', 'm_PathID'}:
                    return ptr(asset(value['m_PathID'])) if not value['m_FileID'] else ptr(0)
                return {k: remap(v) for k,v in value.items()}
            # Prevent traversal through m_Father and omit every managed/collision component.
            if reader.type.name == 'Transform': tree['m_Father'] = ptr(0)
            tree = remap(tree)
            if reader.type.name == 'GameObject':
                tree['m_Component'] = [c for c in tree['m_Component'] if c['component']['m_PathID']]
            if reader.type.name == 'Material': tree['m_Shader'] = ptr(ns['paint_shader'])
            save(new, tree)
            return new
        rig = asset(-3656774699575732902)
    finally:
        resources.close()
    # Restore parents inside the imported subtree only.
    for old,new in mapping.items():
        if native.objects[old].type.name != 'Transform': continue
        tree = ns['data'](new)
        father = native.objects[old].read_typetree()['m_Father']['m_PathID']
        tree['m_Father'] = ptr(mapping.get(father,0))
        save(new,tree)
    # Remove the vanilla sample bins and tray: keep their transforms because the
    # original animation bindings include their paths, but never render them.
    def hide(go):
        for child in ns['descendants'](go):
            for c in ns['components'](child):
                if target.objects[c].type.name == 'MeshRenderer':
                    t=ns['data'](c);t['m_Enabled']=False;save(c,t)
    for old in (-7908311460359021657,4835171535386874512,1675092123969404343):
        if old in mapping: hide(mapping[old])
    ns['parent'](rig,ns['truckt'])
    # Cables are visible only during the carrying portion of the maneuver.
    return {'root':rig,'animator':mapping[-5259252355445833150],
            'grip':mapping[-3342546155044605009], 'wires':mapping[-5349761071817094324],
            'source':'Eco 0.14.3 TruckDumpsterLoaderItem', 'mapping':mapping}
