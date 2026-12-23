using UnityEngine;

namespace EasySoundManager
{
    public class EasyRandomSoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip[] _AudioToPlay;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField, Range(-3f, 3f)] private float _pitch = 1f;

        public void Play()
        {
            EZSoundManager.instance.PlayRandomSound(_AudioToPlay, transform.position, _volume, _pitch);
        }
    }
}