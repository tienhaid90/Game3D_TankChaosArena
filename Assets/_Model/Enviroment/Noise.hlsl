#ifndef PERLIN_NOISE_INCLUDED
#define PERLIN_NOISE_INCLUDED

// Hash function
float2 hash(float2 p)
{
    p = float2(dot(p, float2(127.1, 311.7)),
               dot(p, float2(269.5, 183.3)));
    return frac(sin(p) * 43758.5453);
}

// Fade curve (smooth interpolation)
float fade(float t)
{
    return t * t * t * (t * (t * 6 - 15) + 10);
}

void PerlinNoise_float(
    float2 UV,
    float Scale,
    float Persistence,
    float Roughness,
    float Octaves,
    out float Out
)
{
    float amplitude = 1.0;
    float frequency = Scale;
    float noise = 0.0;

    for (int i = 0; i < (int) Octaves; i++)
    {
        float2 p = UV * frequency;

        float2 i0 = floor(p);
        float2 f0 = frac(p);

        float2 g00 = hash(i0 + float2(0, 0)) * 2 - 1;
        float2 g10 = hash(i0 + float2(1, 0)) * 2 - 1;
        float2 g01 = hash(i0 + float2(0, 1)) * 2 - 1;
        float2 g11 = hash(i0 + float2(1, 1)) * 2 - 1;

        float v00 = dot(g00, f0 - float2(0, 0));
        float v10 = dot(g10, f0 - float2(1, 0));
        float v01 = dot(g01, f0 - float2(0, 1));
        float v11 = dot(g11, f0 - float2(1, 1));

        float2 u = float2(fade(f0.x), fade(f0.y));

        float nx0 = lerp(v00, v10, u.x);
        float nx1 = lerp(v01, v11, u.x);
        float nxy = lerp(nx0, nx1, u.y);

        noise += nxy * amplitude;

        amplitude *= Persistence;
        frequency *= Roughness;
    }

    // Normalize về 0–1
    Out = noise * 0.5 + 0.5;
}

// Hash 1D → 3D (deterministic random)
float3 hash31(float p)
{
    float3 p3 = frac(float3(p, p, p) * float3(0.1031, 0.11369, 0.13787));
    p3 += dot(p3, p3.yzx + 19.19);
    return frac(float3(
        (p3.x + p3.y) * p3.z,
        (p3.x + p3.z) * p3.y,
        (p3.y + p3.z) * p3.x
    ));
}

// Custom Function cho Shader Graph
void RandidTo3d_float(float Value, out float3 Out)
{
    Out = hash31(Value);
}

#endif