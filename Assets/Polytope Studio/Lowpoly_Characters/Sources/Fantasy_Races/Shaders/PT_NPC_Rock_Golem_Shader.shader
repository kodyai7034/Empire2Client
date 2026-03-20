// Made with Amplify Shader Editor v1.9.8.1
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Polytope Studio/PT_NPC_Rock_Golem_Shader"
{
	Properties
	{
		[NoScaleOffset]_BaseTexture("Base Texture", 2D) = "white" {}
		_Smoothness("Smoothness", Range( 0 , 1)) = 0.2
		[HideInInspector]_Vector1("Vector 1", Vector) = (0,1,0,0)
		[Toggle(_TOPPROJECTIONONOFF_ON)] _TopProjectionONOFF("Top Projection ON/OFF", Float) = 0
		_TopProjectionCoverage("Top Projection Coverage", Range( 0 , 1)) = 1
		_TopProjectionColor("Top Projection Color", Color) = (1,1,1,0)
		[Toggle(_GRADIENTONOFF_ON)] _GradientONOFF("Gradient ON/OFF", Float) = 0
		_Gradient("Gradient ", Range( 0 , 1)) = 1
		_GradientPower("Gradient Power", Range( 0 , 100)) = 0
		[HDR]_TopColor("Top Color", Color) = (0.4811321,0.4036026,0.2382966,1)
		[HDR]_GroundColor("Ground Color", Color) = (0.08490568,0.05234205,0.04846032,1)
		[Toggle]_OREEMISSIONONOFF("ORE EMISSION ON/OFF", Float) = 1
		[HDR]_OreEmissionColor("Ore Emission Color", Color) = (1,0.9248579,0,0)
		_OreEmissionIntensity("Ore Emission Intensity", Range( 0 , 100)) = 1
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" "IsEmissive" = "true"  }
		Cull Back
		CGINCLUDE
		#include "UnityPBSLighting.cginc"
		#include "Lighting.cginc"
		#pragma target 3.5
		#pragma shader_feature_local _TOPPROJECTIONONOFF_ON
		#pragma shader_feature_local _GRADIENTONOFF_ON
		#define ASE_VERSION 19801
		struct Input
		{
			float2 uv_texcoord;
			float3 worldNormal;
			float4 vertexColor : COLOR;
		};

		uniform sampler2D _BaseTexture;
		uniform float4 _GroundColor;
		uniform float4 _TopColor;
		uniform float _Gradient;
		uniform float _GradientPower;
		uniform float4 _TopProjectionColor;
		uniform float3 _Vector1;
		uniform float _TopProjectionCoverage;
		uniform float _OREEMISSIONONOFF;
		uniform float _OreEmissionIntensity;
		uniform float4 _OreEmissionColor;
		uniform float _Smoothness;

		void surf( Input i , inout SurfaceOutputStandard o )
		{
			float2 uv_BaseTexture490 = i.uv_texcoord;
			float4 BASETEXTURE498 = tex2D( _BaseTexture, uv_BaseTexture490 );
			float clampResult776 = clamp( pow( ( ( i.uv_texcoord.y + 1.0 ) * _Gradient ) , _GradientPower ) , -1.0 , 1.0 );
			float4 lerpResult778 = lerp( _GroundColor , _TopColor , clampResult776);
			float4 Gradient779 = lerpResult778;
			float4 lerpResult787 = lerp( BASETEXTURE498 , Gradient779 , 1.0);
			#ifdef _GRADIENTONOFF_ON
				float4 staticSwitch785 = lerpResult787;
			#else
				float4 staticSwitch785 = BASETEXTURE498;
			#endif
			float4 TOPPROJECTION759 = _TopProjectionColor;
			float3 ase_normalWS = i.worldNormal;
			float4 transform751 = mul(unity_WorldToObject,float4( ase_normalWS , 0.0 ));
			float3 temp_cast_1 = (transform751.x).xxx;
			float dotResult524 = dot( temp_cast_1 , _Vector1 );
			float saferPower582 = abs( ( ( dotResult524 * _TopProjectionCoverage ) * 3.0 ) );
			float clampResult584 = clamp( pow( saferPower582 , 5.0 ) , 0.0 , 1.0 );
			float TOPPROJECTIONMASK528 = clampResult584;
			float4 lerpResult555 = lerp( staticSwitch785 , TOPPROJECTION759 , TOPPROJECTIONMASK528);
			#ifdef _TOPPROJECTIONONOFF_ON
				float4 staticSwitch557 = lerpResult555;
			#else
				float4 staticSwitch557 = staticSwitch785;
			#endif
			float4 COLOR539 = staticSwitch557;
			o.Albedo = COLOR539.rgb;
			float4 oreemission684 = (( _OREEMISSIONONOFF )?( ( ( _OreEmissionIntensity * _OreEmissionColor ) * i.vertexColor.a ) ):( float4( 0,0,0,0 ) ));
			o.Emission = oreemission684.rgb;
			float4 color617 = IsGammaSpace() ? float4(1,1,1,0) : float4(1,1,1,0);
			o.Smoothness = ( _Smoothness * color617 ).r;
			o.Alpha = 1;
		}

		ENDCG
		CGPROGRAM
		#pragma surface surf Standard keepalpha fullforwardshadows 

		ENDCG
		Pass
		{
			Name "ShadowCaster"
			Tags{ "LightMode" = "ShadowCaster" }
			ZWrite On
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.5
			#pragma multi_compile_shadowcaster
			#pragma multi_compile UNITY_PASS_SHADOWCASTER
			#pragma skip_variants FOG_LINEAR FOG_EXP FOG_EXP2
			#include "HLSLSupport.cginc"
			#if ( SHADER_API_D3D11 || SHADER_API_GLCORE || SHADER_API_GLES || SHADER_API_GLES3 || SHADER_API_METAL || SHADER_API_VULKAN )
				#define CAN_SKIP_VPOS
			#endif
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "UnityPBSLighting.cginc"
			struct v2f
			{
				V2F_SHADOW_CASTER;
				float2 customPack1 : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
				float3 worldNormal : TEXCOORD3;
				half4 color : COLOR0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};
			v2f vert( appdata_full v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID( v );
				UNITY_INITIALIZE_OUTPUT( v2f, o );
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( o );
				UNITY_TRANSFER_INSTANCE_ID( v, o );
				Input customInputData;
				float3 worldPos = mul( unity_ObjectToWorld, v.vertex ).xyz;
				half3 worldNormal = UnityObjectToWorldNormal( v.normal );
				o.worldNormal = worldNormal;
				o.customPack1.xy = customInputData.uv_texcoord;
				o.customPack1.xy = v.texcoord;
				o.worldPos = worldPos;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET( o )
				o.color = v.color;
				return o;
			}
			half4 frag( v2f IN
			#if !defined( CAN_SKIP_VPOS )
			, UNITY_VPOS_TYPE vpos : VPOS
			#endif
			) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID( IN );
				Input surfIN;
				UNITY_INITIALIZE_OUTPUT( Input, surfIN );
				surfIN.uv_texcoord = IN.customPack1.xy;
				float3 worldPos = IN.worldPos;
				half3 worldViewDir = normalize( UnityWorldSpaceViewDir( worldPos ) );
				surfIN.worldNormal = IN.worldNormal;
				surfIN.vertexColor = IN.color;
				SurfaceOutputStandard o;
				UNITY_INITIALIZE_OUTPUT( SurfaceOutputStandard, o )
				surf( surfIN, o );
				#if defined( CAN_SKIP_VPOS )
				float2 vpos = IN.pos;
				#endif
				SHADOW_CASTER_FRAGMENT( IN )
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}
/*ASEBEGIN
Version=19801
Node;AmplifyShaderEditor.CommentaryNode;767;-2016,-448;Inherit;False;1754.419;983.1141;GRADIENT;10;778;777;776;775;774;773;772;770;782;783;GRADIENT;1,1,1,1;0;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;780;-2224,-224;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;770;-1840,96;Inherit;False;Constant;_Float8;Float 8;34;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.CommentaryNode;753;-2880,2080;Inherit;False;2148;1063.8;Comment;4;738;523;737;519;TOP PROJECTION;1,1,1,1;0;0
Node;AmplifyShaderEditor.WorldNormalVector;518;-2832,2560;Inherit;False;False;1;0;FLOAT3;0,0,1;False;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.SimpleAddOpNode;773;-1600,-48;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;772;-1712,320;Float;False;Property;_Gradient;Gradient ;7;0;Create;True;0;0;0;False;0;False;1;0.443;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.WorldToObjectTransfNode;751;-2560,2560;Inherit;False;1;0;FLOAT4;0,0,0,1;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.Vector3Node;519;-2496,2816;Inherit;False;Property;_Vector1;Vector 1;2;1;[HideInInspector];Create;True;0;0;0;False;0;False;0,1,0;0.1,1,0.1;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;774;-1344,80;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;783;-1520,432;Inherit;False;Property;_GradientPower;Gradient Power;8;0;Create;True;0;0;0;False;0;False;0;0;0;100;0;1;FLOAT;0
Node;AmplifyShaderEditor.DotProductOpNode;524;-2128,2608;Inherit;True;2;0;FLOAT;0;False;1;FLOAT3;0,1,0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;523;-2224,2848;Inherit;False;Property;_TopProjectionCoverage;Top Projection Coverage;4;0;Create;True;0;0;0;False;0;False;1;0.518;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.CommentaryNode;535;-1653.702,1225.264;Inherit;False;884.7478;315.1912;Comment;3;491;490;498;BASE TEXTURE;1,1,1,1;0;0
Node;AmplifyShaderEditor.PowerNode;782;-1209.049,264.1887;Inherit;False;False;2;0;FLOAT;0;False;1;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;526;-1872,2592;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;737;-1920,2864;Inherit;False;Constant;_Float9;Float 9;36;0;Create;True;0;0;0;False;0;False;3;0;0;3;0;1;FLOAT;0
Node;AmplifyShaderEditor.TexturePropertyNode;491;-1603.702,1310.455;Inherit;True;Property;_BaseTexture;Base Texture;0;1;[NoScaleOffset];Create;True;0;0;0;False;0;False;4f47f92456dbd2c4c822b334ab590640;a195a893970f3ab4990bd06e18a0b308;False;white;Auto;Texture2D;-1;0;2;SAMPLER2D;0;SAMPLERSTATE;1
Node;AmplifyShaderEditor.ColorNode;775;-1264,-224;Float;False;Property;_TopColor;Top Color;9;1;[HDR];Create;True;0;0;0;False;0;False;0.4811321,0.4036026,0.2382966,1;0.8962264,0.8962264,0.8962264,1;False;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ColorNode;777;-1264,-400;Float;False;Property;_GroundColor;Ground Color;10;1;[HDR];Create;True;0;0;0;False;0;False;0.08490568,0.05234205,0.04846032,1;0.1415094,0.08937437,0,1;False;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ClampOpNode;776;-912,16;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;-1;False;2;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;738;-1600,2784;Inherit;False;Constant;_Float10;Float 10;36;0;Create;True;0;0;0;False;0;False;5;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;581;-1664,2592;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;3;False;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;490;-1355.477,1309.809;Inherit;True;Property;_TextureSample0;Texture Sample 0;17;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.LerpOp;778;-736,-304;Inherit;True;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.PowerNode;582;-1552,2592;Inherit;True;True;2;0;FLOAT;0;False;1;FLOAT;5;False;1;FLOAT;0
Node;AmplifyShaderEditor.CommentaryNode;754;400,1456;Inherit;False;2388;726.9301;Comment;10;558;556;541;539;781;557;785;787;788;789;FINAL COLOR;1,1,1,1;0;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;498;-992.9542,1275.263;Inherit;False;BASETEXTURE;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;779;-48,-320;Inherit;False;Gradient;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.ClampOpNode;584;-1264,2592;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;760;-1488,2016;Inherit;False;Property;_TopProjectionColor;Top Projection Color;5;0;Create;True;0;0;0;False;0;False;1,1,1,0;0.1492261,0.4716981,0.09878961,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.CommentaryNode;692;-5968,-272;Inherit;False;2275.294;729.1099;Comment;7;684;677;676;673;662;664;659;ORE EMISSION;1,1,1,1;0;0
Node;AmplifyShaderEditor.GetLocalVarNode;781;496,1680;Inherit;False;779;Gradient;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.GetLocalVarNode;541;528,1472;Inherit;False;498;BASETEXTURE;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;788;496,1600;Inherit;False;Constant;_Float0;Float 0;14;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;528;-1008,2576;Inherit;True;TOPPROJECTIONMASK;-1;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;759;-1024,2000;Inherit;True;TOPPROJECTION;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.ColorNode;664;-5216,-16;Inherit;False;Property;_OreEmissionColor;Ore Emission Color;12;1;[HDR];Create;True;0;0;0;False;0;False;1,0.9248579,0,0;7.999999,1.335938,0,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.RangedFloatNode;659;-5472,-208;Inherit;False;Property;_OreEmissionIntensity;Ore Emission Intensity;13;0;Create;True;0;0;0;False;0;False;1;7;0;100;0;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;787;864,1552;Inherit;False;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;673;-4848,-128;Inherit;True;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.VertexColorNode;662;-4928,192;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.StaticSwitch;785;1056,1456;Inherit;False;Property;_GradientONOFF;Gradient ON/OFF;6;0;Create;True;0;0;0;False;0;False;0;0;0;True;;Toggle;2;Key0;Key1;Create;True;True;All;9;1;COLOR;0,0,0,0;False;0;COLOR;0,0,0,0;False;2;COLOR;0,0,0,0;False;3;COLOR;0,0,0,0;False;4;COLOR;0,0,0,0;False;5;COLOR;0,0,0,0;False;6;COLOR;0,0,0,0;False;7;COLOR;0,0,0,0;False;8;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.GetLocalVarNode;556;1056,1696;Inherit;False;759;TOPPROJECTION;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.GetLocalVarNode;558;1088,1808;Inherit;False;528;TOPPROJECTIONMASK;1;0;OBJECT;;False;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;555;1376,1584;Inherit;False;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;1;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;676;-4560,-64;Inherit;True;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.ToggleSwitchNode;677;-4320,-176;Inherit;False;Property;_OREEMISSIONONOFF;ORE EMISSION ON/OFF;11;0;Create;True;0;0;0;False;0;False;1;True;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StaticSwitch;557;1632,1568;Inherit;False;Property;_TopProjectionONOFF;Top Projection ON/OFF;3;0;Create;True;0;0;0;False;0;False;0;0;0;True;;Toggle;2;Key0;Key1;Create;True;True;All;9;1;COLOR;0,0,0,0;False;0;COLOR;0,0,0,0;False;2;COLOR;0,0,0,0;False;3;COLOR;0,0,0,0;False;4;COLOR;0,0,0,0;False;5;COLOR;0,0,0,0;False;6;COLOR;0,0,0,0;False;7;COLOR;0,0,0,0;False;8;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;684;-4064,-160;Inherit;False;oreemission;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;731;129.6662,2781.02;Inherit;False;Property;_Smoothness;Smoothness;1;0;Create;True;0;0;0;False;0;False;0.2;0.415;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;617;160,3024;Inherit;False;Constant;_Color0;Color 0;21;0;Create;True;0;0;0;False;0;False;1,1,1,0;0,0,0,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.RegisterLocalVarNode;539;2528,1536;Inherit;True;COLOR;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;614;435.1118,2845.14;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.GetLocalVarNode;691;704,2992;Inherit;False;684;oreemission;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.GetLocalVarNode;412;608,2656;Inherit;True;539;COLOR;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;789;816,1728;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;757;1696,2688;Float;False;True;-1;3;AmplifyShaderEditor.MaterialInspector;0;0;Standard;Polytope Studio/PT_NPC_Rock_Golem_Shader;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;;0;False;;False;0;False;;0;False;;False;0;Opaque;0.5;True;True;0;False;Opaque;;Geometry;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;True;0;0;False;;0;False;;0;0;False;;0;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;-1;-1;-1;-1;0;False;0;0;False;;-1;0;False;;0;0;0;False;0.1;False;;0;False;;False;17;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;16;FLOAT4;0,0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;773;0;780;2
WireConnection;773;1;770;0
WireConnection;751;0;518;0
WireConnection;774;0;773;0
WireConnection;774;1;772;0
WireConnection;524;0;751;1
WireConnection;524;1;519;0
WireConnection;782;0;774;0
WireConnection;782;1;783;0
WireConnection;526;0;524;0
WireConnection;526;1;523;0
WireConnection;776;0;782;0
WireConnection;581;0;526;0
WireConnection;581;1;737;0
WireConnection;490;0;491;0
WireConnection;778;0;777;0
WireConnection;778;1;775;0
WireConnection;778;2;776;0
WireConnection;582;0;581;0
WireConnection;582;1;738;0
WireConnection;498;0;490;0
WireConnection;779;0;778;0
WireConnection;584;0;582;0
WireConnection;528;0;584;0
WireConnection;759;0;760;0
WireConnection;787;0;541;0
WireConnection;787;1;781;0
WireConnection;787;2;788;0
WireConnection;673;0;659;0
WireConnection;673;1;664;0
WireConnection;785;1;541;0
WireConnection;785;0;787;0
WireConnection;555;0;785;0
WireConnection;555;1;556;0
WireConnection;555;2;558;0
WireConnection;676;0;673;0
WireConnection;676;1;662;4
WireConnection;677;1;676;0
WireConnection;557;1;785;0
WireConnection;557;0;555;0
WireConnection;684;0;677;0
WireConnection;539;0;557;0
WireConnection;614;0;731;0
WireConnection;614;1;617;0
WireConnection;789;0;541;0
WireConnection;789;1;781;0
WireConnection;757;0;412;0
WireConnection;757;2;691;0
WireConnection;757;4;614;0
ASEEND*/
//CHKSM=0BC25B8DC74FE555CF4C1631EB15BE93B05967E2