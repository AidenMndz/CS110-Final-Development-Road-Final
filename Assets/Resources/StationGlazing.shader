Shader "EscapeBot/LaminatedGlazing"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Varying { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
            Varying vert(appdata_base v)
            {
                Varying o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                return o;
            }
            fixed4 frag(Varying i):SV_Target
            {
                float3 n=normalize(i.normal);
                float3 v=normalize(_WorldSpaceCameraPos-i.world);
                float edge=pow(1-saturate(abs(dot(n,v))),4);
                float3 reflected=reflect(-v,n);
                half3 sky=DecodeHDR(UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0,reflected,1),unity_SpecCube0_HDR);
                return half4(half3(0.08,0.22,0.25)+sky*0.85,0.075+edge*0.51);
            }
            ENDCG
        }
    }
}
