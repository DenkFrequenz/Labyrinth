using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Labyrinth {
public sealed partial class MazeApp {
 static float MotionEase(float t){t=Mathf.Clamp01(t);return t*t*t*(t*(t*6-15)+10);}
 static List<Vector3> RoundRoute(List<Vector3> source){
  if(source.Count<3)return source;var route=new List<Vector3>{source[0]};
  for(int i=1;i<source.Count-1;i++){
   Vector3 p=source[i],incoming=(p-source[i-1]).normalized,outgoing=(source[i+1]-p).normalized;
   if(Vector3.Dot(incoming,outgoing)>.999f){route.Add(p);continue;}
   float radius=Mathf.Min(.13f,Vector3.Distance(p,source[i-1])*.25f,Vector3.Distance(p,source[i+1])*.25f);
   Vector3 a=p-incoming*radius,b=p+outgoing*radius;route.Add(a);
   for(int k=1;k<=8;k++){float t=k/8f;route.Add((1-t)*(1-t)*a+2*(1-t)*t*p+t*t*b);}
  }
  route.Add(source[source.Count-1]);return route;
 }
 IEnumerator SlideFigure(Transform figure,List<Vector3> route,float duration,bool turn){
  var movement=figure.GetComponent<MiniatureMotion>();if(movement)movement.walking=true;
  var distances=new float[route.Count];for(int i=1;i<route.Count;i++)distances[i]=distances[i-1]+Vector3.Distance(route[i-1],route[i]);
  float total=distances[distances.Length-1],began=Time.time;
  while(Time.time-began<duration){
   float t=(Time.time-began)/duration,distance=MotionEase(t)*total;int i=1;while(i<distances.Length-1&&distances[i]<distance)i++;
   float local=Mathf.InverseLerp(distances[i-1],distances[i],distance);Vector3 point=Vector3.Lerp(route[i-1],route[i],local);
   if(turn){Vector3 direction=route[i]-route[i-1];direction.y=0;if(direction.sqrMagnitude>.0001f)figure.localRotation=Quaternion.RotateTowards(figure.localRotation,Quaternion.LookRotation(-direction),Time.deltaTime*420);}
   figure.localPosition=point;yield return null;
  }
  figure.localPosition=route[route.Count-1];
  if(movement)movement.walking=false;
 }
}
}
