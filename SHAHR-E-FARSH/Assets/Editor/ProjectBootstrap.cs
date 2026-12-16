#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using ShahrEFarsh;

public static class ProjectBootstrap
{
    static readonly string[] SceneNames = { "MainMenu", "CarpetStore", "Warehouse", "Parking", "Underground", "Laboratory", "City", "HiddenPrison", "ExecutiveOffice" };
    static Material wallMat, floorMat, darkMat, goldMat, carpetRed, carpetBlue;

    [MenuItem("SHAHR-E FARSH/Generate Starter Scenes")]
    public static void Generate()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Art/Materials");
        AssetDatabase.Refresh();
        foreach (var name in SceneNames) BuildScene(name);
        AssetDatabase.Refresh();
        EditorBuildSettings.scenes = System.Array.ConvertAll(SceneNames, n => new EditorBuildSettingsScene("Assets/Scenes/" + n + ".unity", true));
        EditorUtility.DisplayDialog("SHAHR-E FARSH", "Nine scenes generated. Open MainMenu and press Play, or open CarpetStore for direct testing.", "OK");
    }

    static void BuildScene(string sceneName)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateMaterials();
        var systems = new GameObject("PersistentSystems");
        systems.AddComponent<GameManager>(); systems.AddComponent<ProgressionManager>(); systems.AddComponent<InventoryManager>(); systems.AddComponent<SaveManager>(); systems.AddComponent<MissionManager>(); systems.AddComponent<EndingManager>(); systems.AddComponent<UIMessage>();
        RenderSettings.ambientLight = new Color(.12f,.115f,.12f);
        RenderSettings.fog = sceneName != "MainMenu"; RenderSettings.fogColor = new Color(.10f,.095f,.09f); RenderSettings.fogDensity=.012f;
        var light = new GameObject("Warm_Showroom_Key_Light"); var dl = light.AddComponent<Light>(); dl.type=LightType.Directional; dl.intensity=.72f; dl.color=new Color(1f,.82f,.66f); light.transform.rotation=Quaternion.Euler(48,-32,0);
        MakeBox("Floor",new Vector3(0,-.25f,0),new Vector3(32,.5f,32),floorMat);
        MakeBox("BackWall",new Vector3(0,2,16),new Vector3(32,4,.4f),wallMat);
        MakeBox("LeftWall",new Vector3(-16,2,0),new Vector3(.4f,4,32),wallMat);
        MakeBox("RightWall",new Vector3(16,2,0),new Vector3(.4f,4,32),wallMat);
        MakeBox("FrontWall_Left",new Vector3(-10,2,-16),new Vector3(12,4,.4f),wallMat);
        MakeBox("FrontWall_Right",new Vector3(10,2,-16),new Vector3(12,4,.4f),wallMat);
        AddText("SH AHR-E FARSH",new Vector3(0,3.2f,15.72f),.65f,goldMat.color);

        if(sceneName=="MainMenu") { new GameObject("MainMenuUI").AddComponent<MainMenuController>(); }
        else
        {
            var player=new GameObject("Soroush_Player_Controller"); player.transform.position=new Vector3(0,1, -11); CharacterBlockoutFactory.CreateSoroush(player.transform); var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.34f; cc.center=new Vector3(0,.9f,0); player.AddComponent<PlayerMotor>(); player.AddComponent<PlayerStealth>(); player.AddComponent<PlayerStamina>(); player.AddComponent<TrapPlacementSystem>(); player.AddComponent<NoiseDecoySystem>(); player.AddComponent<FlashlightSystem>();
            var camObj=new GameObject("PlayerCamera"); var cam=camObj.AddComponent<Camera>(); cam.tag="MainCamera"; cam.fieldOfView=72; var rig=camObj.AddComponent<PlayerCameraRig>(); rig.Configure(player.transform,cam); var scanner=player.AddComponent<InteractionScanner>(); scanner.Configure(cam);
            new GameObject("MobileHUD").AddComponent<MobileGameHUD>();
            BuildSceneSpecific(sceneName);
            BuildArchitecturalDressing(sceneName);
            var ambience = new GameObject("Environmental_Audio");
            ambience.AddComponent<ShahrAmbientAudio>().Configure(sceneName);
            if(sceneName=="Underground" || sceneName=="HiddenPrison") CharacterBlockoutFactory.CreatePejman(new Vector3(0,0,8),player.transform);
        }
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/"+sceneName+".unity");
    }

    static void BuildSceneSpecific(string name)
    {
        if(name=="CarpetStore")
        {
            AddText("نمایشگاه فرش",new Vector3(0,3.15f,14.7f),.48f,new Color(.78f,.67f,.46f));
            AddPointLight("Showroom_Warm_Spot_A",new Vector3(-6,3.6f,1),new Color(1f,.72f,.48f),3.2f,13f);
            AddPointLight("Showroom_Warm_Spot_B",new Vector3(6,3.6f,1),new Color(.72f,.8f,1f),2.8f,12f);
            MakeBox("Reception_Counter",new Vector3(0,.65f,7),new Vector3(5,1.3f,1.1f),darkMat);
            MakeBox("Display_Rug_Red",new Vector3(-6,.035f,1),new Vector3(5,.07f,7),carpetRed);
            MakeBox("Display_Rug_Blue",new Vector3(6,.035f,1),new Vector3(5,.07f,7),carpetBlue);
            for(int i=0;i<5;i++) { float z=-2+i*3; MakeBox("Carpet_Rack_"+i,new Vector3(-11,1.5f,z),new Vector3(.55f,3,.5f),goldMat); MakeBox("Rolled_Carpet_"+i,new Vector3(-10.55f,1.35f,z),new Vector3(.35f,2.2f,.35f),i%2==0?carpetRed:carpetBlue); }
            MakeBox("Office_Door",new Vector3(11,1.5f,7),new Vector3(.25f,3,2),darkMat);
            var warehouseDoor=MakeBox("Warehouse_Door",new Vector3(0,1.5f,15.72f),new Vector3(3,3,.25f),darkMat); warehouseDoor.AddComponent<ScenePortalInteractable>().Configure("Warehouse","storage_key",null);
            AddNote("First_Note",new Vector3(-3,.95f,5),"note_1","قبض فاضل نشان می‌دهد سه شب پیش اینجا بوده... ولی چرا کسی ازش خبر ندارد؟");
            AddCollectible("Storage_Key",new Vector3(3,1.15f,6),"storage_key");
            AddText("انبار",new Vector3(0,2.7f,15.48f),.25f,Color.white);
            AddText("دفتر",new Vector3(11,3.2f,7),.22f,Color.white);
        }
        else if(name=="Warehouse")
        {
            AddFlashlightBattery("Warehouse_Battery_Cell",new Vector3(-5,.25f,-3));
            for(int i=0;i<4;i++) { MakeBox("Storage_Shelf_"+i,new Vector3(-9+i*6,1.6f,3),new Vector3(.4f,3.2f,10),goldMat); for(int j=0;j<3;j++) MakeBox("Stored_Carpet_"+i+"_"+j,new Vector3(-8.7f+i*6,0.5f+j,3),new Vector3(.25f,.6f,8),j%2==0?carpetRed:carpetBlue); }
            AddNote("Second_Note",new Vector3(5,1,7),"note_2","ورودی پارکینگ زیرزمین از پشت انبار است. کد دسترسی: ۷۲۴۱");
            var parkingPortal=MakeBox("Portal_To_Parking",new Vector3(0,1.5f,15.5f),new Vector3(2.4f,2.8f,.2f),goldMat); parkingPortal.AddComponent<ScenePortalInteractable>().Configure("Parking",null,"note_2");
            AddText("پارکینگ زیرزمینی",new Vector3(0,3,15.2f),.4f,Color.white);
            AddCollectible("Trap_Kit",new Vector3(7,.5f,5),"trap_kit");
            var kit = GameObject.Find("Trap_Kit"); if(kit) { Object.DestroyImmediate(kit.GetComponent<CollectibleItem>()); kit.AddComponent<TrapKit>(); }
            AddHidingLocker("Parking_Locker",new Vector3(12,1.1f,-5));
        }
        else if(name=="Parking")
        {
            for(int i=0;i<3;i++) { var car=MakeBox("Parked_Car_"+i,new Vector3(-8+i*8,.75f,1+i%2*5),new Vector3(3.2f,1.5f,5.5f),i==1?carpetBlue:darkMat); MakeBox("Car_Windshield_"+i,car.transform.position+new Vector3(0,.55f,-.5f),new Vector3(2.6f,.55f,1.4f),goldMat); }
            var shutter=MakeBox("Main_Shutter",new Vector3(0,1.8f,15.55f),new Vector3(6,3,.3f),goldMat);
            var accessGate=MakeBox("Access_Gate",new Vector3(-8,1.5f,10),new Vector3(.3f,3,3),darkMat); var keypad=MakeBox("Access_Keypad",new Vector3(-6.5f,1.2f,10),new Vector3(.25f,.5f,.2f),goldMat); keypad.AddComponent<NumericKeypadInteractable>().Configure(accessGate,"7241");
            var fuse=MakeBox("Main_Fuse_Panel",new Vector3(5,1.3f,11),new Vector3(.6f,.9f,.3f),goldMat); fuse.AddComponent<FusePanel>().Configure(shutter);
            var undergroundPortal=MakeBox("Portal_To_Underground",new Vector3(0,1.5f,14.7f),new Vector3(2.4f,2.8f,.2f),goldMat); undergroundPortal.AddComponent<ScenePortalInteractable>().Configure("Underground",null,"parking_code;power_on");
            AddText("کد دسترسی",new Vector3(-6.5f,2,10),.2f,Color.white); AddText("تابلو برق اصلی",new Vector3(5,2,11),.2f,Color.white);
        }
        else if(name=="Underground")
        {
            AddFlashlightBattery("Underground_Battery_Cell",new Vector3(9,.25f,-7));
            for(int i=0;i<5;i++) { MakeBox("Maze_Partition_"+i,new Vector3(-10+i*5,1.5f,3+(i%2)*5),new Vector3(.35f,3,10),darkMat); }
            var door=MakeBox("Laboratory_Door",new Vector3(0,1.5f,15.5f),new Vector3(3,3,.3f),goldMat); var puzzle=new GameObject("Lever_Sequence_231").AddComponent<LeverSequencePuzzle>(); puzzle.Configure(door);
            for(int i=1;i<=3;i++) { var lever=MakeBox("Lever_"+i,new Vector3(-5+i*5,1,6),new Vector3(.3f,1,.3f),goldMat); var leverComponent=lever.AddComponent<LeverInteractable>(); leverComponent.Configure(puzzle,i); puzzle.RegisterLever(leverComponent); }
            AddHidingLocker("Underground_Locker",new Vector3(-12,1.1f,-8));
            var undergroundKit=MakeBox("Underground_Trap_Kit",new Vector3(10,.25f,-7),new Vector3(.45f,.18f,.3f),goldMat); undergroundKit.AddComponent<TrapKit>();
        }
        else if(name=="Laboratory")
        {
            CharacterBlockoutFactory.CreateFazel(new Vector3(7,0,3));
            MakeBox("Fazel_Cell",new Vector3(7,1.5f,7),new Vector3(5,3,.25f),goldMat); AddCollectible("Fazel_Phone",new Vector3(-3,.18f,4),"FazelPhone");
            AddNote("Cell_Note",new Vector3(1,.8f,5),"cell_note","فاضل زنده است... کلیدش پیش اتاق شکنجه‌ست.");
            MakeBox("White_Liquid_Tank",new Vector3(-8,1.5f,7),new Vector3(3,3,3),new Color(.72f,.76f,.75f));
            AddHidingLocker("Laboratory_Cabinet",new Vector3(12,1.1f,-5));
        }
        else if(name=="City")
        {
            for(int i=0;i<5;i++) { MakeBox("City_Building_A_"+i,new Vector3(-12+i*6,3,9),new Vector3(4,6,6),wallMat); MakeBox("City_Building_B_"+i,new Vector3(-12+i*6,3,-2),new Vector3(4,6,6),wallMat); }
            MakeBox("Street_Lamp",new Vector3(8,3,5),new Vector3(.18f,6,.18f),goldMat);
            AddText("خیابان اصلی",new Vector3(0,2,14),.35f,Color.white);
        }
        else if(name=="HiddenPrison")
        {
            for(int i=0;i<4;i++) { var cell=MakeBox("Metal_Cell_"+i,new Vector3(-10+i*6,1.5f,7),new Vector3(4,.12f,4),goldMat); for(int j=0;j<5;j++) MakeBox("Cell_Bar_"+i+"_"+j,new Vector3(-11.7f+i*6+j*.75f,1.5f,5),new Vector3(.08f,3,.08f),goldMat); }
            AddNote("Prison_Code",new Vector3(4,.9f,10),"prison_code","کد خروج تونل شمالی: ۹۱۸۲");
        }
        else if(name=="ExecutiveOffice")
        {
            MakeBox("Executive_Desk",new Vector3(0,.65f,3),new Vector3(6,1.3f,2),darkMat); MakeBox("Empty_Leather_Chair",new Vector3(0,.9f,0),new Vector3(1.2f,1.8f,1.2f),carpetRed);
            AddNote("Rasoul_File",new Vector3(2,1.4f,3),"rasoul_file","پرونده محرمانه: رسول\nمن فقط کاری کردم که همه درباره شهر فرش حرف بزنن.");
            AddText("دفتر مدیرعامل",new Vector3(0,3,15.5f),.42f,goldMat.color);
        }
    }


    static void AddFlashlightBattery(string objectName, Vector3 position)
    {
        var pickup = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pickup.name = objectName; pickup.transform.position = position; pickup.transform.localScale = new Vector3(.22f,.28f,.22f);
        var renderer = pickup.GetComponent<Renderer>(); if(renderer) renderer.sharedMaterial = goldMat;
        var collider = pickup.GetComponent<Collider>(); collider.isTrigger = true;
        pickup.AddComponent<FlashlightBatteryPickup>();
        var glow = pickup.AddComponent<Light>(); glow.type = LightType.Point; glow.range = 2.2f; glow.intensity = .65f; glow.color = new Color(1f,.72f,.35f);
    }

    static void BuildArchitecturalDressing(string sceneName)
    {
        var trim = Mat("Aged_Wood_Trim", new Color(.105f,.075f,.052f));
        var plaster = Mat("Aged_Interior_Plaster", new Color(.43f,.40f,.35f));
        var metal = Mat("Aged_Industrial_Metal", new Color(.19f,.205f,.21f));
        var warm = Mat("Warm_Lamp_Glass", new Color(1f,.72f,.42f));
        // Architectural scale cues: ceiling, skirting, wall pilasters and restrained practical lights.
        MakeBox("Ceiling_Slab",new Vector3(0,4.15f,0),new Vector3(32,.3f,32),darkMat);
        MakeBox("Skirting_Back",new Vector3(0,.12f,15.72f),new Vector3(31.5f,.24f,.12f),trim);
        MakeBox("Skirting_Left",new Vector3(-15.72f,.12f,0),new Vector3(.12f,.24f,31.5f),trim);
        MakeBox("Skirting_Right",new Vector3(15.72f,.12f,0),new Vector3(.12f,.24f,31.5f),trim);
        for(int i=0;i<5;i++)
        {
            float x=-12+i*6;
            MakeBox("Ceiling_Beam_"+i,new Vector3(x,3.98f,0),new Vector3(.16f,.18f,31.2f),metal);
            if(sceneName=="CarpetStore" || sceneName=="Warehouse")
                MakeBox("Wall_Pilaster_"+i,new Vector3(x,2f,15.55f),new Vector3(.22f,3.8f,.18f),trim);
        }
        for(int i=0;i<4;i++)
        {
            float z=-10+i*7;
            var fixture=MakeBox("Ceiling_Fixture_"+i,new Vector3(0,3.82f,z),new Vector3(2.4f,.12f,.42f),warm);
            var lamp=new GameObject("Practical_Light_"+i); lamp.transform.position=new Vector3(0,3.55f,z);
            var l=lamp.AddComponent<Light>(); l.type=LightType.Point; l.range=10; l.intensity=sceneName=="Underground"?1.15f:1.65f;
            l.color=sceneName=="Underground"?new Color(.72f,.79f,1f):new Color(1f,.77f,.53f); l.shadows=LightShadows.None;
            if(sceneName=="Underground" || sceneName=="HiddenPrison") lamp.AddComponent<ShahrLightFlicker>();
        }
        if(sceneName=="CarpetStore")
        {
            // Decorative carpet display bays and layered wall frames; clear central traversal lane remains open.
            for(int i=0;i<3;i++)
            {
                float x=-10+i*10;
                MakeBox("Showroom_Display_Frame_"+i,new Vector3(x,2.1f,13.8f),new Vector3(4.2f,2.7f,.12f),trim);
                MakeBox("Showroom_Display_Inset_"+i,new Vector3(x,2.1f,13.69f),new Vector3(3.75f,2.25f,.05f),i%2==0?carpetRed:carpetBlue);
                MakeBox("Showroom_Display_Header_"+i,new Vector3(x,3.55f,13.55f),new Vector3(4.2f,.12f,.2f),goldMat);
            }
            for(int i=0;i<4;i++)
            {
                float x=-12+i*8;
                MakeBox("Showroom_Pillar_"+i,new Vector3(x,1.9f,-8),new Vector3(.48f,3.8f,.48f),plaster);
                MakeBox("Pillar_Base_"+i,new Vector3(x,.22f,-8),new Vector3(.72f,.32f,.72f),trim);
                MakeBox("Pillar_Capital_"+i,new Vector3(x,3.75f,-8),new Vector3(.72f,.24f,.72f),trim);
            }
        }
        else if(sceneName=="Warehouse")
        {
            for(int i=0;i<6;i++)
            {
                float z=-11+i*4;
                MakeBox("Warehouse_Floor_Drain_"+i,new Vector3(0,.012f,z),new Vector3(1.3f,.025f,.12f),metal);
                MakeBox("Warehouse_Safety_Stripe_"+i,new Vector3(-14,.018f,z),new Vector3(2.4f,.025f,.09f),goldMat);
            }
        }
        else if(sceneName=="Parking" || sceneName=="Underground" || sceneName=="HiddenPrison")
        {
            for(int i=0;i<7;i++)
            {
                float z=-13+i*4;
                MakeBox("Industrial_Pipe_"+i,new Vector3(-14,3.35f,z),new Vector3(.16f,.16f,3.8f),metal);
                MakeBox("Pipe_Clamp_"+i,new Vector3(-14,3.35f,z),new Vector3(.28f,.3f,.12f),goldMat);
            }
            MakeBox("Hazard_Line_Left",new Vector3(-15.45f,.025f,0),new Vector3(.08f,.04f,30),goldMat);
            MakeBox("Hazard_Line_Right",new Vector3(15.45f,.025f,0),new Vector3(.08f,.04f,30),goldMat);
        }
        else if(sceneName=="Laboratory")
        {
            for(int i=0;i<4;i++)
            {
                float x=-11+i*7;
                MakeBox("Lab_Cable_Tray_"+i,new Vector3(x,3.72f,0),new Vector3(.3f,.12f,27),metal);
                MakeBox("Lab_Observation_Window_"+i,new Vector3(x,2.1f,15.55f),new Vector3(2.2f,1.2f,.08f),goldMat);
            }
        }
    }

    static void AddHidingLocker(string name,Vector3 pos)
    {
        var locker=MakeBox(name,pos,new Vector3(1.25f,2.2f,.85f),darkMat);
        var inside=new GameObject(name+"_Inside").transform; inside.position=pos+new Vector3(0,0,-.2f);
        var outside=new GameObject(name+"_Exit").transform; outside.position=pos+new Vector3(0,0,-1.25f);
        locker.AddComponent<HidingSpot>().Configure(inside,outside);
        AddText("مخفیگاه",pos+Vector3.up*1.35f,.16f,Color.white);
    }
    static void AddNote(string name,Vector3 pos,string id,string content)
    {
        var note=MakeBox(name,pos,new Vector3(.55f,.08f,.75f),goldMat); note.AddComponent<StoryNoteInteractable>().Configure(id,content); AddText("یادداشت",pos+Vector3.up*.18f,.13f,Color.white);
    }
    static void AddCollectible(string name,Vector3 pos,string id)
    {
        var item=MakeBox(name,pos,new Vector3(.35f,.12f,.18f),goldMat); item.AddComponent<CollectibleItem>().Configure(id);
    }
    static void CreateMaterials()
    {
        wallMat=Mat("Plaster_Warm",new Color(.34f,.32f,.29f)); floorMat=Mat("Concrete",new Color(.16f,.15f,.14f)); darkMat=Mat("Dark_Wood",new Color(.07f,.065f,.06f)); goldMat=Mat("Brushed_Brass",new Color(.48f,.34f,.16f));
        carpetRed=Mat("Persian_Carpet_Red",Color.white); carpetBlue=Mat("Persian_Carpet_Blue",Color.white);
        var redTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/PersianCarpet_Red.png"); var blueTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/PersianCarpet_Blue.png");
        if(redTexture) carpetRed.mainTexture=redTexture; if(blueTexture) carpetBlue.mainTexture=blueTexture;
        EditorUtility.SetDirty(carpetRed); EditorUtility.SetDirty(carpetBlue); AssetDatabase.SaveAssets();
    }
    static Material Mat(string name,Color c)
    {
        string path="Assets/Art/Materials/"+name+".mat";
        var existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing) { existing.color=c; return existing; }
        var shader=Shader.Find("Universal Render Pipeline/Lit"); if(!shader) shader=Shader.Find("Standard");
        var m=new Material(shader){name=name,color=c};
        if(m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness",name.Contains("Brass") ? 0.62f : 0.18f);
        AssetDatabase.CreateAsset(m,path); return m;
    }
    static GameObject MakeBox(string name,Vector3 pos,Vector3 scale,Material mat) { var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.position=pos; go.transform.localScale=scale; go.GetComponent<Renderer>().sharedMaterial=mat; return go; }
    static void AddPointLight(string name,Vector3 pos,Color color,float intensity,float range) { var go=new GameObject(name); go.transform.position=pos; var l=go.AddComponent<Light>(); l.type=LightType.Point; l.color=color; l.intensity=intensity; l.range=range; l.shadows=LightShadows.Soft; }
    static void AddText(string value,Vector3 pos,float size,Color color) { var go=new GameObject("Sign_"+value); go.transform.position=pos; var t=go.AddComponent<TextMesh>(); t.text=value; t.fontSize=64; t.characterSize=size; t.anchor=TextAnchor.MiddleCenter; t.alignment=TextAlignment.Center; t.color=color; }
}
#endif
