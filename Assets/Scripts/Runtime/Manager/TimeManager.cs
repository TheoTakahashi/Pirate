using UnityEngine;

namespace Game.Runtime.Manager
{
    /// <summary>게임 시간·일시정지·슬로모 관리. Pause는 중첩 가능(Pause 횟수만큼 Resume해야 풀린다).</summary>
    public class TimeManager : MonoBehaviour
    {
        public static TimeManager Instance { get; private set; }

        public float GameTime { get; private set; }
        public int FrameCount { get; private set; }
        public bool IsGamePaused => _pauseDepth > 0;

        int _pauseDepth;
        float _slowMoScale = 1f;

        public void Construct()
        {
            Instance = this;
            GameTime = 0f;
            FrameCount = 0;
            _pauseDepth = 0;
            _slowMoScale = 1f;
            Time.timeScale = 1f;
        }

        public void OnUpdate(float deltaTime)
        {
            GameTime += deltaTime;
            FrameCount++;
        }

        public void Pause()
        {
            _pauseDepth++;
            if (_pauseDepth == 1)
                Time.timeScale = 0f;
        }

        public void Resume()
        {
            if (_pauseDepth <= 0)
                return;
            _pauseDepth--;
            if (_pauseDepth == 0)
                Time.timeScale = _slowMoScale;
        }

        /// <summary>Pause 중이면 스케일만 기억하고, 해제될 때 적용한다.</summary>
        public void SetSlowMo(float scale)
        {
            _slowMoScale = Mathf.Clamp(scale, 0.05f, 1f);
            if (_pauseDepth == 0)
                Time.timeScale = _slowMoScale;
        }

        public void ClearSlowMo()
        {
            _slowMoScale = 1f;
            if (_pauseDepth == 0)
                Time.timeScale = 1f;
        }

        /// <summary>메뉴 복귀 등 — 중첩 Pause·슬로모를 한 번에 해제한다.</summary>
        public void ForceResume()
        {
            _pauseDepth = 0;
            _slowMoScale = 1f;
            Time.timeScale = 1f;
        }
    }
}
