using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShahrEFarsh
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameState State { get; private set; } = GameState.MainMenu;
        public CharacterId SelectedCharacter { get; private set; } = CharacterId.Soroush;
        public int Captures { get; set; }
        public void RegisterCapture()
        {
            Captures++;
            if (Captures >= 3) SetState(GameState.GameOver);
            else UIMessage.Show("پژمان تو را پیدا کرد! تلاش دوباره: " + Captures + "/3");
        }
        public bool FazelFreed { get; set; }
        public bool FoundFazelPhone { get; set; }
        public bool SilentEscape { get; set; }
        public string CurrentScene => SceneManager.GetActiveScene().name;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            State = SceneManager.GetActiveScene().name == "MainMenu" ? GameState.MainMenu : GameState.Playing;
            Time.timeScale = State == GameState.MainMenu ? 0f : 1f;
        }

        public void SetState(GameState state)
        {
            State = state;
            Time.timeScale = state == GameState.Paused || state == GameState.MainMenu ? 0f : 1f;
        }

        public void SelectCharacter(CharacterId id)
        {
            if (id == CharacterId.Pejman && (ProgressionManager.Instance == null || !ProgressionManager.Instance.IsPejmanUnlocked)) return;
            SelectedCharacter = id;
        }

        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
            State = sceneName == "MainMenu" ? GameState.MainMenu : GameState.Playing;
            Time.timeScale = State == GameState.MainMenu ? 0f : 1f;
        }

        public void TogglePause() => SetState(State == GameState.Paused ? GameState.Playing : GameState.Paused);
    }
}
