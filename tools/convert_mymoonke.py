import bpy
import os
import re

root = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
fbx = os.path.join(root, "Assets", "GibbonVR", "Models", "MyMoonke.fbx")
texture_dir = os.path.join(root, "Assets", "GibbonVR", "Textures")
out_dir = os.path.join(root, "webxr", "assets")
out_file = os.path.join(out_dir, "mymoonke.glb")
os.makedirs(out_dir, exist_ok=True)

if not os.path.isfile(fbx):
    raise FileNotFoundError(f"Missing uploaded avatar: {fbx}")

def key(name):
    # FBX paths can contain Windows directories, Cyrillic folder names and mismatched jpg/jpeg extensions.
    base = name.replace("\\\\", "/").split("/")[-1]
    stem = os.path.splitext(base)[0].lower()
    return re.sub(r"[^a-z0-9]", "", stem)

texture_files = {}
for filename in os.listdir(texture_dir):
    path = os.path.join(texture_dir, filename)
    if os.path.isfile(path):
        texture_files[key(filename)] = path

bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=fbx)

# Resolve imported FBX image paths against the textures committed to this repository.
resolved = 0
missing = []
for image in bpy.data.images:
    if image.source != "FILE":
        continue
    basename = image.filepath.replace("\\\\", "/").split("/")[-1]
    candidate = texture_files.get(key(basename))
    if candidate:
        image.filepath = candidate
        image.reload()
        image.pack()
        resolved += 1
    elif image.packed_file:
        resolved += 1
    else:
        missing.append(basename)

# Never call pack_all(): the FBX contains stale absolute Windows paths that do not exist on CI.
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
size = os.path.getsize(out_file)
if size < 1024:
    raise RuntimeError(f"GLB export looks incomplete ({size} bytes)")
print(f"Exported {out_file} ({size} bytes); resolved {resolved} texture(s)")
if missing:
    print("Unresolved FBX texture references: " + ", ".join(missing))
