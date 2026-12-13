"""Lecture seule : inventaire du bundle et données nécessaires aux mesures.
Les objets référencés ne sont jamais exportés dans la distribution.
"""
import argparse
import hashlib
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / 'Build/python-libs'))


def inspect(bundle):
    import UnityPy
    env = UnityPy.load(str(bundle))
    records, errors = [], []
    supported = {'GameObject', 'Transform', 'BoxCollider', 'MeshCollider', 'Mesh',
                 'MeshFilter', 'MeshRenderer', 'MonoBehaviour', 'MonoScript',
                 'Rigidbody', 'Animator', 'Animation', 'AnimationClip', 'AssetBundle'}
    for obj in env.objects:
        if obj.type.name not in supported:
            continue
        try:
            tree = obj.read_typetree()
            if obj.type.name == 'Mesh':
                tree = {k: v for k, v in tree.items() if k in ('m_Name', 'm_LocalAABB', 'm_SubMeshes', 'm_IndexFormat')}
            records.append({'file': obj.assets_file.name, 'id': obj.path_id, 'type': obj.type.name, 'data': tree})
        except Exception as exc:
            errors.append({'id': obj.path_id, 'type': obj.type.name, 'error': str(exc)})
    return {'bundle': str(bundle.resolve()), 'sha256': hashlib.sha256(bundle.read_bytes()).hexdigest(),
            'unityVersions': sorted({str(o.assets_file.unity_version) for o in env.objects}),
            'records': records, 'errors': errors}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('bundle', type=Path)
    parser.add_argument('--output', type=Path, default=ROOT / 'Build/assets-inspection.json')
    args = parser.parse_args()
    result = inspect(args.bundle)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2, ensure_ascii=False), encoding='utf8')
    print(f"{len(result['records'])} objets lus, {len(result['errors'])} erreurs : {args.output}")
    if result['errors']:
        sys.exit(1)
