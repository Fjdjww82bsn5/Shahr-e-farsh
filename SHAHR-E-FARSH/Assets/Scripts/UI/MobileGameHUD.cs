using UnityEngine;

namespace ShahrEFarsh
{
    public sealed class MobileGameHUD : MonoBehaviour
    {
        PlayerMotor motor; InteractionScanner scanner; PlayerCameraRig cameraRig; bool crouched; CharacterThreatAI threat; PlayerStamina stamina; NoiseDecoySystem decoys;
        void Awake() { motor=FindObjectOfType<PlayerMotor>(); scanner=FindObjectOfType<InteractionScanner>(); cameraRig=FindObjectOfType<PlayerCameraRig>(); threat=FindObjectOfType<CharacterThreatAI>(); stamina=motor?motor.GetComponent<PlayerStamina>():null; decoys=motor?motor.GetComponent<NoiseDecoySystem>():null; }
        void OnGUI()
        {
            if(!motor) return;
            if(GameManager.Instance!=null && GameManager.Instance.State==GameState.GameOver)
            {
                float gw=Mathf.Min(420,Screen.width-40), gh=230; Rect gr=new Rect((Screen.width-gw)/2,(Screen.height-gh)/2,gw,gh); GUI.Box(gr,"شکست خوردی؛ پژمان پیدایت کرد.");
                if(GUI.Button(new Rect(gr.x+30,gr.y+75,gw-60,48),"تلاش دوباره")) { GameManager.Instance.Captures=0; GameManager.Instance.LoadScene(GameManager.Instance.CurrentScene); }
                if(GUI.Button(new Rect(gr.x+30,gr.y+135,gw-60,48),"منوی اصلی")) { GameManager.Instance.Captures=0; GameManager.Instance.LoadScene("MainMenu"); }
                return;
            }
            if(GameManager.Instance!=null && GameManager.Instance.State==GameState.Paused)
            {
                float pw=Mathf.Min(420,Screen.width-40), ph=300; Rect pr=new Rect((Screen.width-pw)/2,(Screen.height-ph)/2,pw,ph); GUI.Box(pr,"بازی متوقف شد");
                if(GUI.Button(new Rect(pr.x+35,pr.y+65,pw-70,48),"ادامه بازی")) GameManager.Instance.TogglePause();
                if(GUI.Button(new Rect(pr.x+35,pr.y+125,pw-70,48),"شروع مجدد مرحله")) GameManager.Instance.LoadScene(GameManager.Instance.CurrentScene);
                if(GUI.Button(new Rect(pr.x+35,pr.y+185,pw-70,48),"بازگشت به منوی اصلی")) GameManager.Instance.LoadScene("MainMenu");
                return;
            }
            GUIStyle objective=new GUIStyle(GUI.skin.box){alignment=TextAnchor.MiddleRight,fontSize=16,wordWrap=true,normal={textColor=Color.white}};
            GUI.Box(new Rect(Screen.width-330,14,310,64),StoryProgression.CurrentObjective,objective);
            if(stamina) { GUI.Box(new Rect(Screen.width-230,84,210,22),"توان: "+Mathf.RoundToInt(stamina.Normalized*100)+"%"); GUI.Box(new Rect(Screen.width-230,84,210*stamina.Normalized,22),""); }
            if(threat) GUI.Box(new Rect(Screen.width-230,110,210,26),"خطر: "+(threat.AlertLevel>.72f?"زیاد":threat.AlertLevel>.3f?"مشکوک":"کم"));
            float unit=Mathf.Clamp(Screen.width*.11f,58,86); float x=18, y=Screen.height-unit*2.7f;
            if(GUI.RepeatButton(new Rect(x+unit,y,unit,unit),"▲")) motor.SetMove(new Vector2(0,1));
            else if(GUI.RepeatButton(new Rect(x+unit,y+unit,unit,unit),"▼")) motor.SetMove(new Vector2(0,-1));
            else if(GUI.RepeatButton(new Rect(x,y+unit,unit,unit),"◀")) motor.SetMove(new Vector2(-1,0));
            else if(GUI.RepeatButton(new Rect(x+unit*2,y+unit,unit,unit),"▶")) motor.SetMove(new Vector2(1,0));
            else motor.SetMove(Vector2.zero);
            float bx=Screen.width-unit*1.35f;
            if(GUI.Button(new Rect(bx,Screen.height-unit*3.1f,unit,unit),"تعامل")) scanner?.Interact();
            if(GUI.RepeatButton(new Rect(bx,Screen.height-unit*2f,unit,unit),"دویدن")) motor.SetRun(true); else motor.SetRun(false);
            if(GUI.Button(new Rect(bx,Screen.height-unit*.95f,unit,unit),"پرش")) motor.Jump();
            if(GUI.Button(new Rect(bx-unit*1.15f,Screen.height-unit*.95f,unit,unit),"دوربین")) cameraRig?.SetMode(cameraRig.Mode==CameraMode.FirstPerson?CameraMode.ThirdPerson:CameraMode.FirstPerson);
            if(GUI.Button(new Rect(bx-unit*1.15f,Screen.height-unit*2f,unit,unit),crouched?"ایستادن":"خیز")) { crouched=!crouched; motor.SetCrouch(crouched); }
            var trapSystem= motor.GetComponent<TrapPlacementSystem>();
            if(trapSystem && trapSystem.Kits>0 && GUI.Button(new Rect(bx-unit*1.15f,Screen.height-unit*3.1f,unit,unit),"تله ("+trapSystem.Kits+")")) trapSystem.PlaceTrap();
            if(decoys && decoys.Charges>0 && GUI.Button(new Rect(bx-unit*2.3f,Screen.height-unit*3.1f,unit,unit),"طعمه ("+decoys.Charges+")")) decoys.Deploy();
            var flashlight= motor.GetComponent<FlashlightSystem>();
            if(flashlight)
            {
                if(GUI.Button(new Rect(bx-unit*2.3f,Screen.height-unit*2f,unit,unit),flashlight.IsOn?"فلاش ✓":"فلاش")) flashlight.Toggle();
                GUI.Box(new Rect(bx-unit*2.3f,Screen.height-unit*.95f,unit*1.2f,24),"باتری: "+Mathf.RoundToInt(flashlight.Battery01*100)+"%");
            }
            if(GUI.Button(new Rect(18,14,100,42),"مکث")) GameManager.Instance?.TogglePause();
        }
    }
}
