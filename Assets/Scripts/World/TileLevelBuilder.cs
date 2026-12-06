using UnityEngine;
using UnityEngine.Tilemaps;

namespace Skybound
{
    /// <summary>
    /// Turns a LevelMap into the running level: a Tilemap for the terrain with one
    /// merged CompositeCollider2D, plus the props, coins, enemies and the moving
    /// platforms the map asks for.
    ///
    /// The tilemap is painted at load time, which keeps the repository free of
    /// binary scene data and makes a level a text diff.
    /// </summary>
    public sealed class TileLevelBuilder : MonoBehaviour
    {
        public LevelMap Map { get; private set; }
        public Vector2 SpawnPoint { get; private set; }
        public Vector2 CheckpointPoint { get; private set; }
        public Vector2 GoalPoint { get; private set; }
        public float KillY { get; private set; }
        public float MinX { get; private set; }
        public float MaxX { get; private set; }
        public float MinY { get; private set; }
        public float MaxY { get; private set; }
        public int CoinCount { get; private set; }

        Transform root;
        TilePalette palette;

        public void Build(LevelMap map)
        {
            Clear();
            Map = map;
            if (palette == null) palette = new TilePalette();

            KillY = map.KillY;
            MinX = 0f;
            MaxX = map.Width;
            MinY = 0f;
            MaxY = map.Height;
            CoinCount = 0;
            SpawnPoint = new Vector2(2.5f, map.Height - 2.5f);
            CheckpointPoint = SpawnPoint;
            GoalPoint = new Vector2(map.Width - 2.5f, map.Height - 2.5f);

            root = new GameObject("Level").transform;

            LevelValidator validator = new LevelValidator();
            validator.Validate(map);

            BuildTerrain(map);
            BuildScenery(map);
            BuildEntities(map);
        }

        public void Clear()
        {
            if (root != null) Destroy(root.gameObject);
            root = null;
        }

        // ------------------------------------------------------------------
        // Terrain
        // ------------------------------------------------------------------

        void BuildTerrain(LevelMap map)
        {
            GameObject gridObject = new GameObject("Grid");
            gridObject.transform.SetParent(root, false);
            Grid grid = gridObject.AddComponent<Grid>();
            grid.cellSize = new Vector3(1f, 1f, 0f);

            GameObject terrain = new GameObject("Terrain");
            terrain.transform.SetParent(gridObject.transform, false);

            Tilemap tilemap = terrain.AddComponent<Tilemap>();
            TilemapRenderer renderer = terrain.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = -5;

            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    char c = map.At(x, y);
                    if (c != '#' && c != '=') continue;
                    tilemap.SetTile(new Vector3Int(x, map.Height - 1 - y, 0), TileFor(map, x, y));
                }
            }
            tilemap.CompressBounds();

            Rigidbody2D body = terrain.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;

