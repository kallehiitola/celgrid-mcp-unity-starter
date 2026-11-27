"""Export authentic lossless Cryptbound Unity 2D packs (sprite.png, sprite.json, frames/*.png) from starter-seed."""
from __future__ import annotations

import json
import sqlite3
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT))

import spriteforge as sf
from pose_tools import expand_asset_frames
from sheet_export import describe as describe_sheet

DB_PATH = ROOT / "data" / "starter-seed" / "spriteforge.sqlite3"
OUT_ROOT = Path(__file__).resolve().parent / "Assets" / "Sprites" / "Cryptbound"
OUT_ROOT.mkdir(parents=True, exist_ok=True)

WANTED = {
    "knight_walk": ("Crypt Knight Walk", "walk", True),
    "knight_jump": ("Crypt Knight Jump", "jump", False),
    "knight_attack": ("Crypt Knight Attack", "attack", False),
    "skeleton": ("Skeleton Archer Volley", "volley", True),
    "wraith": ("Crypt Shadow Wraith", "float", True),
    "torch": ("Dungeon Torch Brazier", "burn", True),
    "chest": ("Ironbound Mimic Chest", "chatter", True),
    "potion": ("Ruby Health Potion", "idle", True),
    "sparks": ("Combat Impact Sparks", "burst", True),
}

conn = sqlite3.connect(str(DB_PATH))
rows = conn.execute("SELECT id, metadata FROM assets").fetchall()
conn.close()

by_title = {}
for aid, raw in rows:
    meta = json.loads(raw)
    by_title[meta.get("title")] = (aid, meta)

manifest = {}
for slug, (title, tag, loop_flag) in WANTED.items():
    if title not in by_title:
        raise RuntimeError(f"Missing starter asset: {title}")
    aid, meta = by_title[title]
    sheet, info = describe_sheet(meta)
    info["tag"] = tag
    info["loop"] = loop_flag
    for f in info["frames"]:
        f["name"] = f"{tag}_{f['index']:03}"

    pack_dir = OUT_ROOT / slug
    frames_dir = pack_dir / "frames"
    frames_dir.mkdir(parents=True, exist_ok=True)

    # Full packed sheet
    (pack_dir / "sprite.png").write_bytes(sf.encode_png(sheet, meta["palette"], "transparent"))

    # Individual lossless frames expected by Assets/Editor/CelgridImporter.cs
    frames = expand_asset_frames(meta)
    for i, frame_grid in enumerate(frames):
        (frames_dir / f"{tag}_{i:03}.png").write_bytes(
            sf.encode_png(frame_grid, meta["palette"], "transparent")
        )

    # Unity CelgridImporter.cs manifest schema: {"spritesheet": {"frames": [...], "tag": ..., "loop": ...}}
    sprite_json = {
        "id": aid,
        "title": title,
        "width": meta["width"],
        "height": meta["height"],
        "spritesheet": info,
    }
    (pack_dir / "sprite.json").write_text(json.dumps(sprite_json, indent=2) + "\n", encoding="utf-8")

    manifest[slug] = {
        "id": aid,
        "title": title,
        "tag": tag,
        "width": meta["width"],
        "height": meta["height"],
        "frames": len(frames),
        "fps": round(info["fps"], 2),
        "colors": len(meta["palette"]) - 1,
    }

(OUT_ROOT / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
print(f"EXPORTED_UNITY_CRYPTBOUND_ASSETS count={len(manifest)}")
