using UnityEngine;
using System.Collections.Generic;

namespace ShahrEFarsh
{
    public sealed class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }
        [SerializeField] int capacity = 5;
        readonly List<string> items = new List<string>();
        public IReadOnlyList<string> Items => items;
        void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
        public bool Add(string id) { if (items.Contains(id)) return true; if (items.Count >= capacity) { UIMessage.Show("ظرفیت کیف پر است."); return false; } items.Add(id); SaveManager.Instance?.Save(); return true; }
        public bool Has(string id) => items.Contains(id);
        public bool Remove(string id) => items.Remove(id);
        public void Expand(int amount) => capacity = Mathf.Clamp(capacity + amount, 1, 20);
        public string[] Export() => items.ToArray();
        public void Restore(string[] data) { items.Clear(); if (data != null) items.AddRange(data); }
    }
}
