import bpy
import os

root = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
fbx = os.path.join(root, "Assets", "GibbonVR", "Models", "MyMoonke.fbx")
texture_dir = os.path.join(root, "Assets", "GibbonVR", "Textures")
out_dir = os.path.join(root, "webxr", "assets")
out_file = os.path.join(out_dir, "mymoonke.glb")
os.makedirs(out_dir, exist_ok=True)

if not os.path.isfile(fbx):
    raise FileNotFoundError(f"Missing uploaded avatar: {fbx}")

bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=fbx, automatic_bone_orientation=False)

# Preserve FBX materials where present and pack external image references.
for material in bpy.data.materials:
    if not material.use_nodes:
        material.use_nodes = True
    nodes = material.node_tree.nodes
    principled = next((n for n in nodes if n.type == "BSDF_PRINCIPLED"), None)
    if not principled:
        continue
    # Resolve texture images by filename if the FBX refers to files beside the uploaded textures.
    for node in nodes:
        if node.type == "TEX_IMAGE" and node.image:
            basename = os.path.basename(bpy.path.abspath(node.image.filepath))
            candidate = os.path.join(texture_dir, basename)
            if os.path.isfile(candidate):
                node.image.filepath = candidate
                node.image.reload()
bpy.ops.file.pack_all()
bpy.ops.object.select_all(action="SELECT")
bpy.ops.export_scene.gltf(
    filepath=out_file,
    export_format="GLB",
    use_selection=True,
    export_apply=False,
    export_animations=True,
    export_skins=True,
    export_materials="EXPORT",
)
print(f"Exported {out_file} ({os.path.getsize(out_file)} bytes)")
