using Steamworks;
using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public TMP_Text nick;
    
    public Button createLobbyButton;
    public Button joinLobbyButton;

    public GameObject mainPanel;
    public GameObject codePanel;
    public GameObject lobbyPanel;
    
    public Color disabledColor = new Color(0.45f, 0.45f, 0.45f, 1f);
    
    public void Awake()
    {
        mainPanel.SetActive(true);
        codePanel.SetActive(false);
        lobbyPanel.SetActive(false);
        
        if (SteamManager.Initialized && SteamUser.BLoggedOn())
            nick.text = SteamFriends.GetPersonaName();
        else
        {
            nick.text = "Offline mode";
            createLobbyButton.enabled = false;
            joinLobbyButton.enabled = false;

            createLobbyButton.targetGraphic.color = disabledColor;
            joinLobbyButton.targetGraphic.color = disabledColor;
        }
    }

    public void StartSoloGame()
    {
        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager
            .LoadScene("GameScene", LoadSceneMode.Single);
    }

    public void ShowCodePanel()
    {
        mainPanel.SetActive(false);
        codePanel.SetActive(true);
        lobbyPanel.SetActive(false);
    }

    public void ShowMainPanel()
    {
        codePanel.SetActive(false);
        mainPanel.SetActive(true);
        lobbyPanel.SetActive(false);
    }

    public void ShowLobbyPanel()
    {
        codePanel.SetActive(false);
        mainPanel.SetActive(false);
        lobbyPanel.SetActive(true);
    }


}
