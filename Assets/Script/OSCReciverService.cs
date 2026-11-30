using UnityEngine;
using Unity.Netcode;
using extOSC;
using Unity.VisualScripting;
using System;
using System.Collections;
using System.Collections.Generic;

public class OSCReciverService : NetworkBehaviour
{
    private OSCReceiver oSCReceiver;
    public EEGNetworkState eEGNetworkState;

    private List<OSCBind> binds = new List<OSCBind>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void OnNetworkSpawn(){
        if (NetworkManager.Singleton == null)
            return ;
        
        if (IsServer){
            StartOSCServer();
            NetworkManager.Singleton.OnServerStopped += StopOSCServer;
        }
    }

    void StartOSCServer() {
        oSCReceiver = this.AddComponent<OSCReceiver>();
        oSCReceiver.LocalPort = 5005;
        oSCReceiver.Connect();
        binds.Add(oSCReceiver.Bind("/alpha", OnAlphaMessage));
        binds.Add(oSCReceiver.Bind("/beta", OnBetaMessage));
        binds.Add(oSCReceiver.Bind("/delta", OnDeltaMessage));
        binds.Add(oSCReceiver.Bind("/theta", OnThetaMessage));
    }
    
    void OnAlphaMessage(OSCMessage m)
    {
        Debug.Log(m);
        if (m.ToFloat(out var f))
        {
            eEGNetworkState.alpha.Value = f;
        }
    }

    void OnBetaMessage(OSCMessage m)
    {
        if (m.ToFloat(out var f))
        {
            eEGNetworkState.beta.Value = f;
        }
    }

    void OnDeltaMessage(OSCMessage m)
    {
        if (m.ToFloat(out var f))
        {
            eEGNetworkState.delta.Value = f;
        }
    }

    void OnThetaMessage(OSCMessage m)
    {
        if (m.ToFloat(out var f))
        {
            eEGNetworkState.theta.Value = f;
        }
    }


    void StopOSCServer(bool wasHost) {
        oSCReceiver.Close();
        foreach (var action in binds)
            oSCReceiver.Unbind(action);
    }

    void Oestroy()
    {
        NetworkManager.Singleton.OnServerStarted -= StartOSCServer;
        NetworkManager.Singleton.OnServerStopped -= StopOSCServer;
        StopOSCServer(false);
    }

}
