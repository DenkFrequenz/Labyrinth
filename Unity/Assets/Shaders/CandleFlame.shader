Shader "Labyrinth/CandleFlame" {
 Properties { _Phase("Phase",Float)=0 }
 SubShader {
  Tags { "Queue"="Transparent+10" "RenderType"="Transparent" }
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off
  Cull Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Input { float4 vertex:POSITION;float2 uv:TEXCOORD0; };
   struct Output { float4 vertex:SV_POSITION;float2 uv:TEXCOORD0; };
   float _Phase;
   Output vert(Input v){Output o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
   half4 frag(Output i):SV_Target {
    float t=_Time.y+_Phase;
    float y=saturate((i.uv.y-.07)/.86);
    float sway=(sin(t*3.4+y*4)*.027+sin(t*6.7-y*3)*.011)*y*y;
    float x=i.uv.x-.5-sway;
    float width=.25*pow(max(0,sin(y*3.141593)),.72)*(1-.56*y);
    width*=1+sin(t*5.2-y*6)*.035;
    float body=1-smoothstep(width*.66,width+.015,abs(x));
    float height=smoothstep(.01,.13,y)*(1-smoothstep(.91,1,y));
    body*=height;
    float core=1-smoothstep(.018,width*.65+.019,abs(x));
    core*=1-smoothstep(.35,.82,y);
    float halo=exp(-x*x*54-pow((y-.39)*2,2)*1.8)*.10;
    halo*=smoothstep(0,.15,i.uv.y)*(1-smoothstep(.88,1,i.uv.y));
    half3 orange=half3(1,.24,.018),gold=half3(1,.79,.19),white=half3(1,.98,.79);
    half3 color=lerp(orange,gold,saturate(body*.95));color=lerp(color,white,core*.93);
    float blue=(1-smoothstep(.06,.17,y))*(1-smoothstep(.025,.055,abs(x)));
    color=lerp(color,half3(.24,.47,1),blue*.7);
    return half4(color,saturate(body*.97+halo));
   }
   ENDCG
  }
 }
}
