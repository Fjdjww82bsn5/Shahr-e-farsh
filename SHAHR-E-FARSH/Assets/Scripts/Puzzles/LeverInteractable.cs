using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class LeverInteractable : Interactable
    {
        [SerializeField] LeverSequencePuzzle puzzle;
        [SerializeField] int leverNumber;
        bool used;
        Quaternion restRotation;
        void Awake() { restRotation=transform.localRotation; }
        public void Configure(LeverSequencePuzzle owner, int number) { puzzle=owner; leverNumber=number; restRotation=transform.localRotation; }
        public override void Interact(GameObject actor) { if (used || !puzzle) return; used=true; transform.Rotate(0,0,-35f); puzzle.ActivateLever(leverNumber); }
        public void ResetLever() { used=false; transform.localRotation=restRotation; }
        public void LockLever() { used=true; }
    }
}
