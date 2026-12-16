using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class UIMessage : MonoBehaviour
    {
        static string currentMessage = "";
        static float hideAt;
        GUIStyle style;
        public static void Show(string message) { currentMessage = message ?? ""; hideAt = Time.unscaledTime + 7f; Debug.Log(currentMessage); }
        void OnGUI()
        {
            if (string.IsNullOrEmpty(currentMessage) || Time.unscaledTime > hideAt) return;
            if (style == null) style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Clamp(Screen.width/42, 16, 24), wordWrap = true, normal = { textColor = Color.white } };
            float w = Mathf.Min(Screen.width-32, 760), h = Mathf.Min(130, Screen.height*.22f);
            GUI.Box(new Rect((Screen.width-w)/2, Screen.height-h-24, w, h), currentMessage, style);
        }
    }
}
