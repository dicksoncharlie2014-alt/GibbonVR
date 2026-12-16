using UnityEngine;

namespace GibbonVR.Cosmetics
{
    public class GibbonShop : MonoBehaviour
    {
        public int PlayerCoins = 0;

        public bool Purchase(GibbonCosmetic cosmetic)
        {
            if (cosmetic == null || cosmetic.IsUnlocked)
                return false;

            if (PlayerCoins < cosmetic.UnlockCost)
                return false;

            PlayerCoins -= cosmetic.UnlockCost;
            cosmetic.IsUnlocked = true;

            return true;
        }

        public void AddCoins(int amount)
        {
            if (amount > 0)
                PlayerCoins += amount;
        }
    }
}
