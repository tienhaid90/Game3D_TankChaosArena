#ifndef POLYGON_GRADIENT_INCLUDED
#define POLYGON_GRADIENT_INCLUDED

void PolygonGradient_float(
    float2 UV,
    float Sides,
    float Radius,
    float Smoothness,
    out float Out
)
{
    // Center UV về giữa (0,0)
    float2 p = UV * 2.0 - 1.0;

    // Góc và bán kính
    float angle = atan2(p.y, p.x);
    float r = length(p);

    // Góc mỗi cạnh
    float sector = 2.0 * 3.14159265 / Sides;

    // Snap về cạnh gần nhất
    float d = cos(floor(0.5 + angle / sector) * sector - angle) * r;

    // Gradient mềm
    Out = smoothstep(Radius, Radius - Smoothness, d);
}

#endif