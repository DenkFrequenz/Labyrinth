using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Labyrinth
{
    public static class Art
    {
        public static Color Navy=new Color(.025f,.075f,.13f), Gold=new Color(.88f,.67f,.32f), Cream=new Color(.96f,.9f,.74f), Mint=new Color(.35f,.86f,.77f);
        public static readonly Color[] Colors={new Color(.82f,.24f,.2f),new Color(.22f,.53f,.9f),new Color(.25f,.66f,.44f),new Color(.94f,.7f,.22f)};
        public static readonly string[] Names={"Kelch","Schwert","Goldbeutel","Schlüssel","Edelstein","Ritterhelm","Zauberbuch","Krone","Schatztruhe","Kerzenleuchter","Zaubertrank","Ring","Spinne","Maus","Käfer","Eule","Fledermaus","Eidechse","Zwerg","Drache","Einhorn","Gespenst","Katze","Flaschengeist","Frosch","Laute","Zauberer","Prinzessin","Zauberstab"};
        public static readonly int[] JuniorIcons={19,8,13,24,25,5,9,27,20,21,15,26};
        public static int Icon(Mode mode,int t) => t<0?-1:mode==Mode.Junior?JuniorIcons[t]:t;
        public static string Name(Mode mode,int t) => t<0?"Startfeld":Names[Icon(mode,t)];
        static Dictionary<string,Material> materials=new Dictionary<string,Material>();
        public static Material Mat(Color c,float metallic=0,float smooth=.3f)
        {
            string key=c.ToString()+metallic+":"+smooth;if(materials.TryGetValue(key,out var m))return m;
            var source=Resources.Load<Material>("BaseSurface");m=source!=null?new Material(source):new Material(Shader.Find("Standard"));m.color=c;m.SetFloat("_Metallic",metallic);m.SetFloat("_Glossiness",smooth);materials[key]=m;return m;
        }
        public static GameObject Shape(Transform root,PrimitiveType type,Vector3 position,Vector3 scale,Material material,string name="Detail",bool collider=false)
        {
            var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(root,false);g.transform.localPosition=position;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=material;if(!collider)UnityEngine.Object.Destroy(g.GetComponent<Collider>());return g;
        }
        public static void IconTile(Transform root,int icon,Vector3 position,float size,Color color)
        {
            if(icon<0)return;var tex=Resources.Load<Texture2D>("Icons/"+icon);if(tex==null)return;
            var g=GameObject.CreatePrimitive(PrimitiveType.Quad);g.name="Treasure";UnityEngine.Object.Destroy(g.GetComponent<Collider>());g.transform.SetParent(root,false);g.transform.localPosition=position;g.transform.localRotation=Quaternion.Euler(90,0,0);g.transform.localScale=Vector3.one*size;
            var m=new Material(Resources.Load<Material>("IconSurface"));m.mainTexture=tex;m.color=color;g.GetComponent<Renderer>().material=m;g.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
        public static Transform Wizard(Transform root,Color color) => Miniatures.Create(root,color);
    }
}
