using UnityEngine;

namespace GibbonVR.Cosmetics
{
    public class GibbonPlayerColour : MonoBehaviour
    {
        public Renderer[] BodyParts;
        public Color PlayerColour = Color.green;

        public void SetColour(Color colour)
        {
            PlayerColour = colour;

            foreach (Renderer part in BodyParts)
            {
                if (part != null)
                    part.material.color = colour;
            }
        }
    }
}
