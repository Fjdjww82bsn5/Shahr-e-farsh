using UnityEngine;
using System;

namespace ShahrEFarsh
{
    public sealed class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }
        public MissionId CurrentMission { get; private set; } = MissionId.MysteriousCall;
        public event Action<MissionId> MissionChanged;
        void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
        public void SetMission(MissionId id) { CurrentMission = id; MissionChanged?.Invoke(id); }
        public void CompleteCurrent() { ProgressionManager.Instance?.Complete(CurrentMission); UIMessage.Show("مرحله تکمیل شد."); }
    }
}
