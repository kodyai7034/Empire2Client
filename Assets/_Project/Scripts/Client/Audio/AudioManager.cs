using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.Client.Audio
{
    /// <summary>
    /// Client-side audio manager. Subscribes to game events and plays sounds.
    /// No Mirror dependency — all audio is client-side.
    /// Supports: music (looping), ambient (looping), SFX (one-shot).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;

        [Header("Music")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip worldMusic;
        [SerializeField] private AudioClip combatMusic;

        [Header("UI Sounds")]
        [SerializeField] private AudioClip buttonClickSFX;
        [SerializeField] private AudioClip lootPickupSFX;
        [SerializeField] private AudioClip levelUpSFX;
        [SerializeField] private AudioClip equipSFX;

        [Header("Volume")]
        [Range(0f, 1f)] public float musicVolume = 0.5f;
        [Range(0f, 1f)] public float sfxVolume = 0.8f;

        private bool inCombat;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Create audio sources if not assigned
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }
            if (ambientSource == null)
            {
                ambientSource = gameObject.AddComponent<AudioSource>();
                ambientSource.loop = true;
                ambientSource.playOnAwake = false;
            }

            EventBus.Subscribe<LevelUpEvent>(OnLevelUp);
            EventBus.Subscribe<ItemLootedEvent>(OnItemLooted);
            EventBus.Subscribe<ItemEquippedEvent>(OnItemEquipped);
            EventBus.Subscribe<StateChangedEvent>(OnStateChanged);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<LevelUpEvent>(OnLevelUp);
            EventBus.Unsubscribe<ItemLootedEvent>(OnItemLooted);
            EventBus.Unsubscribe<ItemEquippedEvent>(OnItemEquipped);
            EventBus.Unsubscribe<StateChangedEvent>(OnStateChanged);
            if (Instance == this) Instance = null;
        }

        // ── Music Control ─────────────────────────────────────────

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource.clip == clip) return;
            musicSource.clip = clip;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }

        public void StopMusic()
        {
            musicSource.Stop();
            musicSource.clip = null;
        }

        public void PlayMenuMusic() => PlayMusic(menuMusic);
        public void PlayWorldMusic() => PlayMusic(worldMusic);

        // ── SFX ───────────────────────────────────────────────────

        /// <summary>Play a one-shot SFX at the listener position.</summary>
        public void PlaySFX(AudioClip clip)
        {
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, Camera.main != null ? Camera.main.transform.position : Vector3.zero, sfxVolume);
        }

        /// <summary>Play a one-shot SFX at a world position (3D sound).</summary>
        public static void PlaySFXAtPoint(AudioClip clip, Vector3 position, float volume = 0.8f)
        {
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, position, volume);
        }

        public void PlayButtonClick() => PlaySFX(buttonClickSFX);

        // ── Event Handlers ────────────────────────────────────────

        private void OnLevelUp(LevelUpEvent evt)
        {
            PlaySFX(levelUpSFX);
        }

        private void OnItemLooted(ItemLootedEvent evt)
        {
            PlaySFX(lootPickupSFX);
        }

        private void OnItemEquipped(ItemEquippedEvent evt)
        {
            PlaySFX(equipSFX);
        }

        private void OnStateChanged(StateChangedEvent evt)
        {
            // Toggle combat music when entering/leaving combat
            var newState = (EntityState)evt.NewState;
            var oldState = (EntityState)evt.OldState;

            if (newState == EntityState.Combat && !inCombat)
            {
                inCombat = true;
                if (combatMusic != null)
                    PlayMusic(combatMusic);
            }
            else if (oldState == EntityState.Combat && newState != EntityState.Combat && inCombat)
            {
                inCombat = false;
                if (worldMusic != null)
                    PlayMusic(worldMusic);
            }
        }
    }
}
