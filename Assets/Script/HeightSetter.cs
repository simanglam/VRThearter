using UnityEngine;

public class HeightSetter : MonoBehaviour
{
    public HeightState h;
    public Transform target;
    float baseY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseY = target.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        target.position = new Vector3(target.position.x, baseY + h.height.Value, target.position.z);
    }
}
