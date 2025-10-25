#pragma multi_compile _ _MAIN_LIGHT_SHADOWS
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#ifndef LIGHTING_CEL_SHADED_INCLUDED
#define LIGHTING_CEL_SHADED_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

#ifndef SHADERGRAPH_PREVIEW
struct EdgeConstants
{
    float edgeDiffuse;
    float edgeSpecular;
    float edgeSpecularOffset;
    float edgeDistanceAttenuation;
    float edgeShadowAttenuation;
    float edgeRim;
    float edgeRimOffset;
};
struct SurfaceVariables
{
    float3 normal;
    float3 view;
    float smoothness;
    float shininess;
    float rimThreshold;
    EdgeConstants ec;
};

float3 CalculateCelShading(Light l, SurfaceVariables s)
{
    float shadowAttenuationSmoothStepped =
        smoothstep(0.0f, s.ec.edgeShadowAttenuation, l.shadowAttenuation);
    float distanceAttenuationSmoothStepped =
        smoothstep(0.0f, s.ec.edgeDistanceAttenuation, l.distanceAttenuation);
    float attenuation = shadowAttenuationSmoothStepped * distanceAttenuationSmoothStepped;
    float diffuse = saturate(dot(s.normal, l.direction));
    diffuse *= attenuation;
    
    float3 halfway = SafeNormalize(l.direction + s.view);
    float specular = saturate(dot(s.normal, halfway));
    specular = pow(specular, s.shininess);
    specular *= diffuse * s.smoothness;
    
    float rim = 1 - dot(s.view, s.normal);
    rim *= pow(diffuse, s.rimThreshold);

    diffuse = smoothstep(0.0f, s.ec.edgeDiffuse, diffuse);
    specular = s.smoothness *
        smoothstep(
            (1-s.smoothness) * s.ec.edgeSpecular + s.ec.edgeSpecularOffset,
            s.ec.edgeSpecular + s.ec.edgeSpecularOffset,
            specular); 
    rim = s.smoothness * smoothstep(
        s.ec.edgeRim - 0.5f * s.ec.edgeRimOffset,
        s.ec.edgeRim + 0.5f * s.ec.edgeRimOffset,
        rim);
    return l.color * (diffuse + max(specular, rim));
}
#endif

void LightingCelShaded_float(float edgeDiffuse, float edgeSpecular, float edgeSpecularOffset,
    float edgeDistanceAttenuation, float edgeShadowAttenuation, float edgeRim, float edgeRimOffset, float3 position,
    float rimThreshold, float smoothness, float3 normal, float3 view, out float3 color)
{
    #if defined(SHADERGRAPH_PREVIEW)
    
    
    #else
    SurfaceVariables surface;
    surface.normal = normal;
    surface.view = SafeNormalize(view);
    surface.smoothness = smoothness;
    surface.shininess = exp2(10 * smoothness + 1);
    surface.rimThreshold = rimThreshold;
    surface.ec.edgeDiffuse = edgeDiffuse;
    surface.ec.edgeSpecular = edgeSpecular;
    surface.ec.edgeSpecularOffset = edgeSpecularOffset;
    surface.ec.edgeDistanceAttenuation = edgeDistanceAttenuation;
    surface.ec.edgeShadowAttenuation = edgeShadowAttenuation;
    surface.ec.edgeRim = edgeRim;
    surface.ec.edgeRimOffset = edgeRimOffset;

    
    float4 shadowCoord = TransformWorldToShadowCoord(position);

    
    Light light = GetMainLight(shadowCoord);
    color = CalculateCelShading(light, surface);
    
    #endif
    
    int pixelLightCount = GetAdditionalLightsCount();
    for (int i = 0; i < pixelLightCount; i++)
    {
        light = GetAdditionalLight(i, position, false);
        color += CalculateCelShading(light, surface);
    }
    
}
#endif