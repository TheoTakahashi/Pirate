using System;

namespace Game.Runtime.Stat
{
    public readonly struct StatModifier<TKey> where TKey : struct, Enum
    {
        public readonly TKey Stat;
        public readonly float Amount;
        public readonly object Source;

        public StatModifier(TKey stat, float amount, object source)
        {
            Stat = stat;
            Amount = amount;
            Source = source;
        }
    }
}
