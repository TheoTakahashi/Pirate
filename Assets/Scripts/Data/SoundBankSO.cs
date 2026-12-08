using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sonity;
using UnityEngine;

namespace Game.Data
{
    [Serializable]
    public class SoundBankEntry
    {
        public SoundKey Key;
        [Tooltip("이 키에 매핑할 Sonity SoundEvent. 볼륨/피치/랜덤/2D3D/loop는 SoundEvent·SoundContainer에서 설정.")]
        public SoundEvent Event;
    }

    [CreateAssetMenu(fileName = "SoundBankSO", menuName = "Scriptable Objects/SoundBankSO")]
    public class SoundBankSO : ScriptableObject
    {
        [InfoBox("@GetDuplicateKeysMessage()", InfoMessageType.Error, "@HasDuplicateKeys()")]
        [InfoBox("@GetMissingKeysMessage()", InfoMessageType.Warning, "@HasMissingKeys()")]
        [TableList, Searchable]
        public List<SoundBankEntry> Entries = new();

        bool HasDuplicateKeys() => GetDuplicateKeys().Count > 0;

        bool HasMissingKeys() => GetMissingKeys().Count > 0;

        string GetDuplicateKeysMessage()
        {
            var dups = GetDuplicateKeys();
            if (dups.Count == 0)
                return string.Empty;
            return $"SoundKey 중복: {string.Join(", ", dups)}";
        }

        string GetMissingKeysMessage()
        {
            var missing = GetMissingKeys();
            if (missing.Count == 0)
                return string.Empty;
            return $"SoundKey 미등록: {string.Join(", ", missing)}";
        }

        List<SoundKey> GetDuplicateKeys()
        {
            var seen = new HashSet<SoundKey>();
            var dups = new List<SoundKey>();
            for (var i = 0; i < Entries.Count; i++)
            {
                var key = Entries[i].Key;
                if (!seen.Add(key) && !dups.Contains(key))
                    dups.Add(key);
            }
            return dups;
        }

        List<SoundKey> GetMissingKeys()
        {
            var present = new HashSet<SoundKey>();
            for (var i = 0; i < Entries.Count; i++)
                present.Add(Entries[i].Key);

            var missing = new List<SoundKey>();
            foreach (SoundKey key in Enum.GetValues(typeof(SoundKey)))
            {
                if (key == SoundKey.None)
                    continue;
                if (!present.Contains(key))
                    missing.Add(key);
            }
            return missing;
        }

        void OnValidate()
        {
            if (HasDuplicateKeys())
                Debug.LogError($"[{name}] {GetDuplicateKeysMessage()}", this);
            if (HasMissingKeys())
                Debug.LogWarning($"[{name}] {GetMissingKeysMessage()}", this);
        }
    }
}
