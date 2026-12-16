using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class NumericKeypadInteractable : Interactable
    {
        [SerializeField] string correctCode = "7241";
        [SerializeField] GameObject targetDoor;
        [SerializeField] string successMessage = "قفل باز شد.";
        bool unlocked;
        public void Configure(GameObject door, string code) { targetDoor = door; correctCode = code; }
        public override void Interact(GameObject actor)
        {
            if (unlocked) { UIMessage.Show("این قفل قبلاً باز شده است."); return; }
            KeypadOverlay.Open(correctCode, submitted =>
            {
                if (submitted == correctCode)
                {
                    unlocked = true;
                    if (targetDoor) targetDoor.SetActive(false);
                    UIMessage.Show(successMessage);
                    StoryProgression.MarkFound("parking_code");
                }
                else UIMessage.Show("کد اشتباه است. دوباره امتحان کن.");
            });
        }
    }
}
