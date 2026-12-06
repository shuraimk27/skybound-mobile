using UnityEngine;

namespace Skybound
{
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        Respawning,
        Cleared,
        GameOver,
        Victory
    }

    /// <summary>
    /// The game's state machine: menu, playing, paused, respawning, level cleared,
    /// game over and victory. It owns score, lives, the checkpoint and the save
    /// file, and it is the only object that starts or stops the player.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        public AudioManager Audio;
        public TileLevelBuilder Builder;
        public HudView Hud;
        public PlayerController2D Player;
        public CameraFollow Rig;
        public ParticleFx Fx;
        public ScreenShake Shake;
        public InputRouter Input;
        public PerfMonitor Perf;

        public GameState State { get; private set; }
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public int Coins { get; private set; }
        public int CurrentLevel { get; private set; }
        public int BestScore { get; private set; }
        public int UnlockedLevel { get; private set; }
        public int TotalCoinsThisLevel { get; private set; }

        const string KeyBest = "skybound.best";
        const string KeyUnlocked = "skybound.unlocked";
        const string KeyMusic = "skybound.music";
        const string KeySfx = "skybound.sfx";

        float timer;
        Vector2 respawnPoint;

        public LevelMap CurrentMap
        {
            get { return Builder != null ? Builder.Map : null; }
        }

        public void Init()
        {
            Instance = this;
            Load();
            State = GameState.Menu;
            Time.timeScale = 1f;
        }

        // ------------------------------------------------------------------
        // Flow
        // ------------------------------------------------------------------

        public void StartNewGame()
        {
            StartRunAt(0);
        }

        /// <summary>Start a fresh run at a level the save file has unlocked.</summary>
        public void StartRunAt(int index)
        {
            Score = 0;
            Lives = Tuning.StartingLives;
            StartLevel(index);
        }

        public void StartLevel(int index)
        {
            CurrentLevel = Mathf.Clamp(index, 0, LevelMaps.Count - 1);
            LevelMap map = LevelMaps.Get(CurrentLevel);

            Builder.Build(map);
            respawnPoint = Builder.CheckpointPoint;
            TotalCoinsThisLevel = Builder.CoinCount;
            Coins = 0;

            Player.SetKillY(map.KillY);
            Player.Teleport(respawnPoint + new Vector2(0f, 0.06f));
            Player.SetControl(true);

            Rig.SetBounds(0f, map.Width, 0f, map.Height);
            Rig.Follow(Player.transform);

            Camera view = Rig.GetComponent<Camera>();
            if (view != null) view.backgroundColor = map.Background;

            State = GameState.Playing;
            Time.timeScale = 1f;
            Audio.PlayMusic();
        }

        public void RestartLevel()
        {
            StartLevel(CurrentLevel);
        }

        public void GoToMenu()
        {
            State = GameState.Menu;
            Time.timeScale = 1f;
            Player.SetControl(false);
            Builder.Clear();
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                State = GameState.Paused;
                Time.timeScale = 0f;
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Playing;
                Time.timeScale = 1f;
            }
        }

        public void Quit()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ------------------------------------------------------------------
        // Events from the world
        // ------------------------------------------------------------------

        public void CollectCoin(Vector2 position)
        {
            Score += Tuning.CoinScore;
            Coins++;
            Fx.CoinBurst(position);
            Audio.Play(Sfx.Coin);
        }

        public void ActivateCheckpoint(Vector2 position)
        {
            respawnPoint = position;
            Fx.Burst(position + Vector2.up * 0.4f, Palette.GrassLight, 12, 1.5f, 4.5f, 0.5f, 0.25f, 12f);
            Audio.Play(Sfx.Checkpoint);
        }

        public void ReachGoal()
        {
            if (State != GameState.Playing) return;

            Score += 50;
            State = GameState.Cleared;
            timer = Tuning.LevelClearDelay;
            Player.SetControl(false);
            Player.Bounce();
            Audio.Play(Sfx.Win);
            Fx.Burst(Player.transform.position, Palette.GoldLight, 24, 2f, 7f, 0.8f, 0.3f, 14f);

            UnlockedLevel = Mathf.Max(UnlockedLevel, CurrentLevel + 1);
            SaveBest();
        }

        public void OnPlayerHurt(Vector2 position)
        {
            if (State != GameState.Playing) return;

            Lives--;
            Fx.DeathBurst(position);
            Shake.Shake(0.35f, 0.28f);
            Audio.Play(Sfx.Hurt);

            if (Lives <= 0) GameOver();
            else BeginRespawn();
        }

        public void OnPlayerDeath(Vector2 position)
        {
            if (State != GameState.Playing) return;

            Lives--;
            Fx.DeathBurst(position);
            Shake.Shake(0.4f, 0.34f);
            Audio.Play(Sfx.Death);

            if (Lives <= 0) GameOver();
            else BeginRespawn();
        }

        public void OnEnemyDefeated(Vector2 position)
        {
            Score += Tuning.StompScore;
            Fx.EnemyBurst(position);
            Audio.Play(Sfx.EnemyDefeat);
        }

        public void PlayJump(Vector2 position)
        {
            Audio.Play(Sfx.Jump, 0.8f);
            Fx.JumpPuff(position);
        }

        public void PlayAlert(Vector2 position)
        {
            Audio.Play(Sfx.Alert, 0.6f);
        }

        public void OnPlayerLanded(Vector2 position)
        {
            Audio.Play(Sfx.Land, 0.7f);
            Fx.LandDust(position);
            Shake.Shake(0.08f, 0.1f);
        }

        void BeginRespawn()
        {
            State = GameState.Respawning;
            timer = Tuning.RespawnDelay;
            Player.SetControl(false);
        }

        void GameOver()
        {
            State = GameState.GameOver;
            Player.SetControl(false);
            SaveBest();
        }

        // ------------------------------------------------------------------
        // Loop
        // ------------------------------------------------------------------

        void Update()
        {
            if (Input == null) return;
            float dt = Time.unscaledDeltaTime;

            if (Input.PerfDown && Perf != null) Perf.ShowOverlay = !Perf.ShowOverlay;

            switch (State)
            {
                case GameState.Menu:
                    if (Input.ConfirmDown) StartNewGame();
                    break;

                case GameState.Playing:
                    if (Input.PauseDown) TogglePause();
                    else if (Input.RestartDown) RestartLevel();
                    break;

                case GameState.Paused:
                    if (Input.PauseDown) TogglePause();
                    break;

                case GameState.Respawning:
                    timer -= dt;
                    if (timer <= 0f)
                    {
                        Player.Teleport(respawnPoint + new Vector2(0f, 0.06f));
                        Player.SetControl(true);
                        State = GameState.Playing;
                    }
                    break;

                case GameState.Cleared:
                    timer -= dt;
                    if (timer <= 0f)
                    {
                        if (CurrentLevel + 1 < LevelMaps.Count) StartLevel(CurrentLevel + 1);
                        else
                        {
                            State = GameState.Victory;
                            SaveBest();
                        }
                    }
                    break;

                case GameState.GameOver:
                    if (Input.ConfirmDown) RestartLevel();
                    break;

                case GameState.Victory:
                    if (Input.ConfirmDown) GoToMenu();
                    break;
            }
        }

        // ------------------------------------------------------------------
        // Save file
        // ------------------------------------------------------------------

        void Load()
        {
            BestScore = PlayerPrefs.GetInt(KeyBest, 0);
            UnlockedLevel = PlayerPrefs.GetInt(KeyUnlocked, 0);
            Audio.SetMusicVolume(PlayerPrefs.GetFloat(KeyMusic, 0.45f));
            Audio.SetSfxVolume(PlayerPrefs.GetFloat(KeySfx, 0.85f));
        }

        public void SaveBest()
        {
            if (Score > BestScore) BestScore = Score;
            PlayerPrefs.SetInt(KeyBest, BestScore);
            PlayerPrefs.SetInt(KeyUnlocked, UnlockedLevel);
            PlayerPrefs.Save();
        }

        public void SaveSettings()
        {
            PlayerPrefs.SetFloat(KeyMusic, Audio.MusicVolume);
            PlayerPrefs.SetFloat(KeySfx, Audio.SfxVolume);
            PlayerPrefs.Save();
        }
    }
}
