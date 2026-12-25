# Celgrid MCP + Unity 2D Playable Starter (`celgrid-mcp-unity-starter`)

A clean, zero-mixel **Unity 2D (2022.3 LTS / Unity 6)** starter kit wired directly to **Celgrid MCP** (`https://celgrid.ai/mcp`) with one-click `CelgridImporter.cs` animation import and authentic 24x24 **Cryptbound** sprites exported from [Celgrid](https://celgrid.ai).

## Quickstart in 30 Seconds
1. Copy `Assets/` into any Unity 2D (URP or Built-in) project.
2. In the Unity Project window, select any `Assets/Sprites/Cryptbound/<name>/sprite.json` (for example `knight_walk/sprite.json`).
3. Right-click -> **Assets > Celgrid > Import animation**.
   - `Assets/Editor/CelgridImporter.cs` automatically sets every frame PNG to `FilterMode.Point`, `Uncompressed`, `mipmapEnabled = false`, exact custom bottom-center pivot, and creates a ready-to-use `.anim` clip (`walk.anim`, `jump.anim`, `attack.anim`, etc.).
4. Attach `Assets/Scripts/CryptboundPlayer2D.cs` to your Player GameObject (with `Rigidbody2D`, `SpriteRenderer`, `Animator`) and set Pixels Per Unit to `24` (optional: add Unity's `2D Pixel Perfect` camera at 320x180 reference resolution).

## Add New Matching Enemies or Bosses via Claude Code / Cursor
1. Connect Celgrid's hosted MCP server:
   ```bash
   claude mcp add celgrid --transport http https://celgrid.ai/mcp
   ```
   Or via npm stdio bridge:
   ```bash
   claude mcp add celgrid -e CELGRID_API_KEY=cg_live_your_key -- npx -y github:kallehiitola/celgrid-mcp
   ```
2. Ask your coding agent:
   > "Using Celgrid MCP, generate a 24x24 side-view Cryptbound slime boss locked to the `apollo` palette with a 6-frame attack cycle, export its Unity pack into `Assets/Sprites/Cryptbound/slime_boss/`, and wire an AI patrol script."

## Why Every Pixel Stays Razor Sharp
- Every sprite is an exact 24x24 (or 16x16 VFX) indexed integer matrix locked to the 16-color Dungeon Apollo palette with 0 semi-transparent alpha halo pixels.
- `CelgridImporter.cs` guarantees `FilterMode.Point`, zero texture compression artifacts, and exact frame durations from `sprite.json`.
- Includes `.mcp.json`, `CLAUDE.md`, and `.cursor/rules/celgrid-pixel-art.mdc` so AI coding agents preserve grid and palette rules automatically.

## Bring Your Own Sprites
Have a sprite sheet from somewhere else? The free [Sprite Sheet Cutter](https://celgrid.ai/tools/sprite-sheet-cutter) splits it into frames in your browser and saves a sheet that is already cut, plus one animation clip per row, for Unity (tested in Unity 6). No sign-in, and your sheet is not uploaded.

## Free Browser Pixel Editor
Edit any sprite in this repo for free (no signup, 0 credits, free Unity `.zip` packs) at https://celgrid.ai/studio.

## License
MIT (see `LICENSE`).
