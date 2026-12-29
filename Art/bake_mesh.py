import bmesh


def exclude_atlas_trim(obj):
    """Remove details that reuse atlas swatches from a disposable bake copy."""
    trim = obj.vertex_groups['Atlas trim'].index
    mesh = bmesh.new()
    mesh.from_mesh(obj.data)
    weights = mesh.verts.layers.deform.active
    bmesh.ops.delete(mesh, geom=[v for v in mesh.verts if trim in v[weights]], context='VERTS')
    mesh.to_mesh(obj.data)
    mesh.free()
