#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Labyrinth
{
    public sealed class ProofRunner:MonoBehaviour
    {
        string directory;
        int errors;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot(){if(Environment.GetEnvironmentVariable("LABYRINTH_PROOF")=="1")new GameObject("Editor proof").AddComponent<ProofRunner>();}
        void Awake(){directory=Path.GetFullPath("../proof");Directory.CreateDirectory(directory);Application.logMessageReceived+=Log;}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        void Log(string message,string trace,LogType kind){if(kind==LogType.Exception||kind==LogType.Error)errors++;}
        IEnumerator Shot(string name){yield return new WaitForSeconds(.3f);yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(directory,name+".png"));yield return new WaitForSeconds(.3f);Debug.Log("PROOF_SHOT "+name+" "+Screen.width+"x"+Screen.height);}
        IEnumerator Record(){string folder=Path.GetFullPath("../video");Directory.CreateDirectory(folder);Time.captureFramerate=30;for(int i=0;i<100;i++){yield return new WaitForEndOfFrame();var frame=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(folder,"frame"+i.ToString("D4")+".jpg"),frame.EncodeToJPG(83));Destroy(frame);}Time.captureFramerate=0;}
        IEnumerator Start()
        {
            yield return new WaitForSeconds(2);var app=MazeApp.Instance;
            if(!app){Debug.LogError("No application");UnityEditor.EditorApplication.Exit(1);yield break;}
            var clips=Resources.LoadAll<AudioClip>("Audio/Tabletop");
            if(clips.Length!=13||clips.Any(c=>c.samples==0))Debug.LogError("Missing tabletop audio clips");
            var score=Resources.Load<AudioClip>("Audio/Score");if(!score||score.length<200)Debug.LogError("Missing atmospheric score");
            if(Resources.Load<AudioClip>("Audio/OldTowerInn"))Debug.LogError("Superseded music still included");
            Debug.Log("LABYRINTH_AUDIO_CHECKED tabletopClips="+clips.Length);
            if(Environment.GetEnvironmentVariable("LABYRINTH_PROOF_WIDE")=="1"){
                app.manualAiForProof=true;app.NewGame(Mode.Classic,1,1,123);yield return Shot("11-classic-phone");
                app.NewGame(Mode.Junior,3,2,821);yield return Shot("12-junior-phone");app.selected=Mode.Junior;app.ShowMenu();yield return Shot("13-menu-phone");
                Debug.Log("LABYRINTH_WIDE_DONE errors="+errors);UnityEditor.EditorApplication.Exit(errors==0?0:1);yield break;
            }
            app.manualAiForProof=true;app.ShowMenu();yield return Shot("01-menu");
            app.NewGame(Mode.Classic,1,1,123);yield return Shot("02-classic");
            string gestureState=JsonUtility.ToJson(app.game);
            if(Illustration.Atlas(Mode.Classic)==Illustration.Atlas(Mode.Junior))Debug.LogError("Classic and Junior share artwork");
            var highlighted=app.board.GetComponentsInChildren<TreasureMotion>().FirstOrDefault(t=>t.highlighted);
            if(!highlighted)Debug.LogError("No highlighted target");
            else {var at=highlighted.transform.localPosition;var scale=highlighted.transform.localScale;yield return new WaitForSeconds(.4f);if(Vector3.Distance(at,highlighted.transform.localPosition)>.0001f)Debug.LogError("Target left its printed position");if(Vector3.Distance(scale,highlighted.transform.localScale)<.001f)Debug.LogError("Target icon not wobbling");}
            app.board.view.Orbit(new Vector2(360,80));yield return new WaitForSeconds(.5f);yield return Shot("14-orbit");
            if(Mathf.Abs(app.board.view.Yaw-6)<20)Debug.LogError("Orbit did not move");
            Vector3 beforePan=app.board.view.Focus;
            app.board.view.Pinch(1.5f,new Vector2(60,-35),12);yield return new WaitForSeconds(.5f);yield return Shot("15-zoom-pan");
            if(app.board.view.Zoom>.75f||Vector3.Distance(beforePan,app.board.view.Focus)<.05f)Debug.LogError("Pinch or pan did not move");
            if(gestureState!=JsonUtility.ToJson(app.game))Debug.LogError("Camera interaction changed match");
            app.FocusTarget();yield return new WaitForSeconds(.5f);yield return Shot("16-target-focus");
            app.board.view.ResetView(true);yield return new WaitForSeconds(.2f);
            Debug.Log("LABYRINTH_GESTURES_OK orbit pinch pan targetPulse separateClassicArt noMatchMutation");
            int hitCount=0;foreach(int e in Enumerable.Range(0,app.game.EdgeCount)){var p=app.board.Pos(app.game.Line(e)[0]);var d=app.board.Pos(app.game.Line(e)[1])-p;var h=app.board.Hit(app.board.cameraView.WorldToScreenPoint(p-d*.95f+Vector3.up*.1f));if(h&&h.edge==e)hitCount++;}
            if(hitCount!=12)Debug.LogError("Arrow hit targets "+hitCount+"/12");
            var recording=StartCoroutine(Record());var decision=Opponent.Choose(app.game);yield return app.ShiftTurn(decision.edge,decision.rotation);yield return Shot("03-classic-move");
            yield return app.MoveTurn(decision.to);yield return Shot("04-classic-next");yield return recording;
            string before=JsonUtility.ToJson(app.game);app.ShowMenu();app.Continue();if(before!=JsonUtility.ToJson(app.game))Debug.LogError("Menu changed match");
            app.Save();File.WriteAllText(Path.Combine(Application.persistentDataPath,"match.json"),"interrupted write");app.game=null;app.Load();
            if(before!=JsonUtility.ToJson(app.game))Debug.LogError("Backup recovery changed match");app.Save();app.Continue();
            yield return Shot("05-resume");
            app.NewGame(Mode.Junior,3,2,821);yield return Shot("06-junior");app.ShowRules();yield return Shot("07-rules");
            app.Continue();
            int moves=0;while(app.game.stage!=Stage.Finished&&moves++<250){var d=Opponent.Choose(app.game);if(d.edge>=0)app.game.Shift(d.edge,d.rotation);if(!app.game.Move(d.to)){Debug.LogError("Proof invalid AI move");break;}app.game.Validate();}
            bool juniorFinished=app.game.stage==Stage.Finished;
            if(!juniorFinished)Debug.LogError("Junior match did not finish");
            app.board.Setup(app.game);app.ShowGame();yield return Shot("08-finish");
            app.selected=Mode.Junior;app.ShowMenu();yield return Shot("09-junior-menu");
            app.NewGame(Mode.Classic,1,1,71);app.manualAiForProof=false;
            var human=Opponent.Choose(app.game);yield return app.ShiftTurn(human.edge,human.rotation);yield return app.MoveTurn(human.to);
            float start=Time.realtimeSinceStartup;while((app.busy||app.game.turn!=0)&&Time.realtimeSinceStartup-start<20)yield return null;
            if(app.busy||app.game.turn!=0)Debug.LogError("Automatic opponent did not return control");
            yield return Shot("10-automatic-ai");
            File.WriteAllText(Path.Combine(directory,"result.json"),"{\"errors\":"+errors+",\"arrowHits\":"+hitCount+",\"juniorTurns\":"+moves+",\"juniorFinished\":"+(juniorFinished?"true":"false")+",\"automaticAiReturnedControl\":"+(!app.busy&&app.game.turn==0?"true":"false")+",\"cameraAndTargetChecked\":true}");
            Debug.Log("LABYRINTH_PROOF_DONE errors="+errors);UnityEditor.EditorApplication.Exit(errors==0?0:1);
        }
    }
}
#endif
