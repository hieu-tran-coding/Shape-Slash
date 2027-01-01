using System.IO;
using UnityEngine;

namespace ShapeNSlash.Progression
{
    /// <summary>
    /// Lightweight offline JSON save/load utility for meta-progression and settings.
    /// </summary>
    public static class SaveSystem
    {
        private const string FileName = "shape_n_slash_save.json";
        private static SaveData _cached;

        private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        /// <summary>Raised after every Save()/ResetSave() so open menus can refresh live (e.g. Debug Menu edits).</summary>
        public static event System.Action OnSaveChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            // Domain Reload disabled: drop stale cache/listeners so each Play session re-reads the save file.
            _cached = null;
            OnSaveChanged = null;
        }

        public static SaveData Data
        {
            get
            {
                if (_cached == null)
                    Load();
                return _cached;
            }
        }

        public static SaveData Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    _cached = JsonUtility.FromJson<SaveData>(json);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to load save data: {ex.Message}");
            }

            if (_cached == null)
                _cached = new SaveData();

            if (_cached.unlockedCharacterIds == null || _cached.unlockedCharacterIds.Count == 0)
                _cached.UnlockCharacter("circle_blade");

            if (!_cached.IsCharacterUnlocked(_cached.selectedCharacterId))
                _cached.selectedCharacterId = "circle_blade";

            return _cached;
        }

        public static void Save()
        {
            if (_cached == null) return;
            try
            {
                string json = JsonUtility.ToJson(_cached, true);
                File.WriteAllText(SavePath, json);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to save data: {ex.Message}");
            }

            OnSaveChanged?.Invoke();
        }

        public static void ResetSave()
        {
            _cached = new SaveData();
            Save();
        }
    }
}
