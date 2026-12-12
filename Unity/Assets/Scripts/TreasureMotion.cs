using UnityEngine;
namespace Labyrinth {
public sealed class TreasureMotion : MonoBehaviour {
 public bool highlighted;
 Vector3 resting,scale;
 Quaternion rotation;
 Renderer picture;MaterialPropertyBlock properties;
 void Awake(){resting=transform.localPosition;scale=transform.localScale;rotation=transform.localRotation;picture=GetComponent<Renderer>();properties=new MaterialPropertyBlock();picture.GetPropertyBlock(properties);}
 void Brightness(float value){properties.SetFloat("_Highlight",value);picture.SetPropertyBlock(properties);}
 public void Highlight(bool value){highlighted=value;if(!value){transform.localPosition=resting;transform.localScale=scale;transform.localRotation=rotation;Brightness(0);}}
 void Update(){
  if(!highlighted)return;
  // The actual printed icon stays still. Its silhouette emits a gentle pulse.
  float phase=Time.unscaledTime*2.35f;
  transform.localPosition=resting;
  transform.localScale=scale;
  transform.localRotation=rotation;
  Brightness(.78f+Mathf.Sin(phase)*.22f);
 }
}
public sealed class TargetCardMotion:MonoBehaviour {
 // The card itself remains steady while its board icon glows.
}
}
