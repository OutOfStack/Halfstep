"""Run in Blender's Python from the repo root. Regenerates only the shared right-hand FBX and maps."""
from pathlib import Path

import bpy
import bmesh

art = Path.cwd() / 'Art'
output = Path.cwd() / 'Assets/Sidewinder'
bpy.ops.wm.open_mainfile(filepath=str(art / 'RightGlove.blend'))
glove = bpy.data.objects['RightGlove']
bpy.ops.object.select_all(action='DESELECT')
glove.select_set(True)
bpy.context.view_layer.objects.active = glove
keys = glove.data.shape_keys.key_blocks
assert list(keys.keys()) == ['Basis', 'Longspur', 'Squeeze', 'Wrist']
assert not any(k.value for k in keys)

# The seams and hardware reuse small swatches. Keep them out of the texture bake.
full = glove.data
glove.data = full.copy()
trim = glove.vertex_groups['Atlas trim'].index
mesh = bmesh.new()
mesh.from_mesh(glove.data)
weights = mesh.verts.layers.deform.active
bmesh.ops.delete(mesh, geom=[v for v in mesh.verts if trim in v[weights]], context='VERTS')
mesh.to_mesh(glove.data)
mesh.free()

# Bake the ambient occlusion and wear in the base color without lighting the glove.
for kind, label in [('EMIT', 'Color'), ('NORMAL', 'Normal')]:
    image = bpy.data.images.new(label, width=2048, height=2048, alpha=False, is_data=kind == 'NORMAL')
    if kind == 'NORMAL':
        image.colorspace_settings.name = 'Non-Color'
    for material in glove.data.materials:
        tree = material.node_tree
        shader = next(n for n in tree.nodes if n.type == 'BSDF_PRINCIPLED')
        surface = next(n for n in tree.nodes if n.type == 'OUTPUT_MATERIAL').inputs['Surface']
        if kind == 'EMIT':
            emission = tree.nodes.new('ShaderNodeEmission')
            tree.links.new(shader.inputs['Base Color'].links[0].from_socket, emission.inputs['Color'])
            tree.links.new(emission.outputs[0], surface)
        else:
            tree.links.new(shader.outputs[0], surface)
        target = tree.nodes.new('ShaderNodeTexImage')
        target.image = image
        tree.nodes.active = target
    bpy.ops.object.bake(type=kind, margin=4, use_clear=True, margin_type='EXTEND')
    image.filepath_raw = str(output / f'Right Glove {label}.tga')
    image.file_format = 'TARGA'
    image.save()

glove.data = full

# Collapse the painted details to three surface types for Unity.
def surface_slot(material):
    if material.name in ('Honed', 'Brass', 'Blued'):
        return 1
    return 2 if material.name == 'Porcelain' else 0


slots = [surface_slot(glove.data.materials[f.material_index]) for f in glove.data.polygons]
glove.data.materials.clear()
for name in ['Right Leather', 'Right Metal', 'Right Enamel']:
    glove.data.materials.append(bpy.data.materials.new(name))
for face, slot in zip(glove.data.polygons, slots):
    face.material_index = slot

# The pistol source has its old glove welded into the Frame object. The revolver
# has the same glove as a separate mesh, providing a precise mask to remove it.
with bpy.data.libraries.load(str(art / 'Longspur.blend')) as (_, dst):
    dst.objects = ['Gauntlet']
reference = dst.objects[0]
positions = {v.co[:] for v in reference.data.vertices}
count = len(reference.data.vertices)
bpy.data.objects.remove(reference, do_unlink=True)
bpy.data.orphans_purge(do_recursive=True)

with bpy.data.libraries.load(str(art / 'Sidewinder.blend')) as (_, dst):
    dst.objects = ['Frame']
frame = dst.objects[0]
bpy.context.scene.collection.objects.link(frame)
bpy.context.view_layer.objects.active = frame
frame.select_set(True)
mesh = bmesh.new()
mesh.from_mesh(frame.data)
old = [v for v in mesh.verts if v.co[:] in positions]
if len(old) != count:
    raise ValueError('The original gloves differ. Check the BareFrame extraction before export.')
bmesh.ops.delete(mesh, geom=old, context='VERTS')
mesh.to_mesh(frame.data)
mesh.free()
frame.data.update()
bpy.ops.object.material_slot_remove_unused()
frame.name = frame.data.name = 'BareFrame'
bpy.ops.export_scene.fbx(
    filepath=str(output / 'RightGlove.fbx'), use_selection=True, bake_space_transform=True,
    axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_UNITS', bake_anim=False,
    add_leaf_bones=False, mesh_smooth_type='OFF', use_tspace=False, use_triangles=True, use_mesh_modifiers=False)


