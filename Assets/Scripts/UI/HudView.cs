using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// The whole interface, drawn with IMGUI: title screen, level select, the in-game
    /// HUD, the pause menu with its two volume sliders, the game-over and victory
    /// panels, and the on-screen touch controls.
    ///
    /// IMGUI keeps the project free of a Canvas prefab, a font import and UI wiring;
    /// the layout is built from the safe area and one scale factor, so it is the same
    /// physical size on a phone and a tablet.
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        const float DesignHeight = 540f;

        GameManager game;
        InputRouter input;
        TouchControls touch;

        Texture2D white;
        Texture2D circle;
        GUIStyle titleStyle;
        GUIStyle headingStyle;
        GUIStyle bodyStyle;
        GUIStyle smallStyle;
        GUIStyle buttonStyle;
        GUIStyle centerStyle;
        GUIStyle rightStyle;
        GUIStyle jumpStyle;
        float styleScale = -1f;
        bool showLevels;

        string levelLine = "";
        LevelMap levelLineMap;
        string scoreLine = "";
        int scoreLineScore = -1;
        int scoreLineCoins = -1;
        int scoreLineTotal = -1;
        string bestLine = "";
        int bestLineValue = -1;

        public void Init(GameManager manager, InputRouter router, TouchControls controls)
        {
            game = manager;
            input = router;
            touch = controls;
            white = SolidTexture(Color.white);
            circle = CircleTexture(64);
        }

        void OnDestroy()
        {
            if (white != null) Destroy(white);
            if (circle != null) Destroy(circle);
        }

        static Texture2D SolidTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }

        static Texture2D CircleTexture(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float radius = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - radius;
                    float dy = y + 0.5f - radius;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((radius - distance) / 2f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            texture.Apply();
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }

        void BuildStyles(float scale)
        {
            styleScale = scale;
            titleStyle = TextStyle(Mathf.RoundToInt(76f * scale), TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            headingStyle = TextStyle(Mathf.RoundToInt(34f * scale), TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            bodyStyle = TextStyle(Mathf.RoundToInt(22f * scale), TextAnchor.MiddleCenter, Palette.Muted, FontStyle.Normal);
            smallStyle = TextStyle(Mathf.RoundToInt(18f * scale), TextAnchor.MiddleLeft, Palette.Muted, FontStyle.Normal);
            buttonStyle = TextStyle(Mathf.RoundToInt(26f * scale), TextAnchor.MiddleCenter, Palette.Ink, FontStyle.Bold);
            centerStyle = TextStyle(Mathf.RoundToInt(24f * scale), TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            rightStyle = TextStyle(Mathf.RoundToInt(18f * scale), TextAnchor.MiddleRight, Palette.Muted, FontStyle.Normal);
            jumpStyle = TextStyle(Mathf.RoundToInt(22f * scale), TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
        }

        static GUIStyle TextStyle(int size, TextAnchor anchor, Color color, FontStyle style)
        {
            GUIStyle guiStyle = new GUIStyle(GUI.skin.label);
            guiStyle.fontSize = Mathf.Max(10, size);
            guiStyle.alignment = anchor;
            guiStyle.normal.textColor = color;
            guiStyle.fontStyle = style;
            guiStyle.wordWrap = false;
            guiStyle.richText = false;
            return guiStyle;
        }

        // ------------------------------------------------------------------
        // Drawing helpers
        // ------------------------------------------------------------------

        void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, white);
            GUI.color = previous;
        }

        void Circle(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, circle);
            GUI.color = previous;
        }

        Rect Box(Rect safe, float scale, float x, float y, float width, float height)
        {
            return new Rect(safe.x + x * scale, safe.y + y * scale, width * scale, height * scale);
        }

        Rect FromRight(Rect safe, float scale, float right, float y, float width, float height)
        {
            return new Rect(safe.x + safe.width - (right + width) * scale, safe.y + y * scale, width * scale, height * scale);
        }

        Rect FromBottom(Rect safe, float scale, float x, float bottom, float width, float height)
        {
            return new Rect(safe.x + x * scale, safe.y + safe.height - (bottom + height) * scale, width * scale, height * scale);
        }

        bool Button(Rect rect, string label)
        {
            bool hover = rect.Contains(Event.current.mousePosition);
            Fill(rect, hover ? Palette.Accent : new Color(0.16f, 0.21f, 0.3f, 0.95f));
            bool clicked = GUI.Button(rect, GUIContent.none, GUIStyle.none);
            GUIStyle style = buttonStyle;
            style.normal.textColor = hover ? Palette.Ink : Color.white;
            GUI.Label(rect, label, style);
            return clicked;
        }

        // ------------------------------------------------------------------
        // OnGUI
        // ------------------------------------------------------------------

        void OnGUI()
        {
            if (game == null) return;

            Rect safe = SafeArea.Gui;
            float scale = safe.height / DesignHeight;
            if (Mathf.Abs(scale - styleScale) > 0.005f) BuildStyles(scale);

            switch (game.State)
            {
                case GameState.Menu:
                    DrawMenu(safe, scale);
                    break;
                case GameState.Playing:
                case GameState.Respawning:
                case GameState.Cleared:
                    DrawHud(safe, scale);
                    DrawTouch(safe, scale);
                    break;
                case GameState.Paused:
                    DrawHud(safe, scale);
                    DrawPause(safe, scale);
                    break;
                case GameState.GameOver:
                    DrawHud(safe, scale);
                    DrawGameOver(safe, scale);
                    break;
                case GameState.Victory:
                    DrawVictory(safe, scale);
                    break;
            }

            if (game.Perf != null && game.Perf.ShowOverlay && game.State != GameState.Menu)
            {
                Rect band = Box(safe, scale, 24f, 24f, 420f, 28f);
                Fill(band, new Color(0f, 0f, 0f, 0.45f));
                GUI.Label(band, game.Perf.Overlay(), smallStyle);
            }
        }

        // ------------------------------------------------------------------
        // Title screen
        // ------------------------------------------------------------------

        void DrawMenu(Rect safe, float scale)
        {
            Fill(new Rect(safe.x, safe.y, safe.width, safe.height), new Color(0.05f, 0.07f, 0.12f, 0.96f));

            float centerX = safe.width / scale * 0.5f;

            Rect title = Box(safe, scale, centerX - 300f, 78f, 600f, 100f);
            GUI.Label(title, "SKYBOUND", titleStyle);

            Rect subtitle = Box(safe, scale, centerX - 320f, 168f, 640f, 34f);
            GUI.Label(subtitle, "Mobile Release Candidate  •  Week 3", bodyStyle);

            if (!showLevels)
            {
                Rect play = Box(safe, scale, centerX - 150f, 250f, 300f, 62f);
                if (Button(play, "PLAY")) game.StartNewGame();

                if (game.UnlockedLevel > 0)
                {
                    Rect levels = Box(safe, scale, centerX - 150f, 326f, 300f, 54f);
                    if (Button(levels, "LEVEL SELECT")) showLevels = true;
                }

                Rect quit = Box(safe, scale, centerX - 150f, 394f, 300f, 46f);
                if (Button(quit, "QUIT")) game.Quit();

                if (bestLineValue != game.BestScore)
                {
                    bestLineValue = game.BestScore;
                    bestLine = "Best score " + bestLineValue;
                }
                Rect best = Box(safe, scale, centerX - 260f, 458f, 520f, 30f);
                GUI.Label(best, bestLine, bodyStyle);
            }
            else
            {
                Rect heading = Box(safe, scale, centerX - 260f, 236f, 520f, 40f);
                GUI.Label(heading, "CHOOSE A LEVEL", headingStyle);

                for (int i = 0; i < LevelMaps.Count; i++)
                {
                    bool unlocked = i <= game.UnlockedLevel;
                    Rect row = Box(safe, scale, centerX - 190f, 296f + i * 62f, 380f, 50f);
                    string label = (i + 1) + ".  " + LevelMaps.Get(i).Name + (unlocked ? "" : "  (locked)");
                    if (Button(row, label) && unlocked)
                    {
                        showLevels = false;
                        game.StartRunAt(i);
                    }
                }

                Rect back = Box(safe, scale, centerX - 90f, 440f, 180f, 42f);
                if (Button(back, "BACK")) showLevels = false;
            }

            Rect hint = FromBottom(safe, scale, 0f, 22f, centerX * 2f, 26f);
            GUI.Label(hint, "Drag the left side to move  •  tap or swipe up on the right to jump", smallStyle);
        }

        // ------------------------------------------------------------------
        // In-game HUD
        // ------------------------------------------------------------------

        void DrawHud(Rect safe, float scale)
        {
            LevelMap map = game.CurrentMap;
            if (map == null) return;

            if (levelLineMap != map)
            {
                levelLineMap = map;
                levelLine = map.Name + "   " + map.Subtitle;
            }
            if (scoreLineScore != game.Score || scoreLineCoins != game.Coins || scoreLineTotal != game.TotalCoinsThisLevel)
            {
                scoreLineScore = game.Score;
                scoreLineCoins = game.Coins;
                scoreLineTotal = game.TotalCoinsThisLevel;
                scoreLine = "SCORE " + scoreLineScore + "   COINS " + scoreLineCoins + "/" + scoreLineTotal;
            }

            Rect name = Box(safe, scale, 24f, 60f, 460f, 30f);
            GUI.Label(name, levelLine, smallStyle);

            Rect coins = FromRight(safe, scale, 24f, 24f, 380f, 30f);
            GUI.Label(coins, scoreLine, rightStyle);

            // Lives: one pip per remaining life.
            for (int i = 0; i < Tuning.StartingLives; i++)
            {
                Rect pip = Box(safe, scale, 24f + i * 26f, 96f, 18f, 18f);
                Circle(pip, i < game.Lives ? Palette.Cyan : new Color(1f, 1f, 1f, 0.15f));
            }

            bool touchPause = touch != null && touch.Available;
            if (!touchPause && (game.State == GameState.Playing || game.State == GameState.Paused))
            {
                if (Button(FromRight(safe, scale, 24f, 60f, 54f, 54f), "II")) game.TogglePause();
            }

            if (game.State == GameState.Cleared)
            {
                Rect banner = Box(safe, scale, safe.width / scale * 0.5f - 190f, 210f, 380f, 80f);
                Fill(banner, new Color(0.08f, 0.12f, 0.2f, 0.9f));
                GUI.Label(banner, "LEVEL CLEAR", headingStyle);
            }
        }

        Rect ScreenToGuiRect(Rect screenRect)
        {
            return new Rect(screenRect.x, Screen.height - screenRect.y - screenRect.height, screenRect.width, screenRect.height);
        }

        void DrawTouch(Rect safe, float scale)
        {
            if (touch == null || !touch.Available) return;

            // Thumb-stick.
            Vector2 origin = SafeArea.TouchToGui(touch.StickOrigin);
            float radius = 96f * scale;
            float knobRadius = 34f * scale;
            float alpha = touch.StickVisible ? 0.22f : 0.12f;
            Circle(new Rect(origin.x - radius, origin.y - radius, radius * 2f, radius * 2f), new Color(1f, 1f, 1f, alpha));
            Vector2 knob = SafeArea.TouchToGui(touch.StickKnob);
            Circle(new Rect(knob.x - knobRadius, knob.y - knobRadius, knobRadius * 2f, knobRadius * 2f), new Color(0.27f, 0.88f, 1f, touch.StickVisible ? 0.7f : 0.35f));

            // Jump button.
            Rect jump = ScreenToGuiRect(touch.JumpRect);
            Circle(jump, new Color(0.27f, 0.88f, 1f, touch.JumpTouching ? 0.55f : 0.28f));
            GUI.Label(jump, "JUMP", jumpStyle);

            // Pause button.
            Rect pause = ScreenToGuiRect(touch.PauseRect);
            Circle(pause, new Color(1f, 1f, 1f, 0.18f));
            GUI.Label(pause, "II", centerStyle);
        }

        // ------------------------------------------------------------------
        // Pause
        // ------------------------------------------------------------------

        void DrawPause(Rect safe, float scale)
        {
            Fill(new Rect(safe.x, safe.y, safe.width, safe.height), new Color(0f, 0f, 0f, 0.55f));
            float centerX = safe.width / scale * 0.5f;

            Rect panel = Box(safe, scale, centerX - 210f, 96f, 420f, 360f);
            Fill(panel, new Color(0.07f, 0.1f, 0.16f, 0.97f));

            Rect heading = Box(safe, scale, centerX - 200f, 120f, 400f, 46f);
            GUI.Label(heading, "PAUSED", headingStyle);

            if (Button(Box(safe, scale, centerX - 150f, 186f, 300f, 52f), "RESUME")) game.TogglePause();
            if (Button(Box(safe, scale, centerX - 150f, 250f, 300f, 46f), "RESTART LEVEL")) game.RestartLevel();
            if (Button(Box(safe, scale, centerX - 150f, 306f, 300f, 46f), "MAIN MENU")) game.GoToMenu();

            GUI.Label(Box(safe, scale, centerX - 170f, 372f, 90f, 26f), "MUSIC", smallStyle);
            float music = GUI.HorizontalSlider(Box(safe, scale, centerX - 60f, 380f, 230f, 20f), game.Audio.MusicVolume, 0f, 1f);
            if (!Mathf.Approximately(music, game.Audio.MusicVolume))
            {
                game.Audio.SetMusicVolume(music);
                game.SaveSettings();
            }

            GUI.Label(Box(safe, scale, centerX - 170f, 410f, 90f, 26f), "SOUND", smallStyle);
            float sfx = GUI.HorizontalSlider(Box(safe, scale, centerX - 60f, 418f, 230f, 20f), game.Audio.SfxVolume, 0f, 1f);
            if (!Mathf.Approximately(sfx, game.Audio.SfxVolume))
            {
                game.Audio.SetSfxVolume(sfx);
                game.SaveSettings();
            }
        }

        // ------------------------------------------------------------------
        // End states
        // ------------------------------------------------------------------

        void DrawGameOver(Rect safe, float scale)
        {
            Fill(new Rect(safe.x, safe.y, safe.width, safe.height), new Color(0.03f, 0.03f, 0.06f, 0.7f));
            float centerX = safe.width / scale * 0.5f;

            Rect heading = Box(safe, scale, centerX - 300f, 190f, 600f, 60f);
            GUI.Label(heading, "OUT OF LIVES", headingStyle);

            Rect score = Box(safe, scale, centerX - 300f, 258f, 600f, 34f);
            GUI.Label(score, "Score " + game.Score + "     Best " + game.BestScore, bodyStyle);

            if (Button(Box(safe, scale, centerX - 150f, 320f, 300f, 56f), "TRY AGAIN")) game.RestartLevel();
            if (Button(Box(safe, scale, centerX - 150f, 388f, 300f, 46f), "MAIN MENU")) game.GoToMenu();
        }

        void DrawVictory(Rect safe, float scale)
        {
            Fill(new Rect(safe.x, safe.y, safe.width, safe.height), new Color(0.04f, 0.07f, 0.12f, 0.95f));
            float centerX = safe.width / scale * 0.5f;

            Rect title = Box(safe, scale, centerX - 320f, 130f, 640f, 80f);
            GUI.Label(title, "SKYBOUND COMPLETE", titleStyle);

            Rect score = Box(safe, scale, centerX - 320f, 222f, 640f, 34f);
            GUI.Label(score, "Final score " + game.Score + "     Best " + game.BestScore, bodyStyle);

            if (Button(Box(safe, scale, centerX - 160f, 288f, 320f, 56f), "PLAY AGAIN")) game.StartNewGame();
            if (Button(Box(safe, scale, centerX - 160f, 356f, 320f, 46f), "MAIN MENU")) game.GoToMenu();
        }
    }
}
