using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Labyrinth {
// Camera gestures never commit a move. A board action is dispatched only on a clean tap release.
public sealed class BoardCameraRig : MonoBehaviour {
 public MazeBoard board;
 public float Yaw { get; private set; } = 6;
 public float Pitch { get; private set; } = 48;
 public float Zoom { get; private set; } = 1;
 public Vector3 Focus { get; private set; }
 public bool Dragging { get; private set; }
 float yaw=6,pitch=48,zoom=1,fit=16;
 Vector3 focus;
 Vector2 down,last,centroid;
 float span,angle;
 int finger=-1;
 bool held,multi,wasTouch,menuView;
 public int AcceptedTaps { get; private set; }
 public int CompletedDrags { get; private set; }
 public void Initialize(MazeBoard value) {board=value;Input.simulateMouseWithTouches=false;ResetView(true);}
 public void Viewport(bool menu) {menuView=menu;board.cameraView.rect=menu?new Rect(0,0,1,1):new Rect(.225f,.065f,.775f,.84f);if(menu){yaw=-18;pitch=51;zoom=.88f;focus=new Vector3(-.6f,0,-.8f);}Fit();Apply(true);}
 public void ResetView(bool immediate=false) {yaw=6;pitch=48;zoom=1;focus=new Vector3(0,0,-.35f);Cancel();if(immediate){Yaw=yaw;Pitch=pitch;Zoom=zoom;Focus=focus;}Fit();Apply(immediate);}
 public void Orbit(Vector2 pixels) {
  // Move the visible front of the board with the finger, rather than orbiting
  // the camera in the finger's direction (which makes the board move backwards).
  yaw-=pixels.x*180f/Mathf.Max(300,board.cameraView.pixelWidth);
  pitch=Mathf.Clamp(pitch-pixels.y*110f/Mathf.Max(300,board.cameraView.pixelHeight),25,78);
 }
 public void Pinch(float ratio,Vector2 pan,float twist=0) {
  if(ratio>0)zoom=Mathf.Clamp(zoom/ratio,.50f,1.35f);
  yaw-=twist;
  // Panning follows the screen axes of the rendered view at every orbit angle.
  Vector3 right=Vector3.ProjectOnPlane(board.cameraView.transform.right,Vector3.up).normalized;
  Vector3 forward=Vector3.ProjectOnPlane(board.cameraView.transform.forward,Vector3.up).normalized;
  focus-=(right*pan.x+forward*pan.y)*(board.size*zoom/Mathf.Max(300,board.cameraView.pixelHeight));
  float limit=board.size*.45f;focus.x=Mathf.Clamp(focus.x,-limit,limit);focus.z=Mathf.Clamp(focus.z,-limit,limit);
 }
 public void ShowTarget(Vector3 position) {focus=position;focus.y=0;zoom=.66f;}
 bool HitArea(Vector2 p,int id) => board.cameraView.pixelRect.Contains(p) && !(EventSystem.current && EventSystem.current.IsPointerOverGameObject(id));
 public void Cancel() {held=false;multi=false;Dragging=false;finger=-1;}
 void Update() {
  var app=MazeApp.Instance;if(!board||!app||!app.CanInspectBoard){Cancel();return;}
  if(Input.touchCount>0){wasTouch=true;
   if(Input.touchCount>=2){var a=Input.GetTouch(0);var b=Input.GetTouch(1);var center=(a.position+b.position)*.5f;float distance=Vector2.Distance(a.position,b.position);float degrees=Mathf.Atan2(b.position.y-a.position.y,b.position.x-a.position.x)*Mathf.Rad2Deg;
    if(!multi){if(!(held||HitArea(a.position,a.fingerId))||!HitArea(b.position,b.fingerId)){Cancel();return;}multi=true;held=true;Dragging=true;}
    else Pinch(distance/Mathf.Max(1,span),center-centroid,Mathf.DeltaAngle(angle,degrees));
    centroid=center;span=distance;angle=degrees;return;
   }
   var t=Input.GetTouch(0);if(multi)return;
   if(t.phase==TouchPhase.Began){held=HitArea(t.position,t.fingerId);finger=t.fingerId;down=last=t.position;Dragging=false;}
   if(!held||t.fingerId!=finger)return;
   if(t.phase==TouchPhase.Canceled){Cancel();return;}
   if(t.phase==TouchPhase.Ended){Release(t.position);return;}
   Move(t.position);return;
  }
  if(wasTouch){if(Dragging)CompletedDrags++;Cancel();wasTouch=false;return;}
  Vector2 mouse=Input.mousePosition;
  if(Input.GetMouseButtonDown(0)){held=HitArea(mouse,-1);down=last=mouse;Dragging=false;}
  if(held&&Input.GetMouseButton(0))Move(mouse);
  if(held&&Input.GetMouseButtonUp(0))Release(mouse);
  if(HitArea(mouse,-1)&&Mathf.Abs(Input.mouseScrollDelta.y)>.001f)Pinch(Mathf.Exp(Input.mouseScrollDelta.y*.12f),Vector2.zero);
 }
 void Move(Vector2 p){float threshold=Mathf.Max(10,Screen.dpi>0?Screen.dpi*.045f:12);if(Vector2.Distance(down,p)>threshold)Dragging=true;if(Dragging)Orbit(p-last);last=p;}
 void Release(Vector2 p){if(Vector2.Distance(down,p)>Mathf.Max(10,Screen.dpi>0?Screen.dpi*.045f:12))Dragging=true;bool tap=!Dragging&&!multi; if(Dragging)CompletedDrags++;Cancel();if(tap&&board.cameraView.pixelRect.Contains(p)){AcceptedTaps++;MazeApp.Instance.BoardTap(p);}}
 void Fit(){if(!board||!board.cameraView)return;float extent=board.size*.5f+.85f;float vertical=Mathf.Tan(board.cameraView.fieldOfView*Mathf.Deg2Rad*.5f);float horizontal=vertical*Mathf.Max(.5f,board.cameraView.aspect);fit=(Mathf.Max((extent*1.35f)/horizontal,(extent*1.05f)/vertical)+extent*.65f)*.88f;}
 void LateUpdate(){if(board&&board.cameraView)Apply(false);}
 void Apply(bool snap){if(!board||!board.cameraView)return;float k=snap?1:1-Mathf.Exp(-Time.unscaledDeltaTime*13);float wantedYaw=yaw+(menuView?Mathf.Sin(Time.unscaledTime*.095f)*2.1f:0);Yaw=Mathf.Lerp(Yaw,wantedYaw,k);Pitch=Mathf.Lerp(Pitch,pitch,k);Zoom=Mathf.Lerp(Zoom,zoom,k);Focus=Vector3.Lerp(Focus,focus,k);float y=Yaw*Mathf.Deg2Rad,p=Pitch*Mathf.Deg2Rad;Vector3 dir=new Vector3(Mathf.Sin(y)*Mathf.Cos(p),Mathf.Sin(p),-Mathf.Cos(y)*Mathf.Cos(p));board.cameraView.transform.position=Focus+dir*fit*Zoom;board.cameraView.transform.LookAt(Focus);}
}
}
