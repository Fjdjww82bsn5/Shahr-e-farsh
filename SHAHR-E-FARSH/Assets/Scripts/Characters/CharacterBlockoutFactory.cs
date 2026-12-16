using UnityEngine;

namespace ShahrEFarsh
{
    /// <summary>Creates consistent, clearly-labelled proportion/wardrobe blockouts from the supplied character sheets.</summary>
    public static class CharacterBlockoutFactory
    {
        static Material Mat(string name, Color color)
        {
            var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            return new Material(shader){name=name,color=color};
        }
        static GameObject Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
        {
            var p=GameObject.CreatePrimitive(type); p.name=name; p.transform.SetParent(parent,false); p.transform.localPosition=pos; p.transform.localScale=scale;
            var col=p.GetComponent<Collider>(); if(col) Object.Destroy(col);
            var r=p.GetComponent<Renderer>(); if(r) r.sharedMaterial=mat;
            return p;
        }
        static Material skin, hair, black, shirt, pants, shoes, gray, maroon, navy, white;
        static void Materials()
        {
            skin=Mat("Character_Skin_Blockout",new Color(.61f,.43f,.34f)); hair=Mat("Character_Hair_Blockout",new Color(.035f,.028f,.025f));
            black=Mat("Character_Black",new Color(.025f,.025f,.03f)); shirt=Mat("Soroush_Black_Shirt",new Color(.035f,.035f,.04f));
            pants=Mat("Character_Dark_Trousers",new Color(.055f,.055f,.06f)); shoes=Mat("White_Sneakers",new Color(.82f,.82f,.79f));
            gray=Mat("Pejman_Gray_Jacket",new Color(.48f,.50f,.53f)); maroon=Mat("Fazel_Maroon_Stripe",new Color(.31f,.055f,.075f));
            navy=Mat("Fazel_Navy_Stripe",new Color(.035f,.07f,.15f)); white=Mat("Shirt_White_Detail",new Color(.85f,.83f,.77f));
        }
        static GameObject BuildBase(string name,Vector3 pos,Transform parent=null)
        {
            var root=new GameObject(name); if(parent) root.transform.SetParent(parent,false); root.transform.position=pos; return root;
        }
        static GameObject BuildHuman(string name,Vector3 pos,Transform parent,Material top,Material bottom,Material hairMat,bool beard,bool cargo,bool shorts,bool stripes)
        {
            Materials(); var root=BuildBase(name,pos,parent);
            var visual=new GameObject("Visual_Rig").transform; visual.SetParent(root.transform,false);
            var body=Part(visual,"Torso",PrimitiveType.Capsule,new Vector3(0,1.18f,0),new Vector3(.48f,.66f,.30f),top).transform;
            Part(visual,"Neck",PrimitiveType.Cylinder,new Vector3(0,1.78f,0),new Vector3(.12f,.13f,.12f),skin);
            Part(visual,"Head",PrimitiveType.Sphere,new Vector3(0,1.99f,.015f),new Vector3(.34f,.43f,.31f),skin);
            var eyeMat=Mat("Character_Eyes",new Color(.075f,.055f,.045f));
            Part(visual,"Left_Eye",PrimitiveType.Sphere,new Vector3(-.105f,2.035f,.158f),new Vector3(.045f,.035f,.025f),eyeMat);
            Part(visual,"Right_Eye",PrimitiveType.Sphere,new Vector3(.105f,2.035f,.158f),new Vector3(.045f,.035f,.025f),eyeMat);
            Part(visual,"Nose",PrimitiveType.Sphere,new Vector3(0,1.97f,.17f),new Vector3(.055f,.075f,.07f),skin);
            Part(visual,"Hair_Cap",PrimitiveType.Sphere,new Vector3(0,2.18f,-.015f),new Vector3(.36f,.22f,.33f),hairMat);
            if(beard) Part(visual,"Full_Beard",PrimitiveType.Sphere,new Vector3(0,1.80f,.12f),new Vector3(.27f,.25f,.22f),hairMat);
            if(top==gray)
            {
                Part(visual,"Left_Jacket_Lapel",PrimitiveType.Cube,new Vector3(-.12f,1.43f,.16f),new Vector3(.13f,.46f,.035f),gray).transform.localRotation=Quaternion.Euler(0,0,-13);
                Part(visual,"Right_Jacket_Lapel",PrimitiveType.Cube,new Vector3(.12f,1.43f,.16f),new Vector3(.13f,.46f,.035f),gray).transform.localRotation=Quaternion.Euler(0,0,13);
                Part(visual,"Black_Undershirt",PrimitiveType.Cube,new Vector3(0,1.2f,.17f),new Vector3(.18f,.57f,.035f),black);
            }
            if(stripes)
            {
                for(int i=0;i<5;i++) Part(visual,"Jersey_Stripe_"+i,PrimitiveType.Cube,new Vector3(-.18f+i*.09f,1.2f,.153f),new Vector3(.035f,.58f,.012f),i%2==0?navy:maroon);
                Part(visual,"Jersey_Collar",PrimitiveType.Cube,new Vector3(0,1.49f,.16f),new Vector3(.19f,.045f,.025f),white);
            }
            var la=Part(visual,"Left_Arm",PrimitiveType.Capsule,new Vector3(-.34f,1.15f,0),new Vector3(.15f,.48f,.15f),top).transform;
            var ra=Part(visual,"Right_Arm",PrimitiveType.Capsule,new Vector3(.34f,1.15f,0),new Vector3(.15f,.48f,.15f),top).transform;
            Part(visual,"Left_Hand",PrimitiveType.Sphere,new Vector3(-.34f,.83f,.015f),new Vector3(.11f,.12f,.09f),skin);
            Part(visual,"Right_Hand",PrimitiveType.Sphere,new Vector3(.34f,.83f,.015f),new Vector3(.11f,.12f,.09f),skin);
            var legMat=bottom; float legLength=shorts?.43f:.72f;
            var ll=Part(visual,"Left_Leg",PrimitiveType.Capsule,new Vector3(-.14f,.48f,0),new Vector3(.17f,legLength,.18f),legMat).transform;
            var rl=Part(visual,"Right_Leg",PrimitiveType.Capsule,new Vector3(.14f,.48f,0),new Vector3(.17f,legLength,.18f),legMat).transform;
            if(shorts)
            {
                Part(visual,"Left_Short_Leg",PrimitiveType.Cube,new Vector3(-.14f,.88f,0),new Vector3(.2f,.28f,.22f),bottom);
                Part(visual,"Right_Short_Leg",PrimitiveType.Cube,new Vector3(.14f,.88f,0),new Vector3(.2f,.28f,.22f),bottom);
            }
            if(cargo)
            {
                Part(visual,"Left_Cargo_Pocket",PrimitiveType.Cube,new Vector3(-.23f,.58f,.13f),new Vector3(.12f,.2f,.035f),bottom);
                Part(visual,"Right_Cargo_Pocket",PrimitiveType.Cube,new Vector3(.23f,.58f,.13f),new Vector3(.12f,.2f,.035f),bottom);
            }
            Part(visual,"Left_Shoe",PrimitiveType.Cube,new Vector3(-.14f,.08f,.07f),new Vector3(.22f,.13f,.36f),shoes);
            Part(visual,"Right_Shoe",PrimitiveType.Cube,new Vector3(.14f,.08f,.07f),new Vector3(.22f,.13f,.36f),shoes);
            var anim=root.AddComponent<CharacterVisualRig>(); anim.Configure(la,ra,ll,rl,body);
            return root;
        }
        public static GameObject CreateSoroush(Transform playerRoot)
        {
            Materials();
            var visual=BuildHuman("Soroush_Reference_Blockout",new Vector3(0,-1f,0),playerRoot,shirt,pants,hair,false,true,false,false);
            visual.transform.localPosition=new Vector3(0,-1f,0); visual.transform.localRotation=Quaternion.identity;
            return visual;
        }
        public static GameObject CreateFazel(Vector3 position)
        {
            Materials();
            var root=BuildHuman("Fazel_Reference_Blockout",position,null,maroon,black,hair,false,false,true,true);
            return root;
        }
        public static GameObject CreatePejman(Vector3 position,Transform player)
        {
            Materials();
            var root=BuildHuman("Pejman_Jamshidi_Reference_Blockout",position,null,gray,black,Mat("Pejman_Silver_Gray_Hair",new Color(.48f,.49f,.51f)),true,false,false,false);
            var rig=root.GetComponent<CharacterVisualRig>();
            var ai=root.AddComponent<CharacterThreatAI>(); ai.Configure(player);
            var col=root.AddComponent<CapsuleCollider>(); col.height=2.2f; col.radius=.34f; col.center=new Vector3(0,1.1f,0);
            return root;
        }
    }
}
