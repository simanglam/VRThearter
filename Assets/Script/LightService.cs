
using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System;
using UnityEngine.XR.Interaction.Toolkit.Samples.Hands;

public class LightService : NetworkBehaviour
{
    [Header("Network State")]
    public HeightState h;

    public float duration = 5f;
    private float current;
    private Coroutine heightCoroutine;
    private bool isRunning;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;

        NetworkManager.Singleton.OnServerStopped += OnServerStop;

        StartHeightTransition();
    }

    private void StartHeightTransition()
    {
        if (!IsServer || isRunning)
            return;

        if (h == null)
        {
            Debug.LogError("HeightState reference is missing.");
            return;
        }

        if (duration <= 0f)
        {
            h.light.Value = 1.5f;
            return;
        }

        current = 0f;
        h.height.Value = 0.5f;

        isRunning = true;
        heightCoroutine = StartCoroutine(UpdateHeight());
    }

    private IEnumerator UpdateHeight()
    {
        while (true)
        {
            current += Time.deltaTime;

            float t = (float)Math.Abs(Math.Sin(current));

            h.light.Value = Mathf.Lerp(
                0.5f,
                1.5f,
                t
            );

            yield return null;
        }

        // 確保最後值精確等於目標高度
        h.height.Value = 1.5f;

        heightCoroutine = null;
        isRunning = false;
    }

    private void StopHeightTransition()
    {
        if (heightCoroutine != null)
        {
            StopCoroutine(heightCoroutine);
            heightCoroutine = null;
        }

        isRunning = false;
    }

    private void OnServerStop(bool wasHost)
    {
        StopHeightTransition();
    }

    public override void OnNetworkDespawn()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStopped -= OnServerStop;
        }

        StopHeightTransition();
    }

    private void OnDestroy()
    {
        StopHeightTransition();
    }
}
