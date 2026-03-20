// Made with Amplify Shader Editor v1.9.8.1
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Polytope Studio/ PT_Medieval Modular NPC Transparent Shader PBR"
{
	Properties
	{
		[HDR]_COLOR("COLOR", Color) = (0.3962264,0.3391397,0.2710039,0)
		[Toggle]_EMISSIONONOFF("EMISSION ON/OFF", Float) = 1
		[HDR]_EmissionColor("Emission Color", Color) = (1,0.9248579,0,0)
		_EmissionIntensity("Emission Intensity", Range( 0 , 10)) = 1
		_TopTransparency("Top Transparency", Color) = (0,0,0)
		_GroundTransparency("Ground  Transparency", Color) = (1,1,1)
		[HDR]_TransparencyGradient("TransparencyGradient ", Range( 0 , 1)) = 0.6787593
		_TransparencyPower("Transparency Power", Range( 0 , 10)) = 5.015862
		[HideInInspector]_TextureSample0("Texture Sample 0", 2D) = "white" {}
		[HideInInspector]_TextureSample2("Texture Sample 2", 2D) = "white" {}
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
		[Header(Forward Rendering Options)]
		[ToggleOff] _SpecularHighlights("Specular Highlights", Float) = 1.0
		[ToggleOff] _GlossyReflections("Reflections", Float) = 1.0
	}

	SubShader
	{
		Pass
		{
			ColorMask 0
			ZTest LEqual
			ZWrite On
		}

		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IgnoreProjector" = "True" "ForceNoShadowCasting" = "True" "IsEmissive" = "true"  }
		Cull Back
		CGPROGRAM
		#pragma target 3.5
		#pragma shader_feature _SPECULARHIGHLIGHTS_OFF
		#pragma shader_feature _GLOSSYREFLECTIONS_OFF
		#define ASE_VERSION 19801
		#pragma surface surf StandardSpecular alpha:fade keepalpha noshadow vertex:vertexDataFunc 
		struct Input
		{
			float2 uv_texcoord;
			float4 ase_positionOS4f;
		};

		uniform sampler2D _TextureSample2;
		uniform float4 _TextureSample2_ST;
		uniform float4 _COLOR;
		uniform sampler2D _TextureSample0;
		uniform float4 _TextureSample0_ST;
		uniform float _EMISSIONONOFF;
		uniform float _EmissionIntensity;
		uniform float4 _EmissionColor;
		uniform float3 _TopTransparency;
		uniform float3 _GroundTransparency;
		uniform float _TransparencyGradient;
		uniform float _TransparencyPower;

		void vertexDataFunc( inout appdata_full v, out Input o )
		{
			UNITY_INITIALIZE_OUTPUT( Input, o );
			float4 ase_positionOS4f = v.vertex;
			o.ase_positionOS4f = ase_positionOS4f;
		}

		void surf( Input i , inout SurfaceOutputStandardSpecular o )
		{
			float2 uv_TextureSample2 = i.uv_texcoord * _TextureSample2_ST.xy + _TextureSample2_ST.zw;
			float4 color749 = IsGammaSpace() ? float4(0,1,1,1) : float4(0,1,1,1);
			float2 uv_TextureSample0 = i.uv_texcoord * _TextureSample0_ST.xy + _TextureSample0_ST.zw;
			float4 lerpResult750 = lerp( float4( 0,0,0,0 ) , ( tex2D( _TextureSample2, uv_TextureSample2 ) * _COLOR ) , saturate( ( 1.0 - ( ( distance( color749.rgb , tex2D( _TextureSample0, uv_TextureSample0 ).rgb ) - 0.1 ) / max( 0.0 , 1E-05 ) ) ) ));
			o.Albedo = lerpResult750.rgb;
			float4 temp_output_741_0 = ( _EmissionIntensity * _EmissionColor );
			o.Emission = (( _EMISSIONONOFF )?( temp_output_741_0 ):( float4( 0,0,0,0 ) )).rgb;
			float3 temp_cast_4 = (0.0).xxx;
			o.Specular = temp_cast_4;
			float4 ase_positionOS4f = i.ase_positionOS4f;
			float clampResult731 = clamp( ( (0.5 + (ase_positionOS4f.x - 0.0) * (2.0 - 0.5) / (1.0 - 0.0)) * _TransparencyGradient ) , 0.1 , 1.0 );
			float3 lerpResult734 = lerp( _TopTransparency , _GroundTransparency , clampResult731);
			float3 Gradient736 = lerpResult734;
			float3 temp_cast_5 = (_TransparencyPower).xxx;
			o.Alpha = pow( Gradient736 , temp_cast_5 ).x;
		}

		ENDCG
	}
	CustomEditor "AmplifyShaderEditor.MaterialInspector"
}
/*ASEBEGIN
Version=19801
Node;AmplifyShaderEditor.CommentaryNode;726;1377.3,-1634.172;Inherit;False;1754.419;983.1141;GRADIENT;10;736;734;733;732;731;730;729;728;755;756;GRADIENT;1,1,1,1;0;0
Node;AmplifyShaderEditor.PosVertexDataNode;727;1153.3,-1106.172;Inherit;False;1;0;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.TFHCRemapNode;729;1489.3,-1154.172;Inherit;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;3;FLOAT;0.5;False;4;FLOAT;2;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;728;1409.3,-946.1717;Float;False;Property;_TransparencyGradient;TransparencyGradient ;6;1;[HDR];Create;True;0;0;0;False;0;False;0.6787593;5;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;730;1777.3,-1186.172;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.ClampOpNode;731;2256,-1184;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0.1;False;2;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;732;1473.3,-1378.172;Float;False;Property;_TopTransparency;Top Transparency;4;0;Create;True;0;0;0;False;0;False;0,0,0,1;0.01743852,0.5754717,0,1;False;False;0;6;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ColorNode;733;1472,-1568;Float;False;Property;_GroundTransparency;Ground  Transparency;5;0;Create;True;0;0;0;False;0;False;1,1,1,1;0.05298166,0.3490566,0,1;False;False;0;6;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.CommentaryNode;737;1450.1,189.8283;Inherit;False;1091.294;567.5101;Comment;6;753;752;744;743;742;741;ORE EMISSION;1,1,1,1;0;0
Node;AmplifyShaderEditor.CommentaryNode;735;17.2998,-514.1717;Inherit;False;483.4482;271.3363;Comment;1;745;;1,1,1,1;0;0
Node;AmplifyShaderEditor.LerpOp;734;2577.3,-1490.172;Inherit;True;3;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT;0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.ColorNode;744;1489.3,349.8283;Inherit;False;Property;_EmissionColor;Emission Color;2;1;[HDR];Create;True;0;0;0;False;0;False;1,0.9248579,0,0;7.999999,1.335938,0,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.SamplerNode;745;113.2998,-466.1717;Inherit;True;Property;_TextureSample2;Texture Sample 2;9;1;[HideInInspector];Create;True;0;0;0;False;0;False;-1;f7390e40451b1494fbe67eb39e53d4ec;f7390e40451b1494fbe67eb39e53d4ec;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.SamplerNode;748;65.2998,-114.1717;Inherit;True;Property;_TextureSample0;Texture Sample 0;8;1;[HideInInspector];Create;True;0;0;0;False;0;False;-1;6bb85a5d9f66498428d452f1d30c189c;6bb85a5d9f66498428d452f1d30c189c;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ColorNode;749;417.2998,-34.17169;Inherit;False;Constant;_Color24;Color 24;53;0;Create;True;0;0;0;False;0;False;0,1,1,1;0,0,0,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.ColorNode;751;609.2998,-370.1717;Inherit;False;Property;_COLOR;COLOR;0;1;[HDR];Create;True;0;0;0;False;0;False;0.3962264,0.3391397,0.2710039,0;0.9056604,0.6815338,0.4229263,0;True;True;0;6;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4;FLOAT3;5
Node;AmplifyShaderEditor.RangedFloatNode;752;1488,272;Inherit;False;Property;_EmissionIntensity;Emission Intensity;3;0;Create;True;0;0;0;False;0;False;1;5;0;10;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;756;2432,-752;Inherit;False;Property;_TransparencyPower;Transparency Power;7;0;Create;True;0;0;0;False;0;False;5.015862;4.5;0;10;0;1;FLOAT;0
Node;AmplifyShaderEditor.RegisterLocalVarNode;736;2640,-1104;Inherit;True;Gradient;-1;True;1;0;FLOAT3;0,0,0;False;1;FLOAT3;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;741;1793.3,333.8283;Inherit;True;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;746;913.2998,-466.1717;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.FunctionNode;747;705.2998,-114.1717;Inherit;True;Color Mask;-1;;117;eec747d987850564c95bde0e5a6d1867;0;4;1;FLOAT3;0,0,0;False;3;FLOAT3;0,0,0;False;4;FLOAT;0.1;False;5;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;755;2896,-912;Inherit;False;False;2;0;FLOAT3;0,0,0;False;1;FLOAT;1;False;1;FLOAT3;0
Node;AmplifyShaderEditor.WorldPosInputsNode;738;922.9579,-1419.525;Inherit;False;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.WorldToObjectTransfNode;739;1194.958,-1304.325;Inherit;False;1;0;FLOAT4;0,0,0,1;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.VertexColorNode;742;1809.3,557.8283;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ToggleSwitchNode;743;2321.3,365.8283;Inherit;False;Property;_EMISSIONONOFF;EMISSION ON/OFF;1;0;Create;True;0;0;0;False;0;False;1;True;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;753;2081.3,477.8283;Inherit;True;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.LerpOp;750;2800,-592;Inherit;False;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;754;3072,-928;Inherit;False;Constant;_Smoothness;Smoothness;2;0;Create;True;0;0;0;False;0;False;0;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;725;3568,-976;Float;False;True;-1;3;AmplifyShaderEditor.MaterialInspector;0;0;StandardSpecular;Polytope Studio/ PT_Medieval Modular NPC Transparent Shader PBR;False;False;False;False;False;False;False;False;False;False;False;False;False;False;True;True;False;False;True;True;False;Back;1;False;;3;False;_EmissionIntensity;False;1E-05;False;_EmissionIntensity;1;False;;True;3;Transparent;0.1;True;False;0;False;Transparent;;Transparent;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;False;2;5;False;_Smoothness;10;False;;2;5;False;_Gradient;10;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;-1;-1;-1;-1;0;False;0;0;False;;-1;0;False;_Gradient;0;0;0;False;0.1;False;;0;False;;False;17;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT3;0,0,0;False;4;FLOAT;0;False;5;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;16;FLOAT4;0,0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;729;0;727;1
WireConnection;730;0;729;0
WireConnection;730;1;728;0
WireConnection;731;0;730;0
WireConnection;734;0;732;0
WireConnection;734;1;733;0
WireConnection;734;2;731;0
WireConnection;736;0;734;0
WireConnection;741;0;752;0
WireConnection;741;1;744;0
WireConnection;746;0;745;0
WireConnection;746;1;751;0
WireConnection;747;1;748;0
WireConnection;747;3;749;0
WireConnection;755;0;736;0
WireConnection;755;1;756;0
WireConnection;739;0;738;0
WireConnection;743;1;741;0
WireConnection;753;0;741;0
WireConnection;753;1;742;4
WireConnection;750;1;746;0
WireConnection;750;2;747;0
WireConnection;725;0;750;0
WireConnection;725;2;743;0
WireConnection;725;3;754;0
WireConnection;725;9;755;0
ASEEND*/
//CHKSM=B3B1C8EC9BDEF605CD2560A494FEC9B073D36DD4