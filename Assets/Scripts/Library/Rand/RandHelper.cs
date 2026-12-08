using System;
using System.Collections.Generic;
using Game.Library.Rand;

namespace Game.Library.RandomLib
{
    public static class RandHelper
    {
        public static T[] PickOrThrow<T>(MyRandom random, IReadOnlyList<T> source, int k)
        {
            if (source.Count < k)
                throw new ArgumentException("k is greater than source.Count.", nameof(k));

            var n = source.Count;
            var result = new T[k];

            var indices = new int[n];
            for (var i = 0; i < n; i++)
                indices[i] = i;

            for (var i = 0; i < k; i++)
            {
                var j = random.Range(i, n);
                (indices[i], indices[j]) = (indices[j], indices[i]);
                result[i] = source[indices[i]];
            }

            return result;
        }

        public static T PickWeightedOrThrow<T>(MyRandom random, IReadOnlyList<T> source, Func<T, float> weightSelector)
        {
            if (source.Count == 0)
                throw new ArgumentException("source is empty.", nameof(source));

            var total = 0f;
            for (var i = 0; i < source.Count; i++)
                total += Math.Max(0f, weightSelector(source[i]));

            if (total <= 0f)
                return source[random.Range(0, source.Count)];

            var roll = random.Range(0f, total);
            var acc = 0f;
            for (var i = 0; i < source.Count; i++)
            {
                acc += Math.Max(0f, weightSelector(source[i]));
                if (roll < acc)
                    return source[i];
            }
            return source[source.Count - 1];
        }
    }
}
