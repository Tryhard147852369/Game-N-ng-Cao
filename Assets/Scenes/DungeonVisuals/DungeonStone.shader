Shader "Dungeon/World Stone"
{
    Properties
    {
        _MainTex ("Stone texture", 2D) = "white" {}
        _Color ("Tint", Color) = (0.72, 0.76, 0.8, 1)
        _Scale ("Tiles per metre", Float) = 0.3
        _Smoothness ("Smoothness", Range(0, 1)) = 0.12
        _DampAmount ("Damp at wall base", Range(0, 1)) = 0.45
        _BumpMap ("Surface normal", 2D) = "bump" {}
        _NormalStrength ("Stone relief", Range(0, 1)) = 0.45
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0
        sampler2D _MainTex, _BumpMap;
        fixed4 _Color;
        half _Scale, _Smoothness, _DampAmount, _NormalStrength;
        struct Input
        {
            float3 worldPos;
            float3 baseNormal;
            float3 worldTangent;
            float3 worldBitangent;
        };

        // Tạo hệ trục cho cả mesh vòm không có UV hoặc tangent.
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 axis = abs(v.normal.y) > 0.99 ? float3(1,0,0) : float3(0,1,0);
            v.tangent = float4(normalize(cross(axis, v.normal)), 1);
            o.baseNormal = UnityObjectToWorldNormal(v.normal);
            o.worldTangent = UnityObjectToWorldDir(v.tangent.xyz);
            o.worldBitangent = cross(o.baseNormal, o.worldTangent) * unity_WorldTransformParams.w;
        }

        // Gân đá dùng cùng tỉ lệ thế giới với lớp màu.
        float3 Relief(float3 p, float3 weight, float3 normal)
        {
            float3 x = UnpackNormal(tex2D(_BumpMap, p.yz));
            float3 y = UnpackNormal(tex2D(_BumpMap, p.xz));
            float3 z = UnpackNormal(tex2D(_BumpMap, p.xy));
            float3 detail = float3(0,x.x,x.y) * weight.x;
            detail += float3(y.x,0,y.y) * weight.y + float3(z.x,z.y,0) * weight.z;
            return normalize(normal + detail * _NormalStrength);
        }

        // Chiếu từ ba hướng để tường kéo dài không làm giãn vân đá.
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 normal = normalize(IN.baseNormal);
            float3 weight = pow(abs(normal), 4);
            weight /= max(dot(weight, float3(1, 1, 1)), 0.001);
            float3 p = IN.worldPos * _Scale;
            fixed3 stone = tex2D(_MainTex, p.yz).rgb * weight.x;
            stone += tex2D(_MainTex, p.xz).rgb * weight.y;
            stone += tex2D(_MainTex, p.xy).rgb * weight.z;
            o.Albedo = stone * _Color.rgb;
            // Vết ẩm loang ở chân tường, trần và mặt sàn không bị nhuộm.
            float vertical = 1 - abs(normal.y);
            float patches = tex2D(_MainTex, IN.worldPos.xz * 0.16).r;
            float damp = (1 - smoothstep(0.25, 2.8, IN.worldPos.y));
            damp *= vertical * _DampAmount * lerp(0.4, 1, patches);
            o.Albedo = lerp(o.Albedo, o.Albedo * fixed3(0.38, 0.46, 0.34), damp);
            float3 relief = Relief(p, weight, normal);
            o.Normal = float3(dot(relief, normalize(IN.worldTangent)),
                dot(relief, normalize(IN.worldBitangent)), dot(relief, normal));
            o.Smoothness = _Smoothness;
            o.Metallic = 0;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Standard"
}
