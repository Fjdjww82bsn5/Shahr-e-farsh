using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class FusePanel : Interactable
    {
        [SerializeField] GameObject shutter;
        [SerializeField] string accessCode = "7241";
        bool powered;
        public void Configure(GameObject targetShutter) => shutter = targetShutter;
        public override void Interact(GameObject actor)
        {
            if (powered) { UIMessage.Show("برق از قبل وصل است."); return; }
            powered = true;
            StoryProgression.MarkFound("power_on");
            if (shutter) shutter.transform.position += Vector3.up * 3.5f;
            UIMessage.Show("برق وصل شد. کرکره باز شد.");
        }
    }
}
