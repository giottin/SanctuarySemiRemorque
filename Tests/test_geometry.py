import importlib.util
import json
import math
from pathlib import Path
import unittest

ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('measure',ROOT/'Tools/measure-rig.py')
measure=importlib.util.module_from_spec(spec); spec.loader.exec_module(measure)


class GeometryTests(unittest.TestCase):
    def test_rotation_scale_translation(self):
        t={'m_LocalPosition':dict(x=10,y=20,z=30),'m_LocalScale':dict(x=2,y=3,z=4),
           'm_LocalRotation':dict(x=0,y=math.sqrt(.5),z=0,w=math.sqrt(.5))}
        actual=measure.transform_point(t,[1,0,0])
        for value,expected in zip(actual,[10,20,28]): self.assertAlmostEqual(value,expected)

    def test_native_container_measurement(self):
        rows=json.loads((ROOT/'Build/rig-measurements.json').read_text())
        container=next(r for r in rows if r['path']=='SemiContainerObject/Container/Colliders')
        for value,expected in zip(container['size'],[2.14,2.02,5.10]): self.assertAlmostEqual(value,expected,places=5)

    def test_all_generated_models_fit(self):
        rows=json.loads((ROOT/'AssetsSource/models-manifest.json').read_text())
        self.assertEqual({r['kind'] for r in rows},{'universal','mining','logging','refrigerated','tanker'})
        for row in rows:
            bounds=row['boundsBlender']
            for lo,hi,limit in zip(bounds['min'],bounds['max'],[2.14,5.10,2.18]): self.assertLessEqual(hi-lo,limit+.001)
            self.assertLess(row['triangles'],10000)
            self.assertLessEqual(row['materials'],3)
            self.assertTrue((ROOT/'AssetsSource/Blender'/f"{row['kind']}.blend").is_file())
            self.assertTrue((ROOT/'AssetsSource/Exports'/f"{row['kind']}.fbx").is_file())


if __name__=='__main__': unittest.main(verbosity=2)
