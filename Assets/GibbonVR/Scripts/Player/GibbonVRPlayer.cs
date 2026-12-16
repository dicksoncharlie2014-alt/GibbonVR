using UnityEngine;

namespace GibbonVR.Player
{
    public class GibbonVRPlayer : MonoBehaviour
    {
        public Transform head;
        public Transform leftHand;
        public Transform rightHand;

        public Vector3 HeadPosition => head != null
            ? head.position
            : transform.position;

        public Vector3 LeftHandPosition => leftHand != null
            ? leftHand.position
            : transform.position;

        public Vector3 RightHandPosition => rightHand != null
            ? rightHand.position
            : transform.position;
    }
}
