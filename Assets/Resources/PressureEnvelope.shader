Shader "EscapeBot/PressureEnvelope"
{
    Properties { _FieldColor ("Field colour", Color) = (0.25,0.85,0.94,1) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _FieldColor;
            struct Input { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct Varying { float4 pos : SV_POSITION; float3 local : TEXCOORD0; float3 world : TEXCOORD1; float3 normal : TEXCOORD2; };
            Varying vert(Input v)
            {
                Varying o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.local = v.vertex.xyz;
                o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }
            float seam(float phase)
            {
                float distance = abs(frac(phase + 0.5) - 0.5);
                return 1 - smoothstep(0.008,0.008 + max(fwidth(phase),0.003),distance);
            }
            fixed4 frag(Varying i) : SV_Target
            {
                clip(i.local.y + 0.005);
                float3 p = normalize(i.local);
                float latitude = asin(clamp(p.y,-1,1)) / 1.5707963;
                float longitude = atan2(p.z,p.x) / 6.2831853;
                float ribs = max(seam(latitude*6), seam(longitude*24)*smoothstep(0.01,0.16,1-latitude));
                float rim = pow(1-saturate(abs(dot(normalize(i.normal),normalize(_WorldSpaceCameraPos-i.world)))),2.4);
                float pulse = pow(saturate(cos((latitude-_Time.y*0.065)*6.2831853)),95);
                return fixed4(_FieldColor.rgb,0.035 + 0.28*rim + ribs*0.26 + pulse*0.045);
            }
            ENDCG
        }
    }
}
