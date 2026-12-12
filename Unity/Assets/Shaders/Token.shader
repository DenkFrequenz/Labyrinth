Shader "Labyrinth/Token"
{
    Properties { _MainTex ("Symbol", 2D) = "white" {} _Color ("Color", Color) = (1,1,1,1) _Highlight ("Highlight", Range(0,1)) = 0 _Region ("Atlas region",Vector)=(0,0,1,1) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct Output { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
            sampler2D _MainTex; fixed4 _Color; half _Highlight;float4 _Region;
            Output vert(Input v) { Output o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; return o; }
            half nearby(float2 uv){float2 inside=step(_Region.xy,uv)*step(uv,_Region.xy+_Region.zw);return tex2D(_MainTex,uv).a*inside.x*inside.y;}
            fixed4 frag(Output i) : SV_Target {
                fixed4 c=tex2D(_MainTex,i.uv)*_Color;
                if(_Highlight>.001){
                    float2 r=_Region.zw*.05;
                    half halo=(nearby(i.uv+float2(r.x,0))+nearby(i.uv-float2(r.x,0))+nearby(i.uv+float2(0,r.y))+nearby(i.uv-float2(0,r.y))
                        +nearby(i.uv+r*.707)+nearby(i.uv-r*.707)+nearby(i.uv+float2(r.x,-r.y)*.707)+nearby(i.uv+float2(-r.x,r.y)*.707))*.125;
                    half glow=saturate(halo*_Highlight*1.65)*(1-c.a);
                    half alpha=c.a+glow;
                    half3 lit=lerp(c.rgb,saturate(c.rgb*1.25+half3(.04,.065,.03)),_Highlight*.65);
                    c.rgb=(lit*c.a+half3(.38,1,.76)*glow)/max(.001,alpha);c.a=alpha;
                }
                return c;
            }
            ENDCG
        }
    }
}
