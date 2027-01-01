using System;
using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Progression;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Persistent player settings: volume, fullscreen and VSync use PlayerPrefs; screen shake is stored only in the main save JSON (SaveSystem) so every menu shares one source of truth.
    /// </summary>
    public static class GameSettings
    {
        private const string KeyMasterVolume = "ShapeNSlash_MasterVolume";
        private const string KeyFullscreen   = "ShapeNSlash_Fullscreen";
        private const string KeyVSync        = "ShapeNSlash_VSync";

        public const float DefaultMasterVolume = 0.85f;
        public const bool  DefaultVSync        = true;
        public const bool  DefaultScreenShake  = false;

        public static event Action OnSettingsChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnSettingsChanged = null;
        }

        public static float MasterVolume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMasterVolume, DefaultMasterVolume));
            set
            {
                float clamped = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(KeyMasterVolume, clamped);
                PlayerPrefs.Save();
                AudioListener.volume = clamped;
                OnSettingsChanged?.Invoke();
            }
        }

        public static bool Fullscreen
        {
            get
            {
                if (!PlayerPrefs.HasKey(KeyFullscreen))
                    return Screen.fullScreen;
                return PlayerPrefs.GetInt(KeyFullscreen, 1) != 0;
            }
            set
            {
                PlayerPrefs.SetInt(KeyFullscreen, value ? 1 : 0);
                PlayerPrefs.Save();
                ApplyFullscreen(value);
                OnSettingsChanged?.Invoke();
            }
        }

        public static bool VSync
        {
            get => PlayerPrefs.GetInt(KeyVSync, DefaultVSync ? 1 : 0) != 0;
            set
            {
                PlayerPrefs.SetInt(KeyVSync, value ? 1 : 0);
                PlayerPrefs.Save();
                QualitySettings.vSyncCount = value ? 1 : 0;
                OnSettingsChanged?.Invoke();
            }
        }

        public static bool ScreenShake
        {
            get => SaveSystem.Data.enableScreenShake;
            set
            {
                SaveSystem.Data.enableScreenShake = value;
                SaveSystem.Save();
                ApplySceneSettings();
                OnSettingsChanged?.Invoke();
            }
        }

        public static void ApplyAll()
        {
            AudioListener.volume = MasterVolume;
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            if (PlayerPrefs.HasKey(KeyFullscreen))
                ApplyFullscreen(Fullscreen);
            ApplySceneSettings();
        }

        public static bool ApplySceneSettings()
        {
            bool shake = ScreenShake;
            CameraFollow2D[] followers = UnityEngine.Object.FindObjectsByType<CameraFollow2D>();
            for (int i = 0; i < followers.Length; i++)
            {
                if (followers[i] != null)
                    followers[i].EnableScreenShake = shake;
            }

            return followers.Length > 0;
        }

        public static void ResetToDefaults()
        {
            PlayerPrefs.SetFloat(KeyMasterVolume, DefaultMasterVolume);
            PlayerPrefs.SetInt(KeyFullscreen, 1);
            PlayerPrefs.SetInt(KeyVSync, DefaultVSync ? 1 : 0);
            PlayerPrefs.Save();
            SaveSystem.Data.enableScreenShake = DefaultScreenShake;
            SaveSystem.Save();

            ApplyAll();
            OnSettingsChanged?.Invoke();
        }

        private static void ApplyFullscreen(bool enabled)
        {
            Screen.fullScreenMode = enabled ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.fullScreen = enabled;
        }
    }
}
