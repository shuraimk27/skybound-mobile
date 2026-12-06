using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Every sprite in the game is painted into one 512x512 texture at startup.
    /// One texture + one material means the whole scene batches into a handful of
    /// draw calls, which is the single biggest reason this build runs smoothly on
    /// low-end phones. Nothing is imported from disk.
    /// </summary>
    public sealed class SpriteAtlas
    {
        public const int Cell = 32;
        public const int Columns = 16;
        public const int Size = Cell * Columns;

        static SpriteAtlas shared;
        public static SpriteAtlas Shared
        {
            get
            {
                if (shared == null) shared = new SpriteAtlas();
                return shared;
            }
        }

        readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        readonly List<KeyValuePair<string, Vector2Int>> painted = new List<KeyValuePair<string, Vector2Int>>();
        readonly Color32[] pixels = new Color32[Size * Size];
        Texture2D texture;
        int nextCell;

        public Sprite BackdropFar { get; private set; }
        public Sprite BackdropNear { get; private set; }

        SpriteAtlas()
        {
            PaintAll();
            texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.name = "SkyboundAtlas";
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            for (int i = 0; i < painted.Count; i++)
            {
                Vector2Int cell = painted[i].Value;
                Rect rect = new Rect(cell.x * Cell, cell.y * Cell, Cell, Cell);
                Sprite sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), Cell, 0, SpriteMeshType.FullRect);
                sprite.name = painted[i].Key;
                sprites[painted[i].Key] = sprite;
            }

            BackdropFar = BuildBackdrop("BackdropFar", new Color32(0x16, 0x21, 0x38, 0xFF), 0.55f, 7);
            BackdropNear = BuildBackdrop("BackdropNear", new Color32(0x1C, 0x2A, 0x46, 0xFF), 1f, 11);
        }

        public Sprite Get(string key)
        {
            Sprite value;
            if (sprites.TryGetValue(key, out value)) return value;
            Debug.LogWarning("SpriteAtlas: no sprite named " + key);
            return sprites["dot"];
        }

        // ------------------------------------------------------------------
        // Painting
        // ------------------------------------------------------------------

        void Paint(string key, Action<Painter> draw)
        {
            int column = nextCell % Columns;
            int row = nextCell / Columns;
            nextCell++;

            Painter painter = new Painter(pixels, Size, column * Cell, row * Cell);
            draw(painter);
            painted.Add(new KeyValuePair<string, Vector2Int>(key, new Vector2Int(column, row)));
        }

        void PaintAll()
        {
            Paint("dot", p => p.Circle(16, 16, 7f, Palette.White));
            Paint("spark", p => { p.Rect(13, 13, 6, 6, Palette.White); p.Rect(15, 11, 2, 10, Palette.White); p.Rect(11, 15, 10, 2, Palette.White); });
            Paint("ring", p =>
            {
                p.Circle(16, 16, 13f, Palette.White);
                p.Circle(16, 16, 9f, new Color32(0, 0, 0, 0));
            });

            // Solid tiles: full bleed so neighbouring cells read as one surface.
            Paint("dirt", p =>
            {
                p.Rect(0, 0, 32, 32, Palette.Dirt);
                p.Rect(0, 0, 32, 4, Palette.DirtDark);
                p.Speckle(26, Palette.DirtLight, 0.7f, 4);
                p.Rect(6, 22, 5, 3, Palette.DirtLight);
                p.Rect(19, 12, 6, 3, Palette.DirtDark);
            });
            Paint("grass", p =>
            {
                p.Rect(0, 0, 32, 32, Palette.Dirt);
                p.Speckle(20, Palette.DirtLight, 0.7f, 4);
                p.Rect(0, 0, 32, 4, Palette.DirtDark);
                p.Rect(0, 24, 32, 8, Palette.Grass);
                p.Rect(0, 29, 32, 3, Palette.GrassLight);
                p.Rect(3, 22, 4, 3, Palette.Grass);
                p.Rect(22, 21, 3, 4, Palette.Grass);
            });
            Paint("stone", p =>
            {
                p.Rect(0, 0, 32, 32, Palette.Stone);
                p.Rect(0, 0, 32, 2, Palette.StoneDark);
                p.Rect(0, 15, 32, 2, Palette.StoneDark);
                p.Rect(15, 0, 2, 16, Palette.StoneDark);
                p.Rect(6, 17, 2, 15, Palette.StoneDark);
                p.Rect(24, 17, 2, 15, Palette.StoneDark);
                p.Rect(2, 24, 10, 2, Palette.StoneLight);
                p.Rect(18, 26, 8, 2, Palette.StoneLight);
            });
            Paint("platform", p =>
            {
                p.Rect(0, 12, 32, 20, new Color32(0, 0, 0, 0));
                p.Rect(0, 8, 32, 8, Palette.Wood);
                p.Rect(0, 13, 32, 3, Palette.WoodLight);
                p.Rect(0, 6, 32, 2, Palette.WoodDark);
                p.Rect(3, 2, 3, 6, Palette.WoodDark);
                p.Rect(26, 2, 3, 6, Palette.WoodDark);
            });
            Paint("spike", p =>
            {
                p.Rect(0, 0, 32, 32, new Color32(0, 0, 0, 0));
                p.Rect(0, 0, 32, 6, Palette.StoneDark);
                for (int i = 0; i < 3; i++)
                {
                    int x = 2 + i * 10;
                    p.Triangle(x, 6, x + 10, 6, x + 5, 28, Palette.SpikeDark);
                    p.Triangle(x + 1, 6, x + 8, 6, x + 5, 25, Palette.Spike);
                }
            });

            // Player.
            Paint("hero_idle", p => Hero(p, 0, false));
            Paint("hero_run0", p => Hero(p, 1, false));
            Paint("hero_run1", p => Hero(p, -1, false));
            Paint("hero_jump", p => Hero(p, 0, true));
            Paint("hero_fall", p => Hero(p, 0, true));
            Paint("hero_hurt", p => Hero(p, 1, true));

            // Enemies.
            Paint("patrol0", p => Patrol(p, 0));
            Paint("patrol1", p => Patrol(p, 1));
            Paint("chaser0", p => Chaser(p, 0));
            Paint("chaser1", p => Chaser(p, 1));

            // Pickups and props.
            Paint("coin0", p => Coin(p, 0.32f));
            Paint("coin1", p => Coin(p, 0.62f));
            Paint("coin2", p => Coin(p, 1f));
            Paint("coin3", p => Coin(p, 0.62f));
            Paint("flag0", p => Flag(p, 0));
            Paint("flag1", p => Flag(p, 1));
           Paint("checkpoint_off", p => Checkpoint(p, false));
            Paint("checkpoint_on", p => Checkpoint(p, true));
            Paint("bolt", p =>
            {
                p.Circle(16, 16, 14f, Palette.Purple);
                p.Circle(16, 16, 11f, Palette.PurpleDark);
                p.Triangle(11, 22, 21, 19, 14, 9, Palette.White);
                p.Rect(14, 12, 6, 4, Palette.White);
            });
        }

        static void Hero(Painter p, int legPhase, bool airborne)
        {
            Color32 body = Palette.Cyan;
            Color32 dark = Palette.CyanDark;
            p.Rect(9, 3, 14, 22, body);
            p.Rect(7, 7, 18, 15, body);
            p.Rect(9, 3, 14, 3, dark);
            p.Rect(10, 20, 12, 6, body);
            p.Rect(12, 21, 8, 4, Palette.White);
            p.Rect(13, 22, 2, 2, Palette.Ink);
            p.Rect(17, 22, 2, 2, Palette.Ink);
            if (airborne)
            {
                p.Rect(8, 0, 6, 4, dark);
                p.Rect(18, 0, 6, 4, dark);
                p.Rect(4, 12, 4, 5, dark);
                p.Rect(24, 12, 4, 5, dark);
            }
            else
            {
                p.Rect(10 + legPhase * 2, 0, 5, 4, dark);
                p.Rect(17 - legPhase * 2, 0, 5, 4, dark);
                p.Rect(24, 9, 3, 8, dark);
            }
        }

        static void Patrol(Painter p, int frame)
        {
            p.Rect(4, 4, 24, 18, Palette.Patrol);
            p.Rect(3, 7, 26, 12, Palette.Patrol);
            p.Rect(5, 2, 5, 4, Palette.PatrolDark);
            p.Rect(22, 2, 5, 4, Palette.PatrolDark);
            p.Rect(4, 19, 24, 4, Palette.PatrolLight);
            p.Rect(9, 12, 5, 5, Palette.White);
            p.Rect(18, 12, 5, 5, Palette.White);
            p.Rect(11, 13, 2, 2, Palette.Ink);
            p.Rect(19, 13, 2, 2, Palette.Ink);
            for (int i = 0; i < 3; i++) p.Triangle(7 + i * 8, 21, 12 + i * 8, 21, 9 + i * 8, 28, Palette.PatrolDark);
            if (frame == 1) { p.Rect(3, 3, 4, 3, Palette.PatrolDark); p.Rect(25, 3, 4, 3, Palette.PatrolDark); }
        }

        static void Chaser(Painter p, int frame)
        {
            p.Rect(5, 3, 22, 20, Palette.Chaser);
            p.Rect(3, 8, 26, 12, Palette.Chaser);
            p.Rect(6, 21, 5, 6, Palette.ChaserDark);
            p.Rect(21, 21, 5, 6, Palette.ChaserDark);
            p.Rect(7, 8, 6, 5, Palette.White);
            p.Rect(19, 8, 6, 5, Palette.White);
            p.Rect(9 + frame, 9, 3, 3, Palette.Ink);
            p.Rect(21 - frame, 9, 3, 3, Palette.Ink);
            p.Rect(8, 16, 16, 2, Palette.ChaserDark);
            p.Rect(6, 1, 6, 4, Palette.ChaserDark);
            p.Rect(20, 1, 6, 4, Palette.ChaserDark);
        }

        static void Coin(Painter p, float width)
        {
            float w = 12f * width;
            p.Circle(16, 16, 13f, Palette.DarkGold);
            p.Circle(16, 16, 10.5f, Palette.Gold);
            p.Rect(16 - w, 7, w * 2f, 18, Palette.GoldLight);
            p.Rect(16 - w, 7, Mathf.Max(1f, w * 0.7f), 18, Palette.GoldShine);
            if (width > 0.5f) p.Rect(13, 20, 3, 3, Palette.GoldShine);
        }

        static void Flag(Painter p, int frame)
        {
            p.Rect(9, 0, 3, 30, Palette.Metal);
            p.Rect(9, 27, 10, 3, Palette.Metal);
            int wave = frame == 0 ? 0 : 2;
            p.Rect(12, 18, 15, 9, Palette.Cyan);
            p.Triangle(27, 18, 27, 27, 31, 22 - wave, Palette.Cyan);
            p.Rect(12, 18, 3, 9, Palette.CyanDark);
            p.Rect(3, 0, 15, 3, Palette.MetalDark);
        }

        static void Checkpoint(Painter p, bool claimed)
        {
            Color32 cloth = claimed ? Palette.Grass : Palette.StoneLight;
            p.Rect(14, 0, 3, 26, Palette.Metal);
            p.Rect(16, 18, 11, 7, cloth);
            p.Triangle(27, 18, 27, 25, 31, 21, cloth);
            p.Rect(8, 0, 15, 3, Palette.MetalDark);
            if (claimed) p.Circle(26, 8, 4, Palette.GrassLight);
        }

        Sprite BuildBackdrop(string name, Color32 color, float heightScale, int seed)
        {
            const int width = 512;
            const int height = 256;
            Color32[] buffer = new Color32[width * height];
            System.Random rng = new System.Random(seed);

            Painter p = new Painter(buffer, width, 0, 0, width, height);
            for (int i = 0; i < 9; i++)
            {
                float cx = (float)rng.NextDouble() * width;
                float cy = (float)rng.NextDouble() * height * 0.35f;
                float radius = 60f + (float)rng.NextDouble() * 90f;
                p.Circle(cx, cy, radius, color);
            }
            p.Rect(0, 0, width, 60, color);

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = name;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(buffer);
            texture.Apply(false, true);

            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0f), 64f * heightScale, 0, SpriteMeshType.FullRect);
        }

        sealed class Painter
        {
            readonly Color32[] pixels;
            readonly int width;
            readonly int originX;
            readonly int originY;

            public Painter(Color32[] pixels, int width, int originX, int originY) : this(pixels, width, originX, originY, Cell, Cell) { }

            public Painter(Color32[] pixels, int width, int originX, int originY, int cellWidth, int cellHeight)
            {
                this.pixels = pixels;
                this.width = width;
                this.originX = originX;
                this.originY = originY;
                Height = cellHeight;
                Width = cellWidth;
            }

            public int Width { get; private set; }
            public int Height { get; private set; }

            public void Set(int x, int y, Color color)
            {
                if (x < 0 || y < 0 || x >= Width || y >= Height) return;
                int index = (originY + y) * width + originX + x;
                Color32 value = color;
                if (value.a == 0)
                {
                    pixels[index] = new Color32(0, 0, 0, 0);
                    return;
                }
                if (value.a >= 255)
                {
                    pixels[index] = value;
                    return;
                }
                Color32 old = pixels[index];
                float a = value.a / 255f;
                pixels[index] = new Color32(
                    (byte)(value.r * a + old.r * (1f - a)),
                    (byte)(value.g * a + old.g * (1f - a)),
                    (byte)(value.b * a + old.b * (1f - a)),
                    (byte)Mathf.Min(255f, value.a + old.a * (1f - a)));
            }

            public void Rect(int x, int y, int w, int h, Color color)
            {
                for (int iy = y; iy < y + h; iy++)
                    for (int ix = x; ix < x + w; ix++)
                        Set(ix, iy, color);
            }

            public void Rect(float x, float y, float w, float h, Color color)
            {
                Rect(Mathf.RoundToInt(x), Mathf.RoundToInt(y), Mathf.RoundToInt(w), Mathf.RoundToInt(h), color);
            }

            public void Circle(float cx, float cy, float radius, Color color)
            {
                int minX = Mathf.FloorToInt(cx - radius);
                int maxX = Mathf.CeilToInt(cx + radius);
                int minY = Mathf.FloorToInt(cy - radius);
                int maxY = Mathf.CeilToInt(cy + radius);
                float r2 = radius * radius;
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float dx = x + 0.5f - cx;
                        float dy = y + 0.5f - cy;
                        if (dx * dx + dy * dy <= r2) Set(x, y, color);
                    }
                }
            }

            public void Triangle(float xa, float ya, float xb, float yb, float xc, float yc, Color color)
            {
                int minX = Mathf.FloorToInt(Mathf.Min(xa, Mathf.Min(xb, xc)));
                int maxX = Mathf.CeilToInt(Mathf.Max(xa, Mathf.Max(xb, xc)));
                int minY = Mathf.FloorToInt(Mathf.Min(ya, Mathf.Min(yb, yc)));
                int maxY = Mathf.CeilToInt(Mathf.Max(ya, Mathf.Max(yb, yc)));
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float px = x + 0.5f;
                        float py = y + 0.5f;
                        float d1 = Sign(px, py, xa, ya, xb, yb);
                        float d2 = Sign(px, py, xb, yb, xc, yc);
                        float d3 = Sign(px, py, xc, yc, xa, ya);
                        bool hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
                        bool hasPos = d1 > 0 || d2 > 0 || d3 > 0;
                        if (!(hasNeg && hasPos)) Set(x, y, color);
                    }
                }
            }

            static float Sign(float px, float py, float ax, float ay, float bx, float by)
            {
                return (px - bx) * (ay - by) - (ax - bx) * (py - by);
            }

            /// <summary>Deterministic noise speckles so tiles never look flat.</summary>
            public void Speckle(int count, Color color, float maxFraction, int seed)
            {
                System.Random rng = new System.Random(seed);
                for (int i = 0; i < count; i++)
                {
                    int x = rng.Next(0, Width);
                    int y = rng.Next(0, Height);
                    if (x / (float)Width > maxFraction) continue;
                    Set(x, y, color);
                }
            }
        }
    }

    /// <summary>The whole visual palette in one place so the game reads as one set.</summary>
    public static class Palette
    {
        public static readonly Color32 Ink = new Color32(0x0B, 0x11, 0x1E, 0xFF);
        public static readonly Color32 White = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        public static readonly Color32 Dirt = new Color32(0x6B, 0x4F, 0x37, 0xFF);
        public static readonly Color32 DirtDark = new Color32(0x4E, 0x39, 0x27, 0xFF);
        public static readonly Color32 DirtLight = new Color32(0x87, 0x66, 0x47, 0xFF);
        public static readonly Color32 Grass = new Color32(0x43, 0xA8, 0x6B, 0xFF);
        public static readonly Color32 GrassLight = new Color32(0x62, 0xC9, 0x84, 0xFF);
        public static readonly Color32 Stone = new Color32(0x55, 0x5F, 0x6E, 0xFF);
        public static readonly Color32 StoneDark = new Color32(0x3A, 0x43, 0x50, 0xFF);
        public static readonly Color32 StoneLight = new Color32(0x74, 0x80, 0x92, 0xFF);
        public static readonly Color32 Wood = new Color32(0x8A, 0x63, 0x3F, 0xFF);
        public static readonly Color32 WoodLight = new Color32(0xA8, 0x7C, 0x4F, 0xFF);
        public static readonly Color32 WoodDark = new Color32(0x5C, 0x40, 0x28, 0xFF);
        public static readonly Color32 Spike = new Color32(0xF0, 0x6A, 0x5A, 0xFF);
        public static readonly Color32 SpikeDark = new Color32(0x9E, 0x36, 0x2C, 0xFF);
        public static readonly Color32 Cyan = new Color32(0x46, 0xE0, 0xFF, 0xFF);
        public static readonly Color32 CyanDark = new Color32(0x1F, 0x9C, 0xC6, 0xFF);
        public static readonly Color32 Patrol = new Color32(0xFF, 0x7A, 0x59, 0xFF);
        public static readonly Color32 PatrolDark = new Color32(0xB4, 0x45, 0x2C, 0xFF);
        public static readonly Color32 PatrolLight = new Color32(0xFF, 0xA9, 0x8A, 0xFF);
        public static readonly Color32 Chaser = new Color32(0xC0, 0x5C, 0xFF, 0xFF);
        public static readonly Color32 ChaserDark = new Color32(0x7B, 0x2C, 0xB8, 0xFF);
        public static readonly Color32 Purple = new Color32(0x8B, 0x5C, 0xFF, 0xFF);
        public static readonly Color32 PurpleDark = new Color32(0x4B, 0x2E, 0x9E, 0xFF);
        public static readonly Color32 Gold = new Color32(0xE8, 0xB4, 0x3C, 0xFF);
        public static readonly Color32 DarkGold = new Color32(0xB4, 0x82, 0x1E, 0xFF);
        public static readonly Color32 GoldLight = new Color32(0xFF, 0xD7, 0x6B, 0xFF);
        public static readonly Color32 GoldShine = new Color32(0xFF, 0xF2, 0xC0, 0xFF);
        public static readonly Color32 Metal = new Color32(0xB9, 0xC4, 0xD4, 0xFF);
        public static readonly Color32 MetalDark = new Color32(0x75, 0x82, 0x94, 0xFF);
        public static readonly Color32 Background = new Color32(0x0D, 0x14, 0x24, 0xFF);
        public static readonly Color32 Panel = new Color32(0x12, 0x1C, 0x30, 0xEE);
        public static readonly Color32 Accent = new Color32(0x46, 0xE0, 0xFF, 0xFF);
        public static readonly Color32 Muted = new Color32(0x8C, 0x9B, 0xB4, 0xFF);
    }
}
