using UnityEngine;

namespace GibbonVR.Audio
{
    public class GibbonAudioManager : MonoBehaviour
    {
        public AudioSource audioSource;

        public void PlaySound(AudioClip clip)
        {
            if (audioSource == null || clip == null)
                return;

            audioSource.PlayOneShot(clip);
        }

        public void SetVolume(float volume)
        {
            if (audioSource != null)
                audioSource.volume = Mathf.Clamp01(volume);
        }
    }
}
