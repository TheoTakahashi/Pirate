using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime.Stat
{
    public class StatBlock<TKey> where TKey : struct, Enum
    {
        const float IntEpsilon = 1e-4f;

        readonly Dictionary<TKey, float> _base = new();
        readonly List<StatModifier<TKey>> _modifiers = new();

        public IReadOnlyList<StatModifier<TKey>> Modifiers => _modifiers;

        public float Get(TKey stat) => GetBase(stat) + GetBonus(stat);

        public int GetInt(TKey stat) => ToInt(Get(stat));

        public float GetBase(TKey stat) => _base.TryGetValue(stat, out var value) ? value : 0f;

        public void SetBase(TKey stat, float value) => _base[stat] = value;

        public void AddBase(TKey stat, float amount) => _base[stat] = GetBase(stat) + amount;

        public float GetBonus(TKey stat)
        {
            var sum = 0f;
            var comparer = EqualityComparer<TKey>.Default;
            for (var i = 0; i < _modifiers.Count; i++)
            {
                if (comparer.Equals(_modifiers[i].Stat, stat))
                    sum += _modifiers[i].Amount;
            }
            return sum;
        }

        public void AddModifier(TKey stat, float amount, object source) => _modifiers.Add(new(stat, amount, source));

        public void RemoveModifiers(object source) => _modifiers.RemoveAll(m => ReferenceEquals(m.Source, source));

        public void ClearModifiers() => _modifiers.Clear();

        public static int ToInt(float value) => Mathf.FloorToInt(value + IntEpsilon);
    }
}
