using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkManager))]
public class MainMenuNetworkManagerCleanup : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;

        var nm = GetComponent<NetworkManager>();
        var current = NetworkManager.Singleton;

        if (current != null && current != nm)
        {
            nm.enabled = false;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}