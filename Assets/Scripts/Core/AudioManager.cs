using UnityEngine;

namespace ShadowSwap.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Ambient")]
        [SerializeField] private AudioClip ambientMusic;

        [Header("Physical Body SFX")]
        [SerializeField] private AudioClip physicalFootstep;
        [SerializeField] private AudioClip physicalMetal;
        [SerializeField] private AudioClip physicalDoor;
        [SerializeField] private AudioClip physicalButton;
        [SerializeField] private AudioClip physicalSwap;
        [SerializeField] private AudioClip physicalDeath;

        [Header("Shadow Body SFX")]
        [SerializeField] private AudioClip shadowEcho;
        [SerializeField] private AudioClip shadowWhisper;
        [SerializeField] private AudioClip shadowSwap;

        [Header("World SFX")]
        [SerializeField] private AudioClip laserHit;
        [SerializeField] private AudioClip doorOpen;
        [SerializeField] private AudioClip alarmTrigger;
        [SerializeField] private AudioClip keyCardPickup;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            PlayMusic(ambientMusic);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource == null) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip);
        }

        public void PlayPhysicalFootstep() => PlaySfx(physicalFootstep);
        public void PlayPhysicalMetal() => PlaySfx(physicalMetal);
        public void PlayPhysicalDoor() => PlaySfx(physicalDoor);
        public void PlayPhysicalButton() => PlaySfx(physicalButton);
        public void PlayPhysicalSwap() => PlaySfx(physicalSwap);
        public void PlayPhysicalDeath() => PlaySfx(physicalDeath);
        public void PlayShadowEcho() => PlaySfx(shadowEcho);
        public void PlayShadowWhisper() => PlaySfx(shadowWhisper);
        public void PlayShadowSwap() => PlaySfx(shadowSwap);
        public void PlayLaserHit() => PlaySfx(laserHit);
        public void PlayDoorOpen() => PlaySfx(doorOpen);
        public void PlayAlarmTrigger() => PlaySfx(alarmTrigger);
        public void PlayKeyCardPickup() => PlaySfx(keyCardPickup);
    }
}
