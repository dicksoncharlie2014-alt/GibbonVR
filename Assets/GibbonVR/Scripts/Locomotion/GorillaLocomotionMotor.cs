
using UnityEngine;

namespace GibbonVR.Locomotion
{
    [RequireComponent(typeof(Rigidbody))]
    public class GorillaLocomotionMotor : MonoBehaviour
    {
        public Transform leftHand;
        public Transform rightHand;

        public float movementMultiplier = 1.0f;
        public float maxSpeed = 8.0f;

        private Rigidbody body;
        private Vector3 lastHandPosition;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.freezeRotation = true;
        }

        private void FixedUpdate()
        {
            if (leftHand == null || rightHand == null)
                return;

            Vector3 handMovement =
                (leftHand.position + rightHand.position) * 0.5f
                - lastHandPosition;

            Vector3 movement = -handMovement * movementMultiplier;

            body.AddForce(
                movement / Time.fixedDeltaTime,
                ForceMode.Acceleration
            );

            body.linearVelocity = Vector3.ClampMagnitude(
                body.linearVelocity,
                maxSpeed
            );

            lastHandPosition =
                (leftHand.position + rightHand.position) * 0.5f;
        }
    }
}
