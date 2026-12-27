using Core;
using Unity.Netcode;
using UnityEngine;

public class Wall : NetworkBehaviour, IDamageable
{
    public NetworkVariable<float> hp = new NetworkVariable<float>(
        100f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public void TakeDamage(float totalDamage)
    {
        // Jeśli wywołał to klient, przekaż informację do serwera
        if (!IsServer)
        {
            TakeDamageServerRpc(totalDamage);
            return;
        }

        // Jeśli jesteśmy już na serwerze (np. Host), zadaj obrażenia bezpośrednio
        ApplyDamage(totalDamage);
    }

    // RequireOwnership = false pozwala KAŻDEMU graczowi zgłosić trafienie w tę ścianę
    [ServerRpc(RequireOwnership = false)]
    private void TakeDamageServerRpc(float totalDamage)
    {
        ApplyDamage(totalDamage);
    }

    private void ApplyDamage(float totalDamage)
    {
        hp.Value -= totalDamage;
        Debug.Log($"HP ściany: {hp.Value}");

        if (hp.Value <= 0f)
        {
            Death();
        }
    }

    public void Death()
    {
        if (!IsServer) return;
        
        // Upewnij się, że obiekt jest zespawnowany w sieci przed wywołaniem Despawn
        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn(true);
        }
    }
}