using UnityEngine;
using UnityEngine.Tilemaps;

namespace Skybound
{
    /// <summary>
    /// A tile that points at a sprite in the shared atlas. It is a ScriptableObject
    /// created at runtime, so the project carries no .asset files that can go
    /// missing — open the repo on any machine and the tiles are there.
    /// </summary>
    public sealed class WorldTile : TileBase
    {
        public Sprite Sprite;
        public Tile.ColliderType Collider = Tile.ColliderType.Grid;

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            tileData.sprite = Sprite;
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.gameObject = null;
            tileData.flags = TileFlags.LockColor | TileFlags.LockTransform;
            tileData.colliderType = Collider;
        }
    }

    /// <summary>The four tiles the level format needs.</summary>
    public sealed class TilePalette
    {
        public readonly WorldTile Grass;
        public readonly WorldTile Dirt;
        public readonly WorldTile Stone;
        public readonly WorldTile Platform;

        public TilePalette()
        {
            SpriteAtlas atlas = SpriteAtlas.Shared;
            Grass = Make("grass", atlas.Get("grass"));
            Dirt = Make("dirt", atlas.Get("dirt"));
            Stone = Make("stone", atlas.Get("stone"));
            Platform = Make("platform", atlas.Get("platform"));
        }

        static WorldTile Make(string name, Sprite sprite)
        {
            WorldTile tile = ScriptableObject.CreateInstance<WorldTile>();
            tile.name = "Tile_" + name;
            tile.Sprite = sprite;
            tile.Collider = Tile.ColliderType.Grid;
            return tile;
        }
    }
}
