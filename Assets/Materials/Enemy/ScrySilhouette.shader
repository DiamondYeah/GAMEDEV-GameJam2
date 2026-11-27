// Highlight shader for the Scrying Eye.
// _ZTest decides where it draws:
//   Greater   (5) = only where the object is hidden behind something (see-through-walls silhouette)
//   LessEqual (4) = only where the object is visible (tint + glowing rim)
// EnemySilhouette uses one material of each so the enemy is highlighted both ways.
// Works in Built-in and URP (legacy-style unlit shader). Not for HDRP.
Shader "Custom/ScrySilhouette"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.15, 0.15, 0.85)
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest (Greater = behind walls only)", Float) = 5
        _RimPower ("Rim Power", Range(0.5, 6)) = 2
        _RimStrength ("Rim Strength (0 = flat color)", Range(0, 5)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent+10"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            ZTest [_ZTest]
            ZWrite Off
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            // Pulls the highlight slightly toward the camera so it doesn't flicker
            // against the enemy's own surface.
            Offset -1, -1

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _RimPower;
            float _RimStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);

                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDir = _WorldSpaceCameraPos - worldPos;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Brighter toward the edges of the object (as seen from the camera)
                float rim = pow(1.0 - saturate(dot(normalize(i.worldNormal), normalize(i.viewDir))), _RimPower);

                fixed4 col = _Color;
                col.a = saturate(col.a * (1.0 + rim * _RimStrength));
                return col;
            }
            ENDCG
        }
    }
}
