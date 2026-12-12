using UnityEngine;
namespace Labyrinth {
public sealed class MiniatureLeg {
 public Transform hip,knee,foot;
 const float Length=.18f,HipHeight=.36f;
 public static MiniatureLeg Create(Transform root,int side,Material cloth,Material leather){
  var leg=new MiniatureLeg();
  leg.hip=new GameObject(side<0?"Left leg":"Right leg").transform;leg.hip.SetParent(root,false);leg.hip.localPosition=new Vector3(side*.115f,HipHeight,0);
  Art.Shape(leg.hip,PrimitiveType.Capsule,Vector3.down*(Length*.5f),new Vector3(.085f,Length*.5f,.09f),cloth,"Upper leg");
  leg.knee=new GameObject("Knee").transform;leg.knee.SetParent(leg.hip,false);leg.knee.localPosition=Vector3.down*Length;
  Art.Shape(leg.knee,PrimitiveType.Capsule,Vector3.down*(Length*.5f),new Vector3(.085f,Length*.5f,.09f),leather,"Boot shaft");
  leg.foot=new GameObject("Foot").transform;leg.foot.SetParent(leg.knee,false);leg.foot.localPosition=Vector3.down*Length;
  Art.Shape(leg.foot,PrimitiveType.Sphere,new Vector3(0,-.013f,-.064f),new Vector3(.15f,.11f,.27f),leather,"Leather boot");
  leg.Pose(0,0);return leg;
 }
 public void Pose(float phase,float amount){
  float p=Mathf.Repeat(phase,1),z,lift;
  if(p<.6f){z=Mathf.Lerp(-.15f,.15f,p/.6f);lift=0;}
  else{float t=(p-.6f)/.4f;z=Mathf.Lerp(.15f,-.15f,Mathf.SmoothStep(0,1,t));lift=Mathf.Sin(t*Mathf.PI)*.085f;}
  z=Mathf.Lerp(-.025f,z,amount);lift*=amount;
  float down=HipHeight-(.045f+lift),distance=Mathf.Sqrt(down*down+z*z);
  float angle=Mathf.Atan2(-z,down),bend=Mathf.Acos(Mathf.Clamp(distance/(Length*2),0,1));
  float upper=(angle+bend)*Mathf.Rad2Deg,lower=-bend*2*Mathf.Rad2Deg;
  hip.localRotation=Quaternion.Euler(upper,0,0);knee.localRotation=Quaternion.Euler(lower,0,0);
  foot.localRotation=Quaternion.Euler(-upper-lower+lift*80,0,0);
 }
}
}
