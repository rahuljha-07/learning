using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Statue.Core
{
    public interface IProgressStore
    {
        ProgressData Load();
        void Save(ProgressData data);
    }

    // Each slot is independently checksummed. Publishing one slot never alters the other.
    public sealed class FileProgressStore : IProgressStore
    {
        private const string HeaderPrefix = "StatueSave/";
        private const int FormatVersion = 1;
        private static readonly string Header = HeaderPrefix + FormatVersion.ToString(CultureInfo.InvariantCulture) + " ";
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        private readonly string path;
        private readonly Func<string, ProgressData> decode;
        private readonly Func<ProgressData, string> encode;
        private readonly Action<string> log;
        private Slot loaded;
        private bool hasLoaded;

        private sealed class Slot
        {
            public string Path;
            public long Revision;
            public string Contents;
            public ProgressData Data;
        }

        public FileProgressStore(string path, Func<string, ProgressData> decode, Func<ProgressData, string> encode,
            Action<string> log = null)
        {
            this.path = Path.GetFullPath(path);
            this.decode = decode ?? throw new ArgumentNullException(nameof(decode));
            this.encode = encode ?? throw new ArgumentNullException(nameof(encode));
            this.log = log;
        }

        public ProgressData Load()
        {
            using (Lock())
            {
                loaded = Latest(reportRecovery: true);
                hasLoaded = true;
                if (loaded == null)
                    return new ProgressData();

                var copy = loaded.Data.Copy();
                copy.version = ProgressData.CurrentVersion;
                return copy;
            }
        }

        public void Save(ProgressData data)
        {
            if (!Valid(data) || data.version != ProgressData.CurrentVersion)
                throw new ArgumentException("Invalid progress.", nameof(data));

            using (Lock())
            {
                if (!hasLoaded)
                    throw new InvalidOperationException("Load progress before saving.");

                var latest = Latest();
                if (loaded?.Path != latest?.Path || loaded?.Contents != latest?.Contents)
                    throw new IOException("Progress changed since it was loaded.");

                var revision = checked((latest?.Revision ?? 0) + 1);
                var payload = revision.ToString(CultureInfo.InvariantCulture) + "\n" + encode(data);
                var contents = Header + Checksum(payload) + "\n" + payload;
                var bytes = Utf8.GetBytes(contents);
                var target = latest?.Path == path ? path + ".bak" : path;
                var pending = path + ".tmp";
                using (var stream = new FileStream(pending, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(flushToDisk: true);
                }

                File.Delete(target);
                File.Move(pending, target);
                loaded = new Slot { Path = target, Revision = revision, Contents = contents };
            }
        }

        private FileStream Lock()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            return new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }

        private Slot Latest(bool reportRecovery = false)
        {
            var primary = Read(path, out var badPrimary);
            var backup = Read(path + ".bak", out var badBackup);
            if (reportRecovery && (badPrimary || badBackup || (primary == null && backup != null)))
                log?.Invoke(primary == null && backup == null ? "No valid progress save found." : "Recovered a valid progress save.");

            return primary != null && (backup == null || primary.Revision >= backup.Revision) ? primary : backup;
        }

        private Slot Read(string file, out bool damaged)
        {
            damaged = false;
            string contents;
            try
            {
                contents = File.ReadAllText(file, Utf8);
            }
            catch (FileNotFoundException) { return null; }
            catch (DecoderFallbackException)
            {
                damaged = true;
                return null;
            }

            var payload = contents;
            long revision = 0;
            var currentFormat = contents.StartsWith(Header, StringComparison.Ordinal);
            if (currentFormat)
            {
                int separator = contents.IndexOf('\n');
                int revisionEnd = separator < 0 ? -1 : contents.IndexOf('\n', separator + 1);
                if (revisionEnd < 0 || !long.TryParse(contents.Substring(separator + 1, revisionEnd - separator - 1),
                        NumberStyles.None, CultureInfo.InvariantCulture, out revision) || revision <= 0 ||
                    !string.Equals(contents.Substring(Header.Length, separator - Header.Length),
                        Checksum(contents.Substring(separator + 1)), StringComparison.Ordinal))
                {
                    damaged = true;
                    return null;
                }

                payload = contents.Substring(revisionEnd + 1);
            }
            else if (contents.StartsWith(HeaderPrefix, StringComparison.Ordinal))
            {
                int versionEnd = contents.IndexOf(' ', HeaderPrefix.Length);
                if (versionEnd < 0)
                    versionEnd = contents.Length;
                if (int.TryParse(contents.Substring(HeaderPrefix.Length, versionEnd - HeaderPrefix.Length),
                        NumberStyles.None, CultureInfo.InvariantCulture, out int format) && format > FormatVersion)
                    throw new NotSupportedException("This progress file uses a newer save format.");

                damaged = true;
                return null;
            }

            ProgressData data;
            try { data = decode(payload); }
            catch (ArgumentException) { data = null; }

            if (data?.version > ProgressData.CurrentVersion)
                throw new NotSupportedException("This progress file uses a newer data version.");

            int expectedVersion = currentFormat ? ProgressData.CurrentVersion : 1;
            damaged = !Valid(data) || data.version != expectedVersion;
            return damaged ? null : new Slot { Path = file, Revision = revision, Contents = contents, Data = data };
        }

        private static bool Valid(ProgressData data) =>
            data != null && data.coins >= 0 && data.level >= 0 && ValidIds(data.owned) && ValidIds(data.rewards);

        private static bool ValidIds(List<string> ids)
        {
            if (ids == null)
                return false;

            var unique = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in ids)
            {
                if (string.IsNullOrWhiteSpace(id) || !unique.Add(id))
                    return false;
            }

            return true;
        }

        private static string Checksum(string payload)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Utf8.GetBytes(payload)));
        }
    }
}
