using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class MainMenuController : MonoBehaviour
    {
        void OnGUI()
        {
            float w = Mathf.Min(620, Screen.width-40), h = Mathf.Min(560, Screen.height-40);
            Rect r = new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
            GUI.Box(r, "");
            GUIStyle title = new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter, fontSize=Mathf.Clamp(Screen.width/22,28,48), fontStyle=FontStyle.Bold, normal={textColor=new Color(.78f,.68f,.48f)} };
            GUI.Label(new Rect(r.x+20,r.y+28,w-40,90),"شهر فرش",title);
            GUIStyle sub = new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter, fontSize=16, normal={textColor=Color.white} };
            GUI.Label(new Rect(r.x+20,r.y+115,w-40,35),"یک تماس ناشناس؛ یک فروشگاه خالی؛ رازی در زیرزمین.",sub);
            string[] labels={"شروع بازی","ادامه بازی","تنظیمات","خروج"};
            for(int i=0;i<labels.Length;i++)
            {
                Rect b=new Rect(r.x+w*.2f,r.y+185+i*68,w*.6f,52);
                if(GUI.Button(b,labels[i]))
                {
                    if(i==0)
                    {
                        StoryProgression.Reset(); InventoryManager.Instance?.Restore(new string[0]); ProgressionManager.Instance?.ResetProgress(); EndingManager.Instance?.ResetEndings();
                        if(GameManager.Instance!=null) { GameManager.Instance.Captures=0; GameManager.Instance.FazelFreed=false; GameManager.Instance.FoundFazelPhone=false; GameManager.Instance.SilentEscape=false; }
                        MissionManager.Instance?.SetMission(MissionId.MysteriousCall); GameManager.Instance?.LoadScene("CarpetStore");
                    }
                    else if(i==1) { bool loaded=SaveManager.Instance!=null && SaveManager.Instance.Load(); string scene=loaded?SaveManager.Instance.SavedScene:"CarpetStore"; GameManager.Instance?.LoadScene(scene); }
                    else if(i==2) UIMessage.Show("تنظیمات گرافیک و صدا در مرحله بعدی توسعه اضافه می‌شود.");
                    else Application.Quit();
                }
            }
            GUI.Label(new Rect(r.x+20,r.y+h-42,w-40,24),"نسخه توسعه — فصل اول",sub);
        }
    }
}
