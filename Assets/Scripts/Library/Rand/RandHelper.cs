using System;
using System.Collections.Generic;
using Game.Library.Rand;

namespace Game.Library.RandomLib
{
    public static class RandHelper
    {
        /// <summary>
        /// n개 원소 중 중복 없이 k개를 균등하게 고른다 (예: 10개 중 3개).
        /// Fisher–Yates 부분 셔플: i = 0..k-1마다 [i, n)에서 j를 고르고 i↔j 스왑 후 source[indices[i]]를 뽑음 — O(k), 원본 복사 없음.
        /// </summary>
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

        /// <summary>
        /// 가중치에 비례해 원소 1개를 뽑는다(복원 추출). 음수 가중치는 0으로 취급.
        /// 가중치 합이 0이면 균등 폴백. 원본 복사 없음 — O(n).
        /// </summary>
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
