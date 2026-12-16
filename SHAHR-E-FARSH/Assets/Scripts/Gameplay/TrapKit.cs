using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class TrapKit : Interactable
    {
        public override void Interact(GameObject actor)
        {
            var placement = actor.GetComponent<TrapPlacementSystem>();
            if (!placement) placement = actor.AddComponent<TrapPlacementSystem>();
            placement.AddKit();
            UIMessage.Show("یک تله به تجهیزاتت اضافه شد.");
            Destroy(gameObject);
        }
    }
    public sealed class TrapPlacementSystem : MonoBehaviour
    {
        [SerializeField] int kits = 0; [SerializeField] float placeDistance = 1.35f;
        public int Kits => kits;
        public void AddKit() => kits = Mathf.Min(3, kits + 1);
        public bool PlaceTrap()
        {
            if (kits <= 0 || (GameManager.Instance && GameManager.Instance.State != GameState.Playing)) return false;
            Vector3 p = transform.position + transform.forward * placeDistance;
            if (Physics.CheckSphere(p + Vector3.up * .12f, .38f, ~0, QueryTriggerInteraction.Ignore))
            { UIMessage.Show("اینجا فضای کافی برای تله نیست."); return false; }
            var trap = new GameObject("Soroush_Deployable_Trap"); trap.transform.position = p;
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder); visual.name = "Trap_Visual"; visual.transform.SetParent(trap.transform, false); visual.transform.localScale = new Vector3(.38f,.06f,.38f); visual.transform.localPosition = Vector3.zero;
            var renderer = visual.GetComponent<Renderer>(); renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")); renderer.material.color = new Color(.22f,.19f,.15f);
            var col = visual.GetComponent<Collider>(); if (col) Destroy(col);
            var trigger = trap.AddComponent<SphereCollider>(); trigger.isTrigger = true; trigger.radius = .55f;
            trap.AddComponent<PlacedTrap>(); kits--; UIMessage.Show("تله کار گذاشته شد."); return true;
        }
    }
    public sealed class PlacedTrap : MonoBehaviour
    {
        bool triggered;
        void OnTriggerEnter(Collider other)
        {
            if (triggered || !other.GetComponent<CharacterThreatAI>()) return;
            triggered = true; var ai = other.GetComponent<CharacterThreatAI>(); ai.Stun(6f);
            UIMessage.Show("پژمان در تله افتاد؛ فرصت فرار داری."); Destroy(gameObject, .5f);
        }
    }
}
