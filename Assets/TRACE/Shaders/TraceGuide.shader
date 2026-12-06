Shader "TRACE/Guide" {
 Properties { _Color("Color",Color)=(0.25,0.9,0.85,0.25) _Width("Radius",Float)=0.002 _Level("Difficulty",Float)=1 _Part("Part",Float)=-1 _Dash("Dashed",Float)=1 _Markers("Starts",Float)=0 _PartColors("Part colors",Float)=0 }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" } Pass {
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Back
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct appdata {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;float2 meta:TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 meta:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO};
 float4 _Color;float _Width,_Level,_Part,_Dash,_Markers,_PartColors;
 v2f vert(appdata v){v2f o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);float marker=step(9,v.meta.y);o.pos=UnityObjectToClipPos(v.vertex+float4(v.normal*_Width*lerp(1,2.4,marker),0));o.uv=v.uv;o.meta=v.meta;return o;}
 fixed4 frag(v2f i):SV_Target {float marker=step(9,i.meta.y);clip(_Level+0.1-(i.meta.y-marker*10));if(_Part>=0)clip(.1-abs(i.meta.x-_Part));if(marker>.5)clip(_Markers-.5);if(_Dash>.5&&marker<.5)clip(.45-frac(i.uv.x*25));float3 tint=.55+.45*cos(6.28318*(i.meta.x*.173+float3(0,.33,.67)));return float4(lerp(_Color.rgb,tint,_PartColors),min(1,_Color.a+marker*.3));}
 ENDCG
 } }
}
