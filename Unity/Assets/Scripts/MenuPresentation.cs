using System;
using UnityEngine;
using UnityEngine.UI;

namespace Labyrinth {
public sealed partial class MazeApp {
 static readonly Color Parchment=new Color(.94f,.89f,.76f),MutedInk=new Color(.63f,.67f,.66f);
 RectTransform Surface(Transform parent,string name,Rect r,MenuSurface.Style style,bool blocks=true){var p=RectChild(parent,name,r);var s=p.gameObject.AddComponent<MenuSurface>();s.style=style;s.raycastTarget=blocks;return p;}
 void RuleLine(Transform parent,Rect r){Panel(parent,r,new Color(.63f,.47f,.24f,.65f),false);}
 Button FolioButton(Transform parent,string text,Rect r,Action action,bool primary=false,string detail=null,int size=29){
  var p=Surface(parent,"Menu "+text,r,primary?MenuSurface.Style.Primary:MenuSurface.Style.Button);var button=p.gameObject.AddComponent<Button>();button.transition=Selectable.Transition.None;button.targetGraphic=p.GetComponent<MenuSurface>();
  var motion=p.gameObject.AddComponent<MenuInteraction>();motion.surface=p.GetComponent<MenuSurface>();button.onClick.AddListener(()=>{audioDirector.Play(GameCue.Ui);action();});
  Color ink=primary?InkBrown:Parchment;
  if(detail==null)Label(p,text,new Rect(.06f,.06f,.88f,.88f),size,ink,true);
  else {Label(p,text,new Rect(.075f,.42f,.78f,.43f),size,ink,true,TextAnchor.MiddleLeft);Label(p,detail,new Rect(.078f,.13f,.78f,.23f),17,primary?InkBrown:MutedInk,false,TextAnchor.MiddleLeft);Label(p,"›",new Rect(.88f,.19f,.07f,.60f),38,ink);}
  return button;
 }
 void MenuBackdrop(bool animate){Clear();Surface(screen,"Menu atmosphere",new Rect(0,0,1,1),MenuSurface.Style.Veil,false);if(animate)screen.gameObject.AddComponent<MenuEntrance>();}
 void MenuBrand(){
  var logo=Label(screen,"LABYRINTH",new Rect(.22f,.73f,.56f,.14f),83,Parchment,true);
  var shadow=logo.gameObject.AddComponent<Outline>();shadow.effectDistance=new Vector2(2,-2);shadow.effectColor=new Color(.01f,.018f,.025f,.95f);
  RuleLine(screen,new Rect(.35f,.715f,.30f,.0015f));
 }
 public void ShowMenu(){
  StopAllCoroutines();busy=false;menu=true;paused=false;
  board.Setup(Match.Create(selected,1,1,8271));board.Resize(true);board.HideMarkers();board.SetTreasureHighlights(false);
  audioDirector.SetMenu(true);MenuBackdrop(true);MenuBrand();
  bool resume=game!=null&&game.stage!=Stage.Finished;
  if(resume){
   FolioButton(screen,"Fortsetzen",new Rect(.34f,.485f,.32f,.13f),Continue,true,(game.mode==Mode.Classic?"Klassik":"Junior")+" · Runde "+game.rounds);
   FolioButton(screen,"Neue Partie",new Rect(.34f,.325f,.32f,.115f),()=>ShowSetup(true));
  }else FolioButton(screen,"Neue Partie",new Rect(.34f,.43f,.32f,.13f),()=>ShowSetup(true),true);
  FolioButton(screen,"Spielregeln",new Rect(.34f,.205f,.154f,.075f),ShowRules,false,null,20);
  FolioButton(screen,"Klang",new Rect(.506f,.205f,.154f,.075f),ShowAudioSettings,false,null,20);
 }
 public void ShowSetup(bool animate=false){
  menu=true;paused=false;busy=false;board.Setup(Match.Create(selected,1,1,8271));board.Resize(true);board.HideMarkers();board.SetTreasureHighlights(false);MenuBackdrop(animate);
  var panel=Surface(screen,"Match setup",new Rect(.23f,.08f,.54f,.84f),MenuSurface.Style.Panel);
  Button(panel,"‹",new Rect(.04f,.875f,.08f,.07f),ShowMenu,Color.clear,Parchment,34);
  Label(panel,"Neue Partie",new Rect(.18f,.86f,.64f,.095f),41,Parchment,true);
  ModeChoice(panel,Mode.Classic,new Rect(.065f,.60f,.422f,.215f));
  ModeChoice(panel,Mode.Junior,new Rect(.513f,.60f,.422f,.215f));
  Label(panel,"Gegner",new Rect(.075f,.475f,.25f,.07f),23,Parchment,true,TextAnchor.MiddleLeft);
  FolioButton(panel,"−",new Rect(.57f,.475f,.09f,.07f),()=>{opponents=Mathf.Max(1,opponents-1);ShowSetup();},false,null,26);
  Label(panel,opponents+" KI",new Rect(.665f,.475f,.17f,.07f),24,Parchment);
  FolioButton(panel,"+",new Rect(.84f,.475f,.09f,.07f),()=>{opponents=Mathf.Min(3,opponents+1);ShowSetup();},false,null,26);
  Label(panel,"Spielstärke",new Rect(.075f,.39f,.35f,.05f),18,MutedInk,false,TextAnchor.MiddleLeft);
  string[] levels={"Leicht","Mittel","Schwer"};for(int i=0;i<3;i++){int level=i;FolioButton(panel,levels[i],new Rect(.065f+i*.298f,.295f,.274f,.08f),()=>{difficulty=level;ShowSetup();},difficulty==i,null,21);}
  if(selected==Mode.Junior){Label(panel,"Kreuzungen",new Rect(.075f,.20f,.28f,.05f),19,MutedInk,false,TextAnchor.MiddleLeft);for(int i=0;i<=4;i++){int count=i;FolioButton(panel,i.ToString(),new Rect(.49f+i*.089f,.192f,.075f,.062f),()=>{junctions=count;ShowSetup();},junctions==i,null,19);}}
  FolioButton(panel,"Partie beginnen",new Rect(.25f,.057f,.50f,.10f),()=>{if(game!=null&&game.stage!=Stage.Finished)ConfirmNew();else NewGame(selected,opponents,difficulty);},true,null,27);
 }
 void ModeChoice(Transform parent,Mode mode,Rect r){
  bool active=selected==mode;var p=Surface(parent,"Mode "+mode,r,active?MenuSurface.Style.Primary:MenuSurface.Style.Button);var button=p.gameObject.AddComponent<Button>();button.transition=Selectable.Transition.None;button.targetGraphic=p.GetComponent<MenuSurface>();button.onClick.AddListener(()=>{audioDirector.Play(GameCue.Ui);selected=mode;ShowSetup();});
  var motion=p.gameObject.AddComponent<MenuInteraction>();motion.surface=p.GetComponent<MenuSurface>();
  Icon(p,mode==Mode.Classic?19:15,new Rect(.045f,.15f,.29f,.70f),Color.white,mode);
  Label(p,mode==Mode.Classic?"Klassik":"Junior",new Rect(.36f,.51f,.57f,.29f),27,active?InkBrown:Parchment,true,TextAnchor.MiddleLeft);
  Label(p,mode==Mode.Classic?"7 × 7 · 24 Schätze":"5 × 5 · 12 Schätze",new Rect(.365f,.23f,.56f,.20f),16,active?InkBrown:MutedInk,false,TextAnchor.MiddleLeft);
 }
 public void ShowAudioSettings(){
  bool wasPaused=paused;paused=true;
  var veil=Panel(screen,new Rect(0,0,1,1),new Color(.003f,.012f,.02f,.86f),false);
  var panel=Surface(veil,"Sound settings",new Rect(.28f,.21f,.44f,.58f),MenuSurface.Style.Panel);
  Label(panel,"Klang",new Rect(.1f,.77f,.8f,.13f),44,Parchment,true);
  Label(panel,"Musik und Spielgeräusche getrennt einstellen",new Rect(.09f,.69f,.82f,.06f),18,MutedInk);
  VolumeSlider(panel,"Musik",.48f,audioDirector.MusicVolume,v=>audioDirector.MusicVolume=v);
  VolumeSlider(panel,"Spielgeräusche",.27f,audioDirector.EffectsVolume,v=>audioDirector.EffectsVolume=v);
  FolioButton(panel,"Zurück",new Rect(.13f,.11f,.74f,.10f),()=>{paused=wasPaused;Destroy(veil.gameObject);},true,null,24);
  Button(panel,"Projekt & Urheber",new Rect(.13f,.025f,.74f,.06f),ShowCredits,Color.clear,MutedInk,16);
 }
 void VolumeSlider(Transform parent,string text,float y,float value,Action<float> apply){
  var caption=Label(parent,text,new Rect(.13f,y+.08f,.50f,.055f),23,Parchment,true,TextAnchor.MiddleLeft);
  var amount=Label(parent,Mathf.RoundToInt(value*100)+" %",new Rect(.65f,y+.08f,.22f,.055f),19,MutedInk,false,TextAnchor.MiddleRight);
  var track=RectChild(parent,text+" volume",new Rect(.13f,y,.74f,.067f));
  Panel(track,new Rect(0,.39f,1,.22f),new Color(.19f,.24f,.26f),false);
  var fillArea=RectChild(track,"Fill area",new Rect(0,.39f,1,.22f));var fill=Panel(fillArea,new Rect(0,0,1,1),Art.Gold,false);
  var handleArea=RectChild(track,"Handle area",new Rect(.015f,.22f,.97f,.56f));var handle=Panel(handleArea,new Rect(0,0,.02f,1),Parchment);handle.sizeDelta=new Vector2(17,0);
  var slider=track.gameObject.AddComponent<Slider>();slider.fillRect=fill;slider.handleRect=handle;slider.targetGraphic=handle.GetComponent<Image>();slider.minValue=0;slider.maxValue=1;slider.value=value;
  slider.onValueChanged.AddListener(v=>{apply(v);amount.text=Mathf.RoundToInt(v*100)+" %";});
 }
}
}
