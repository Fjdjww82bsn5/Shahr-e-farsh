using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class KeyDoor : Interactable
    {
        [SerializeField] string requiredKey;
        [SerializeField] Transform hinge;
        [SerializeField] float openAngle = 95f;
        bool opened;
        public override void Interact(GameObject actor)
        {
            if (opened) return;
            if (!string.IsNullOrEmpty(requiredKey) && !InventoryManager.Instance.Has(requiredKey)) { UIMessage.Show("این در قفل است."); return; }
            opened = true;
            if (hinge) hinge.localRotation = Quaternion.Euler(0, openAngle, 0);
            else transform.Rotate(0, openAngle, 0);
        }
    }
}
