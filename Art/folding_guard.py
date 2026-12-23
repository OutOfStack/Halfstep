"""Run in Blender's Python from the repo root. Only edits the in-memory copy of Sidewinder."""
from pathlib import Path

import bpy
import bmesh
from mathutils import Matrix

root = Path.cwd()
bpy.ops.wm.open_mainfile(filepath=str(root / 'Art/Sidewinder.blend'))
guard = bpy.data.objects['Guard']
guard.matrix_world = Matrix.Identity(4)
guard.name = guard.data.name = 'FoldingGuard'
bpy.ops.object.select_all(action='DESELECT')
guard.select_set(True)
bpy.context.view_layer.objects.active = guard

# Split along the rails so each section can slide without stretching its fasteners or UVs.
panels = bmesh.new()
for column in (-1, 0, 1):
    for row in (-1, 0, 1):
        panel = bmesh.new()
        panel.from_mesh(guard.data)
        for axis, side, half in [(0, column, .103), (2, row, .123)]:
            for sign in (-1, 1):
                if side and side != sign:
                    continue
                normal = [0., 0., 0.]
                normal[axis] = sign
                cut = bmesh.ops.bisect_plane(
                    panel, geom=list(panel.verts) + list(panel.edges) + list(panel.faces),
                    plane_co=[x * half for x in normal], plane_no=normal,
                    clear_inner=side != 0, clear_outer=side == 0, dist=.000001)
                edges = [e for e in cut['geom_cut'] if isinstance(e, bmesh.types.BMEdge) and e.is_boundary]
                for face in bmesh.ops.holes_fill(panel, edges=edges)['faces']:
                    face.material_index = 0
                    face.smooth = False
        # A fine reveal keeps vertices on adjacent panels distinct on FBX import.
        for v in panel.verts:
            v.co.x += column * .0006
            v.co.z += row * .0006
        temp = bpy.data.meshes.new('Panel')
        panel.to_mesh(temp)
        panel.free()
        panels.from_mesh(temp)
        bpy.data.meshes.remove(temp)
panels.to_mesh(guard.data)
panels.free()
guard.data.update()
guard.shape_key_add(name='Basis')
width = guard.shape_key_add(name='Sides')
height = guard.shape_key_add(name='Ends')
for v in guard.data.vertices:
    x, _, z = v.co
    # Stack the wings behind the center plate, then nest the two end rows behind them.
    if abs(x) > .1033:
        width.data[v.index].co.x += -.174 if x > 0 else .174
        width.data[v.index].co.y += .064 if x > 0 else .128
    if abs(z) > .1233:
        height.data[v.index].co.z += -.198 if z > 0 else .198
        height.data[v.index].co.y += .384 if z > 0 else .192

width.value = height.value = 0

bpy.ops.export_scene.fbx(
    filepath=str(root / 'Assets/Sidewinder/FoldingGuard.fbx'), use_selection=True,
    use_mesh_modifiers=False, bake_space_transform=True, axis_forward='-Z', axis_up='Y',
    apply_scale_options='FBX_SCALE_UNITS', bake_anim=False, add_leaf_bones=False,
    mesh_smooth_type='OFF', use_triangles=True)
