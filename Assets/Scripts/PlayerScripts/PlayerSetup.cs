using GunScripts;
using Unity.Netcode;
using UnityEngine;

public class PlayerSetup : NetworkBehaviour
{
    public Camera playerCam;
    public AudioListener audioListener;
    public MonoBehaviour[] ownerOnlyBehaviours;
    
    private Transform weaponHolder;
    
    public override void OnNetworkSpawn()
    {
        bool isLocal = IsOwner;

        if (playerCam != null) playerCam.enabled = isLocal;
        if (audioListener != null) audioListener.enabled = isLocal;

        foreach (var behaviour in ownerOnlyBehaviours)
            if (behaviour != null) behaviour.enabled = isLocal;
        
        weaponHolder = playerCam.transform.Find("Weapon Holder");
        Gun startingGun = weaponHolder.GetChild(0).GetComponent<Gun>();
        if (startingGun != null)
            startingGun.Initialize(playerCam, Vector3.zero);
    }
}
