using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [Serializable]
    public class VfxData
    {
        public VfxKey Key;
        public VfxReference Prefab;
        public float LifeTime = 3f;
    }

    [Serializable]
    public class TrailVfxData
    {
        public TrailVfxKey Key;
        public TrailVfxReference Prefab;
    }

    [Serializable]
    public class ParticleTrailVfxData
    {
        public ParticleTrailVfxKey Key;
        [Tooltip("루트에 ParticleTrailVfxReference(Particle=루트 파티클) 부착. TrailVfxData와 같은 축.")]
        public ParticleTrailVfxReference Prefab;
    }

    [CreateAssetMenu(fileName = "VfxDataSO", menuName = "Scriptable Objects/VfxDataSO")]
    public class VfxDataSO : ScriptableObject
    {
        public List<VfxData> VfxDataList = new();
        public List<TrailVfxData> TrailVfxDataList = new();
        public List<ParticleTrailVfxData> ParticleTrailVfxDataList = new();
    }
}
