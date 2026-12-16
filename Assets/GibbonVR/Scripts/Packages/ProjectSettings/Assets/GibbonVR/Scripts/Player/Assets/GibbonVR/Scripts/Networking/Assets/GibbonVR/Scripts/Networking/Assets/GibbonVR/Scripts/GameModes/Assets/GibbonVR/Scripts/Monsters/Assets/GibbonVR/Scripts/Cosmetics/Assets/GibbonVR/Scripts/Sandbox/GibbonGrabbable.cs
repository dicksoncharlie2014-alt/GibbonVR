using UnityEngine;

namespace GibbonVR.Sandbox
{
    [RequireComponent(typeof(Rigidbody))]
    public class GibbonGrabbable : MonoBehaviour
    {
        public bool IsGrabbed { get; private set; }

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Grab()
        {
            IsGrabbed = true;
            body.isKinematic = true;
        }

        public void Release()
        {
            IsGrabbed = false;
            body.isKinematic = false;
        }
    }
}
