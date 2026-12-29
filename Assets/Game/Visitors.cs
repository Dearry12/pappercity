using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The friendly things that come into the box: paper people to save, and magic ammo to pick up.
    public sealed class Visitors : MonoBehaviour
    {
        private const int MaxHeld = 2;
        private const float SideRoom = 0.9f;
        private const float GiftRoom = 1.5f;
        private const float MagicHeight = 2.2f;
        private const float MagicHop = 1.5f;

        private readonly List<PaperPerson> people = new List<PaperPerson>();
        private RoundController round;
        private LevelDefinition level;
        private Sprite[] faces;
        private GameArt art;
        private Shapes shapes;
        private VisitPlanner peoplePlan;
        private VisitPlanner magicPlan;
        private VisitPlanner giftPlan;
        private CityPart[] city;
        private FallingItem magic;
        private int nextFace;

        public bool HasRoom => HeldCount() < MaxHeld;

        public void Setup(LevelDefinition levelDefinition, WorldDefinition world, RoundController owner, GameTuning tuning, GameArt gameArt, Shapes gameShapes)
        {
            level = levelDefinition;
            faces = world.people;
            round = owner;
            art = gameArt;
            shapes = gameShapes;
            int seed = tuning.PickSeed();
            peoplePlan = new VisitPlanner(level.duration, level.people, seed);
            magicPlan = new VisitPlanner(level.duration, level.magic.Length == 0 ? 0 : level.magicCount, seed + 1);
            giftPlan = new VisitPlanner(level.duration, level.gifts, seed + 3);
            nextFace = seed % faces.Length;
        }

        public void Tick(RoundState state)
        {
            if (state.IsCatTired) return;
            if (peoplePlan.TryTake(state.Elapsed)) SendPerson();
            if (giftPlan.TryTake(state.Elapsed)) SendGift();
            // Only one piece of magic at a time.
            if (magic == null && magicPlan.TryTake(state.Elapsed)) PlaceMagic();
        }

        private void SendPerson()
        {
            float limit = PlayArea.HalfWidth - SideRoom;
            var place = new Vector2(Random.Range(-limit, limit), PlayArea.DropHeight);
            people.Add(PaperPerson.Create(faces[nextFace], place, this, round, art, shapes));
            nextFace = (nextFace + 1) % faces.Length;
            round.PersonAppeared();
        }

        private void SendGift()
        {
            float limit = PlayArea.HalfWidth - GiftRoom;
            GiftBox.Create(new Vector2(Random.Range(-limit, limit), PlayArea.HalfHeight + 1f), round, art, shapes);
            round.GiftAppeared();
        }

        // What falls out of a mystery gift.
        public void DropMagic(Vector2 place)
        {
            magic = round.Spawn(level.magic[Random.Range(0, level.magic.Length)], place, Vector2.up * MagicHop);
            round.MagicAppeared(magic);
        }

        // Far away from the magnet, so the player has to go and get it.
        private void PlaceMagic()
        {
            ItemDefinition item = level.magic[Random.Range(0, level.magic.Length)];
            float side = IdleWatch.FarSide(round.MagnetPosition.x / PlayArea.Scale, Random.value < 0.5f ? -1f : 1f);
            float x = side * Random.Range(0.55f, 0.95f) * PlayArea.AmmoHalfWidth;
            magic = round.Spawn(item, new Vector2(x, PlayArea.RoofHeight + MagicHeight), Vector2.up * MagicHop);
            round.MagicAppeared(magic);
        }

        public void Remove(PaperPerson person)
        {
            people.Remove(person);
            Destroy(person.gameObject);
        }

        // One hangs on the left, the other on the right.
        public float FreeSide()
        {
            foreach (PaperPerson person in people)
            {
                if (person.IsHeld) return -person.Side;
            }
            return -1f;
        }

        private int HeldCount()
        {
            int count = 0;
            foreach (PaperPerson person in people)
            {
                if (person.IsHeld) count++;
            }
            return count;
        }

        // How high the city is at this place.
        public float TopAt(float x)
        {
            float top = PlayArea.GroundTop;
            foreach (CityPart part in City())
            {
                if (part.IsBuilding && Mathf.Abs(part.transform.position.x - x) <= part.HalfWidth) top = Mathf.Max(top, part.Top);
            }
            return top;
        }

        public Vector2 NearestRoof(float x)
        {
            var best = new Vector2(x, PlayArea.GroundTop);
            float distance = float.MaxValue;
            foreach (CityPart part in City())
            {
                float away = Mathf.Abs(part.transform.position.x - x);
                if (!part.IsBuilding || away >= distance) continue;
                distance = away;
                best = new Vector2(part.transform.position.x, part.Top);
            }
            return best;
        }

        private CityPart[] City()
        {
            return city ?? (city = FindObjectsByType<CityPart>());
        }
    }
}
