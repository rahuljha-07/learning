using UnityEngine;

namespace Statue.Core
{
    public sealed class LocalProgress : IProgressStore
    {
        private readonly FileProgressStore journal;

        public LocalProgress(string path)
        {
            journal = new FileProgressStore(path, Decode,
                data => JsonUtility.ToJson(data), message => Debug.LogWarning(message));
        }

        public ProgressData Load() => journal.Load();
        public void Save(ProgressData data) => journal.Save(data);

        private static ProgressData Decode(string json)
        {
            // Preserve invalid values for required fields missing from a damaged legacy save.
            var data = new ProgressData
            {
                version = 0,
                coins = -1,
                level = -1,
                rewards = null,
                owned = null
            };
            JsonUtility.FromJsonOverwrite(json, data);
            return data;
        }
    }
}