            TilemapCollider2D tileCollider = terrain.AddComponent<TilemapCollider2D>();
            CompositeCollider2D composite = terrain.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            composite.generationType = CompositeCollider2D.GenerationType.Synchronous;
            tileCollider.usedByComposite = true;
        }

        TileBase TileFor(LevelMap map, int x, int y)
        {
            if (map.At(x, y) == '=') return palette.Platform;

            bool openAbove = map.At(x, y - 1) != '#' && map.At(x, y - 1) != '=';
            if (openAbove) return palette.Grass;

            int depth = 0;
            for (int above = y - 1; above >= 0; above--)
            {
                char c = map.At(x, above);
                if (c != '#' && c != '=') break;
                depth++;
            }
            return depth <= 1 ? palette.Grass : (depth == 2 ? palette.Dirt : palette.Stone);
        }

        void BuildScenery(LevelMap map)
        {
            int hills = Mathf.CeilToInt(map.Width / 16f) + 1;
            for (int i = 0; i < hills; i++)
            {
                GameObject far = new GameObject("HillFar");
                far.transform.SetParent(root, false);
                far.transform.position = new Vector3(i * 16f + 3f, -1.6f, 2f);
                far.transform.localScale = new Vector3(1.7f, 1.1f, 1f);
                SpriteRenderer farRenderer = far.AddComponent<SpriteRenderer>();
                farRenderer.sprite = SpriteAtlas.Shared.BackdropFar;
                farRenderer.sortingOrder = -40;

                GameObject near = new GameObject("HillNear");
                near.transform.SetParent(root, false);
                near.transform.position = new Vector3(i * 16f + 11f, -2.2f, 2f);
                near.transform.localScale = new Vector3(2.1f, 1.4f, 1f);
                SpriteRenderer nearRenderer = near.AddComponent<SpriteRenderer>();
                nearRenderer.sprite = SpriteAtlas.Shared.BackdropNear;
                nearRenderer.sortingOrder = -35;
            }
        }

        // ------------------------------------------------------------------
        // Entities
        // ------------------------------------------------------------------

        void BuildEntities(LevelMap map)
        {
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    char c = map.At(x, y);
                    if (c == '.' || c == '#' || c == '=') continue;
                    Vector2 position = map.CellCenter(x, y);

                    switch (c)
                    {
                        case 'S':
                            SpawnPoint = position;
                            CheckpointPoint = position;
                            break;
                        case 'K':
                            CreateCheckpoint(position);
                            break;
                        case 'G':
                            GoalPoint = position;
                            CreateGoal(position);
                            break;
                        case 'C':
                            CreateCoin(position);
                            CoinCount++;
                            break;
                        case 'P':
                            CreatePatrol(position);
                            break;
                        case 'H':
                            CreateChaser(position);
                            break;
                        case 'M':
                            CreateMover(position);
                            break;
                        case '^':
                            CreateSpike(position);
                            break;
                    }
                }
            }
        }

        GameObject NewRoot(string name, Vector2 position)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = position;
            return go;
        }

        GameObject NewVisual(Transform parent, string spriteName, int order, float scale)
        {
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * scale;
            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteAtlas.Shared.Get(spriteName);
            renderer.sortingOrder = order;
            return visual;
        }

        void CreateCoin(Vector2 position)
        {
            GameObject go = NewRoot("Coin", position);
            NewVisual(go.transform, "coin2", 8, 0.62f);
            CircleCollider2D trigger = go.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.34f;
            go.AddComponent<Coin>();
        }

        void CreateSpike(Vector2 position)
        {
            GameObject go = NewRoot("Spikes", position);
            NewVisual(go.transform, "spike", 2, 1f);
            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.86f, 0.4f);
            trigger.offset = new Vector2(0f, -0.26f);
            go.AddComponent<Hazard>();
        }

        void CreateCheckpoint(Vector2 position)
        {
            GameObject go = NewRoot("Checkpoint", position);
            NewVisual(go.transform, "checkpoint_off", 4, 1f);
            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.5f, 1.5f);
            trigger.offset = new Vector2(0f, 0.25f);
            go.AddComponent<Checkpoint>();
        }

        void CreateGoal(Vector2 position)
        {
            GameObject go = NewRoot("Goal", position);
            NewVisual(go.transform, "flag0", 4, 1.05f);
            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.7f, 1.6f);
            trigger.offset = new Vector2(0.1f, 0.3f);
            go.AddComponent<GoalFlag>();
        }

        void CreatePatrol(Vector2 position)
        {
            EnemyBase enemy = CreateEnemy<PatrolEnemy>(position, "patrol0");
            enemy.Speed = Tuning.PatrolSpeed;
        }

        void CreateChaser(Vector2 position)
        {
            EnemyBase enemy = CreateEnemy<ChaseEnemy>(position, "chaser0");
            enemy.Speed = Tuning.ChaseSpeed;
        }

        T CreateEnemy<T>(Vector2 position, string spriteName) where T : EnemyBase
        {
            GameObject go = NewRoot("Enemy_" + typeof(T).Name, position);
            NewVisual(go.transform, spriteName, 6, 0.95f);

            Rigidbody2D body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;

            BoxCollider2D trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.82f, 0.82f);

            T enemy = go.AddComponent<T>();
            enemy.Origin = position;
            return enemy;
        }

        void CreateMover(Vector2 position)
        {
            GameObject go = NewRoot("MovingPlatform", position);
            go.transform.localScale = new Vector3(2.6f, 0.62f, 1f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteAtlas.Shared.Get("platform");
            renderer.sortingOrder = 3;

            Rigidbody2D body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.size = Vector2.one;

            MovingPlatform mover = go.AddComponent<MovingPlatform>();
            mover.Origin = position;
            mover.Travel = map.MoverTravel;
            mover.Speed = 1.1f;
            mover.Phase = Mathf.PI * 0.5f;
        }
    }
}
