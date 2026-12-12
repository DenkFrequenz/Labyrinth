using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Labyrinth
{
    [Serializable] public sealed class SavedMatch { public string payload, sha; }
    public sealed partial class MazeApp:MonoBehaviour
    {
        public static MazeApp Instance;
        public Match game;
        public MazeBoard board;
        public bool menu=true,busy;
        public Mode selected=Mode.Classic;
        public int opponents=1,difficulty=0,rotation,junctions=4;
        public bool manualAiForProof;
        bool paused,appSuspended;
        public bool CanInspectBoard => !menu&&!paused&&!appSuspended&&game!=null;
        RectTransform root,screen;
        Font body,title;
        Sprite rounded;
        Text toast;
        GameAudio audioDirector;
        float toastUntil;
        string SavePath=>Path.Combine(Application.persistentDataPath,"match.json");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void StartApp()
        {if(Instance)return;new GameObject("Labyrinth").AddComponent<MazeApp>();}
        void Awake()
        {
            if(Instance){Destroy(gameObject);return;}Instance=this;Application.targetFrameRate=60;
            body=Resources.Load<Font>("Fonts/Body");title=Resources.Load<Font>("Fonts/Title");rounded=RoundSprite();
            audioDirector=gameObject.AddComponent<GameAudio>();
            var canvas=new GameObject("Interface").AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=10;
            canvas.gameObject.AddComponent<GraphicRaycaster>();var scaler=canvas.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=0;
            root=new GameObject("Safe Area",typeof(RectTransform)).GetComponent<RectTransform>();root.SetParent(canvas.transform,false);SetSafeArea();
            if(!FindFirstObjectByType<EventSystem>()){var events=new GameObject("Input",typeof(EventSystem),typeof(StandaloneInputModule));}
            board=new GameObject("Board").AddComponent<MazeBoard>();Load();
            selected=(Mode)Mathf.Clamp(PlayerPrefs.GetInt("mode",game!=null?(int)game.mode:0),0,1);
            opponents=Mathf.Clamp(PlayerPrefs.GetInt("opponents",game!=null?game.pawns.Length-1:1),1,3);
            difficulty=Mathf.Clamp(PlayerPrefs.GetInt("difficulty",game!=null?game.difficulty:0),0,2);ShowMenu();
        }
        void SetSafeArea(){Rect a=Screen.safeArea;root.anchorMin=new Vector2(a.x/Screen.width,a.y/Screen.height);root.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);root.offsetMin=root.offsetMax=Vector2.zero;}
        void Update()
        {
            SetSafeArea();if(toast && Time.unscaledTime>toastUntil)toast.gameObject.SetActive(false);
            if(Input.GetKeyDown(KeyCode.Escape)){if(!busy){if(menu)Application.Quit();else ShowPause();}}
        }
        public void BoardTap(Vector2 point)
        {
            if(!CanInspectBoard||busy||game.turn!=0||game.stage==Stage.Finished)return;
            var hit=board.Hit(point);if(!hit)return;
            if(hit.edge>=0){if(game.stage==Stage.Shift)StartCoroutine(ShiftTurn(hit.edge,rotation));return;}
            if(hit.tile>=0){if(game.stage==Stage.Move||game.CanDirectJunior){if(game.Path(game.pawns[0].position,hit.tile).Count>0&&(game.stage==Stage.Move||hit.tile==game.Goal(0)))StartCoroutine(MoveTurn(hit.tile));else Notify("Dorthin führt gerade kein freier Weg.");}else Notify("Schiebe zuerst eine Reihe über einen goldenen Pfeil.");}
        }
        void OnApplicationPause(bool value){appSuspended=value;if(value){if(board&&board.view)board.view.Cancel();Save();}}
        void OnApplicationFocus(bool value){if(!value&&board&&board.view)board.view.Cancel();}
        void OnApplicationQuit(){Save();}
        public void NewGame(Mode mode,int ai,int strength,int seed=0)
        {StopAllCoroutines();busy=false;paused=false;rotation=0;selected=mode;opponents=ai;difficulty=strength;game=Match.Create(mode,ai,strength,seed==0?Environment.TickCount:seed,junctions);PlayerPrefs.SetInt("mode",(int)mode);PlayerPrefs.SetInt("opponents",ai);PlayerPrefs.SetInt("difficulty",strength);PlayerPrefs.Save();menu=false;board.Setup(game);Save();ShowGame();if(!manualAiForProof)StartCoroutine(PresentNewMatch());}
        public void Continue(){if(game==null)return;StopAllCoroutines();menu=false;paused=false;busy=false;board.Setup(game);ShowGame();if(!manualAiForProof&&game.turn!=0&&game.stage!=Stage.Finished)StartCoroutine(Think());}
        void Clear(){if(screen){screen.gameObject.SetActive(false);Destroy(screen.gameObject);}screen=RectChild(root,"Screen",new Rect(0,0,1,1));}
        void ConfirmNew(){Modal("Neue Partie?","Die bisherige Partie wird durch eine neue ersetzt.","Neue Partie",()=>NewGame(selected,opponents,difficulty),"Zurück",()=>ShowSetup());}
        public void ShowGame()
        {
            menu=false;Clear();board.Resize(false);audioDirector.SetMenu(false);
            BuildGameHud();if(game.stage==Stage.Finished)ShowResult();
        }
        public void FocusTarget(){if(!CanInspectBoard)return;int cell=game.Goal(0);if(cell>=0)board.view.ShowTarget(board.Pos(cell));else Notify("Der gesuchte Schatz liegt auf der freien Karte.");}
        void SmallTile(RectTransform p,Tile t,Rect r)
        {
            var frame=RectChild(p,"Free card frame",r);var box=RectChild(frame,"Free card",new Rect(0,0,1,1));var fit=box.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=1;
            var texture=box.gameObject.AddComponent<RawImage>();texture.texture=Resources.Load<Texture2D>("Illustrated/Stone");texture.raycastTarget=false;
            Panel(box,new Rect(.28f,.28f,.44f,.44f),Art.Cream,false);
            if((t.exits&1)!=0)Panel(box,new Rect(.28f,.5f,.44f,.5f),Art.Cream,false);
            if((t.exits&2)!=0)Panel(box,new Rect(.5f,.28f,.5f,.44f),Art.Cream,false);
            if((t.exits&4)!=0)Panel(box,new Rect(.28f,0,.44f,.5f),Art.Cream,false);
            if((t.exits&8)!=0)Panel(box,new Rect(0,.28f,.5f,.44f),Art.Cream,false);
            if(t.treasure>=0)Icon(box,Art.Icon(game.mode,t.treasure),new Rect(.27f,.27f,.46f,.46f),Color.white,game.mode);
        }
        void ShowPause(){if(busy)return;paused=true;Modal("Partie pausiert","Dein Spielstand wird automatisch gespeichert.","Weiterspielen",()=>{paused=false;ShowGame();},"Hauptmenü",()=>{Save();ShowMenu();});}
        void ShowResult()
        {
            bool win=game.winners.Contains(0);string heading=game.winners.Length>1?"Unentschieden":win?"Du hast gewonnen!":"KI "+game.winners[0]+" gewinnt";
            var veil=Panel(screen,new Rect(0,0,1,1),new Color(0,.025f,.05f,.82f),false);
            var panel=Surface(veil,"Match result",new Rect(.25f,.13f,.50f,.74f),MenuSurface.Style.Panel);
            var border=panel.gameObject.AddComponent<Outline>();border.effectColor=Art.Gold;border.effectDistance=new Vector2(2,2);
            Label(panel,heading,new Rect(.06f,.81f,.88f,.13f),42,Art.Gold,true);
            Label(panel,"Spielstärke: "+new[]{"Leicht","Mittel","Schwer"}[game.difficulty],new Rect(.06f,.765f,.88f,.04f),18,Art.Cream);
            Icon(panel,7,new Rect(.32f,.50f,.36f,.28f),Color.white);
            Label(panel,game.mode==Mode.Junior?"Alle zwölf Schätze sind gefunden.":"Alle eigenen Schätze gefunden und zurück am Start.",new Rect(.07f,.42f,.86f,.08f),24,Art.Cream);
            Label(panel,"GEFUNDENE SCHÄTZE",new Rect(.07f,.35f,.86f,.04f),17,Art.Gold);
            float width=.86f/game.pawns.Length;
            for(int i=0;i<game.pawns.Length;i++){
                var pawn=game.pawns[i];bool winner=game.winners.Contains(i);
                var card=Panel(panel,new Rect(.07f+i*width,.19f,width-.012f,.14f),winner?new Color(.23f,.30f,.29f):new Color(.10f,.18f,.24f));
                Label(card,i==0?"DU":"KI "+i,new Rect(.04f,.59f,.92f,.30f),20,Color.Lerp(Art.Colors[pawn.color],Art.Cream,.4f));
                Label(card,pawn.found.ToString(),new Rect(.04f,.08f,.92f,.51f),36,winner?Art.Gold:Art.Cream,true);
            }
            Button(panel,"Neue Partie",new Rect(.07f,.055f,.415f,.09f),()=>NewGame(game.mode,game.pawns.Length-1,game.difficulty),Art.Gold,Art.Navy,25);
            Button(panel,"Hauptmenü",new Rect(.515f,.055f,.415f,.09f),ShowMenu,new Color(.14f,.24f,.28f),Art.Cream,24);
        }
        public void ShowRules()
        {
            if(busy)return;bool wasMenu=menu;paused=true;Mode m=menu?selected:game.mode;
            string text=m==Mode.Classic?"1  Drehe die freie Karte und schiebe sie bei einem goldenen Pfeil ein. Du musst zuerst schieben.\n\n2  Ziehe über verbundene Wege zu deinem aktuellen Schatz. Andere Figuren blockieren dich nicht. Du darfst stehen bleiben.\n\n3  Finde alle deine Schätze und kehre danach auf dein Startfeld zurück.\n\nDie letzte Verschiebung darf nicht direkt rückgängig gemacht werden. Herausgeschobene Figuren kommen auf der gegenüberliegenden Seite wieder herein.":"1  Alle suchen denselben offenliegenden Schatz.\n\n2  Schiebe eine Reihe und ziehe über verbundene Wege. Ist der Schatz schon erreichbar, darfst du in dieser Originalfassung direkt zu ihm ziehen.\n\n3  Wer den Schatz erreicht, erhält ihn. Danach wird das nächste gemeinsame Ziel aufgedeckt.\n\nNach zwölf Schätzen gewinnt, wer die meisten gefunden hat. Es gibt keine Rückkehr zum Start. Die letzte Verschiebung darf nicht direkt zurückgeschoben werden. Herausgeschobene Figuren kommen gegenüber wieder herein. Vor der Partie kannst du bis zu vier Kreuzungen wählen.";
            Modal(m==Mode.Classic?"So geht Klassik":"So geht Junior",text,"Verstanden",()=>{paused=false;if(wasMenu)ShowMenu();else ShowGame();});
        }
        void ShowCredits()
        {
            var veil=Panel(screen,new Rect(0,0,1,1),new Color(.005f,.012f,.026f,.76f),false);
            var panel=Surface(veil,"Project and credits",new Rect(.22f,.12f,.56f,.76f),MenuSurface.Style.Panel);
            panel.gameObject.AddComponent<MenuEntrance>();
            Label(panel,"Projekt & Urheber",new Rect(.07f,.84f,.86f,.10f),35,Parchment,true);
            Label(panel,Resources.Load<TextAsset>("Credits").text,new Rect(.08f,.22f,.84f,.59f),20,MutedInk,false,TextAnchor.UpperLeft);
            FolioButton(panel,"GitHub-Projekt",new Rect(.07f,.08f,.28f,.09f),()=>Application.OpenURL("https://github.com/DenkFrequenz/Labyrinth"),true,null,21);
            FolioButton(panel,"Fehler melden",new Rect(.36f,.08f,.28f,.09f),()=>Application.OpenURL("https://github.com/DenkFrequenz/Labyrinth/issues"),false,null,21);
            FolioButton(panel,"Zurück",new Rect(.65f,.08f,.28f,.09f),()=>Destroy(veil.gameObject),false,null,21);
        }
        RectTransform Modal(string heading,string message,string yes,Action yesAction,string no=null,Action noAction=null)
        {
            bool longText=message.Length>220;
            var veil=Panel(screen,new Rect(0,0,1,1),new Color(.005f,.012f,.026f,.76f),false);
            Rect bounds=longText?new Rect(.25f,.14f,.50f,.72f):new Rect(.29f,.30f,.42f,.40f);
            var panel=Surface(veil,"Dialog",bounds,MenuSurface.Style.Panel);panel.gameObject.AddComponent<MenuEntrance>();
            Label(panel,heading,new Rect(.08f,longText?.80f:.71f,.84f,.13f),longText?35:36,Parchment,true);
            Label(panel,message,new Rect(.09f,longText?.22f:.38f,.82f,longText?.55f:.24f),longText?22:23,MutedInk,false,longText?TextAnchor.UpperLeft:TextAnchor.MiddleCenter);
            FolioButton(panel,yes,new Rect(.09f,.10f,no==null?.82f:.39f,longText?.085f:.17f),yesAction,true,null,23);
            if(no!=null)FolioButton(panel,no,new Rect(.52f,.10f,.39f,longText?.085f:.17f),noAction,false,null,23);
            return veil;
        }
        public IEnumerator ShiftTurn(int edge,int turns)
        {
            busy=true;board.HideMarkers();int[] line=game.Line(edge);int entering=game.spare.id;var oldPos=new Dictionary<int,Vector3>();foreach(var pair in board.tiles)oldPos[pair.Key]=pair.Value.localPosition;
            Vector3 direction=board.Pos(line[1])-board.Pos(line[0]);oldPos[entering]=board.Pos(line[0])-direction;
            int exiting=game.board[line[game.size-1]].id;Vector3[] pawnStart=game.pawns.Select(p=>board.Pos(p.position)+Vector3.up*.11f).ToArray();bool[] wrapped=game.pawns.Select(p=>p.position==line[game.size-1]).ToArray();
            if(!game.Shift(edge,turns)){busy=false;ShowGame();yield break;}
            rotation=0;board.MakeTile(game.board[line[0]],game.mode,oldPos[entering],line[0]);Save();ShowGame();audioDirector.Play(GameCue.Slide);
            var targets=new Dictionary<int,Vector3>();for(int i=0;i<game.board.Length;i++)targets[game.board[i].id]=board.Pos(i);targets[exiting]=board.Pos(line[game.size-1])+direction;
            float start=Time.time;while(Time.time-start<.78f){float f=MotionEase((Time.time-start)/.78f);foreach(var pair in board.tiles)pair.Value.localPosition=Vector3.Lerp(oldPos[pair.Key],targets[pair.Key],f);for(int i=0;i<board.wizards.Length;i++){Vector3 end=board.Pos(game.pawns[i].position)+Vector3.up*.11f;board.wizards[i].localPosition=wrapped[i]?pawnStart[i]+direction*f:Vector3.Lerp(pawnStart[i],end,f);}yield return null;}
            audioDirector.Play(GameCue.Place);
            for(int i=0;i<wrapped.Length;i++)if(wrapped[i]){
                Vector3 a=pawnStart[i]+direction,b=board.Pos(game.pawns[i].position)+Vector3.up*.11f;
                Vector3 side=Vector3.Cross(Vector3.up,direction);if(Vector3.Dot(a,side)<0)side=-side;
                float margin=board.size*.5f+.65f;
                Vector3 c=a+side*(margin-Vector3.Dot(a,side)),d=b-direction+side*(margin-Vector3.Dot(b-direction,side));
                var route=RoundRoute(new List<Vector3>{a,c,d,b-direction,b});
                yield return SlideFigure(board.wizards[i],route,1.12f,false);
            }
            foreach(var w in board.wizards)w.localScale=Vector3.one*.75f;board.Refresh(game);busy=false;ShowGame();
        }
        public IEnumerator MoveTurn(int to)
        {
            int who=game.turn;var path=game.Path(game.pawns[who].position,to);if(path.Count==0)yield break;
            busy=true;board.HideMarkers();int prior=game.pawns[who].found,oldTarget=game.Target(who);if(!game.Move(to)){busy=false;yield break;}Save();
            if(path.Count>1){audioDirector.Play(GameCue.Pawn);var route=RoundRoute(path.Select(cell=>board.Pos(cell)+Vector3.up*.085f).ToList());yield return SlideFigure(board.wizards[who],route,Mathf.Clamp((path.Count-1)*.44f,.48f,8f),true);audioDirector.Play(GameCue.Pawn);}
            bool collected=game.pawns[who].found>prior;
            if(collected){audioDirector.Play(GameCue.Collect);yield return board.Collect(game.mode,oldTarget,to);}
            board.Refresh(game);
            if(collected&&!manualAiForProof&&game.stage!=Stage.Finished&&(who==0||game.mode==Mode.Junior)){ShowGame();yield return DealTarget(false);}
            busy=false;ShowGame();if(collected)Notify(who==0?"Schatz gefunden!":"KI "+who+" hat einen Schatz gefunden.");
            if(!manualAiForProof&&game.stage!=Stage.Finished&&game.turn!=0)StartCoroutine(Think());
        }
        IEnumerator Think()
        {
            busy=true;ShowGame();yield return new WaitForSeconds(.65f);while(paused||appSuspended||menu)yield return null;
            int to;
            if(game.stage==Stage.Move){var reach=game.Reachable(game.pawns[game.turn].position);int goal=game.Goal(game.turn);to=reach.Contains(goal)?goal:reach.OrderBy(p=>goal<0?0:Math.Abs(p%game.size-goal%game.size)+Math.Abs(p/game.size-goal/game.size)).First();}
            else
            {
                var copy=game.Copy();var task=Task.Run(()=>Opponent.Choose(copy));while(!task.IsCompleted)yield return null;
                if(task.IsFaulted){busy=false;Notify("Der KI-Zug konnte nicht berechnet werden. Bitte die Partie fortsetzen.");yield break;}
                var decision=task.Result;to=decision.to;while(paused||appSuspended||menu)yield return null;
                if(decision.edge>=0)yield return ShiftTurn(decision.edge,decision.rotation);
            }
            busy=true;yield return new WaitForSeconds(.25f);while(paused||appSuspended||menu)yield return null;yield return MoveTurn(to);
        }
        void Notify(string message){if(toast)Destroy(toast.gameObject);toast=Label(screen,message,new Rect(.14f,.85f,.52f,.045f),25,Art.Mint);toastUntil=Time.unscaledTime+3;}
        public void Save()
        {
            if(game==null)return;try{
                string json=JsonUtility.ToJson(game);var saved=new SavedMatch{payload=json,sha=Hash(json)};Directory.CreateDirectory(Application.persistentDataPath);string tmp=SavePath+".tmp";
                byte[] bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(saved));using(var file=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){file.Write(bytes,0,bytes.Length);file.Flush(true);}
                if(File.Exists(SavePath))File.Replace(tmp,SavePath,SavePath+".bak");else File.Move(tmp,SavePath);
            }catch(Exception e){Debug.LogError("Save failed: "+e.Message);if(screen)Notify("Spielstand konnte nicht gespeichert werden.");}
        }
        public void Load()
        {
            foreach(string path in new[]{SavePath,SavePath+".bak"})try{if(!File.Exists(path))continue;var saved=JsonUtility.FromJson<SavedMatch>(File.ReadAllText(path));if(Hash(saved.payload)!=saved.sha)continue;var g=JsonUtility.FromJson<Match>(saved.payload);g.Validate();game=g;return;}catch(Exception e){Debug.LogWarning("Save recovery: "+e.Message);}
        }
        static string Hash(string s){using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(s)));}
        RectTransform RectChild(Transform parent,string name,Rect r){var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();t.SetParent(parent,false);t.anchorMin=new Vector2(r.x,r.y);t.anchorMax=new Vector2(r.xMax,r.yMax);t.offsetMin=t.offsetMax=Vector2.zero;return t;}
        RectTransform Panel(Transform parent,Rect r,Color color,bool curve=true){var p=RectChild(parent,"Panel",r);var image=p.gameObject.AddComponent<Image>();image.color=color;if(curve){image.sprite=rounded;image.type=Image.Type.Sliced;}return p;}
        Text Label(Transform parent,string value,Rect r,int size,Color color,bool serif=false,TextAnchor align=TextAnchor.MiddleCenter)
        {var t=RectChild(parent,value,r).gameObject.AddComponent<Text>();t.text=value;t.font=serif?title:body;t.fontSize=size;t.color=color;t.alignment=align;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;t.resizeTextForBestFit=true;t.resizeTextMinSize=Math.Max(12,Mathf.FloorToInt(size*.75f));t.resizeTextMaxSize=size;return t;}
        Button Button(Transform parent,string value,Rect r,Action action,Color background,Color foreground,int size=28)
        {var p=Panel(parent,r,background);p.name="Button "+value;var b=p.gameObject.AddComponent<Button>();b.targetGraphic=p.GetComponent<Image>();var colors=b.colors;colors.pressedColor=new Color(.65f,.73f,.78f);colors.highlightedColor=Color.white;colors.fadeDuration=.08f;b.colors=colors;b.onClick.AddListener(()=>{audioDirector.Play(GameCue.Ui);action();});var label=Label(p,value,new Rect(.025f,.04f,.95f,.92f),size,foreground);label.resizeTextForBestFit=true;label.resizeTextMinSize=Math.Min(16,size);label.resizeTextMaxSize=size;return b;}
        RawImage Icon(Transform parent,int id,Rect rect,Color color,Mode? mode=null){Mode style=mode??(game!=null?game.mode:selected);var frame=RectChild(parent,"Icon frame "+id,rect);var img=RectChild(frame,"Icon "+id,new Rect(0,0,1,1)).gameObject.AddComponent<RawImage>();var fit=img.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=1;img.texture=Illustration.Atlas(style);img.uvRect=Illustration.IconRect(id,style);img.color=Color.white;img.raycastTarget=false;return img;}
        static Sprite RoundSprite(){int n=64;var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);var colors=new Color[n*n];for(int y=0;y<n;y++)for(int x=0;x<n;x++){float dx=Mathf.Max(14-x,x-(n-15)),dy=Mathf.Max(14-y,y-(n-15));float d=Mathf.Sqrt(Mathf.Max(0,dx)*Mathf.Max(0,dx)+Mathf.Max(0,dy)*Mathf.Max(0,dy));colors[y*n+x]=new Color(1,1,1,Mathf.Clamp01(14.5f-d));}tex.SetPixels(colors);tex.Apply();return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));}
    }
}
