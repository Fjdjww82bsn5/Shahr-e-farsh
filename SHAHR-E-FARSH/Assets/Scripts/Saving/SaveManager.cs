using UnityEngine;
using System.IO;

namespace ShahrEFarsh
{
    public sealed class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }
        string PathName => Path.Combine(Application.persistentDataPath, "shahr-e-farsh-save.json");
        public string SavedScene { get; private set; } = "CarpetStore";
        Vector3 pendingPosition; bool hasPendingPosition;
        void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded; }
        void OnDestroy() { if (Instance == this) UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded; }
        void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            if(!hasPendingPosition) return; var player=FindObjectOfType<PlayerMotor>(); if(player) player.transform.position=pendingPosition; hasPendingPosition=false;
        }
        public void Save()
        {
            var d = new SaveData();
            if (InventoryManager.Instance) d.inventory = InventoryManager.Instance.Export();
            if (ProgressionManager.Instance) d.completedMissions = ProgressionManager.Instance.GetCompletedMissions();
            if (EndingManager.Instance) d.endings = EndingManager.Instance.Export();
            d.storyFlags = StoryProgression.Export();
            d.scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (GameManager.Instance) { d.fazelFreed=GameManager.Instance.FazelFreed; d.foundPhone=GameManager.Instance.FoundFazelPhone; d.silentEscape=GameManager.Instance.SilentEscape; d.captures=GameManager.Instance.Captures; }
            var player = FindObjectOfType<PlayerMotor>(); if (player) d.playerPosition = new[] { player.transform.position.x, player.transform.position.y, player.transform.position.z };
            string tmp = PathName + ".tmp"; File.WriteAllText(tmp, JsonUtility.ToJson(d, true)); if (File.Exists(PathName)) File.Delete(PathName); File.Move(tmp, PathName);
        }
        public bool Load()
        {
            if (!File.Exists(PathName)) return false;
            try
            {
                var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(PathName)); if (d == null || d.version != 1) return false;
                InventoryManager.Instance?.Restore(d.inventory); ProgressionManager.Instance?.Restore(d.completedMissions); EndingManager.Instance?.Restore(d.endings); StoryProgression.Restore(d.storyFlags);
                SavedScene = string.IsNullOrEmpty(d.scene) ? "CarpetStore" : d.scene;
                if(d.playerPosition!=null && d.playerPosition.Length==3) { pendingPosition=new Vector3(d.playerPosition[0],d.playerPosition[1],d.playerPosition[2]); hasPendingPosition=true; }
                if (GameManager.Instance) { GameManager.Instance.FazelFreed=d.fazelFreed; GameManager.Instance.FoundFazelPhone=d.foundPhone; GameManager.Instance.SilentEscape=d.silentEscape; GameManager.Instance.Captures=d.captures; }
                return true;
            }
            catch (System.Exception e) { Debug.LogError("Save load failed: " + e.Message); return false; }
        }
    }
}
