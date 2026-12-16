Shader "Dungeon/Trail Dust"
{
    Properties
    {
        _MainTex ("Worn dust", 2D) = "white" {}
        _Color ("Dust tint", Color) = (0.78, 0.69, 0.48, 0.7)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" }
        ZWrite Off
        Offset -1, -1
        CGPROGRAM
        #pragma surface surf Lambert alpha:fade vertex:vert noshadow
        #pragma target 3.0
        sampler2D _MainTex;
        fixed4 _Color;
        struct Input { float2 uv_MainTex; fixed4 color : COLOR; };

        // Mỗi dấu có độ mờ khác nhau để giống bụi bị giẫm.
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.color = v.color;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed grain = tex2D(_MainTex, IN.uv_MainTex).a;
            o.Albedo = _Color.rgb;
            o.Emission = _Color.rgb * 0.18;
            o.Alpha = _Color.a * IN.color.a * lerp(0.4, 1, grain);
        }
        ENDCG
    }
    FallBack "Transparent/Diffuse"
}
