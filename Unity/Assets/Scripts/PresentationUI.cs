using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Labyrinth {
[RequireComponent(typeof(CanvasRenderer))]
public sealed class MenuSurface:MaskableGraphic {
 public enum Style { Veil, Panel, Button, Primary, Tab }
 public Style style;
 public float emphasis;
 static readonly Color Ink=new Color(.016f,.040f,.075f),Edge=new Color(.69f,.53f,.28f);
 static Texture2D grain;
 public override Texture mainTexture {get{if(!grain){grain=new Texture2D(128,128,TextureFormat.RGB24,false);grain.wrapMode=TextureWrapMode.Repeat;var pixels=new Color[128*128];for(int y=0;y<128;y++)for(int x=0;x<128;x++){float n=.90f+Mathf.PerlinNoise(x*.51f,y*.51f)*.10f;pixels[y*128+x]=new Color(n,n,n);}grain.SetPixels(pixels);grain.Apply(false,true);}return grain;}}
 void Quad(VertexHelper h,Rect r,Color bottom,Color top){int n=h.currentVertCount;h.AddVert(new Vector3(r.xMin,r.yMin),bottom,Vector2.zero);h.AddVert(new Vector3(r.xMin,r.yMax),top,Vector2.up);h.AddVert(new Vector3(r.xMax,r.yMax),top,Vector2.one);h.AddVert(new Vector3(r.xMax,r.yMin),bottom,Vector2.right);h.AddTriangle(n,n+1,n+2);h.AddTriangle(n,n+2,n+3);}
 void Horizontal(VertexHelper h,Rect r,Color left,Color right){int n=h.currentVertCount;h.AddVert(new Vector3(r.xMin,r.yMin),left,Vector2.zero);h.AddVert(new Vector3(r.xMin,r.yMax),left,Vector2.up);h.AddVert(new Vector3(r.xMax,r.yMax),right,Vector2.one);h.AddVert(new Vector3(r.xMax,r.yMin),right,Vector2.right);h.AddTriangle(n,n+1,n+2);h.AddTriangle(n,n+2,n+3);}
 Vector2[] Corners(Rect r,float cut){return new[]{new Vector2(r.xMin+cut,r.yMin),new Vector2(r.xMax-cut,r.yMin),new Vector2(r.xMax,r.yMin+cut),new Vector2(r.xMax,r.yMax-cut),new Vector2(r.xMax-cut,r.yMax),new Vector2(r.xMin+cut,r.yMax),new Vector2(r.xMin,r.yMax-cut),new Vector2(r.xMin,r.yMin+cut)};}
 void Shape(VertexHelper h,Rect r,float cut,Color low,Color high){var p=Corners(r,cut);int n=h.currentVertCount;h.AddVert(r.center,Color.Lerp(low,high,.5f),Vector2.one*.5f);for(int i=0;i<8;i++)h.AddVert(p[i],Color.Lerp(low,high,Mathf.InverseLerp(r.yMin,r.yMax,p[i].y)),new Vector2((p[i].x-r.x)/128,(p[i].y-r.y)/128));for(int i=0;i<8;i++)h.AddTriangle(n,n+1+i,n+1+(i+1)%8);}
 void Line(VertexHelper h,Vector2 a,Vector2 b,float width,Color color){Vector2 d=(b-a).normalized;Vector2 n=new Vector2(-d.y,d.x)*width*.5f;int k=h.currentVertCount;h.AddVert(a-n,color,Vector2.zero);h.AddVert(a+n,color,Vector2.zero);h.AddVert(b+n,color,Vector2.zero);h.AddVert(b-n,color,Vector2.zero);h.AddTriangle(k,k+1,k+2);h.AddTriangle(k,k+2,k+3);}
 void Diamond(VertexHelper h,Vector2 p,float width,float height,Color color){int n=h.currentVertCount;h.AddVert(p+Vector2.left*width,color,Vector2.zero);h.AddVert(p+Vector2.up*height,color,Vector2.zero);h.AddVert(p+Vector2.right*width,color,Vector2.zero);h.AddVert(p+Vector2.down*height,color,Vector2.zero);h.AddTriangle(n,n+1,n+2);h.AddTriangle(n,n+2,n+3);}
 void Ornament(VertexHelper h,Rect r,bool large){Color gold=new Color(.79f,.64f,.36f,.8f);float length=large?36:20;foreach(int sx in new[]{-1,1})foreach(int sy in new[]{-1,1}){Vector2 corner=new Vector2(sx<0?r.xMin+11:r.xMax-11,sy<0?r.yMin+11:r.yMax-11);Vector2 x=new Vector2(-sx,0),y=new Vector2(0,-sy);Line(h,corner+x*5,corner+x*length,1,gold);Line(h,corner+y*5,corner+y*length,1,gold);Diamond(h,corner+x*2+y*2,2,3,gold);if(large){for(int i=0;i<3;i++){Vector2 a=corner+x*(10+i*8)+y*(5+i*2);Diamond(h,a,3,1.7f,gold);}}}}
 Rect Inset(Rect r,float d)=>new Rect(r.x+d,r.y+d,r.width-d*2,r.height-d*2);
 protected override void OnPopulateMesh(VertexHelper h){
  h.Clear();Rect r=rectTransform.rect;
  if(style==Style.Veil){
   int strips=36;for(int i=0;i<strips;i++){float x=i/(float)strips,next=(i+1)/(float)strips;float a=.42f+.38f*(1-Mathf.Abs(x-.5f)*2),b=.42f+.38f*(1-Mathf.Abs(next-.5f)*2);Horizontal(h,new Rect(r.x+r.width*x,r.y,r.width*(next-x),r.height),new Color(.008f,.017f,.025f,a),new Color(.008f,.017f,.025f,b));}
   Quad(h,new Rect(r.x,r.y,r.width,r.height*.15f),new Color(0,0,0,.60f),Color.clear);Quad(h,new Rect(r.x,r.yMax-r.height*.19f,r.width,r.height*.19f),Color.clear,new Color(0,0,0,.35f));return;
  }
  float c=style==Style.Panel?16:9;
  Shape(h,new Rect(r.x-1,r.y-5,r.width+2,r.height+4),c,new Color(0,0,0,.45f),new Color(0,0,0,.12f));
  bool gold=style==Style.Primary;
  Shape(h,r,c,Color.Lerp(new Color(.25f,.19f,.11f),Edge,emphasis),Color.Lerp(Edge,new Color(.96f,.80f,.48f),emphasis));
  Color low=gold?new Color(.61f,.39f,.16f):Ink;
  Color high=gold?new Color(.91f,.76f,.43f):new Color(.075f,.15f,.23f);
  high=Color.Lerp(high,gold?new Color(.85f,.63f,.30f):new Color(.12f,.20f,.22f),emphasis*.65f);
  Shape(h,Inset(r,1.5f),c-1,low,high);
  if(style==Style.Panel){Shape(h,Inset(r,6),c-5,new Color(.30f,.23f,.13f),new Color(.49f,.37f,.19f));Shape(h,Inset(r,7),c-6,Ink,new Color(.04f,.09f,.14f));}
  else {Quad(h,new Rect(r.x+14,r.yMax-5,r.width-28,1),new Color(1,.83f,.52f,.22f),new Color(1,.83f,.52f,.22f));}
  Ornament(h,r,style==Style.Panel);
 }
 public void SetEmphasis(float value){if(Mathf.Abs(value-emphasis)<.001f)return;emphasis=value;SetVerticesDirty();}
}
public sealed class MenuInteraction:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler,ISelectHandler,IDeselectHandler {
 public MenuSurface surface;bool hot,down;float glow;
 public void OnPointerEnter(PointerEventData e){hot=true;}public void OnPointerExit(PointerEventData e){hot=false;down=false;}public void OnPointerDown(PointerEventData e){down=true;}public void OnPointerUp(PointerEventData e){down=false;}
 public void OnSelect(BaseEventData e){hot=true;}public void OnDeselect(BaseEventData e){hot=false;down=false;}
 void Update(){float k=1-Mathf.Exp(-Time.unscaledDeltaTime*18);glow=Mathf.Lerp(glow,hot?1:0,k);surface.SetEmphasis(glow);transform.localScale=Vector3.Lerp(transform.localScale,Vector3.one*(down?.982f:1),k);}
}
public sealed class MenuEntrance:MonoBehaviour {
 CanvasGroup group;float t;
 void Awake(){group=gameObject.AddComponent<CanvasGroup>();group.alpha=0;}
 void Update(){t+=Time.unscaledDeltaTime;group.alpha=Mathf.SmoothStep(0,1,t/.28f);if(t>=.28f)Destroy(this);}
}
}
