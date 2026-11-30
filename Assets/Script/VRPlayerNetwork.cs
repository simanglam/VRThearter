using UnityEngine;
using Unity.Netcode;

public class VRPlayerNetwork : NetworkBehaviour
{
    public Transform head, leftHand, rightHand;
    public Transform baseHead;
    public Transform childTransform;
    public Vector3 thirdPov;
    public bool rotation;
    public bool position;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IsOwner)
        {
            if (VRRigRef.ins.baseHead != null)
                baseHead.rotation = VRRigRef.ins.baseHead.transform.rotation;
            if (rotation)
            {
                head.transform.rotation = VRRigRef.ins.baseHead.rotation;
                // leftHand.transform.rotation = VRRigRef.ins.leftHand.rotation;
                // rightHand.transform.rotation = VRRigRef.ins.rightHand.rotation;
            }

            if (position)
            {
                if (childTransform != null)
                {
                    Vector3 offset = VRRigRef.ins.head.position - childTransform.position + baseHead.rotation * thirdPov;
                    head.transform.position += offset;
                }
                else 
                    head.transform.position = VRRigRef.ins.head.position;   
                // leftHand.transform.position = VRRigRef.ins.leftHand.position;
                // rightHand.transform.position = VRRigRef.ins.rightHand.position;
            }
        }
    }
}
