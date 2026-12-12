using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Labyrinth {
public sealed class BoardHit:MonoBehaviour {public int tile=-1,edge=-1;}
public sealed class MazeBoard:MonoBehaviour {
 public Camera cameraView;
 public BoardCameraRig view;
 public readonly Dictionary<int,Transform> tiles=new Dictionary<int,Transform>();
 public Transform[] wizards;
 readonly List<GameObject> arrows=new List<GameObject>(),marks=new List<GameObject>();
 Transform contents;public int size;
 public Vector3 Pos(int cell)=>new Vector3(cell%size-(size-1)*.5f,0,(size-1)*.5f-cell/size);
 public void Setup(Match match){
  size=match.size;if(contents)Destroy(contents.gameObject);contents=new GameObject("Enchanted tabletop").transform;contents.SetParent(transform,false);tiles.Clear();arrows.Clear();marks.Clear();
  if(!cameraView){var backdrop=new GameObject("Background Camera").AddComponent<Camera>();backdrop.depth=-10;backdrop.clearFlags=CameraClearFlags.SolidColor;backdrop.backgroundColor=Art.Navy;backdrop.cullingMask=0;cameraView=new GameObject("Game Camera").AddComponent<Camera>();cameraView.gameObject.AddComponent<AudioListener>();cameraView.clearFlags=CameraClearFlags.SolidColor;cameraView.backgroundColor=new Color(.045f,.06f,.11f);cameraView.orthographic=true;cameraView.nearClipPlane=.1f;cameraView.farClipPlane=200;}
  cameraView.orthographic=false;cameraView.fieldOfView=35;
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.68f,.75f,.89f);RenderSettings.ambientEquatorColor=new Color(.40f,.43f,.53f);RenderSettings.ambientGroundColor=new Color(.22f,.16f,.1f);
  var sun=new GameObject("Warm window light").AddComponent<Light>();sun.transform.SetParent(contents,false);sun.type=LightType.Directional;sun.transform.localRotation=Quaternion.Euler(52,-38,0);sun.color=new Color(1,.91f,.76f);sun.intensity=1.05f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.6f;sun.shadowBias=.02f;sun.shadowNormalBias=.1f;
  TableEnvironment.Build(contents,size,match.mode);
  if(!view){view=gameObject.AddComponent<BoardCameraRig>();view.Initialize(this);}else view.ResetView(true);
  for(int i=0;i<match.board.Length;i++)MakeTile(match.board[i],match.mode,Pos(i),i);MakeTile(match.spare,match.mode,new Vector3(50,0,0),-1);
  wizards=new Transform[match.pawns.Length];for(int i=0;i<wizards.Length;i++){wizards[i]=Miniatures.Create(contents,Art.Colors[match.pawns[i].color],match.pawns[i].color);wizards[i].localScale=Vector3.one*.75f;}
  for(int e=0;e<match.EdgeCount;e++){int[] line=match.Line(e);Vector3 d=Pos(line[1])-Pos(line[0]);var a=new GameObject("Insert "+e);a.transform.SetParent(contents,false);a.transform.localPosition=Pos(line[0])-d*.95f+Vector3.up*.03f;a.transform.localRotation=Quaternion.LookRotation(d);var v=new List<Vector3>{new Vector3(-.14f,0,-.18f),new Vector3(0,0,.16f),new Vector3(.14f,0,-.18f)};Illustration.Mesh(a.transform,"Brass arrow",v,new List<int>{0,1,2},null,Art.Mat(Art.Gold,.4f));var box=a.AddComponent<BoxCollider>();box.size=new Vector3(.66f,.2f,.66f);a.AddComponent<BoardHit>().edge=e;arrows.Add(a);}
  Refresh(match);Resize(false);
 }
 public Transform MakeTile(Tile t,Mode mode,Vector3 position,int cell){
  if(tiles.TryGetValue(t.id,out var old))Destroy(old.gameObject);var root=new GameObject("Illustrated card "+t.id).transform;root.SetParent(contents,false);root.localPosition=position;tiles[t.id]=root;
  RoundedCard(root,Illustration.Texture("Stone",mode==Mode.Junior?new Color(.8f,.97f,.92f):new Color(1,.95f,.78f)));
  var collider=root.gameObject.AddComponent<BoxCollider>();collider.center=Vector3.up*.03f;collider.size=new Vector3(.984f,.07f,.984f);root.gameObject.AddComponent<BoardHit>().tile=cell;
  Corridor(root,t.exits,.25f,.064f,Art.Mat(new Color(.40f,.25f,.09f)));Corridor(root,t.exits,.23f,.066f,Art.Mat(new Color(.91f,.81f,.58f)));Corridor(root,t.exits,.207f,.068f,Art.Mat(new Color(1,.97f,.83f))).name="Walkway";
  foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1}){var gem=Art.Shape(root,PrimitiveType.Cube,new Vector3(x*.355f,.07f,z*.355f),new Vector3(.085f,.012f,.085f),Art.Mat(new Color(.015f,.22f,.45f),.2f),"Blue mosaic");gem.transform.localRotation=Quaternion.Euler(0,45,0);}
  if(t.treasure>=0)Illustration.Icon(root,Art.Icon(mode,t.treasure),new Vector3(0,.078f,0),.58f,mode).AddComponent<TreasureMotion>();
  if(cell==0||cell==size-1||cell==size*(size-1)||cell==size*size-1){int color=cell==0?0:cell==size-1?1:cell==size*size-1?2:3;Art.Shape(root,PrimitiveType.Cylinder,new Vector3(0,.074f,0),new Vector3(.34f,.004f,.34f),Art.Mat(Art.Colors[color]),"Home");}return root;
 }
 static GameObject Corridor(Transform root,int exits,float w,float y,Material mat){var v=new List<Vector3>();var tr=new List<int>();Action<float,float,float,float> rect=(x0,z0,x1,z1)=>{int i=v.Count;v.AddRange(new[]{new Vector3(x0,y,z0),new Vector3(x0,y,z1),new Vector3(x1,y,z1),new Vector3(x1,y,z0)});tr.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});};rect(-w,-w,w,w);if((exits&1)!=0)rect(-w,w,w,.492f);if((exits&2)!=0)rect(w,-w,.492f,w);if((exits&4)!=0)rect(-w,-.492f,w,-w);if((exits&8)!=0)rect(-.492f,-w,-w,w);return Illustration.Mesh(root,"Ivory path",v,tr,null,mat);}
 static void RoundedCard(Transform root,Material mat){
  var rim=new List<Vector3>();for(int c=0;c<4;c++){float a=c*Mathf.PI*.5f;Vector3 center=new Vector3(c==0||c==3?.407f:-.407f,0,c<2?.407f:-.407f);for(int j=0;j<=6;j++){float b=a+j*Mathf.PI/12;rim.Add(center+new Vector3(Mathf.Cos(b)*.085f,0,Mathf.Sin(b)*.085f));}}
  var v=new List<Vector3>{Vector3.up*.063f};var uv=new List<Vector2>{Vector2.one*.5f};var tri=new List<int>();for(int i=0;i<rim.Count;i++){v.Add(rim[i]+Vector3.up*.063f);uv.Add(new Vector2(rim[i].x+.5f,rim[i].z+.5f));tri.AddRange(new[]{0,(i+1)%rim.Count+1,i+1});}Illustration.Mesh(root,"Rounded illustrated face",v,tri,uv,mat);
  v=new List<Vector3>();tri=new List<int>();for(int i=0;i<rim.Count;i++){int j=(i+1)%rim.Count,k=v.Count;v.AddRange(new[]{rim[i],rim[j],rim[i]+Vector3.up*.061f,rim[j]+Vector3.up*.061f});tri.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});}Illustration.Mesh(root,"Card thickness",v,tri,null,Art.Mat(new Color(.56f,.37f,.17f)));
 }
 public void Resize(bool menu){
  view.Viewport(menu);
 }
 public void SetTreasureHighlights(bool active){if(active)return;foreach(var motion in contents.GetComponentsInChildren<TreasureMotion>())motion.Highlight(false);foreach(var pawn in wizards)pawn.GetComponent<PawnHighlight>().SetHighlighted(false);}
 void PathTint(Transform tile,bool reachable){var path=tile.Find("Walkway");if(!path)return;var block=new MaterialPropertyBlock();block.SetColor("_Color",reachable?new Color(.43f,1,.70f):new Color(1,.97f,.83f));path.GetComponent<Renderer>().SetPropertyBlock(block);}
 public void Refresh(Match match){
  for(int i=0;i<match.board.Length;i++){var t=tiles[match.board[i].id];t.localPosition=Pos(i);PathTint(t,false);foreach(var h in t.GetComponentsInChildren<BoardHit>())h.tile=i;}tiles[match.spare.id].localPosition=new Vector3(50,0,0);
  int goal=match.Target(0);foreach(var tile in match.board){var motion=tiles[tile.id].GetComponentInChildren<TreasureMotion>();if(motion)motion.Highlight(goal>=0&&tile.treasure==goal&&match.stage!=Stage.Finished);}var spareMotion=tiles[match.spare.id].GetComponentInChildren<TreasureMotion>();if(spareMotion)spareMotion.Highlight(false);
  for(int i=0;i<wizards.Length;i++){wizards[i].localPosition=Pos(match.pawns[i].position)+Vector3.up*.085f;wizards[i].GetComponent<PawnHighlight>().SetHighlighted(match.stage!=Stage.Finished&&i==match.turn);}
  foreach(var m in marks)Destroy(m);marks.Clear();bool human=match.turn==0&&match.stage!=Stage.Finished;for(int e=0;e<arrows.Count;e++)arrows[e].SetActive(human&&match.stage==Stage.Shift&&e!=match.forbidden);
  if(human&&(match.stage==Stage.Move||match.CanDirectJunior)){var reachable=match.stage==Stage.Move?match.Reachable(match.pawns[0].position):new List<int>{match.Goal(0)};foreach(int i in reachable)PathTint(tiles[match.board[i].id],true);}
 }
 public void Celebrate(int cell){var g=new GameObject("Treasure sparkles");g.transform.SetParent(contents,false);g.transform.localPosition=Pos(cell)+Vector3.up*.3f;var ps=g.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.duration=1.1f;main.loop=false;main.startLifetime=.9f;main.startSpeed=1.1f;main.startSize=.055f;main.startColor=Art.Gold;main.gravityModifier=.3f;var em=ps.emission;em.rateOverTime=0;em.SetBursts(new[]{new ParticleSystem.Burst(0,42)});var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.18f;ps.GetComponent<ParticleSystemRenderer>().material=VisualEffects.SparkMaterial();ps.Play();Destroy(g,2);}
 public System.Collections.IEnumerator Collect(Mode mode,int target,int cell){
  var glow=new GameObject("Collected treasure light").AddComponent<Light>();glow.transform.SetParent(contents,false);glow.transform.localPosition=Pos(cell)+Vector3.up*.55f;glow.type=LightType.Point;glow.color=new Color(1,.75f,.30f);glow.range=1.8f;glow.shadows=LightShadows.None;
  float began=Time.time;while(Time.time-began<.62f){float f=(Time.time-began)/.62f;glow.intensity=Mathf.Sin(f*Mathf.PI)*1.6f;yield return null;}Destroy(glow.gameObject);
 }
 public void HideMarkers(){foreach(var a in arrows)a.SetActive(false);foreach(var m in marks)m.SetActive(false);foreach(var t in tiles.Values)PathTint(t,false);}
 public BoardHit Hit(Vector2 point){if(Physics.Raycast(cameraView.ScreenPointToRay(point),out var hit,100))return hit.collider.GetComponent<BoardHit>();return null;}
}}
