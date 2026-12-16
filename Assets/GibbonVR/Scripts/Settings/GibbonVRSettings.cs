using UnityEngine;

namespace GibbonVR.Settings
{
    public class GibbonVRSettings : MonoBehaviour
    {
        [Range(0f, 1f)]
        public float MasterVolume = 1f;

        public bool ComfortVignette = false;
        public bool LeftHandedMode = false;
        public bool SpatialAudio = true;

        public void SetMasterVolume(float volume)
        {
            MasterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = MasterVolume;
        }
    }
}
