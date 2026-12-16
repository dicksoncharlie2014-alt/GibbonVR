using System.Collections.Generic;
using UnityEngine;

namespace GibbonVR.Cosmetics
{
    public class GibbonInventory : MonoBehaviour
    {
        public List<GibbonCosmetic> OwnedCosmetics =
            new List<GibbonCosmetic>();

        public GibbonCosmetic EquippedCosmetic;

        public void AddCosmetic(GibbonCosmetic cosmetic)
        {
            if (cosmetic == null ||
                OwnedCosmetics.Contains(cosmetic))
                return;

            cosmetic.IsUnlocked = true;
            OwnedCosmetics.Add(cosmetic);
        }

        public void EquipCosmetic(GibbonCosmetic cosmetic)
        {
            if (cosmetic == null ||
                !OwnedCosmetics.Contains(cosmetic))
                return;

            if (EquippedCosmetic != null)
                EquippedCosmetic.Unequip();

            EquippedCosmetic = cosmetic;
            cosmetic.Equip();
        }

        public void UnequipCosmetic()
        {
            if (EquippedCosmetic == null)
                return;

            EquippedCosmetic.Unequip();
            EquippedCosmetic = null;
        }
    }
}
