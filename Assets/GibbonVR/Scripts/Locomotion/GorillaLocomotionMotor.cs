using UnityEngine;

namespace GibbonVR.Locomotion
{
    [RequireComponent(typeof(Rigidbody))]
    public class GorillaLocomotionMotor : MonoBehaviour
    {
        [Header("Tracked hands")]
        public Transform leftHand;
        public Transform rightHand;

        [Header("Movement")]
        [Min(0f)] public float movementMultiplier = 1.35f;
        [Min(0f)] public float maxSpeed = 8.0f;
        [Min(0.01f)] public float maxHandStep = 0.35f;

        [Header("Surface contact")]
        [Tooltip("Layers the player can push against. Set this to the world/locomotion layers.")]
        public LayerMask locomotionLayers = ~0;
        [Min(0.01f)] public float handRadius = 0.09f;
        [Tooltip("Virtual reach below the tracked hand. Lets players push off the floor without crouching all the way down.")]
        [Min(0f)] public float virtualFloorReach = 1.0f;

        private Rigidbody body;
        private Vector3 lastLeftLocalPosition;
        private Vector3 lastRightLocalPosition;
        private bool hasInitialHandPositions;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (body == null || leftHand == null || rightHand == null)
            {
                hasInitialHandPositions = false;
                return;
            }

            // Store hand positions relative to the player so moving the Rigidbody
            // does not look like extra controller movement on the next physics tick.
            Vector3 leftLocal = transform.InverseTransformPoint(leftHand.position);
            Vector3 rightLocal = transform.InverseTransformPoint(rightHand.position);

            // Establish a baseline first. Never launch the player from world zero.
            if (!hasInitialHandPositions)
            {
                lastLeftLocalPosition = leftLocal;
                lastRightLocalPosition = rightLocal;
                hasInitialHandPositions = true;
                return;
            }

            Vector3 movement = Vector3.zero;
            AddHandPush(leftHand, leftLocal, lastLeftLocalPosition, ref movement);
            AddHandPush(rightHand, rightLocal, lastRightLocalPosition, ref movement);

            Vector3 displacement = movement * movementMultiplier;
            if (displacement.sqrMagnitude > 0f)
            {
                body.MovePosition(body.position + displacement);
            }

            body.linearVelocity = Vector3.ClampMagnitude(
                body.linearVelocity,
                maxSpeed
            );

            lastLeftLocalPosition = leftLocal;
            lastRightLocalPosition = rightLocal;
        }

        private void AddHandPush(
            Transform hand,
            Vector3 currentLocalPosition,
            Vector3 previousLocalPosition,
            ref Vector3 movement)
        {
            Vector3 localDelta = currentLocalPosition - previousLocalPosition;
            if (localDelta.sqrMagnitude < 0.000004f ||
                localDelta.sqrMagnitude > maxHandStep * maxHandStep)
            {
                return;
            }

            if (!HasSurfaceContact(hand.position))
                return;

            // Push the body in the opposite direction to the planted hand.
            movement -= transform.TransformDirection(localDelta);
        }

        private bool HasSurfaceContact(Vector3 handPosition)
        {
            if (Physics.CheckSphere(
                handPosition,
                handRadius,
                locomotionLayers,
                QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            // Virtual reach gives the player a larger effective arm length.
            // A hand held around waist height can still push off the floor.
            return Physics.SphereCast(
                handPosition,
                handRadius * 0.8f,
                Vector3.down,
                out _,
                virtualFloorReach,
                locomotionLayers,
                QueryTriggerInteraction.Ignore
            );
        }

        private void OnDisable()
        {
            hasInitialHandPositions = false;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (leftHand != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(leftHand.position, handRadius);
                Gizmos.DrawLine(
                    leftHand.position,
                    leftHand.position + Vector3.down * virtualFloorReach
                );
            }

            if (rightHand != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(rightHand.position, handRadius);
                Gizmos.DrawLine(
                    rightHand.position,
                    rightHand.position + Vector3.down * virtualFloorReach
                );
            }
        }
#endif
    }
}
