
using UnityEngine;

namespace GibbonVR
{
    public class GibbonVRPlayer : MonoBehaviour
    {
        public Transform head;
        public Transform leftHand;
        public Transform rightHand;

        private void LateUpdate()
        {
            if (head == null || leftHand == null || rightHand == null)
                return;

            // Keep the player rig ready for multiplayer tracking.
            // Head and hand positions will be sent by a network system later.
        }
    }
}
