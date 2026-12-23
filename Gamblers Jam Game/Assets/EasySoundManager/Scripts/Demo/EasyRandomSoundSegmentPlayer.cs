using UnityEngine;

namespace EasySoundManager
{
    public class EasyRandomSoundSegmentPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip[] _AudioToPlay;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField, Range(-3f, 3f)] private float _pitch = 1f;
        [Tooltip("From where you want to Start your sound clip to play, 0 will start it from beginning")]
        [SerializeField] private float _startTime = 0;
        [Tooltip("To where you want your clip to play, -1 will play it to the end")]
        [SerializeField] private float _endTime = -1;

        public void Play()
        {
            EZSoundManager.instance.PlayRandomSound(_AudioToPlay, transform.position, _volume, _pitch, _startTime, _endTime);
        }
    }
}
