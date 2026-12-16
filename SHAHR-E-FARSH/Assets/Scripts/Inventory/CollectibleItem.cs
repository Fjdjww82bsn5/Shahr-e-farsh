using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class CollectibleItem : Interactable
    {
        [SerializeField] string itemId;
        public void Configure(string id) => itemId = id;
        public override void Interact(GameObject actor)
        {
            if (InventoryManager.Instance.Add(itemId))
            {
                StoryProgression.MarkFound(itemId);
                if(itemId=="FazelPhone" && GameManager.Instance!=null) GameManager.Instance.FoundFazelPhone=true;
                UIMessage.Show(itemId + " دریافت شد."); Destroy(gameObject);
            }
        }
    }
}
