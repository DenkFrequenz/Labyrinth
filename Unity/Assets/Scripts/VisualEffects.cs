using UnityEngine;
namespace Labyrinth {
public static class VisualEffects {
 static Material spark;
 public static Material SparkMaterial(){if(spark)return spark;var tex=new Texture2D(32,32,TextureFormat.RGBA32,false);var colors=new Color[1024];for(int y=0;y<32;y++)for(int x=0;x<32;x++){float dx=(x-15.5f)/15.5f,dy=(y-15.5f)/15.5f,r=Mathf.Sqrt(dx*dx+dy*dy);float rays=Mathf.Max(Mathf.Exp(-Mathf.Abs(dx)*22-Mathf.Abs(dy)*3),Mathf.Exp(-Mathf.Abs(dy)*22-Mathf.Abs(dx)*3));colors[y*32+x]=new Color(1,.82f,.30f,Mathf.Clamp01((1-r)*.4f+rays*.6f));}tex.SetPixels(colors);tex.Apply();spark=new Material(Resources.Load<Material>("IconSurface"));spark.mainTexture=tex;spark.color=Color.white;return spark;}
}}
