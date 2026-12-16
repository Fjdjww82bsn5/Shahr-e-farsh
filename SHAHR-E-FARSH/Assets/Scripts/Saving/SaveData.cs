using System;

namespace ShahrEFarsh
{
    [Serializable] public sealed class SaveData
    {
        public int version = 1;
        public string scene = "CarpetStore";
        public float[] playerPosition = { 0, 1, 0 };
        public string[] inventory = Array.Empty<string>();
        public string[] completedMissions = Array.Empty<string>();
        public string[] endings = Array.Empty<string>();
        public string[] storyFlags = Array.Empty<string>();
        public bool fazelFreed, foundPhone, silentEscape;
        public int captures;
    }
}
