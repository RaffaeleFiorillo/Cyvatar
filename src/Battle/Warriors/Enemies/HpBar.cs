using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.IO;
using System;


namespace Cyvatar.src.Battle.Warriors.Enemies
{
    public class HpBar : IDisposable
    {
        protected static readonly Texture2D HpBarrBorder = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "HpBarrBorder.png"));
        protected Vector2 HpBorderCoo;
        
        protected Rectangle HpRectangle;
        protected Color HpColor = Color.Green;
        protected float MaxHp;
        protected int HpMaxHeight = 100;

        /// <summary>
        /// This value is added to the position (Coo) of the player to get the position of the Hp Bar.
        /// </summary>
        protected Vector2 BarShift;

        public HpBar(Vector2 enemyCoo, Vector2 relativeShift, float maxHp=100)
        {
            MaxHp = maxHp;
            BarShift = relativeShift;

            HpBorderCoo = enemyCoo+relativeShift;
            HpRectangle = new Rectangle((int)HpBorderCoo.X, (int)HpBorderCoo.Y+2, 17, 100);
        }

        public void UpdateHpBar(float currentEnemyHp)
        {
            float hpPercentage = currentEnemyHp/MaxHp;
            if (hpPercentage >= 0.75)
                HpColor = Color.Green;
            else if (hpPercentage >= 0.35)
                HpColor = Color.Orange;
            else
                HpColor = Color.Red;

            int originalBottom = HpRectangle.Bottom;
            HpRectangle.Height = (int)(hpPercentage * MaxHp);
            HpRectangle.Y = originalBottom - HpRectangle.Height;
        }

        public void UpdatePosition(Vector2 enemyCoo)
        {
            HpBorderCoo = enemyCoo + BarShift;

            HpRectangle.X = (int)HpBorderCoo.X;
            HpRectangle.Y = (int)HpBorderCoo.Y + 2 +(HpMaxHeight - HpRectangle.Height);
        }

        public void Draw()
        {
            GraphicManager.DrawRectangle(HpRectangle, HpColor);
            GraphicManager.Draw(HpBarrBorder, HpBorderCoo);
        }

        public void Dispose()
        {
            HpBarrBorder?.Dispose();
        }
    }
}