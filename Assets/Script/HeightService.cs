
using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class HeightService : NetworkBehaviour
{
    [Header("Network State")]
    public HeightState h;
    public EEGNetworkState eeg;

    [Header("Height Settings")]
    public float duration = 5f;
    public float startHeight = 0f;
    public float targetHeight = 2f;

    private float current = 0;
    private float offset = 0;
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
            h.height.Value = targetHeight;
            return;
        }

        current = 0f;
        h.height.Value = startHeight;

        isRunning = true;
        heightCoroutine = StartCoroutine(UpdateHeight());
    }

    private IEnumerator UpdateHeight()
    {
        while (current < 10)
        {
            current += Time.deltaTime;
            yield return null;
        }
        current = 0;
        while ((current + offset) < duration)
        {
            current += Time.deltaTime;
            if (eeg.alpha.Value > 1.75)
            {
                offset += duration * 0.0f;
            }
            float t = Mathf.Clamp01((current + offset) / duration);

            h.height.Value = Mathf.Lerp(
                startHeight,
                targetHeight,
                t
            );

            yield return null;
        }

        // 確保最後值精確等於目標高度
        h.height.Value = targetHeight;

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
