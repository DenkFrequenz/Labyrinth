using System;
using UnityEngine;
using UnityEngine.UI;

namespace Labyrinth {
public sealed partial class MazeApp {
 static readonly Color InkBrown=new Color(.20f,.14f,.085f);
 static Sprite parchment;
 RectTransform PaperCard(Transform parent,string name,Rect r){
  var rect=RectChild(parent,name,r);var image=rect.gameObject.AddComponent<Image>();
  if(!parchment){var t=Resources.Load<Texture2D>("Interface/Parchment");parchment=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(180,220,180,220));}
  image.sprite=parchment;image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=2;
  var shadow=rect.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.4f);shadow.effectDistance=new Vector2(3,-5);
  return rect;
 }
 RectTransform TreasureCard(Transform parent,Rect r,int target,bool interactive){
  var card=PaperCard(parent,"Treasure card",r);
  Label(card,game.mode==Mode.Junior?"Gemeinsamer Schatz":"Dein Schatz",new Rect(.10f,.84f,.80f,.075f),22,InkBrown,true);
  if(target>=0){var icon=Icon(card,Art.Icon(game.mode,target),new Rect(.14f,.29f,.72f,.51f),Color.white,game.mode);icon.gameObject.AddComponent<TargetCardMotion>();}
  else Label(card,"⌂",new Rect(.15f,.31f,.70f,.45f),100,InkBrown);
  Label(card,Art.Name(game.mode,target),new Rect(.09f,.19f,.82f,.11f),30,InkBrown,true);
  if(interactive)Button(card,"Auf dem Brett zeigen",new Rect(.13f,.073f,.74f,.068f),FocusTarget,Color.clear,InkBrown,17);
  return card;
 }
 void BuildGameHud(){
  // The card lives on the left; the complete interactive board stays to its right.
  var header=Surface(screen,"Match title",new Rect(.014f,.912f,.196f,.075f),MenuSurface.Style.Panel);
  FolioButton(header,"‹",new Rect(.025f,.15f,.18f,.70f),ShowPause,false,null,35);
  Label(header,game.mode==Mode.Classic?"Klassik":"Junior",new Rect(.23f,.42f,.69f,.52f),22,Parchment,true,TextAnchor.MiddleLeft);
  Label(header,new[]{"Leicht","Mittel","Schwer"}[game.difficulty]+" · Runde "+game.rounds,new Rect(.23f,.04f,.69f,.34f),15,MutedInk,false,TextAnchor.MiddleLeft);
  float width=.60f/game.pawns.Length;
  for(int i=0;i<game.pawns.Length;i++){
   var pawn=game.pawns[i];bool active=i==game.turn&&game.stage!=Stage.Finished;
   var card=Surface(screen,"Player "+i,new Rect(.24f+i*width,.92f,width-.009f,.064f),active?MenuSurface.Style.Primary:MenuSurface.Style.Panel);
   Color ink=active?InkBrown:Parchment;Color colour=Color.Lerp(Art.Colors[pawn.color],Color.white,.25f);
   var stripe=Panel(card,new Rect(.065f,.22f,.025f,.56f),colour,false);stripe.name="Player colour";
   Label(card,i==0?"Du":"KI "+i,new Rect(.14f,.20f,.37f,.60f),22,ink,true,TextAnchor.MiddleLeft);
   string count=pawn.found+(game.mode==Mode.Classic?" / "+pawn.cards.Length:"");
   Label(card,count,new Rect(.49f,.20f,.42f,.60f),22,ink,false,TextAnchor.MiddleRight);
  }
  FolioButton(screen,"?",new Rect(.926f,.92f,.052f,.064f),ShowRules,false,null,25);
  TreasureCard(screen,new Rect(.014f,.385f,.196f,.505f),game.Target(0),true);
  var controls=Surface(screen,"Turn controls",new Rect(.014f,.08f,.196f,.283f),MenuSurface.Style.Panel);
  bool activeMove=!busy&&game.turn==0&&game.stage!=Stage.Finished;
  if(game.stage==Stage.Shift){
   Label(controls,"1 · Verschieben",new Rect(.08f,.77f,.84f,.14f),22,Parchment,true);
   SmallTile(controls,game.spare.Rotated(rotation),new Rect(.28f,.30f,.44f,.43f));
   var left=FolioButton(controls,"↶",new Rect(.07f,.40f,.17f,.23f),()=>{if(activeMove){rotation=(rotation+3)%4;audioDirector.Play(GameCue.Rotate);ShowGame();}},false,null,33);
   var right=FolioButton(controls,"↷",new Rect(.76f,.40f,.17f,.23f),()=>{if(activeMove){rotation=(rotation+1)%4;audioDirector.Play(GameCue.Rotate);ShowGame();}},false,null,33);
   left.interactable=right.interactable=activeMove;
   Label(controls,game.CanDirectJunior?"Schieben oder direkt zum Schatz":"Karte drehen · Pfeil antippen",new Rect(.075f,.10f,.85f,.15f),17,MutedInk);
  }else if(game.stage==Stage.Move){
   Label(controls,"2 · Figur ziehen",new Rect(.08f,.73f,.84f,.15f),23,Parchment,true);
   Label(controls,"Die hellen Wege sind erreichbar.",new Rect(.09f,.43f,.82f,.20f),20,MutedInk);
   FolioButton(controls,"Hier bleiben",new Rect(.12f,.14f,.76f,.21f),()=>{if(activeMove)StartCoroutine(MoveTurn(game.pawns[0].position));},true,null,22).interactable=activeMove;
  }else Label(controls,"Partie beendet",new Rect(.08f,.35f,.84f,.25f),24,Parchment,true);
  string action=game.stage==Stage.Finished?"Partie beendet":busy?(game.turn==0?"Dein Zug":"KI "+game.turn+" ist am Zug"):game.turn==0?"Dein Zug":"KI "+game.turn+" ist am Zug";
  Label(screen,action,new Rect(.39f,.014f,.35f,.043f),24,Parchment,true);
  FolioButton(screen,"Ansicht zurück",new Rect(.845f,.012f,.135f,.047f),()=>board.view.ResetView(),false,null,17);
 }
}
}
