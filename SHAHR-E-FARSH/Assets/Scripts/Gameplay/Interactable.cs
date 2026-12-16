using UnityEngine;

namespace ShahrEFarsh
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] string prompt = "تعامل";
        public string Prompt => prompt;
        public abstract void Interact(GameObject actor);
    }
}
