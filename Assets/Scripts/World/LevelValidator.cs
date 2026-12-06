using System.Collections.Generic;
using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// A cheap integrity check that runs every time a level loads. It catches the
    /// mistakes that are easy to make while editing the character map: a row of the
    /// wrong length, a missing spawn, an enemy placed in mid-air. Warnings, not
    /// crashes, so the level still opens and the mistake is visible.
    /// </summary>
    public sealed class LevelValidator
    {
        public readonly List<string> Issues = new List<string>();

        public bool Validate(LevelMap map)
        {
            Issues.Clear();
            if (map == null || map.Rows == null || map.Rows.Length == 0)
            {
                Issues.Add("level is empty");
                return false;
            }

            int width = map.Rows[0].Length;
            for (int y = 0; y < map.Rows.Length; y++)
            {
                if (map.Rows[y].Length != width)
                    Issues.Add("row " + y + " is " + map.Rows[y].Length + " characters, expected " + width);
            }

            int spawns = 0;
            int goals = 0;
            int checkpoints = 0;

            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    char c = map.At(x, y);
                    if (c == 'S') spawns++;
                    if (c == 'G') goals++;
                    if (c == 'K') checkpoints++;

                    bool needsGround = c == 'S' || c == 'G' || c == 'K' || c == 'P' || c == 'H';
                    if (!needsGround) continue;

                    char below = map.At(x, y + 1);
                    if (below != '#' && below != '=')
                        Issues.Add("'" + c + "' at column " + x + ", row " + y + " has no ground under it");
                }
            }

            if (spawns != 1) Issues.Add("expected exactly one spawn 'S', found " + spawns);
            if (goals != 1) Issues.Add("expected exactly one goal 'G', found " + goals);
            if (checkpoints > 1) Issues.Add("more than one checkpoint 'K' is not supported (" + checkpoints + ")");

            for (int i = 0; i < Issues.Count; i++)
            {
                Debug.LogWarning("[Skybound] " + map.Name + ": " + Issues[i]);
            }

            return Issues.Count == 0;
        }
    }
}
