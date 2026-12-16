using System.Collections.Generic;
using UnityEngine;

namespace ShahrEFarsh
{
    public static class StoryProgression
    {
        static readonly HashSet<string> found = new HashSet<string>();
        public static bool HasFound(string id) => found.Contains(id);
        public static void MarkFound(string id) { if (!string.IsNullOrEmpty(id) && found.Add(id)) SaveManager.Instance?.Save(); }
        public static string CurrentObjective
        {
            get
            {
                if (!HasFound("note_1")) return "نمایشگاه را بررسی کن و سرنخی از فاضل پیدا کن.";
                if (!HasFound("storage_key")) return "کلید انبار را پیدا کن.";
                if (!HasFound("note_2")) return "یادداشت دوم را در انبار پیدا کن.";
                if (!HasFound("parking_code")) return "کد دسترسی پارکینگ را به خاطر بسپار: ۷۲۴۱";
                return "مسیر زیرزمینی را پیدا کن.";
            }
        }
        public static void Reset() => found.Clear();
        public static string[] Export() { var a=new string[found.Count]; found.CopyTo(a); return a; }
        public static void Restore(string[] values) { found.Clear(); if(values!=null) foreach(var v in values) found.Add(v); }
    }
}
