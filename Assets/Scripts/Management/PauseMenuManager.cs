using System;
using Steamworks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    
    [NonSerialized] public static bool IsPaused = false;
    private bool isLeaving;

    private void Start()
    {
        SetPaused(false);
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (isLeaving) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetPaused(!IsPaused);
        }
    }

    public void ResumeGame()
    {
        SetPaused(false);
    }

    public void LeaveToMainMenu()
    {
        if (isLeaving) return;
        isLeaving = true;

        LeaveSteamLobbyIfJoined();

        var nm = NetworkManager.Singleton;
        if (nm != null && (nm.IsListening || nm.IsClient || nm.IsServer))
            nm.Shutdown();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;

        if (pausePanel != null)
            pausePanel.SetActive(IsPaused);

        Cursor.lockState = IsPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = IsPaused;
    }

    private void LeaveSteamLobbyIfJoined()
    {
        if (!SteamManager.Initialized) return;
        LobbyManager.Instance?.LeaveLobby();
        Destroy(LobbyManager.Instance?.gameObject);
    }
}