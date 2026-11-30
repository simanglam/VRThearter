using Unity.Netcode;
using UnityEngine;

public class HeightState : NetworkBehaviour
{
    public NetworkVariable<float> height = new NetworkVariable<float>(
        0
    );

    public NetworkVariable<float> light = new NetworkVariable<float>(
        0
    );
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
