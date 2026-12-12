#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Labyrinth {
public sealed class GestureDirectionProof : MonoBehaviour {
 [Serializable] public sealed class Sample {
  public string mode, gesture;
  public float orientation, dx, dy;
  public bool passed;
 }
 [Serializable] public sealed class Report {
  public string version;
  public int checks, failures;
  public List<Sample> samples=new List<Sample>();
 }
 readonly Report report=new Report();
 string output;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(Environment.GetEnvironmentVariable("LABYRINTH_DIRECTION_PROOF")=="1")new GameObject("Gesture direction proof").AddComponent<GestureDirectionProof>();}
 void Check(Mode mode,float orientation,string gesture,Vector2 movement,Vector2 expected) {
  float along=Vector2.Dot(movement,expected);
  float across=Mathf.Abs(Vector2.Dot(movement,new Vector2(-expected.y,expected.x)));
  bool passed=along>2 && (gesture.StartsWith("orbit") || across<along*.15f+1);
  report.checks++;if(!passed)report.failures++;
  report.samples.Add(new Sample{mode=mode.ToString(),orientation=orientation,gesture=gesture,dx=movement.x,dy=movement.y,passed=passed});
  Debug.Log("DIRECTION "+mode+" "+orientation+" "+gesture+" delta="+movement+" passed="+passed);
 }
 IEnumerator Start() {
  yield return new WaitForSeconds(1);
  var app=MazeApp.Instance;
  output=Path.GetFullPath("../proof-direction");Directory.CreateDirectory(output);
  string label=Environment.GetEnvironmentVariable("LABYRINTH_DIRECTION_BASELINE")=="1"?"baseline":"fixed";
  report.version=Application.version;
  app.manualAiForProof=true;
  foreach(Mode mode in new[]{Mode.Classic,Mode.Junior}) {
   app.NewGame(mode,1,0,123);
   string state=JsonUtility.ToJson(app.game);
   var view=app.board.view;var camera=app.board.cameraView;
   foreach(float orientation in new[]{0f,90f,180f,270f}) {
    view.ResetView(true);view.Pinch(1,Vector2.zero,orientation);
    yield return new WaitForSeconds(.5f);
    Vector3 towardsCamera=camera.transform.position-view.Focus;towardsCamera.y=0;
    Vector3 marker=view.Focus+towardsCamera.normalized*(app.board.size*.22f);
    if(mode==Mode.Classic&&orientation==0)ScreenCapture.CaptureScreenshot(Path.Combine(output,label+"-before.png"));
    foreach(int direction in new[]{1,-1}) {
     Vector2 before=camera.WorldToScreenPoint(marker);
     view.Orbit(new Vector2(72*direction,0));yield return new WaitForSeconds(.5f);
     Vector2 after=camera.WorldToScreenPoint(marker);
     Check(mode,orientation,"orbit "+(direction>0?"right":"left"),after-before,Vector2.right*direction);
     if(mode==Mode.Classic&&orientation==0&&direction==1)ScreenCapture.CaptureScreenshot(Path.Combine(output,label+"-right.png"));
    }
    Vector3 anchor=view.Focus;
    foreach(Vector2 direction in new[]{Vector2.right,Vector2.left,Vector2.up,Vector2.down}) {
     Vector2 before=camera.WorldToScreenPoint(anchor);
     view.Pinch(1,direction*72);yield return new WaitForSeconds(.5f);
     Vector2 after=camera.WorldToScreenPoint(anchor);
     Check(mode,orientation,"pan "+direction,after-before,direction);
    }
   }
   bool unchanged=state==JsonUtility.ToJson(app.game);
   report.checks++;if(!unchanged)report.failures++;
   Debug.Log("DIRECTION_MATCH_UNCHANGED "+mode+" "+unchanged);
  }
  File.WriteAllText(Path.Combine(output,label+".json"),JsonUtility.ToJson(report,true));
  Debug.Log("LABYRINTH_DIRECTION_PROOF checks="+report.checks+" failures="+report.failures);
  yield return new WaitForSeconds(.3f);
  UnityEditor.EditorApplication.Exit(report.failures==0?0:1);
 }
}
}
#endif
