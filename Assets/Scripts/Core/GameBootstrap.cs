using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Builds the running game from an empty scene and wires the systems together:
    /// camera, audio, particles, input, the level builder, the HUD and the manager.
    /// It also starts itself when you press Play in an empty scene, so the project
    /// cannot be broken by a missing scene setup.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            if (FindFirstObjectByType<GameBootstrap>() != null) return;
            GameObject game = new GameObject("Game");
            game.AddComponent<GameBootstrap>();
        }

        void Start()
        {
            Physics2D.queriesHitTriggers = false;
            Physics2D.gravity = new Vector2(0f, -9.81f);

            Camera camera = EnsureCamera();
            ScreenShake shake = camera.gameObject.AddComponent<ScreenShake>();
            CameraFollow follow = camera.gameObject.GetComponent<CameraFollow>();
            if (follow == null) follow = camera.gameObject.AddComponent<CameraFollow>();
            follow.Shake = shake;

            GameObject audioObject = new GameObject("Audio");
            AudioManager audio = audioObject.AddComponent<AudioManager>();

            GameObject fxObject = new GameObject("Particles");
            ParticleFx fx = fxObject.AddComponent<ParticleFx>();

            GameObject perfObject = new GameObject("Performance");
            PerfMonitor perf = perfObject.AddComponent<PerfMonitor>();

            GameObject inputObject = new GameObject("Input");
            InputRouter router = inputObject.AddComponent<InputRouter>();
            TouchControls touch = inputObject.AddComponent<TouchControls>();
            router.Touch = touch;

            PlayerController2D player = CreatePlayer();
            player.Input = router;

            TileLevelBuilder builder = new GameObject("LevelBuilder").AddComponent<TileLevelBuilder>();
            HudView hud = new GameObject("Hud").AddComponent<HudView>();

            GameManager manager = gameObject.AddComponent<GameManager>();
            manager.Audio = audio;
            manager.Builder = builder;
            manager.Hud = hud;
            manager.Player = player;
            manager.Rig = follow;
            manager.Fx = fx;
            manager.Shake = shake;
            manager.Input = router;
            manager.Perf = perf;

            hud.Init(manager, router, touch);
            manager.Init();
        }

        static Camera EnsureCamera()
        {
            Camera camera = Camera.main;

            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.orthographic = true;
            camera.orthographicSize = Tuning.CameraSize;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Background;

            if (camera.GetComponent<AudioListener>() == null)
                camera.gameObject.AddComponent<AudioListener>();

            return camera;
        }

        static PlayerController2D CreatePlayer()
        {
            GameObject go = new GameObject("Player");

            Rigidbody2D body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = Tuning.GravityScale;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.72f, 0.9f);

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteAtlas.Shared.Get("hero_idle");
            renderer.sortingOrder = 10;

            PlayerAnimator animator = visual.AddComponent<PlayerAnimator>();

            PlayerController2D player = go.AddComponent<PlayerController2D>();
            player.Animator = animator;
            return player;
        }
    }
}
