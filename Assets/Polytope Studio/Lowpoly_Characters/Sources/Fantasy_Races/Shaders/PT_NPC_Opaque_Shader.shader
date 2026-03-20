// Made with Amplify Shader Editor v1.9.8.1
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Polytope Studio/PT_NPC_Opaque_Shader"
{
	Properties
	{
		[NoScaleOffset]_BaseTexture("Base Texture", 2D) = "white" {}
		_Smoothness("Smoothness", Range( 0 , 1)) = 0.7748996
		[Toggle]_GradientONOFF("Gradient ON/OFF", Float) = 0
		[HDR]_TopColor("Top Color", Color) = (0.4811321,0.4036026,0.2382966,1)
		[HDR]_GroundColor("Ground Color", Color) = (0.08490568,0.05234205,0.04846032,1)
		_Gradient("Gradient ", Range( 0 , 1)) = 1
		_GradientPower("Gradient Power", Range( 0 , 100)) = 0
		_SecondColor("Second Color", Color) = (1,0,0,0)
		[Toggle(_CUSTOMWIND_ON)] _CUSTOMWIND("CUSTOM WIND", Float) = 1
		[Toggle(_WINDMASKONOFF_ON)] _WINDMASKONOFF("WIND MASK ON/OFF", Float) = 0
		_WindMovement("Wind Movement", Range( 0 , 10)) = 0.5
		_WindDensity("Wind Density", Range( 0 , 5)) = 3.3
		_WindStrength("Wind Strength", Range( 0 , 1)) = 0.3
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Opaque"  "Queue" = "Geometry+0" }
		Cull Back
		CGPROGRAM
		#include "UnityShaderVariables.cginc"
		#pragma target 3.5
		#pragma shader_feature _CUSTOMWIND_ON
		#pragma shader_feature_local _WINDMASKONOFF_ON
		#define ASE_VERSION 19801
		#pragma surface surf Standard keepalpha addshadow fullforwardshadows vertex:vertexDataFunc 
		struct Input
		{
			float2 uv_texcoord;
		};

		uniform float _WindMovement;
		uniform float _WindDensity;
		uniform float _WindStrength;
		uniform float _GradientONOFF;
		uniform sampler2D _BaseTexture;
		uniform float4 _GroundColor;
		uniform float4 _TopColor;
		uniform float _Gradient;
		uniform float _GradientPower;
		uniform float4 _SecondColor;
		uniform float _Smoothness;


		float3 mod2D289( float3 x ) { return x - floor( x * ( 1.0 / 289.0 ) ) * 289.0; }

		float2 mod2D289( float2 x ) { return x - floor( x * ( 1.0 / 289.0 ) ) * 289.0; }

		float3 permute( float3 x ) { return mod2D289( ( ( x * 34.0 ) + 1.0 ) * x ); }

		float snoise( float2 v )
		{
			const float4 C = float4( 0.211324865405187, 0.366025403784439, -0.577350269189626, 0.024390243902439 );
			float2 i = floor( v + dot( v, C.yy ) );
			float2 x0 = v - i + dot( i, C.xx );
			float2 i1;
			i1 = ( x0.x > x0.y ) ? float2( 1.0, 0.0 ) : float2( 0.0, 1.0 );
			float4 x12 = x0.xyxy + C.xxzz;
			x12.xy -= i1;
			i = mod2D289( i );
			float3 p = permute( permute( i.y + float3( 0.0, i1.y, 1.0 ) ) + i.x + float3( 0.0, i1.x, 1.0 ) );
			float3 m = max( 0.5 - float3( dot( x0, x0 ), dot( x12.xy, x12.xy ), dot( x12.zw, x12.zw ) ), 0.0 );
			m = m * m;
			m = m * m;
			float3 x = 2.0 * frac( p * C.www ) - 1.0;
			float3 h = abs( x ) - 0.5;
			float3 ox = floor( x + 0.5 );
			float3 a0 = x - ox;
			m *= 1.79284291400159 - 0.85373472095314 * ( a0 * a0 + h * h );
			float3 g;
			g.x = a0.x * x0.x + h.x * x0.y;
			g.yz = a0.yz * x12.xz + h.yz * x12.yw;
			return 130.0 * dot( m, g );
		}


		float4 CalculateContrast( float contrastValue, float4 colorTarget )
		{
			float t = 0.5 * ( 1.0 - contrastValue );
			return mul( float4x4( contrastValue,0,0,t, 0,contrastValue,0,t, 0,0,contrastValue,t, 0,0,0,1 ), colorTarget );
		}

		void vertexDataFunc( inout appdata_full v, out Input o )
		{
			UNITY_INITIALIZE_OUTPUT( Input, o );
			float4 ase_positionOS4f = v.vertex;
			float simplePerlin2D622 = snoise( (ase_positionOS4f*1.0 + ( _Time.y * _WindMovement )).xy*_WindDensity );
			simplePerlin2D622 = simplePerlin2D622*0.5 + 0.5;
			float4 appendResult632 = (float4(( ( ( ( simplePerlin2D622 - 0.5 ) / 10.0 ) * _WindStrength ) + ase_positionOS4f.x ) , ase_positionOS4f.y , ase_positionOS4f.z , 1.0));
			#ifdef _WINDMASKONOFF_ON
				float staticSwitch633 = ( ( 1.0 - v.texcoord.xy.y ) * 5.0 );
			#else
				float staticSwitch633 = ase_positionOS4f.y;
			#endif
			float4 lerpResult635 = lerp( ase_positionOS4f , appendResult632 , staticSwitch633);
			float4 transform636 = mul(unity_WorldToObject,float4( _WorldSpaceCameraPos , 0.0 ));
			float4 temp_cast_2 = (transform636.w).xxxx;
			#ifdef _CUSTOMWIND_ON
				float4 staticSwitch638 = ( lerpResult635 - temp_cast_2 );
			#else
				float4 staticSwitch638 = ase_positionOS4f;
			#endif
			float4 LOCALWIND639 = staticSwitch638;
			v.vertex.xyz = LOCALWIND639.xyz;
			v.vertex.w = 1;
		}

		void surf( Input i , inout SurfaceOutputStandard o )
		{
			float2 uv_BaseTexture2 = i.uv_texcoord;
			float4 tex2DNode2 = tex2D( _BaseTexture, uv_BaseTexture2 );
			float clampResult663 = clamp( pow( ( ( i.uv_texcoord.y + 1.0 ) * _Gradient ) , _GradientPower ) , -1.0 , 1.0 );
			float4 lerpResult664 = lerp( _GroundColor , _TopColor , clampResult663);
			float4 Gradient654 = lerpResult664;
			float grayscale674 = dot(tex2DNode2.rgb, float3(0.299,0.587,0.114));
			float saferPower676 = abs( grayscale674 );
			float4 temp_cast_1 = (pow( saferPower676 , 0.5 )).xxxx;
			float4 blendOpSrc680 = Gradient654;
			float4 blendOpDest680 = CalculateContrast(1.8,temp_cast_1);
			float2 temp_cast_2 = (0.5).xx;
			float2 uv_TexCoord578 = i.uv_texcoord + temp_cast_2;
			float clampResult596 = clamp( step( uv_TexCoord578.x , 1.0 ) , 0.0 , 1.0 );
			float2 temp_cast_3 = (0.0).xx;
			float2 uv_TexCoord577 = i.uv_texcoord + temp_cast_3;
			float clampResult585 = clamp( ( ( 1.0 - clampResult596 ) * step( uv_TexCoord577.y , 0.5 ) ) , 0.0 , 1.0 );
			float FRUITSMASK586 = clampResult585;
			float4 lerpBlendMode680 = lerp(blendOpDest680,( blendOpSrc680 * blendOpDest680 ),( 1.0 - FRUITSMASK586 ));
			float4 lerpResult681 = lerp( float4( 0,0,0,0 ) , ( saturate( lerpBlendMode680 )) , 1.0);
			float4 lerpResult688 = lerp( lerpResult681 , _SecondColor , FRUITSMASK586);
			float4 COLOR683 = (( _GradientONOFF )?( lerpResult688 ):( tex2DNode2 ));
			o.Albedo = COLOR683.rgb;
			o.Smoothness = ( _Smoothness * ( 1.0 - FRUITSMASK586 ) );
			o.Alpha = 1;
		}

		ENDCG
	}
	Fallback "Diffuse"
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}
/*ASEBEGIN
Version=19801
Node;AmplifyShaderEditor.CommentaryNode;574;1680,-1504;Inherit;False;1868.886;616.2441;mask;13;586;585;584;582;581;580;579;578;577;576;592;596;575;;1,1,1,1;0;0
Node;AmplifyShaderEditor.RangedFloatNode;575;1696,-1424;Inherit;False;Constant;_Float0;Float 0;11;0;Create;True;0;0;0;False;0;False;0.5;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.CommentaryNode;615;-4551.278,1265.143;Inherit;False;3563.478;765.4585;WIND;24;639;638;637;636;635;634;633;632;631;630;629;628;627;626;625;624;623;622;621;620;619;618;617;616;WIND;1,1,1,1;0;0
Node;AmplifyShaderEditor.CommentaryNode;653;-2448,-1456;Inherit;False;1754.419;983.1141;GRADIENT;10;664;663;662;661;660;659;658;657;656;655;GRADIENT;1,1,1,1;0;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;578;2000,-1456;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;579;1888,-1296;Float;False;Constant;_Float3;Float 3;11;0;Create;True;0;0;0;False;0;False;1;1;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleTimeNode;616;-4455.682,1594.339;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;617;-4526.1,1723.463;Inherit;False;Property;_WindMovement;Wind Movement;11;0;Create;True;0;0;0;False;0;False;0.5;0.5;0;10;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;655;-2272,-912;Inherit;False;Constant;_Float8;Float 8;34;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;665;-2464,-1152;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;576;1696,-1120;Inherit;False;Constant;_Float1;Float 1;11;0;Create;True;0;0;0;False;0;False;0;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.StepOpNode;581;2384,-1440;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;618;-4261.693,1597.278;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.PosVertexDataNode;619;-4354.106,1301.285;Inherit;False;1;0;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleAddOpNode;656;-2032,-1056;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;657;-2144,-688;Float;False;Property;_Gradient;Gradient ;5;0;Create;True;0;0;0;False;0;False;1;0.443;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;577;2000,-1168;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ClampOpNode;596;2624,-1456;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;580;2000,-992;Inherit;False;Constant;_Float5;Float 5;11;0;Create;True;0;0;0;False;0;False;0.5;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;620;-4207.618,1726.763;Inherit;False;Property;_WindDensity;Wind Density;12;0;Create;True;0;0;0;False;0;False;3.3;1.91;0;5;0;1;FLOAT;0
Node;AmplifyShaderEditor.ScaleAndOffsetNode;621;-4118.006,1491.76;Inherit;False;3;0;FLOAT4;0,0,0,0;False;1;FLOAT;1;False;2;FLOAT;0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;658;-1776,-928;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;659;-1952,-576;Inherit;False;Property;_GradientPower;Gradient Power;6;0;Create;True;0;0;0;False;0;False;0;0;0;100;0;1;FLOAT;0
Node;AmplifyShaderEditor.StepOpNode;582;2256,-1200;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.OneMinusNode;584;3024,-1408;Inherit;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.CommentaryNode;671;-2992,64;Inherit;False;2729.862;955.7487;COLOR;15;683;682;681;680;679;678;677;676;675;674;2;127;684;685;688;COLOR;1,1,1,1;0;0
Node;AmplifyShaderEditor.NoiseGeneratorNode;622;-3890.281,1503.992;Inherit;False;Simplex2D;True;False;2;0;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;660;-1632,-752;Inherit;False;False;2;0;FLOAT;0;False;1;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;592;2672,-1232;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.TexturePropertyNode;127;-2944,208;Inherit;True;Property;_BaseTexture;Base Texture;0;1;[NoScaleOffset];Create;True;0;0;0;False;0;False;3d577945f17f0414097ec4011ba3a64a;3d577945f17f0414097ec4011ba3a64a;False;white;Auto;Texture2D;-1;0;2;SAMPLER2D;0;SAMPLERSTATE;1
Node;AmplifyShaderEditor.SimpleSubtractOpNode;623;-3684.491,1516.59;Inherit;False;2;0;FLOAT;0;False;1;FLOAT;0.5;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;661;-1696,-1232;Float;False;Property;_TopColor;Top Color;3;1;[HDR];Create;True;0;0;0;False;0;False;0.4811321,0.4036026,0.2382966,1;0.8962264,0.8962264,0.8962264,1;False;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ClampOpNode;663;-1344,-992;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;-1;False;2;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;662;-1696,-1408;Float;False;Property;_GroundColor;Ground Color;4;1;[HDR];Create;True;0;0;0;False;0;False;0.08490568,0.05234205,0.04846032,1;0.1415094,0.08937437,0,1;False;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ClampOpNode;585;2944,-1200;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;2;-2608,192;Inherit;True;Property;_TextureSample0;Texture Sample 0;1;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;black;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.SimpleDivideOpNode;624;-3544.645,1511.105;Inherit;False;2;0;FLOAT;0;False;1;FLOAT;10;False;1;FLOAT;0
Node;AmplifyShaderEditor.TexCoordVertexDataNode;625;-4008.122,1832.116;Inherit;False;0;2;0;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;626;-3877.751,1750.948;Inherit;False;Property;_WindStrength;Wind Strength;13;0;Create;True;0;0;0;False;0;False;0.3;0.203;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;664;-1168,-1312;Inherit;True;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;586;3248,-1232;Inherit;True;FRUITSMASK;-1;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.TFHCGrayscale;674;-2288,272;Inherit;True;1;1;0;FLOAT3;0,0,0;False;1;FLOAT;0
Node;AmplifyShaderEditor.OneMinusNode;627;-3751.038,1871.178;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;628;-3419.844,1509.483;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;629;-3971.92,2026.42;Inherit;False;Constant;_VertexMask;Vertex Mask;21;0;Create;True;0;0;0;False;0;False;5;0.5;-5;5;0;1;FLOAT;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;654;-880,-1296;Inherit;False;Gradient;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.GetLocalVarNode;675;-1920,560;Inherit;True;586;FRUITSMASK;1;0;OBJECT;;False;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;676;-2048,288;Inherit;True;True;2;0;FLOAT;0;False;1;FLOAT;0.5;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;630;-3506.188,1751.684;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;631;-3273.152,1412.394;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleContrastOpNode;678;-1792,288;Inherit;True;2;1;COLOR;0,0,0,0;False;0;FLOAT;1.8;False;1;COLOR;0
Node;AmplifyShaderEditor.OneMinusNode;679;-1680,544;Inherit;True;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.GetLocalVarNode;677;-1824,160;Inherit;False;654;Gradient;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.DynamicAppendNode;632;-3023.009,1353.298;Inherit;True;FLOAT4;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;1;False;1;FLOAT4;0
Node;AmplifyShaderEditor.StaticSwitch;633;-3264.064,1698.952;Inherit;False;Property;_WINDMASKONOFF;WIND MASK ON/OFF;10;0;Create;True;0;0;0;False;0;False;0;0;0;True;;Toggle;2;Key0;Key1;Create;True;True;All;9;1;FLOAT;0;False;0;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT;0;False;7;FLOAT;0;False;8;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.WorldSpaceCameraPos;634;-2902.26,1654.427;Inherit;False;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.BlendOpsNode;680;-1440,240;Inherit;True;Multiply;True;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;1;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;684;-1376,544;Inherit;False;Constant;_Float2;Float 2;13;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;635;-2778.247,1368.13;Inherit;True;3;0;FLOAT4;0,0,0,0;False;1;FLOAT4;0,0,0,0;False;2;FLOAT;0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.WorldToObjectTransfNode;636;-2653.194,1647.678;Inherit;False;1;0;FLOAT4;0,0,0,1;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ColorNode;685;-1312,672;Inherit;False;Property;_SecondColor;Second Color;7;0;Create;True;0;0;0;False;0;False;1,0,0,0;1,0,0,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.LerpOp;681;-1184,384;Inherit;True;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleSubtractOpNode;637;-2480.229,1386.635;Inherit;True;2;0;FLOAT4;0,0,0,0;False;1;FLOAT;0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.LerpOp;688;-896,528;Inherit;True;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.ToggleSwitchNode;682;-912,144;Inherit;True;Property;_GradientONOFF;Gradient ON/OFF;2;0;Create;True;0;0;0;False;0;False;0;True;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StaticSwitch;638;-2237.332,1298.908;Inherit;True;Property;_CUSTOMWIND;CUSTOM WIND;9;0;Create;True;0;0;0;False;0;False;0;1;1;True;;Toggle;2;Key0;Key1;Create;False;True;All;9;1;FLOAT4;0,0,0,0;False;0;FLOAT4;0,0,0,0;False;2;FLOAT4;0,0,0,0;False;3;FLOAT4;0,0,0,0;False;4;FLOAT4;0,0,0,0;False;5;FLOAT4;0,0,0,0;False;6;FLOAT4;0,0,0,0;False;7;FLOAT4;0,0,0,0;False;8;FLOAT4;0,0,0,0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.GetLocalVarNode;599;1332.476,562.7034;Inherit;False;586;FRUITSMASK;1;0;OBJECT;;False;1;FLOAT;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;683;-480,144;Inherit;True;COLOR;-1;True;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;639;-1492.558,1301.6;Inherit;True;LOCALWIND;-1;True;1;0;FLOAT4;0,0,0,0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.OneMinusNode;600;1540.107,584.6141;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;566;1395.757,413.0894;Inherit;False;Property;_Smoothness;Smoothness;1;0;Create;True;0;0;0;False;0;False;0.7748996;0.48;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.GetLocalVarNode;367;480,160;Inherit;True;683;COLOR;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;598;1710.176,434.369;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.GetLocalVarNode;354;1641.764,673.1421;Inherit;False;639;LOCALWIND;1;0;OBJECT;;False;1;FLOAT4;0
Node;AmplifyShaderEditor.GetLocalVarNode;669;1839.328,-131.6005;Inherit;False;654;Gradient;1;0;OBJECT;;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;130;2576,-224;Inherit;False;Property;_MaskClipValue;Mask Clip Value;8;1;[HideInInspector];Fetch;True;0;0;0;False;0;False;0.5;0.5;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;651;2592,160;Float;False;True;-1;3;AmplifyShaderEditor.MaterialInspector;0;0;Standard;Polytope Studio/PT_NPC_Opaque_Shader;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;0;False;;0;False;;False;0;False;;0;False;;False;0;Opaque;0.5;True;True;0;False;Opaque;;Geometry;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;True;0;0;False;;0;False;;0;0;False;;0;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Absolute;0;;-1;-1;-1;-1;0;False;0;0;False;;-1;0;False;;0;0;0;False;0.1;False;;0;False;;False;17;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;16;FLOAT4;0,0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;578;1;575;0
WireConnection;581;0;578;1
WireConnection;581;1;579;0
WireConnection;618;0;616;0
WireConnection;618;1;617;0
WireConnection;656;0;665;2
WireConnection;656;1;655;0
WireConnection;577;1;576;0
WireConnection;596;0;581;0
WireConnection;621;0;619;0
WireConnection;621;2;618;0
WireConnection;658;0;656;0
WireConnection;658;1;657;0
WireConnection;582;0;577;2
WireConnection;582;1;580;0
WireConnection;584;0;596;0
WireConnection;622;0;621;0
WireConnection;622;1;620;0
WireConnection;660;0;658;0
WireConnection;660;1;659;0
WireConnection;592;0;584;0
WireConnection;592;1;582;0
WireConnection;623;0;622;0
WireConnection;663;0;660;0
WireConnection;585;0;592;0
WireConnection;2;0;127;0
WireConnection;624;0;623;0
WireConnection;664;0;662;0
WireConnection;664;1;661;0
WireConnection;664;2;663;0
WireConnection;586;0;585;0
WireConnection;674;0;2;0
WireConnection;627;0;625;2
WireConnection;628;0;624;0
WireConnection;628;1;626;0
WireConnection;654;0;664;0
WireConnection;676;0;674;0
WireConnection;630;0;627;0
WireConnection;630;1;629;0
WireConnection;631;0;628;0
WireConnection;631;1;619;1
WireConnection;678;1;676;0
WireConnection;679;0;675;0
WireConnection;632;0;631;0
WireConnection;632;1;619;2
WireConnection;632;2;619;3
WireConnection;633;1;619;2
WireConnection;633;0;630;0
WireConnection;680;0;677;0
WireConnection;680;1;678;0
WireConnection;680;2;679;0
WireConnection;635;0;619;0
WireConnection;635;1;632;0
WireConnection;635;2;633;0
WireConnection;636;0;634;0
WireConnection;681;1;680;0
WireConnection;681;2;684;0
WireConnection;637;0;635;0
WireConnection;637;1;636;4
WireConnection;688;0;681;0
WireConnection;688;1;685;0
WireConnection;688;2;675;0
WireConnection;682;0;2;0
WireConnection;682;1;688;0
WireConnection;638;1;619;0
WireConnection;638;0;637;0
WireConnection;683;0;682;0
WireConnection;639;0;638;0
WireConnection;600;0;599;0
WireConnection;598;0;566;0
WireConnection;598;1;600;0
WireConnection;651;0;367;0
WireConnection;651;4;598;0
WireConnection;651;11;354;0
ASEEND*/
//CHKSM=38B3763C383E8777D3712629E3ACEA739F299099