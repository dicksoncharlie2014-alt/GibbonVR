using UnityEngine;

namespace GibbonVR.Locomotion
{
    [RequireComponent(typeof(Rigidbody))]
    public class GibbonBounce : MonoBehaviour
    {
        public float BounceForce = 5f;
        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Bounce(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.001f)
                return;

            body.AddForce(
                direction.normalized * BounceForce,
                ForceMode.Impulse
            );
        }
    }
}
