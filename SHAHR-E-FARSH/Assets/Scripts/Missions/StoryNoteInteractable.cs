using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class StoryNoteInteractable : Interactable
    {
        [TextArea(3, 8)] [SerializeField] string noteText;
        [SerializeField] string noteId;
        bool read;
        public void Configure(string id, string content) { noteId = id; noteText = content; }
        public override void Interact(GameObject actor)
        {
            read = true;
            if (!string.IsNullOrEmpty(noteId)) StoryProgression.MarkFound(noteId);
            UIMessage.Show(noteText + "\n\n(برای بستن، دوباره تعامل را بزن)");
        }
    }
}
