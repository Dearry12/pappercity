using System;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The pause sheet: resume, restart, back to the map, and the sound and music switches.
    public static class PauseScreen
    {
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 ButtonSize = new Vector2(600f, 150f);

        public static Dialog Open(PaperUi ui, SoundPlayer sounds, Action onResume)
        {
            GameArt art = ui.Art;
            Dialog dialog = ui.OpenDialog("Paused", new Vector2(820f, 1080f));
            ui.Button(dialog.Sheet, art.yellow, "Resume", art.iconPlay, Center, new Vector2(0f, 230f), ButtonSize, onResume);
            ui.Button(dialog.Sheet, art.blue, "Restart", art.iconRestart, Center, new Vector2(0f, 60f), ButtonSize, GameSession.StartRound);
            ui.Button(dialog.Sheet, art.green, "Map", art.iconMap, Center, new Vector2(0f, -110f), ButtonSize, GameSession.OpenMap);
            SettingsRow.Add(ui, dialog.Sheet, sounds, -340f);
            return dialog;
        }
    }
}
