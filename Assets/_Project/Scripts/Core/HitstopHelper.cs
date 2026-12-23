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
        private Coroutine _activeRoutine;

        public static void Trigger(float duration)
        {
            if (duration <= 0f) return;

            if (_instance == null)
            {
                GameObject host = new GameObject("[HitstopHelper]");
                DontDestroyOnLoad(host);
                _instance = host.AddComponent<HitstopHelper>();
            }

            _instance.Play(duration);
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
            Time.timeScale = 1f;
            _activeRoutine = null;
        }
    }
}
