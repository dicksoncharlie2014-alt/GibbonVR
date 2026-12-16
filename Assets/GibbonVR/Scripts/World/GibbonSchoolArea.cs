using UnityEngine;

namespace GibbonVR.World
{
    public class GibbonSchoolArea : MonoBehaviour
    {
        public string AreaName = "Classroom";
        public int MaximumPlayers = 10;

        public bool IsSecretArea;
        public bool IsUnlocked = true;

        public void UnlockArea()
        {
            IsUnlocked = true;
        }

        public void LockArea()
        {
            IsUnlocked = false;
        }
    }
}
