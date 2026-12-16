using UnityEngine;

namespace GibbonVR.Monsters
{
    public class GibbonMonster : MonoBehaviour
    {
        public string MonsterName = "Forest Monster";
        public float MovementSpeed = 4f;
        public bool IsActive;

        public void ActivateMonster()
        {
            IsActive = true;
            Debug.Log(MonsterName + " has appeared!");
        }

        public void DeactivateMonster()
        {
            IsActive = false;
            Debug.Log(MonsterName + " has disappeared!");
        }
    }
}
