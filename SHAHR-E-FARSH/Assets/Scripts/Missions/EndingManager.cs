using UnityEngine;
using System.Collections.Generic;

namespace ShahrEFarsh
{
    public sealed class EndingManager : MonoBehaviour
    {
        public static EndingManager Instance { get; private set; }
        readonly HashSet<EndingId> unlocked = new HashSet<EndingId>();
        void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
        public bool TryResolve(EndingId ending)
        {
            bool valid = ending switch
            {
                EndingId.SilentCarpet => GameManager.Instance.Captures == 0 && GameManager.Instance.FoundFazelPhone && GameManager.Instance.FazelFreed && GameManager.Instance.SilentEscape,
                EndingId.TwoPersonEscape => GameManager.Instance.FazelFreed,
                EndingId.EscapeAlone => !GameManager.Instance.FazelFreed,
                _ => true
            };
            if (valid) { unlocked.Add(ending); GameManager.Instance.SetState(GameState.Ending); SaveManager.Instance?.Save(); }
            return valid;
        }
        public bool IsUnlocked(EndingId id) => unlocked.Contains(id);
        public void ResetEndings() { unlocked.Clear(); }
        public string[] Export() { var a = new string[unlocked.Count]; int i=0; foreach (var e in unlocked) a[i++]=e.ToString(); return a; }
        public void Restore(string[] names) { unlocked.Clear(); if (names == null) return; foreach (var n in names) if (System.Enum.TryParse(n, out EndingId e)) unlocked.Add(e); }
        public static readonly EndingId[] AllEndings = (EndingId[])System.Enum.GetValues(typeof(EndingId));
    }
}
