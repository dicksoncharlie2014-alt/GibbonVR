using UnityEngine;

namespace GibbonVR.Cosmetics
{
    public class GibbonCosmetic : MonoBehaviour
    {
        public string CosmeticName = "Cool Hat";
        public string Category = "Hat";
        public int UnlockCost = 0;
        public bool IsUnlocked;
        public bool IsEquipped;

        public void Equip()
        {
            if (IsUnlocked)
                IsEquipped = true;
        }

        public void Unequip()
        {
            IsEquipped = false;
        }
    }
}
