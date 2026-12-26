using GunScripts;
using Steamworks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject playerPrefab;

    private GameObject playerInscance;
    private Transform weaponHolder;
    private Camera playerCam;
    
    void Awake()
    {
        //SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        playerInscance = Instantiate(playerPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        playerCam = playerInscance.GetComponentInChildren<Camera>();
        weaponHolder = playerCam.transform.Find("Weapon Holder");
        
        Gun startingGun = weaponHolder.GetChild(0).GetComponent<Gun>();
        if (startingGun != null)
        {
            startingGun.Initialize(playerCam, Vector3.zero);
        }
        
        if (SteamManager.Initialized)
            Debug.Log(SteamFriends.GetPersonaName());
        else
            Debug.Log("offline");
    }
}
