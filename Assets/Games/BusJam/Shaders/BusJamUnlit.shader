// 不吃光的颜色：车顶问号（裁切）和尘土（透明）。和 Lambert 一样按实例上色。
Shader "BusJam/Unlit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _InstanceColor ("Color", Color) = (1, 1, 1, 1)
        [Toggle] _Cutout ("Cutout", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Cutout;

            UNITY_INSTANCING_BUFFER_START(BusJamUnlitProps)
                UNITY_DEFINE_INSTANCED_PROP(float4, _InstanceColor)
            UNITY_INSTANCING_BUFFER_END(BusJamUnlitProps)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 col = UNITY_ACCESS_INSTANCED_PROP(BusJamUnlitProps, _InstanceColor);
                col *= tex2D(_MainTex, i.uv);
                clip(col.a - _Cutout * 0.4);
                return col;
            }
            ENDCG
        }
    }
}
