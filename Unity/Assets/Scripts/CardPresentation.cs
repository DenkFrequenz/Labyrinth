using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Labyrinth {
public sealed partial class MazeApp {
 public IEnumerator PresentNewMatch(){
  busy=true;ShowGame();yield return DealTarget(true);busy=false;ShowGame();
 }
 RectTransform CardBack(Transform parent,Rect r){
  var card=Surface(parent,"Card back",r,MenuSurface.Style.Panel);
  var cloth=RectChild(card,"Woven cover",new Rect(.085f,.07f,.83f,.86f));
  var image=cloth.gameObject.AddComponent<RawImage>();image.texture=Resources.Load<Texture2D>("Illustrated/Cloth");image.color=new Color(.65f,.73f,.85f);image.raycastTarget=false;
  var seal=Surface(card,"Embossed seal",new Rect(.25f,.31f,.50f,.38f),MenuSurface.Style.Primary,false);
  Label(seal,"L",new Rect(.1f,.1f,.8f,.8f),68,InkBrown,true);
  return card;
 }
 IEnumerator DealTarget(bool shuffle){
  // Match state is saved before this presentation begins. A suspended or closed
  // app resumes the same target without replaying or drawing an extra card.
  var dockedCard=screen.Find("Treasure card");
  if(dockedCard)dockedCard.gameObject.SetActive(false);
  var overlay=RectChild(screen,"Card presentation",new Rect(0,0,1,1));
  var dim=Panel(overlay,new Rect(0,0,1,1),new Color(.003f,.009f,.02f,.68f),false);
  var stack=new RectTransform[shuffle?6:3];
  Rect centre=new Rect(.385f,.16f,.23f,.69f);
  for(int i=0;i<stack.Length;i++){stack[i]=CardBack(overlay,centre);stack[i].anchoredPosition=new Vector2((i-2)*3,-i*2);stack[i].localRotation=Quaternion.Euler(0,0,(i-2)*2);}
  if(shuffle){
   audioDirector.Play(GameCue.Rotate);float start=Time.time;
   while(Time.time-start<1.15f){float f=(Time.time-start)/1.15f;for(int i=0;i<stack.Length;i++){float wave=Mathf.Sin(f*Mathf.PI*4+i*.38f)*Mathf.Sin(f*Mathf.PI);stack[i].anchoredPosition=new Vector2(wave*(i%2==0?100:-100),-i*2+Mathf.Abs(wave)*16);stack[i].localRotation=Quaternion.Euler(0,0,wave*12+(i-2)*2*(1-f));}yield return null;}
   audioDirector.Play(GameCue.Place);
  }
  var back=stack[stack.Length-1];float began=Time.time;
  while(Time.time-began<.26f){float f=(Time.time-began)/.26f;back.anchoredPosition=Vector2.up*(Mathf.Sin(f*Mathf.PI*.5f)*22);back.localScale=new Vector3(Mathf.Cos(f*Mathf.PI*.5f),1,1);yield return null;}
  foreach(var card in stack)Destroy(card.gameObject);
  var face=TreasureCard(overlay,centre,game.Target(0),false);face.anchoredPosition=Vector2.up*22;
  began=Time.time;while(Time.time-began<.26f){float f=(Time.time-began)/.26f;face.localScale=new Vector3(Mathf.Sin(f*Mathf.PI*.5f),1,1);yield return null;}face.localScale=Vector3.one;
  audioDirector.Play(GameCue.Place);yield return new WaitForSeconds(.85f);
  Rect destination=new Rect(.014f,.385f,.196f,.505f);began=Time.time;
  while(Time.time-began<.65f){float f=MotionEase((Time.time-began)/.65f);face.anchorMin=Vector2.Lerp(centre.min,destination.min,f);face.anchorMax=Vector2.Lerp(centre.max,destination.max,f);face.offsetMin=face.offsetMax=Vector2.zero;face.anchoredPosition=Vector2.up*(22*(1-f)+Mathf.Sin(f*Mathf.PI)*45);face.localRotation=Quaternion.Euler(0,0,Mathf.Sin(f*Mathf.PI)*-5);dim.GetComponent<Image>().color=new Color(.003f,.009f,.02f,.68f*(1-f));yield return null;}
  Destroy(overlay.gameObject);
  if(dockedCard)dockedCard.gameObject.SetActive(true);
 }
}
}
