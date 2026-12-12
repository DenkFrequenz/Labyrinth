using System;
using UnityEngine;

namespace Labyrinth {
public enum GameCue { Ui, Rotate, Slide, Place, Pawn, Collect }
public sealed class GameAudio:MonoBehaviour {
 AudioSource effects,scoreA,scoreB;bool inMenu=true,suspended;float musicLevel,effectsLevel,crossfade;
 public float MusicVolume {get=>musicLevel;set{musicLevel=Mathf.Clamp01(value);PlayerPrefs.SetFloat("musicVolume",musicLevel);}}
 public float EffectsVolume {get=>effectsLevel;set{effectsLevel=Mathf.Clamp01(value);PlayerPrefs.SetFloat("effectsVolume",effectsLevel);}}
 public bool HasMusic=>scoreA&&scoreA.clip;
 void Awake(){
  bool wasMuted=PlayerPrefs.GetInt("sound",1)==0;musicLevel=PlayerPrefs.GetFloat("musicVolume",wasMuted?0:.45f);effectsLevel=PlayerPrefs.GetFloat("effectsVolume",wasMuted?0:.55f);
  effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;
  scoreA=MakeScore();scoreB=MakeScore();var clip=Resources.Load<AudioClip>("Audio/Score");scoreA.clip=scoreB.clip=clip;if(clip)scoreA.Play();
 }
 AudioSource MakeScore(){var s=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.loop=false;s.volume=0;return s;}
 public void SetMenu(bool value){inMenu=value;}
 void OnApplicationPause(bool value){suspended=value;if(value){scoreA.Pause();scoreB.Pause();PlayerPrefs.Save();}else{scoreA.UnPause();scoreB.UnPause();}}
 void Update(){
  if(suspended||!scoreA.clip)return;
  float target=musicLevel*(inMenu?.70f:.55f);
  const float overlap=5f;
  if(scoreA.time>=scoreA.clip.length-overlap&&!scoreB.isPlaying){scoreB.time=0;scoreB.Play();crossfade=0;}
  if(scoreB.isPlaying){crossfade=Mathf.Clamp01(crossfade+Time.unscaledDeltaTime/overlap);scoreA.volume=target*Mathf.Cos(crossfade*Mathf.PI*.5f);scoreB.volume=target*Mathf.Sin(crossfade*Mathf.PI*.5f);if(crossfade>=1){scoreA.Stop();var old=scoreA;scoreA=scoreB;scoreB=old;crossfade=0;}}
  else scoreA.volume=Mathf.Lerp(scoreA.volume,target,1-Mathf.Exp(-Time.unscaledDeltaTime*3));
 }
 int variant;
 public void Play(GameCue cue){
  if(effectsLevel<=0||suspended)return;
  string[] names;float gain;
  switch(cue){
   case GameCue.Rotate:names=new[]{"card-slide-2","card-slide-3"};gain=.38f;break;
   case GameCue.Slide:names=new[]{"card-shove-1","card-shove-3"};gain=.60f;break;
   case GameCue.Place:names=new[]{"card-place-2","card-place-4"};gain=.46f;break;
   case GameCue.Pawn:names=new[]{"chip-lay-1","chip-lay-2","chip-lay-3"};gain=.25f;break;
   case GameCue.Collect:names=new[]{"chips-handle-1","chips-handle-2"};gain=.35f;break;
   default:names=new[]{"card-place-1","card-place-3"};gain=.25f;break;
  }
  var clip=Resources.Load<AudioClip>("Audio/Tabletop/"+names[variant++%names.Length]);if(clip)effects.PlayOneShot(clip,effectsLevel*gain);
 }
}
}
