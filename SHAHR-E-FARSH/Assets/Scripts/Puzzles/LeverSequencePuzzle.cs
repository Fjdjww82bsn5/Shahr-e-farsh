using UnityEngine;
using System.Collections.Generic;

namespace ShahrEFarsh
{
    public sealed class LeverSequencePuzzle : MonoBehaviour
    {
        [SerializeField] int[] solution = { 2, 3, 1 };
        [SerializeField] GameObject laboratoryDoor;
        readonly List<int> entered = new List<int>();
        readonly List<LeverInteractable> levers = new List<LeverInteractable>();
        bool completed;
        public void Configure(GameObject door) => laboratoryDoor = door;
        public void RegisterLever(LeverInteractable lever) { if(lever && !levers.Contains(lever)) levers.Add(lever); }
        public void ActivateLever(int number)
        {
            if (completed || entered.Count >= solution.Length) return;
            entered.Add(number);
            int index = entered.Count - 1;
            if (entered[index] != solution[index])
            {
                entered.Clear(); foreach(var lever in levers) if(lever) lever.ResetLever();
                UIMessage.Show("ترتیب اشتباه است! صدایی از راهرو می‌آید...");
                return;
            }
            if (entered.Count == solution.Length)
            {
                completed=true; foreach(var lever in levers) if(lever) lever.LockLever();
                if (laboratoryDoor) laboratoryDoor.transform.position += Vector3.up * 3f;
                UIMessage.Show("قفل آزمایشگاه باز شد.");
                StoryProgression.MarkFound("laboratory_unlocked");
            }
        }
        public void ResetPuzzle() { if(completed) return; entered.Clear(); foreach(var lever in levers) if(lever) lever.ResetLever(); }
    }
}
