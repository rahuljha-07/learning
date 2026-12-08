using Statue.Core;
using Statue.UI;
using UnityEngine;

namespace Statue.WaterSort
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class ReefFeedback : MonoBehaviour
    {
        private AudioSource speaker;
        private AudioClip selection;
        private AudioClip pour;
        private AudioClip completion;
        private bool soundEnabled = true;
        private readonly IHaptics haptics = new MobileHaptics();

        public bool SoundEnabled
        {
            get => soundEnabled;
            set
            {
                soundEnabled = value;
                if (!value)
                    Stop();
            }
        }

        public bool HapticsEnabled { get; set; }

        private void Awake()
        {
            speaker = GetComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0;
            if (FindFirstObjectByType<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();

            selection = CreateClip(ReefCue.Selection);
            pour = CreateClip(ReefCue.Pour);
            completion = CreateClip(ReefCue.Completion);
        }

        public void PlaySelection() => Play(selection);

        public void PlayPour() => Play(pour);

        public void PlayCompletion()
        {
            Play(completion);
            if (HapticsEnabled && isActiveAndEnabled)
                haptics.Completion();
        }

        public void Stop()
        {
            if (speaker != null)
                speaker.Stop();
        }

        private void Play(AudioClip clip)
        {
            if (!SoundEnabled || !isActiveAndEnabled || clip == null)
                return;

            speaker.clip = clip;
            speaker.Play();
        }

        private static AudioClip CreateClip(ReefCue cue)
        {
            float[] samples = ReefSound.CreateSamples(cue);
            var clip = AudioClip.Create("Reef " + cue, samples.Length, 1, ReefSound.SampleRate, false);
            if (clip != null && clip.SetData(samples, 0))
                return clip;

            Destroy(clip);
            Debug.LogWarning("Could not initialize reef audio cue " + cue);
            return null;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                Stop();
        }

        private void OnDisable() => Stop();

        private void OnDestroy()
        {
            Destroy(selection);
            Destroy(pour);
            Destroy(completion);
        }
    }
}
