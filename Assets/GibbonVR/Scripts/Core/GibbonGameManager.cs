using UnityEngine;
using GibbonVR.GameModes;

namespace GibbonVR.Core
{
    public class GibbonGameManager : MonoBehaviour
    {
        public static GibbonGameManager Instance { get; private set; }

        public GibbonGameMode CurrentMode =
            GibbonGameMode.Regular;

        public bool GameStarted { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartGame(GibbonGameMode mode)
        {
            CurrentMode = mode;
            GameStarted = true;

            Debug.Log("GibbonVR mode started: " + mode);
        }

        public void StopGame()
        {
            GameStarted = false;
            Debug.Log("GibbonVR game stopped.");
        }
    }
}
