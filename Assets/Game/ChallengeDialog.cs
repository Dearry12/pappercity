using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Before a level on Hard or Very Hard: the player picks one of three challenge cards, or two of four.
    // The choice is part of the fun, because some cards fit some magnets better.
    public sealed class ChallengeDialog : MonoBehaviour
    {
        private const float CardsTop = -350f;
        private const float Gap = 34f;
        private const float FrameSize = 44f;
        private const float CheckSize = 96f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 SmallCard = new Vector2(278f, 344f);
        private static readonly Vector2 BigCard = new Vector2(330f, 408f);
        private static readonly Color Waiting = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color Purple = new Color(0.42f, 0.27f, 0.72f);
        private static readonly Color Warning = new Color(0.8f, 0.24f, 0.2f);

        private readonly List<ChallengeCard> picked = new List<ChallengeCard>();
        private PaperUi ui;
        private SoundPlayer sounds;
        private List<ChallengeCard> offer;
        private GameObject[] marks;
        private GameObject[] checks;
        private int needed;
        private Text task;
        private PaperButton start;
        private Image startSheet;
        private Action<ChallengeSet> done;

        // seed: the same seed shows the same cards, so closing the sheet does not bring new ones.
        public static void Open(PaperUi ui, SoundPlayer sounds, LevelPlace place, Difficulty difficulty, int power, int seed, Action<ChallengeSet> onStart)
        {
            List<ChallengeCard> cards = ChallengeSet.Offer(DifficultyRules.CardsOffered(difficulty), seed);
            bool isSmall = cards.Count <= 3;
            Vector2 size = isSmall ? SmallCard : BigCard;
            int columns = isSmall ? 3 : 2;
            int rows = (cards.Count + columns - 1) / columns;
            float cardsHeight = rows * (size.y + Gap);
            Dialog dialog = ui.OpenDialog(place.Name + "  " + DifficultyText.Title(difficulty), new Vector2(980f, 690f + cardsHeight));
            var screen = dialog.Sheet.gameObject.AddComponent<ChallengeDialog>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.offer = cards;
            screen.needed = DifficultyRules.CardsToPick(difficulty);
            screen.done = onStart;
            screen.marks = new GameObject[cards.Count];
            screen.checks = new GameObject[cards.Count];
            for (int i = 0; i < cards.Count; i++)
            {
                var spot = new Vector2((i % columns - (columns - 1) * 0.5f) * (size.x + Gap), CardsTop - size.y * 0.5f + 50f - i / columns * (size.y + Gap));
                screen.AddCard(dialog.Sheet, i, spot, size);
            }
            screen.AddFoot(dialog, CardsTop + 50f - cardsHeight, DifficultyText.PowerAdvice(difficulty, place.WorldIndex, power), power);
            screen.Refresh();
        }

        private void AddCard(RectTransform sheet, int index, Vector2 spot, Vector2 size)
        {
            GameArt art = ui.Art;
            ChallengeCard card = offer[index];
            float scale = size.x / SmallCard.x;
            Image frame = ui.Picture(sheet, art.yellow, TopCenter, spot, size + Vector2.one * FrameSize);
            var button = (RectTransform)ui.Button(sheet, art.challenges[(int)card], "", null, TopCenter, spot, size, () => Pick(card)).transform;
            ui.Label(button, DifficultyText.Title(card), Mathf.RoundToInt(42 * scale), Center, new Vector2(0f, -44f) * scale, new Vector2(270f, 60f) * scale, Color.white);
            ui.Label(button, DifficultyText.Description(card), Mathf.RoundToInt(30 * scale), Center, new Vector2(0f, -110f) * scale, new Vector2(240f, 90f) * scale, Color.white).lineSpacing = 0.9f;
            marks[index] = frame.gameObject;
            checks[index] = ui.Picture(button, art.roundPaper, Vector2.one, Vector2.one * -30f, Vector2.one * CheckSize).gameObject;
            ui.Picture((RectTransform)checks[index].transform, art.iconCheck, Center, Vector2.zero, Vector2.one * CheckSize * 0.62f);
        }

        private void AddFoot(Dialog dialog, float top, string advice, int power)
        {
            GameArt art = ui.Art;
            RectTransform sheet = dialog.Sheet;
            task = ui.Label(sheet, "", 50, TopCenter, new Vector2(0f, -226f), new Vector2(860f, 70f), Purple);
            bool isStrong = advice.Length == 0;
            ui.Picture(sheet, art.magnet.strain, TopCenter, new Vector2(-370f, top - 66f), Vector2.one * 96f);
            ui.Label(sheet, isStrong ? "Magnet power " + power + " is strong enough." : advice, 42, TopCenter, new Vector2(50f, top - 66f), new Vector2(740f, 70f), isStrong ? PaperUi.Ink : Warning);
            start = ui.Button(sheet, art.yellow, "Start", art.iconPlay, TopCenter, new Vector2(0f, top - 206f), new Vector2(620f, 150f), Finish);
            startSheet = start.GetComponent<Image>();
            ui.Button(sheet, art.roundYellow, "", art.iconClose, Vector2.one, new Vector2(-40f, -40f), Vector2.one * 130f, dialog.Close);
        }

        private void Finish()
        {
            if (picked.Count == needed) done(new ChallengeSet(picked));
        }

        // One card too many puts back the one that was picked first.
        private void Pick(ChallengeCard card)
        {
            sounds.Play(SoundId.Sticker);
            if (!picked.Remove(card))
            {
                picked.Add(card);
                if (picked.Count > needed) picked.RemoveAt(0);
            }
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < offer.Count; i++)
            {
                bool isPicked = picked.Contains(offer[i]);
                marks[i].SetActive(isPicked);
                checks[i].SetActive(isPicked);
            }
            int left = needed - picked.Count;
            task.text = Words.Of(left == 0 ? "Ready!" : "Pick " + left + (picked.Count > 0 ? " more card" : " challenge card") + (left > 1 ? "s" : ""));
            startSheet.color = left == 0 ? Color.white : Waiting;
            if (left == 0) start.Nudge();
        }
    }
}
