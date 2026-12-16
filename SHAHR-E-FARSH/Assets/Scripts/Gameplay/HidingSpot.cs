using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class HidingSpot : Interactable
    {
        [SerializeField] Transform hidePosition, exitPosition;
        public Transform HidePosition => hidePosition ? hidePosition : transform;
        public Transform ExitPosition => exitPosition ? exitPosition : transform;
        public void Configure(Transform inside, Transform outside) { hidePosition = inside; exitPosition = outside; }
        public override void Interact(GameObject actor)
        {
            var stealth = actor.GetComponent<PlayerStealth>();
            if (!stealth) stealth = actor.AddComponent<PlayerStealth>();
            if (stealth.IsHidden) stealth.Exit(); else stealth.Enter(this);
        }
    }
}
