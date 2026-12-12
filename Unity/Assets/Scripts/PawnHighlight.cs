using System.Collections.Generic;
using UnityEngine;
namespace Labyrinth {
// Colour and light belong to the figure itself; no selection geometry is added.
public sealed class PawnHighlight:MonoBehaviour {
 public bool highlighted;
 struct Surface {public Renderer renderer;public Color color;}
 readonly List<Surface> surfaces=new List<Surface>();
 MaterialPropertyBlock properties;bool ready;
 public void SetHighlighted(bool value){highlighted=value;}
 void Start(){
  properties=new MaterialPropertyBlock();
  foreach(var renderer in GetComponentsInChildren<Renderer>()){
   var material=renderer.sharedMaterial;
   if(!material||!material.HasProperty("_Color"))continue;
   material.EnableKeyword("_EMISSION");
   surfaces.Add(new Surface{renderer=renderer,color=material.color});
  }
  ready=true;
 }
 void LateUpdate(){
  if(!ready)return;
  float pulse=highlighted?.30f+Mathf.Sin(Time.unscaledTime*3.1f)*.08f:0;
  foreach(var s in surfaces){if(!s.renderer)continue;
   properties.Clear();
   properties.SetColor("_Color",Color.Lerp(s.color,new Color(Mathf.Min(1,s.color.r*1.45f+.15f),Mathf.Min(1,s.color.g*1.45f+.15f),Mathf.Min(1,s.color.b*1.45f+.15f)),highlighted?.7f:0));
   properties.SetColor("_EmissionColor",s.color*pulse);
   s.renderer.SetPropertyBlock(properties);
  }
 }
}
}
