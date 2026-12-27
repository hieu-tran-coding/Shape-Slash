using System.Collections;
using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Lightweight hitstop pulse helper to give melee hits tactile impact without corrupting Time.timeScale.
    /// </summary>
    public class HitstopHelper : MonoBehaviour
    {
        private static HitstopHelper _instance;
        private static bool _isGamePaused;
        private Coroutine _activeRoutine;

        public static bool IsGamePaused
        {
            get => _isGamePaused;
            set
            {
                _isGamePaused = value;
                if (value)
                    Cancel();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
            _isGamePaused = false;
        }

        public static void Trigger(float duration)
        {
            if (duration <= 0f || _isGamePaused || Time.timeScale <= 0f) return;

            if (_instance == null)
            {
                GameObject host = new GameObject("[HitstopHelper]");
                DontDestroyOnLoad(host);
                _instance = host.AddComponent<HitstopHelper>();
            }

            _instance.Play(duration);
        }

        public static void Cancel()
        {
            if (_instance != null && _instance._activeRoutine != null)
            {
                _instance.StopCoroutine(_instance._activeRoutine);
                _instance._activeRoutine = null;
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }

        private void Play(float duration)
        {
            if (_activeRoutine != null)
                StopCoroutine(_activeRoutine);

            _activeRoutine = StartCoroutine(HitstopRoutine(duration));
        }

        private IEnumerator HitstopRoutine(float duration)
        {
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(duration);
            if (!_isGamePaused && Time.timeScale > 0f)
                Time.timeScale = 1f;
            _activeRoutine = null;
        }
    }
}
