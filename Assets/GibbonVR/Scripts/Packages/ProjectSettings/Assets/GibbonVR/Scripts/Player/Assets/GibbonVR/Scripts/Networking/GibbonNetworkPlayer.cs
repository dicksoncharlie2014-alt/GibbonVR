using UnityEngine;

namespace GibbonVR.Networking
{
    public class GibbonNetworkPlayer : MonoBehaviour
    {
        public string DisplayName = "Gibbon Player";

        public Vector3 HeadPosition;
        public Quaternion HeadRotation;

        public Vector3 LeftHandPosition;
        public Quaternion LeftHandRotation;

        public Vector3 RightHandPosition;
        public Quaternion RightHandRotation;

        public void UpdatePlayerPose(
            Transform head,
            Transform leftHand,
            Transform rightHand)
        {
            if (head == null || leftHand == null || rightHand == null)
                return;

            HeadPosition = head.position;
            HeadRotation = head.rotation;

            LeftHandPosition = leftHand.position;
            LeftHandRotation = leftHand.rotation;

            RightHandPosition = rightHand.position;
            RightHandRotation = rightHand.rotation;
        }
    }
}
