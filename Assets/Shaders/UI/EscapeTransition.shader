Shader "UI/EscapeTransition"
{
    // claude-generated
    // 던전 탈출용 화면 트랜지션(레이어 A). 풀스크린 UI Image에 얹어 쓴다.
    // _Progress 0 → 1 로 갈수록 "투명한 원"이 _Center(포탈 화면 위치)로 오므라들어 화면을 덮는다 = 포탈로 빨려듦.
    // 걷을 땐 1 → 0. Canvas 셰이더라 모바일에서도 싸다.
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color    ("Cover Color", Color) = (0,0,0,1)
        _Progress ("Progress", Range(0,1)) = 0
        _Center   ("Center UV", Vector) = (0.5,0.5,0,0)
        _Softness ("Edge Softness", Range(0.001,0.5)) = 0.08
        _Aspect   ("Aspect w/h", Float) = 1.7777778
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGBA

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 color       : COLOR;
                float2 uv          : TEXCOORD0;
            };

            float4 _Color;
            float4 _Center;
            float  _Progress;
            float  _Softness;
            float  _Aspect;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.color = IN.color;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float2 d = IN.uv - _Center.xy;
                d.x *= _Aspect;                          // 비율 보정 → 진짜 원형
                float dist = length(d);

                // progress 0 → 반지름 크게(거의 투명), progress 1 → 반지름 0(포탈 한 점으로 수렴).
                float radius = (1.0 - _Progress) * 1.5;
                // dist < radius(원 안) → 0(투명, 통과), dist > radius(원 밖) → 1(덮임). smoothstep이 곧 cover.
                float cover  = smoothstep(radius - _Softness, radius, dist);

                half4 col = _Color * IN.color;           // 머티리얼 색 × UI Image 색
                col.a *= cover;
                return col;
            }
            ENDHLSL
        }
    }

    Fallback Off
}
