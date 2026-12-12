#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Labyrinth {
public sealed class PresentationProof:MonoBehaviour {
 string directory;int errors,checks;readonly List<string> failures=new List<string>();
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(Environment.GetEnvironmentVariable("LABYRINTH_PRESENTATION_PROOF")=="1")new GameObject("Presentation proof").AddComponent<PresentationProof>();}
 void Awake(){directory=Path.GetFullPath(Environment.GetEnvironmentVariable("LABYRINTH_PROOF_OUTPUT")??"../proof-presentation");Directory.CreateDirectory(directory);Application.logMessageReceived+=Log;}
 void OnDestroy(){Application.logMessageReceived-=Log;}
 float elapsed;void Update(){elapsed+=Time.unscaledDeltaTime;if(elapsed>180){Debug.LogError("Presentation proof timed out");UnityEditor.EditorApplication.Exit(1);}}
 void Log(string m,string trace,LogType kind){if(kind==LogType.Exception||kind==LogType.Error){errors++;failures.Add(m);}}
 void Check(bool value,string label){checks++;if(!value)Debug.LogError("PRESENTATION_CHECK "+label);}
 IEnumerator Shot(string name){yield return new WaitForSeconds(.5f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(directory,name+".png"));yield return new WaitForSeconds(.2f);Debug.Log("PRESENTATION_SHOT "+name);}
 IEnumerator Clip(string name,int frames=48){string folder=Path.Combine(directory,name);Directory.CreateDirectory(folder);Time.captureFramerate=15;for(int i=0;i<frames;i++){yield return new WaitForEndOfFrame();var frame=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(folder,i.ToString("D3")+".jpg"),frame.EncodeToJPG(85));Destroy(frame);}Time.captureFramerate=0;}
 bool HasForbiddenTarget()=>FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(t=>t.name=="Visible target above pawns"||t.name=="Pulsing target halo");
 IEnumerator FollowFigure(Transform figure,Camera camera,Action<float> observe){var hip=figure.GetComponent<MiniatureMotion>().legs[0].hip;var initial=hip.localRotation;while(figure){observe(Quaternion.Angle(initial,hip.localRotation));camera.transform.position=figure.position+new Vector3(-1.7f,1.3f,-2.5f);camera.transform.LookAt(figure.position+Vector3.up*.5f);yield return null;}}
 IEnumerator Start(){
  yield return new WaitForSeconds(2);var app=MazeApp.Instance;Check(app!=null,"application started");if(!app){UnityEditor.EditorApplication.Exit(1);yield break;}app.manualAiForProof=true;
  app.NewGame(Mode.Classic,1,0,123);string saved=JsonUtility.ToJson(app.game);app.ShowMenu();yield return Shot("01-home");Check(saved==JsonUtility.ToJson(app.game),"menu preserves live match");
  app.Continue();var dealing=StartCoroutine(Clip("card-deal",75));yield return app.PresentNewMatch();yield return dealing;
  Check(saved==JsonUtility.ToJson(app.game),"shuffle and deal preserve the saved match");
  Check(!FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(t=>t.name=="Card presentation"),"dealt card overlay is removed");
  Check(!FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(t=>t.name=="Current player ring"||t.name=="Reachable ring"),"no ring selections on board");
  var activePawn=app.board.wizards[0].GetComponent<PawnHighlight>();Check(activePawn.highlighted,"current figure is directly highlighted");
  var head=app.board.wizards[0].GetComponent<MiniatureMotion>().head;var headBefore=head.localRotation;yield return new WaitForSeconds(.65f);Check(Quaternion.Angle(headBefore,head.localRotation)>.1f,"figure has visible idle animation");
  var candles=app.board.GetComponentsInChildren<CandleFlame>();Check(candles.Length==2&&candles.All(c=>c.glow&&c.picture),"two living candle flames survive environment batching");
  app.board.view.enabled=false;var camera=app.board.cameraView;var candle=candles[0];camera.transform.position=candle.transform.position+new Vector3(1,.65f,-1.7f);camera.transform.LookAt(candle.transform.position+Vector3.up*.09f);
  float lightMin=2,lightMax=0;var candleClip=StartCoroutine(Clip("candle-flame"));for(int f=0;f<40;f++){yield return null;lightMin=Mathf.Min(lightMin,candle.glow.intensity);lightMax=Mathf.Max(lightMax,candle.glow.intensity);}yield return candleClip;
  Check(lightMax-lightMin>.005f&&lightMin>.8f&&lightMax<1.10f,"candle light fluctuates gently");app.board.view.enabled=true;app.board.view.ResetView(true);
  app.SendMessage("ShowPause");yield return Shot("08-pause");app.Continue();
  app.ShowSetup();yield return Shot("02-classic-setup");app.selected=Mode.Junior;app.ShowSetup();yield return Shot("03-junior-setup");
  var audio=app.GetComponent<GameAudio>();float oldMusic=audio.MusicVolume,oldEffects=audio.EffectsVolume;app.ShowAudioSettings();yield return Shot("04-audio");
  var sliders=FindObjectsByType<Slider>(FindObjectsSortMode.None);Check(sliders.Length==2,"separate music and effects controls");foreach(var s in sliders)s.value=s.name.StartsWith("Musik")?.73f:.22f;
  Check(Mathf.Abs(audio.MusicVolume-.73f)<.001f&&Mathf.Abs(audio.EffectsVolume-.22f)<.001f,"sliders update independent volumes");audio.MusicVolume=oldMusic;audio.EffectsVolume=oldEffects;app.Continue();
  int ring=Enumerable.Range(0,24).First(i=>Art.Name(Mode.Classic,i)=="Ring");
  // Swap real dealt cards: keep the complete deck valid while reproducing the reported target.
  int previous=app.game.pawns[0].cards[0];foreach(var p in app.game.pawns)for(int c=0;c<p.cards.Length;c++)if(p.cards[c]==ring)p.cards[c]=previous;app.game.pawns[0].cards[0]=ring;
  app.board.Refresh(app.game);app.ShowGame();yield return new WaitForSeconds(.2f);var target=app.board.GetComponentsInChildren<TreasureMotion>().Single(t=>t.highlighted);var anchor=target.transform.localPosition;var startScale=target.transform.localScale;var startRotation=target.transform.localRotation;
  var recording=StartCoroutine(Clip("target-glow"));float glowMin=2,glowMax=0;var property=new MaterialPropertyBlock();for(int f=0;f<40;f++){yield return null;Check(Vector3.Distance(anchor,target.transform.localPosition)<.00001f&&Vector3.Distance(startScale,target.transform.localScale)<.00001f&&Quaternion.Angle(startRotation,target.transform.localRotation)<.001f,"target stays still on its tile");target.GetComponent<Renderer>().GetPropertyBlock(property);float brightness=property.GetFloat("_Highlight");glowMin=Mathf.Min(glowMin,brightness);glowMax=Mathf.Max(glowMax,brightness);}
  yield return recording;Check(glowMax-glowMin>.3f,"visible light pulse without icon movement");Check(!HasForbiddenTarget(),"no floating duplicate or target halo");yield return Shot("05-ring-on-tile");
  app.board.view.Orbit(new Vector2(280,150));yield return Shot("06-ring-low-angle");app.board.view.ResetView(true);
  int edge=0;var line=app.game.Line(edge);app.game.pawns[0].position=line.Last();app.board.Refresh(app.game);yield return new WaitForSeconds(.1f);
  recording=StartCoroutine(Clip("shift-and-wrap",60));yield return app.ShiftTurn(edge,0);yield return recording;
  Check(app.game.pawns[0].position==line[0],"pawn wraps to opposite inserted tile");Check(Vector3.Distance(app.board.wizards[0].localPosition,app.board.Pos(line[0])+Vector3.up*.085f)<.001f,"animated wrapped pawn arrives at logical square");Check(!HasForbiddenTarget(),"shift does not reintroduce target overlay");
  app.game.pawns[0].position=Enumerable.Range(0,app.game.board.Length).OrderByDescending(c=>app.game.Reachable(c).Count).First();app.board.Refresh(app.game);
  var reach=app.game.Reachable(app.game.pawns[0].position);int to=reach.OrderByDescending(c=>app.game.Path(app.game.pawns[0].position,c).Count).First();var path=app.game.Path(app.game.pawns[0].position,to);Check(path.Count>1,"multi-square animation route available");
  float legMotion=0;app.board.view.enabled=false;var follow=StartCoroutine(FollowFigure(app.board.wizards[0],camera,d=>legMotion=Mathf.Max(legMotion,d)));
  recording=StartCoroutine(Clip("figure-route",90));yield return app.MoveTurn(to);yield return recording;StopCoroutine(follow);app.board.view.enabled=true;app.board.view.ResetView(true);Check(legMotion>15,"walking figure articulates its legs");Check(app.game.pawns[0].position==to,"figure route commits correct destination");Check(Vector3.Distance(app.board.wizards[0].localPosition,app.board.Pos(to)+Vector3.up*.085f)<.001f,"animated figure arrives at logical destination");
  app.NewGame(Mode.Junior,1,0,821);yield return Shot("07-junior-game");Check(!HasForbiddenTarget(),"junior has no duplicate or target halo");
  File.WriteAllText(Path.Combine(directory,"result.json"),JsonUtility.ToJson(new Result{errors=errors,checks=checks,failures=failures.ToArray(),musicConfigured=audio.HasMusic},true));Debug.Log("LABYRINTH_PRESENTATION_DONE checks="+checks+" errors="+errors);UnityEditor.EditorApplication.Exit(errors==0?0:1);
 }
 [Serializable]class Result{public int errors,checks;public bool musicConfigured;public string[] failures;}
}
}
#endif
