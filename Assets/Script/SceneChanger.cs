using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class SceneChanger : NetworkBehaviour
{
    public string nextScene;

    public void OnAnimationFinished()
    {
        changeRpc();
    }

    [Rpc(SendTo.Server)]
    public void changeRpc()
    {
        NetworkManager.Singleton.SceneManager.LoadScene(nextScene, LoadSceneMode.Single);
    }
}