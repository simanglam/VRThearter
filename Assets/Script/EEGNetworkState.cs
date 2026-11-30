using Unity.Netcode;
using UnityEngine;

public class EEGNetworkState : NetworkBehaviour
{
    public NetworkVariable<float> alpha = new NetworkVariable<float>(
        0
    );

    public NetworkVariable<float> beta = new NetworkVariable<float>(
        0
    );

    public NetworkVariable<float> theta = new NetworkVariable<float>(
        0
    );

    public NetworkVariable<float> delta = new NetworkVariable<float>(
        0
    );
    public override void OnNetworkSpawn()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
