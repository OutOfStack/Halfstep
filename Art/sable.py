"""Run in Blender from the repository root to regenerate the Sable variant's shared maps and joint-local FBX."""
from pathlib import Path
import sys
import bpy
from mathutils import Matrix

sys.path.insert(0, str(Path.cwd() / 'Art'))
from bake_mesh import exclude_atlas_trim

root = Path.cwd()
folder = root / 'Assets/Fighter'
bpy.ops.wm.open_mainfile(filepath=str(root / 'Art/Sable.blend'))
scene = bpy.context.scene
parts = [scene.objects[key] for key in ('Sable','Jacket','GunArm','GuardArm')]
assert all(part.type == 'MESH' and len(part.data.uv_layers) == 1 for part in parts)
bpy.ops.object.select_all(action='DESELECT')
for part in parts:
    part.data.uv_layers.active.name = "Surface"
    part.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
scene.cycles.device = 'CPU'
scene.cycles.samples = 3
scene.cycles.use_denoising = False
scene.render.bake.margin_type = 'EXTEND'
bpy.ops.object.duplicate()
bpy.ops.object.join()
# Exclude the metalwork and stitching that borrow swatches from the atlas.
atlas = bpy.context.object
exclude_atlas_trim(atlas)
assert len(atlas.data.uv_layers) == 1
for part in parts:
    part.hide_render = True

for label, kind, size in [('Color', 'EMIT', 4096), ('Normal', 'NORMAL', 2048)]:
    image = bpy.data.images.new(label, width=size, height=size, alpha=False, is_data=kind == 'NORMAL')
    if kind == 'NORMAL':
        image.colorspace_settings.name = 'Non-Color'
    for mat in atlas.data.materials:
        tree = mat.node_tree
        shader = next(n for n in tree.nodes if n.type == 'BSDF_PRINCIPLED')
        output = next(n for n in tree.nodes if n.type == 'OUTPUT_MATERIAL')
        if kind == 'EMIT':
            flat = tree.nodes.new('ShaderNodeEmission')
            tree.links.new(shader.inputs['Base Color'].links[0].from_socket, flat.inputs[0])
            tree.links.new(flat.outputs[0], output.inputs[0])
        else:
            tree.links.new(shader.outputs[0], output.inputs[0])
        target = tree.nodes.new('ShaderNodeTexImage')
        target.image = image
        tree.nodes.active = target
    print('Baking', label, flush=True)
    bpy.ops.object.bake(type=kind, margin=8 if size == 4096 else 4, use_clear=True, margin_type='EXTEND')
    image.filepath_raw = str(folder / f'Sable {label}.tga')
    image.file_format = 'TARGA'
    image.save()

bpy.data.objects.remove(atlas, do_unlink=True)

def finish(material):
    return {
        'Felt': 'Cloth', 'Kerchief': 'Cloth', 'Hide': 'Leather', 'Welt': 'Leather',
        'Porcelain': 'Steel', 'Blackened': 'Steel', 'Nickel': 'Steel', 'Bronze': 'Steel',
        'Glass': 'Glass', 'Lens': 'Light', 'Spark': 'Light', 'Turquoise': 'Steel',
    }[material.name]

# Remap only the export copy. A single shared atlas preserves each painted detail.
finishes = {}
for part in parts:
    part.hide_render = False
    part.select_set(True)
    part.matrix_world = Matrix.Identity(4)
    mesh = part.data
    slots = [finish(mesh.materials[p.material_index]) for p in mesh.polygons]
    mesh.materials.clear()
    ordered = list(dict.fromkeys(slots))
    for label in ordered:
        if label not in finishes:
            finishes[label] = bpy.data.materials.new('Sable ' + label)
        mesh.materials.append(finishes[label])
    for face, label in zip(mesh.polygons, slots):
        face.material_index = ordered.index(label)
    print(part.name, ordered, flush=True)
rig = scene.objects['Coat rig']
rig.matrix_world = Matrix.Identity(4)
rig.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.export_scene.fbx(
    filepath=str(folder / 'Sable.fbx'), use_selection=True, bake_space_transform=True,
    axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_UNITS', bake_anim=False,
    add_leaf_bones=False, mesh_smooth_type='OFF', use_tspace=False, use_triangles=True, use_mesh_modifiers=False)

