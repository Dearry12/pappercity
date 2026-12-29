using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Two round buttons that switch the sound and the music on and off.
    public static class SettingsRow
    {
        private const float ButtonSize = 170f;
        private const float Spread = 120f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        public static void Add(PaperUi ui, RectTransform sheet, SoundPlayer sounds, float y)
        {
            GameArt art = ui.Art;
            Image sound = null;
            Image music = null;

            void Refresh()
            {
                sound.sprite = GameSettings.IsSoundOn ? art.iconSoundOn : art.iconSoundOff;
                music.sprite = GameSettings.IsMusicOn ? art.iconMusicOn : art.iconMusicOff;
            }

            sound = AddButton(ui, sheet, new Vector2(-Spread, y), () =>
            {
                GameSettings.IsSoundOn = !GameSettings.IsSoundOn;
                Refresh();
            });
            music = AddButton(ui, sheet, new Vector2(Spread, y), () =>
            {
                GameSettings.IsMusicOn = !GameSettings.IsMusicOn;
                sounds.RefreshMusic();
                Refresh();
            });
            Refresh();
        }

        private static Image AddButton(PaperUi ui, RectTransform sheet, Vector2 position, System.Action onClick)
        {
            PaperButton button = ui.Button(sheet, ui.Art.roundYellow, "", ui.Art.iconSoundOn, Center, position, Vector2.one * ButtonSize, onClick);
            return button.transform.GetChild(0).GetComponent<Image>();
        }
    }
}
