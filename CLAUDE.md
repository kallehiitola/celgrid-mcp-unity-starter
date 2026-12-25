# Cryptbound Unity 2D Starter - Agent Instructions

This Unity 2D starter uses **Celgrid MCP (`https://celgrid.ai/mcp` / `npx -y github:kallehiitola/celgrid-mcp`)** for all pixel art sprites and frame-by-frame animations.

## Art & Engine Rules
- Palette lock: `apollo` (Dungeon Apollo, 16 colors).
- Character and prop grid size: `24x24` pixels (`24` Pixels Per Unit), `side` view, `dark` outline. VFX grid size: `16x16`.
- Always call `celgrid_guide` first in a fresh session.
- Generate base poses at `frames: 1, quality: "studio"`, then animate cycles with `source_asset` + `source_frame: 1`.
- Export via `celgrid_export` and unzip into `Assets/Sprites/Cryptbound/<name>/` (`sprite.json` + `frames/*.png`), then run **Assets > Celgrid > Import animation** (`Assets/Editor/CelgridImporter.cs`) so every texture imports with `FilterMode.Point`, `Uncompressed`, `mipmapEnabled = false`, and exact custom pivot.
- Never drop blurry diffusion PNGs into `Assets/Sprites/`.
