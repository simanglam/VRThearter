using Unity.Netcode;
using UnityEngine;

public class NetworkSession : NetworkBehaviour
{
    void OnAwake()
    {
        if (!IsServer)
            return ;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
