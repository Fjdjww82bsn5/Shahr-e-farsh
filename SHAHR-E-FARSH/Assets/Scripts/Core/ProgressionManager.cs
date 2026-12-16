using UnityEngine;
using System.Collections.Generic;

namespace ShahrEFarsh
{
    public sealed class ProgressionManager : MonoBehaviour
    {
        public static ProgressionManager Instance { get; private set; }
        private readonly HashSet<MissionId> completed = new HashSet<MissionId>();
        public bool IsPejmanUnlocked => completed.Contains(MissionId.FazelCityRoute) && completed.Contains(MissionId.SoroushCityRoute);
        private void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
        public void Complete(MissionId mission) { completed.Add(mission); SaveManager.Instance?.Save(); }
        public bool IsComplete(MissionId mission) => completed.Contains(mission);
        public void ResetProgress() { completed.Clear(); }
        public string[] GetCompletedMissions() { var a = new string[completed.Count]; int i=0; foreach (var m in completed) a[i++]=m.ToString(); return a; }
        public void Restore(string[] names) { completed.Clear(); if (names == null) return; foreach (var n in names) if (System.Enum.TryParse(n, out MissionId m)) completed.Add(m); }
    }
}
