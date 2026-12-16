using UnityEngine;

namespace GibbonVR.Locomotion
{
    public class GibbonClimbable : MonoBehaviour
    {
        public bool IsClimbable = true;

        public bool CanClimb()
        {
            return IsClimbable;
        }
    }
}
