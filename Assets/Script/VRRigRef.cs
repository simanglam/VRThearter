using UnityEngine;

public class VRRigRef : MonoBehaviour
{
    public static VRRigRef ins;
    public Transform head, leftHand, rightHand, baseHead;

    private void Awake()
    {
        ins = this;
    }

}
