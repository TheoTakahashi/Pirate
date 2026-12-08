using System;

namespace Game.Runtime.Save
{
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
    }
}
