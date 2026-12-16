using System;
using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class KeypadOverlay : MonoBehaviour
    {
        static KeypadOverlay instance;
        static string expected;
        static Action<string> callback;
        string entered = "";
        bool visible;
        public static void Open(string code, Action<string> onSubmit)
        {
            if (!instance) { var go = new GameObject("KeypadOverlay"); instance = go.AddComponent<KeypadOverlay>(); }
            expected = code; callback = onSubmit; instance.entered = ""; instance.visible = true;
        }
        void OnGUI()
        {
            if (!visible) return;
            float w = Mathf.Min(420, Screen.width - 32), h = 430;
            Rect panel = new Rect((Screen.width-w)/2, (Screen.height-h)/2, w, h);
            GUI.Box(panel, "ورود کد دسترسی");
            GUIStyle display = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 30, normal = { textColor = Color.white } };
            GUI.Label(new Rect(panel.x+20,panel.y+38,w-40,48), entered.PadRight(4, '•'), display);
            string[] keys = { "1","2","3","4","5","6","7","8","9","پاک","0","تأیید" };
            for (int i=0;i<keys.Length;i++)
            {
                int col=i%3, row=i/3; Rect r=new Rect(panel.x+24+col*((w-48)/3),panel.y+100+row*68,(w-60)/3,58);
                if (GUI.Button(r,keys[i]))
                {
                    if (keys[i]=="پاک") entered="";
                    else if (keys[i]=="تأیید") { visible=false; callback?.Invoke(entered); }
                    else if (entered.Length<8) entered+=keys[i];
                }
            }
            if (GUI.Button(new Rect(panel.x+24,panel.y+h-48,w-48,34),"انصراف")) visible=false;
        }
    }
}
