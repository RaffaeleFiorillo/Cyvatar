using Microsoft.Xna.Framework;
using Cyvatar.src.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework.Graphics;


namespace Cyvatar.src.Battle.Animations
{
    public class MagicBubbleAnimation : Animation
    {
        protected class Particle
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public int Size;
            public Color Color;
        }

        protected int _ParticleCount;
        protected readonly List<Color> _ParticleColors;
        protected readonly List<Texture2D> _Particles = new();
        protected readonly List<Vector2> _Offsets = new();

        public Vector2 Center { get; set; }

        public readonly float MaxRadius = 20f;

        public int Radius { get; private set; } = 1;

        public MagicBubbleAnimation(Vector2 centerCoo, int radius, List<Color> colors, int particleCount=10) : base()
        {
            Center = centerCoo;
            Radius = radius;
            _ParticleColors = colors;
            CreateParticles(particleCount);
        }

        public void CreateParticles(int particleCount)
        {
            _ParticleCount = particleCount;
            for (int i = 0; i <= particleCount; i++)
            {
                _Particles.Add(GraphicManager.CreateCircleTexture(10));
                _Offsets.Add(new Vector2(-Utils.Random.RandInt((int)(Radius * 1)), -Utils.Random.RandInt((int)(Radius * 1))));
            }
        }

        public override void UpdateCoordinates(Vector2 coo){Center = coo;}

        public override void Reset()
        {
            CreateParticles(_ParticleCount);
        }

        public override void Update()
        {
           
        }

        public override void Draw()
        {
            for (int i = 0; i <= _Particles.Count-1; i++)
            {
                GraphicManager.Draw(_Particles[i], Center+Random.ChooseRandom(_Offsets), Random.ChooseRandom(_ParticleColors));
            }
        }

        public override void Dispose()
        {
        }
    }
}
