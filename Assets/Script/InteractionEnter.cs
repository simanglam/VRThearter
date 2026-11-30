using Unity.Netcode;
using UnityEngine;
using System.Linq;

public class InteractionEnter : NetworkBehaviour
{
    public float radius = 2f;
    public Transform origin;
    public Transform cameraOffset;
    public Transform camera;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            PlaceClients();
    }

    void PlaceClients()
    {
        var clients = NetworkManager.Singleton.ConnectedClientsIds
            .OrderBy(id => id)
            .ToArray();

        int count = clients.Length;

        for (int i = 0; i < count; i++)
        {
            ulong clientId = clients[i];

            // Two players face each other
            float angle = i * 180f;

            Vector3 direction =
                Quaternion.Euler(0, angle, 0) * origin.right;

            Vector3 pos = origin.position + direction * radius;
            pos.y -= 1;

            Quaternion rot = Quaternion.LookRotation(
                origin.position - pos,
                origin.up
            );

            PlaceSelfRpc(
                pos,
                rot,
                RpcTarget.Single(clientId, RpcTargetUse.Temp)
            );
        }
    }

    [Rpc(SendTo.SpecifiedInParams)]
    void PlaceSelfRpc(
        Vector3 pos,
        Quaternion rot,
        RpcParams rpcParams = default)
    {
        Debug.Log("Recived: " + pos + " " + rot);
        // Only modify the local player's object
        cameraOffset.transform.SetPositionAndRotation(pos, rot);
    }
}
