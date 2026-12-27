using Microsoft.Xna.Framework;
using Cyvatar.src.Utils;
using System.Collections.Generic;
using System.Linq;
using Cyvatar.src.Battle.Fields;


namespace Cyvatar.src.Battle.Warriors
{
    /// <summary>
    /// This class is used by instances of Warrior to display the hits taken during the battle.
    /// </summary>
    public class HitDisplayer
    {
        private List<HitValue> Hits = new List<HitValue>();
        private float TotalDamage = 0;
        public Vector2 CenterCoo;
        private int Radius;

        public HitDisplayer(Vector2 center, int radius)
        {
            CenterCoo = center;
            Radius = radius;
        }

        /// <summary>
        /// This method creates a random coordinate to where a Hit value should be displayed.
        /// The coordinates are created within a certain radius from a given central point.
        /// </summary>
        /// <returns></returns>
        protected Vector2 CreateRandomHitValuePosition()
        {
            int xShift = Random.RandRange(10, Radius) * (Random.RandDouble() > 0.5 ? -1 : 1);
            int yShift = Random.RandRange(10, (int)(Radius * 0.25)) * (Random.RandDouble() > 0.5 ? -1 : 1);
            
            return new Vector2(CenterCoo.X + xShift, CenterCoo.Y + yShift);
        }

        public void UpdateCoordinates(int x, int y)
        {
            CenterCoo = FieldCell.GetCellCenterCoo(x, y);
            Clear();
        }

        public void AddHit(float hitValue)
        {
            TotalDamage = (float)System.Math.Round(TotalDamage+hitValue, 3);

            // There cannot be more than 4 Hits displayed at once.
            if (Hits.Count > 6) Hits.RemoveAt(0);

            Hits.Add(new HitValue((float)System.Math.Round(hitValue), CreateRandomHitValuePosition()));
        }

        public void Clear()
        {
            Hits.Clear();
            TotalDamage = 0;
        }

        public void Update()
        {
            foreach (HitValue hit in Hits) hit.Update();

            // Remove all faded hits
            Hits = Hits.Where(hv => hv.Solidity > 0).ToList();
        }

        public void Draw() 
        {
            foreach (HitValue hit in Hits) hit.Draw();
        }
    }
}