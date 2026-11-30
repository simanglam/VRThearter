using Unity.Netcode;
using UnityEngine;

public class Lighting : MonoBehaviour
{
    public Material mat;
    public HeightState h;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        mat.SetFloat("_RimPower", h.light.Value);
    }
}
