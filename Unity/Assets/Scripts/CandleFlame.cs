using UnityEngine;
using UnityEngine.Rendering;
namespace Labyrinth {
public sealed class CandleFlame : MonoBehaviour {
 public Light glow;
 public Renderer picture;
 float phase;
 Camera view;
 public static void Create(Transform parent,Vector3 wick,float phase){
  var root=new GameObject("Living candle flame").transform;
  root.SetParent(parent,false);root.localPosition=wick;
  var flame=root.gameObject.AddComponent<CandleFlame>();flame.phase=phase;
  var sheet=Art.Shape(root,PrimitiveType.Quad,Vector3.up*.16f,new Vector3(.32f,.38f,1),new Material(Resources.Load<Material>("FlameSurface")),"Flame");
  flame.picture=sheet.GetComponent<Renderer>();flame.picture.shadowCastingMode=ShadowCastingMode.Off;flame.picture.receiveShadows=false;
  var properties=new MaterialPropertyBlock();properties.SetFloat("_Phase",phase);flame.picture.SetPropertyBlock(properties);
  var lamp=new GameObject("Warm candle light").transform;lamp.SetParent(root,false);lamp.localPosition=Vector3.up*.1f;
  flame.glow=lamp.gameObject.AddComponent<Light>();flame.glow.type=LightType.Point;
  flame.glow.color=new Color(1,.70f,.36f);flame.glow.range=3.8f;flame.glow.intensity=.95f;
  flame.glow.shadows=LightShadows.None;flame.glow.renderMode=LightRenderMode.ForcePixel;
 }
 void LateUpdate(){
  if(!view){var app=MazeApp.Instance;if(app&&app.board)view=app.board.cameraView;}
  if(view){var direction=view.transform.position-picture.transform.position;direction.y=0;if(direction.sqrMagnitude>.001f)picture.transform.rotation=Quaternion.LookRotation(direction);}
  float t=Time.unscaledTime;
  float slow=Mathf.PerlinNoise(t*.85f,phase)*2-1,quick=Mathf.PerlinNoise(t*3.1f,phase+9)*2-1;
  glow.intensity=.95f*(1+slow*.085f+quick*.025f);
 }
 void OnDestroy(){if(picture)Destroy(picture.sharedMaterial);}
}
}
