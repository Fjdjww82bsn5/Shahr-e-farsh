using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class ScenePortalInteractable : Interactable
    {
        [SerializeField] string destinationScene;
        [SerializeField] string requiredItem;
        [SerializeField] string requiredStoryFlag;
        public void Configure(string destination,string item,string storyFlag) { destinationScene=destination; requiredItem=item; requiredStoryFlag=storyFlag; }
        public override void Interact(GameObject actor)
        {
            if(!string.IsNullOrEmpty(requiredItem) && (InventoryManager.Instance==null || !InventoryManager.Instance.Has(requiredItem))) { UIMessage.Show("برای باز کردن این مسیر، کلید لازم است."); return; }
            if(!string.IsNullOrEmpty(requiredStoryFlag))
            {
                string[] flags=requiredStoryFlag.Split(';');
                foreach(string flag in flags) if(!StoryProgression.HasFound(flag)) { UIMessage.Show("هنوز همه شرایط باز شدن این مسیر فراهم نشده است."); return; }
            }
            GameManager.Instance?.LoadScene(destinationScene);
        }
    }
}
