using UnityEngine;
namespace Labyrinth {
public static class Miniatures {
 public static Transform Create(Transform root,Color color,int variant=0){
 var g=new GameObject("Painted miniature").transform;g.SetParent(root,false);var gold=Art.Mat(Art.Gold,.65f,.7f);var cloth=Art.Mat(color,0,.32f);var skin=Art.Mat(new Color(.96f,.71f,.49f),0,.28f);var white=Art.Mat(new Color(.96f,.91f,.74f));var hair=Art.Mat(variant==0?new Color(.87f,.82f,.7f):variant==1?new Color(.35f,.15f,.055f):variant==2?new Color(.18f,.075f,.028f):new Color(.8f,.42f,.06f));
 var body=new GameObject("Robes").transform;body.SetParent(g,false);
 Illustration.Lathe(body,Vector3.zero,new[]{new Vector2(.25f,.18f),new Vector2(.25f,.26f),new Vector2(.20f,.38f),new Vector2(.16f,.66f),new Vector2(.20f,.78f),new Vector2(.09f,.83f)},cloth,.045f);
 Illustration.Ring(body,new Vector3(0,.48f,0),.184f,.017f,gold);Art.Shape(body,PrimitiveType.Sphere,new Vector3(0,.48f,-.2f),new Vector3(.11f,.1f,.025f),gold);Art.Shape(body,PrimitiveType.Sphere,new Vector3(0,.49f,-.22f),Vector3.one*.047f,Art.Mat(Art.Mint,.25f,.9f));
 var arms=new Transform[2];
 for(int i=0;i<2;i++){int s=i==0?-1:1;var arm=new GameObject(s<0?"Left arm":"Right arm").transform;arm.SetParent(g,false);arm.localPosition=new Vector3(s*.17f,.73f,-.02f);arms[i]=arm;var sleeve=Art.Shape(arm,PrimitiveType.Capsule,new Vector3(s*.06f,-.08f,0),new Vector3(.18f,.18f,.19f),cloth);sleeve.transform.localRotation=Quaternion.Euler(0,0,s*36);Art.Shape(arm,PrimitiveType.Sphere,new Vector3(s*.15f,-.25f,-.04f),new Vector3(.125f,.14f,.13f),skin);Illustration.Combine(arm);}
 var leather=Art.Mat(new Color(.22f,.105f,.047f),0,.38f);var legs=new[]{MiniatureLeg.Create(g,-1,cloth,leather),MiniatureLeg.Create(g,1,cloth,leather)};
 for(int i=0;i<9;i++){float y=.22f+i*.052f;Art.Shape(body,PrimitiveType.Sphere,new Vector3(.04f,y,-(.26f-(y-.1f)*.16f)),Vector3.one*.025f,gold);}Illustration.Combine(body);
 var head=new GameObject("Head").transform;head.SetParent(g,false);head.localPosition=new Vector3(0,.92f,-.01f);
 Art.Shape(head,PrimitiveType.Sphere,Vector3.zero,new Vector3(.38f,.42f,.34f),skin);
 for(int s=-1;s<=1;s+=2){Art.Shape(head,PrimitiveType.Sphere,new Vector3(s*.19f,-.025f,0),new Vector3(.09f,.14f,.08f),skin);Art.Shape(head,PrimitiveType.Sphere,new Vector3(s*.08f,.025f,-.15f),new Vector3(.095f,.07f,.04f),white);Art.Shape(head,PrimitiveType.Sphere,new Vector3(s*.08f,.022f,-.174f),new Vector3(.04f,.05f,.015f),Art.Mat(new Color(.13f,.26f,.22f)));Art.Shape(head,PrimitiveType.Sphere,new Vector3(s*.08f,.025f,-.183f),Vector3.one*.022f,Art.Mat(Art.Navy));Art.Shape(head,PrimitiveType.Sphere,new Vector3(s*.08f-.01f,.038f,-.191f),Vector3.one*.012f,Art.Mat(Color.white));var brow=Art.Shape(head,PrimitiveType.Capsule,new Vector3(s*.081f,.086f,-.16f),new Vector3(.026f,.062f,.032f),hair);brow.transform.localRotation=Quaternion.Euler(0,0,90+s*10);}
 Art.Shape(head,PrimitiveType.Sphere,new Vector3(0,-.018f,-.188f),new Vector3(.095f,.11f,.085f),skin);Art.Shape(head,PrimitiveType.Sphere,new Vector3(0,-.109f,-.15f),new Vector3(.075f,.022f,.023f),Art.Mat(new Color(.4f,.12f,.09f)));
 for(int i=0;i<18;i++){float a=i*2*Mathf.PI/18;if(variant==2&&Mathf.Sin(a)<-.1f)continue;var p=new Vector3(Mathf.Cos(a)*.16f,.09f+Mathf.Sin(i*2)*.018f,Mathf.Sin(a)*.12f+.015f);Art.Shape(head,PrimitiveType.Sphere,p,new Vector3(.085f,.12f,.08f),hair);}
 if(variant==0){for(int i=0;i<11;i++){float x=(i-5)*.026f;var b=Art.Shape(head,PrimitiveType.Capsule,new Vector3(x,-.17f,-.12f),new Vector3(.06f,.12f+(.14f-Mathf.Abs(x))*.6f,.06f),hair);b.transform.localRotation=Quaternion.Euler(-12,0,x*100);}for(int s=-1;s<=1;s+=2){var m=Art.Shape(head,PrimitiveType.Capsule,new Vector3(s*.055f,-.085f,-.17f),new Vector3(.055f,.075f,.065f),hair);m.transform.localRotation=Quaternion.Euler(0,0,s*62);}}
 else {for(int s=-1;s<=1;s+=2)for(int i=0;i<5;i++)Art.Shape(head,PrimitiveType.Sphere,new Vector3(s*(.17f+Mathf.Sin(i)*.01f),.015f-i*.058f,.01f),new Vector3(.105f,.12f,.11f),hair);}
 if(variant==2){var hood=new GameObject("Forest hood").transform;hood.SetParent(head,false);hood.localRotation=Quaternion.Euler(90,0,0);Illustration.Lathe(hood,Vector3.zero,new[]{new Vector2(.22f,-.14f),new Vector2(.255f,-.06f),new Vector2(.26f,.07f),new Vector2(.18f,.18f),new Vector2(.01f,.23f)},cloth);Illustration.Ring(hood,new Vector3(0,-.14f,0),.22f,.012f,gold);}
 else {Illustration.Lathe(head,new Vector3(0,.13f,.015f),new[]{new Vector2(.31f,0),new Vector2(.33f,.026f),new Vector2(.23f,.047f),new Vector2(.20f,.075f),new Vector2(.16f,.21f),new Vector2(.09f,variant==1?.28f:.39f),new Vector2(.032f,variant==1?.34f:.53f),new Vector2(.002f,variant==1?.33f:.52f)},cloth,0,variant==0?.23f:-.25f);Illustration.Ring(head,new Vector3(.004f,.225f,.015f),.19f,.021f,gold);Art.Shape(head,PrimitiveType.Sphere,new Vector3(.01f,.247f,-.183f),new Vector3(.07f,.068f,.026f),gold);}
 Illustration.Combine(head);
 var staff=new GameObject("Staff").transform;staff.SetParent(g,false);var wood=Art.Mat(new Color(.24f,.095f,.028f));Illustration.Branch(staff,new Vector3(.33f,.12f,-.06f),new Vector3(.37f,1.22f,-.04f),.04f,wood);Illustration.Ring(staff,new Vector3(.37f,1.22f,-.04f),.09f,.018f,gold);Art.Shape(staff,PrimitiveType.Sphere,new Vector3(.37f,1.24f,-.04f),Vector3.one*.12f,Art.Mat(variant%2==0?Art.Mint:new Color(.65f,.4f,.94f),.35f,.9f));Illustration.Combine(staff);
 staff.SetParent(arms[1],false);staff.localPosition=new Vector3(-.17f,-.73f,.02f);
 var motion=g.gameObject.AddComponent<MiniatureMotion>();motion.head=head;motion.body=body;motion.staff=staff;motion.arms=arms;motion.legs=legs;motion.phase=variant*1.7f;g.gameObject.AddComponent<PawnHighlight>();return g;
 }
}
public sealed class MiniatureMotion:MonoBehaviour {
 public Transform head,body,staff;public Transform[] arms;public MiniatureLeg[] legs;public float phase;public bool walking;
 Vector3 headPosition,previousPosition;Quaternion headRotation,staffRotation;float stride,gait;
 void Start(){headPosition=head.localPosition;headRotation=head.localRotation;staffRotation=staff.localRotation;previousPosition=transform.localPosition;}
 void Update(){
  if(!head||!body||!staff)return;
  float distance=Vector3.Distance(transform.localPosition,previousPosition);previousPosition=transform.localPosition;
  if(walking)gait+=Mathf.Min(distance,.6f)/.8f;
  float t=Time.time+phase;stride=Mathf.MoveTowards(stride,walking?1:0,Time.deltaTime*8);
  float breath=Mathf.Sin(t*1.65f),step=Mathf.Sin(gait*Mathf.PI*2);
  head.localPosition=headPosition+Vector3.up*(breath*.009f+Mathf.Abs(step)*.027f*stride);
  head.localRotation=headRotation*Quaternion.Euler(Mathf.Sin(t*1.1f)*3.2f+stride*3,Mathf.Sin(t*.61f)*9*(1-stride),Mathf.Sin(t*.87f)*2);
  body.localScale=new Vector3(1+breath*.007f,1+breath*.01f,1+breath*.007f);
  body.localPosition=Vector3.up*(Mathf.Abs(step)*.018f*stride);
  body.localRotation=Quaternion.Euler(stride*-5,step*4*stride,Mathf.Sin(t*.9f)*1.5f+step*3.4f*stride);
  for(int i=0;i<2;i++){legs[i].Pose(gait+i*.5f,stride);arms[i].localRotation=Quaternion.Euler((i==0?1:-1)*step*23*stride+Mathf.Sin(t*.8f+i)*1.4f,0,0);}
  staff.localRotation=staffRotation*Quaternion.Euler(Mathf.Sin(t*1.2f)*1.2f,0,Mathf.Sin(t*.93f)*1.5f);
 }
}
}
