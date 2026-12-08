using UnityEngine;

namespace Game.Runtime.Manager
{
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

        public void ForceResume()
        {
            _pauseDepth = 0;
            _slowMoScale = 1f;
            Time.timeScale = 1f;
        }
    }
}
