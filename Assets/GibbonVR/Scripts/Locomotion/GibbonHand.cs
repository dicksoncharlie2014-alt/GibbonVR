
using UnityEngine;

namespace GibbonVR.Locomotion
{
    public class GibbonHand : MonoBehaviour
    {
        public bool IsLeftHand;

        public Vector3 PreviousPosition { get; private set; }

        public Vector3 Velocity { get; private set; }

        private void Start()
        {
            PreviousPosition = transform.position;
        }

        private void FixedUpdate()
        {
            Velocity = (transform.position - PreviousPosition)
                / Time.fixedDeltaTime;

            PreviousPosition = transform.position;
        }
    }
}
