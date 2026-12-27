using System;
using System.Collections.Generic;
using System.Text;
using Steamworks;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class LobbyManager : MonoBehaviour
{
    public static LobbyManager Instance;
    
    [SerializeField] private TMP_InputField codeInput;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private int maxMembers = 8;
    
    public TMP_Text playerList;
    public TMP_Text lobbyCodeText;
    
    public GameObject mainPanel;
    public GameObject codePanel;
    public GameObject lobbyPanel;

    public Button startButton;
    
    private const string GameKey = "ptak2137";
    [NonSerialized] public string pendingCode = "";
    [NonSerialized] public CSteamID currentLobby = CSteamID.Nil;

    private Callback<LobbyCreated_t> lobbyCreated;
    private Callback<LobbyMatchList_t> lobbyList;
    private Callback<LobbyEnter_t> lobbyEntered;
    private Callback<LobbyChatUpdate_t> lobbyChatUpdate;
    private Callback<LobbyDataUpdate_t> lobbyDataUpdate;

    private bool isHost = false;
    private bool hasStartedMatch = false;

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

    private void OnEnable()
    {
        if (!SteamManager.Initialized) return;

        lobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        lobbyList = Callback<LobbyMatchList_t>.Create(OnLobbyList);
        lobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
        lobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdate);
        lobbyDataUpdate = Callback<LobbyDataUpdate_t>.Create(OnLobbyDataUpdate);
    }

    private void OnDisable()
    {
        lobbyCreated?.Dispose();
        lobbyList?.Dispose();
        lobbyEntered?.Dispose();
        lobbyChatUpdate?.Dispose();
        lobbyDataUpdate?.Dispose();
    }

    public void HostLobbyWithCode()
    {
        Debug.Log($"Initialized: {SteamManager.Initialized}");
        if (!SteamManager.Initialized || !SteamUser.BLoggedOn()) return;

        pendingCode = GenerateCode(6);
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, maxMembers);
        SetStatus($"Tworzenie lobby (kod: {pendingCode})...");
    }

    public void JoinLobbyByCode()
    {
        if (!SteamManager.Initialized || !SteamUser.BLoggedOn()) return;

        string code = codeInput != null ? codeInput.text.Trim().ToUpperInvariant() : "";
        if (string.IsNullOrEmpty(code))
        {
            SetStatus("Wpisz kod lobby.");
            return;
        }

        SteamMatchmaking.AddRequestLobbyListStringFilter("game_key", GameKey, ELobbyComparison.k_ELobbyComparisonEqual);
        SteamMatchmaking.AddRequestLobbyListStringFilter("code", code, ELobbyComparison.k_ELobbyComparisonEqual);
        SteamMatchmaking.RequestLobbyList();
        SetStatus($"Szukanie kodu {code}...");
    }

    private void OnLobbyCreated(LobbyCreated_t result)
    {
        if (result.m_eResult != EResult.k_EResultOK)
        {
            SetStatus($"Błąd tworzenia: {result.m_eResult}");
            return;
        }

        currentLobby = new CSteamID(result.m_ulSteamIDLobby);
        SteamMatchmaking.SetLobbyData(currentLobby, "game_key", GameKey);
        SteamMatchmaking.SetLobbyData(currentLobby, "code", pendingCode);

        if (codeInput != null) codeInput.text = pendingCode;
        SetStatus($"Lobby gotowe. Kod: {pendingCode}");
    }

    private void OnLobbyList(LobbyMatchList_t result)
    {
        if (result.m_nLobbiesMatching == 0)
        {
            SetStatus("Nie znaleziono lobby o takim kodzie.");
            return;
        }

        CSteamID targetLobby = SteamMatchmaking.GetLobbyByIndex(0);
        SteamMatchmaking.JoinLobby(targetLobby);
    }

    private void OnLobbyEntered(LobbyEnter_t result)
    {
        if (result.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
        {
            SetStatus("Nie udało się wejść do lobby.");
            return;
        }

        currentLobby = new CSteamID(result.m_ulSteamIDLobby);
        string code = SteamMatchmaking.GetLobbyData(currentLobby, "code");
        SetStatus($"Dołączono do lobby (kod: {code})");
        
        mainPanel.SetActive(false);
        codePanel.SetActive(false);
        lobbyPanel.SetActive(true);
        lobbyCodeText.text = $"Code: {pendingCode}";
        
        isHost = SteamMatchmaking.GetLobbyOwner(currentLobby) == SteamUser.GetSteamID();
        if (startButton != null)
        {
            startButton.gameObject.SetActive(isHost);
            startButton.interactable = isHost;
        }
        
        UpdatePlayerList();
    }
    
    private void OnLobbyChatUpdate(LobbyChatUpdate_t callback)
    {
        if (currentLobby == CSteamID.Nil) return;
        if (callback.m_ulSteamIDLobby != currentLobby.m_SteamID) return;

        isHost = SteamMatchmaking.GetLobbyOwner(currentLobby) == SteamUser.GetSteamID();
        startButton.enabled = isHost;
        
        UpdatePlayerList();
    }
    
    private void OnLobbyDataUpdate(LobbyDataUpdate_t callback)
    {
        if (hasStartedMatch) return;
        if (currentLobby == CSteamID.Nil) return;
        if (callback.m_ulSteamIDLobby != currentLobby.m_SteamID) return;

        string startFlag = SteamMatchmaking.GetLobbyData(currentLobby, "start");
        if (startFlag != "1") return;

        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        hasStartedMatch = true;

        if (isHost)
        {
            nm.OnServerStarted += OnHostServerStarted;
            if (!nm.StartHost())
            {
                nm.OnServerStarted -= OnHostServerStarted;
                hasStartedMatch = false;
            }
        }
        else
        {
            CSteamID hostId = SteamMatchmaking.GetLobbyOwner(currentLobby);
            SetTransportTargetSteamId(nm, hostId);
            nm.StartClient();
        }
    }

    private void OnHostServerStarted()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        nm.OnServerStarted -= OnHostServerStarted;
        nm.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }

    private void SetTransportTargetSteamId(NetworkManager nm, CSteamID hostId)
    {
        var transport = nm.NetworkConfig.NetworkTransport;
        if (transport == null) return;
        
        var type = transport.GetType();
        var prop = type.GetProperty("ConnectToSteamID") ?? type.GetProperty("TargetSteamID");
        if (prop != null && prop.CanWrite)
        {
            prop.SetValue(transport, hostId.m_SteamID);
            return;
        }

        var field = type.GetField("ConnectToSteamID") ?? type.GetField("TargetSteamID");
        if (field != null)
            field.SetValue(transport, hostId.m_SteamID);
    }

    private static string GenerateCode(int length)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var sb = new StringBuilder(length);
        
        for (int i = 0; i < length; i++)
            sb.Append(chars[Random.Range(0, chars.Length)]);
        
        return sb.ToString();
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
        Debug.Log($"[LobbyCode] {msg}");
    }

    private void UpdatePlayerList()
    {
        if (currentLobby == CSteamID.Nil) return;
        
        int count = SteamMatchmaking.GetNumLobbyMembers(currentLobby);
        CSteamID owner = SteamMatchmaking.GetLobbyOwner(currentLobby);
        var lines = new List<string>(count);

        for (int i = 0; i < count; i++)
        {
            CSteamID member = SteamMatchmaking.GetLobbyMemberByIndex(currentLobby, i);
            string nick = SteamFriends.GetFriendPersonaName(member);
            string hostTag = member == owner ? " (Host)" : "";
            lines.Add($"• {nick}{hostTag}");
        }

        playerList.text = string.Join("\n", lines);
    }
    
    public void CopyCode()
    {
        GUIUtility.systemCopyBuffer = pendingCode;
    }

    public void LeaveLobby()
    {
        if (SteamManager.Initialized && currentLobby != CSteamID.Nil)
            SteamMatchmaking.LeaveLobby(currentLobby);
        
        currentLobby = CSteamID.Nil;
        pendingCode = "";
        hasStartedMatch = false;

        if (codeInput != null) codeInput.text = "";
    }
    
    public void LeaveLobbyFromMainMenu()
    {
        LeaveLobby();
        
        mainPanel.SetActive(true);
        codePanel.SetActive(false);
        lobbyPanel.SetActive(false);
    }

    public void StartGame()
    {
        SteamMatchmaking.SetLobbyData(currentLobby, "start", "1");
    }
}