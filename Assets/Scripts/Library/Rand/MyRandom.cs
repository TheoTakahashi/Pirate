#nullable enable

using System;
using SystemRandom = System.Random;

namespace Game.Library.Rand
{
    public class MyRandom
    {
        public static readonly MyRandom Default = new(new MyRandomSystem(new SystemRandom(0)));

        readonly IRandom _core;

        public MyRandom(IRandom core)
        {
            _core = core;
        }

        public static MyRandom Create(int seed)
        {
            return new MyRandom(new MyRandomSystem(new SystemRandom(seed)));
        }

        public float FloatValue => _core.Range(0f, 1f);

        public int Range(int minInclusive, int maxExclusive)
            => _core.Range(minInclusive, maxExclusive);

        public float Range(float minInclusive, float maxExclusive)
            => _core.Range(minInclusive, maxExclusive);

        public static (float x, float y) UnitCircle()
        {
            float angle = Default.Range(0f, (float)Math.PI * 2);
            float x = MathF.Cos(angle);
            float y = MathF.Sin(angle);
            return (x, y);
        }

        public static int Sign()
        {
            return Default.Range(0, 2) == 0 ? -1 : 1;
        }

        public static (float x, float y) InsideUnitCircle()
        {
            float angle = Default.Range(0f, (float)Math.PI * 2);
            float radius = MathF.Sqrt(Default.Range(0f, 1f));
            float x = radius * MathF.Cos(angle);
            float y = radius * MathF.Sin(angle);
            return (x, y);
        }
    }

    class MyRandomSystem : IRandom
    {
        readonly SystemRandom _rand;

        public MyRandomSystem(SystemRandom rand)
        {
            _rand = rand;
        }

        public int Range(int minInclusive, int maxExclusive) => _rand.Next(minInclusive, maxExclusive);
        public float Range(float minInclusive, float maxExclusive)
            => (float)_rand.NextDouble() * (maxExclusive - minInclusive) + minInclusive;
    }
}
