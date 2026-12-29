using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The townsfolk put metal things on the roofs. There is a limit, so used ammo has to be picked up again.
    public sealed class AmmoSupply : MonoBehaviour
    {
        private const float HopSpeed = 2.5f * PlayArea.Scale;

        private readonly List<ItemDefinition> items = new List<ItemDefinition>();

        private RoundController round;
        private GameTuning tuning;
        private DropPlanner planner;
        private bool isStocked;

        public void Setup(LevelDefinition level, RoundController owner, GameTuning gameTuning)
        {
            round = owner;
            tuning = gameTuning;
            var entries = new List<DropEntry>();
            foreach (LevelDrop drop in level.drops)
            {
                if (drop.item.IsHostile) continue;
                items.Add(drop.item);
                entries.Add(drop.ToEntry());
            }
            var pace = new DropPace(tuning.supplyInterval, tuning.supplyInterval, tuning.maxAmmo);
            planner = new DropPlanner(entries, pace, tuning.PickSeed());
        }

        public void Tick(float deltaTime, RoundState state, int ammoInPlay)
        {
            if (!isStocked)
            {
                isStocked = true;
                for (int i = 0; i < tuning.startAmmo; i++) TryPlace(tuning.supplyInterval, state, i);
                return;
            }
            TryPlace(deltaTime, state, ammoInPlay);
        }

        private void TryPlace(float deltaTime, RoundState state, int ammoInPlay)
        {
            if (!planner.TryPlan(deltaTime, state.Elapsed, state.Progress, false, ammoInPlay, out Drop drop)) return;
            round.Spawn(items[drop.Entry], new Vector2(drop.Position * PlayArea.AmmoHalfWidth, PlayArea.RoofHeight), Vector2.up * HopSpeed);
        }
    }
}
