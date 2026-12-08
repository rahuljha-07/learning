using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Statue.WaterSort
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class ReefMusic : MonoBehaviour
    {
        private AudioSource speaker;
        private AudioClip loop;
        private CancellationTokenSource rendering;
        private bool musicEnabled;
        private bool suspended;
        private bool started;

        public bool MusicEnabled
        {
            get => musicEnabled;
            set
            {
                musicEnabled = value;
                RefreshPlayback();
            }
        }

        private void Awake()
        {
            speaker = GetComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.loop = true;
            speaker.spatialBlend = 0;
            speaker.volume = .32f;
        }

        private void OnEnable() => RefreshPlayback();

        private void OnDisable() => RefreshPlayback();

        private void OnApplicationPause(bool paused)
        {
            suspended = paused;
            RefreshPlayback();
        }

        private void RefreshPlayback()
        {
            if (!musicEnabled || !isActiveAndEnabled || suspended)
            {
                if (speaker != null && speaker.isPlaying)
                    speaker.Pause();
                return;
            }

            if (loop == null)
            {
                if (rendering == null)
                    GenerateLoop();
                return;
            }

            if (speaker.isPlaying)
                return;
            if (started)
                speaker.UnPause();
            else
            {
                speaker.Play();
                started = true;
            }
        }

        private async void GenerateLoop()
        {
            var job = new CancellationTokenSource();
            rendering = job;
            try
            {
                var samples = await Task.Run(() => ReefMusicScore.CreateSamples(job.Token), job.Token);
                if (job.IsCancellationRequested || this == null)
                    return;

                var clip = AudioClip.Create("Glass Shallows", samples.Length, 1, ReefMusicScore.SampleRate, false);
                if (clip == null || !clip.SetData(samples, 0))
                {
                    Destroy(clip);
                    Debug.LogWarning("Could not prepare reef music.");
                    return;
                }
                loop = clip;
                speaker.clip = loop;
                RefreshPlayback();
            }
            catch (OperationCanceledException) { }
            finally
            {
                rendering = null;
                job.Dispose();
            }
        }

        private void OnDestroy()
        {
            rendering?.Cancel();
            Destroy(loop);
        }
    }
}
