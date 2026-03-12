#version 330 core

// --------------------------------------------------
// Variables

out vec4 FragColor;

uniform float u_time;
uniform float u_progress;
uniform vec2 u_resolution;
uniform vec2 u_clickPos;
uniform sampler2D u_screenshot;


// --------------------------------------------------
// Random Number Generator - Author @patriciogv - 2015
// http://patriciogonzalezvivo.com
float random (vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898,78.233)))* 43758.5453123);
}

// 2D Noise based on Morgan McGuire @morgan3d
// https://www.shadertoy.com/view/4dS3Wd
float noise(in vec2 st) {
    vec2 i = floor(st);
    vec2 f = fract(st);

    // Four corners in 2D of a tile
    float a = random(i);
    float b = random(i + vec2(1.0, 0.0));
    float c = random(i + vec2(0.0, 1.0));
    float d = random(i + vec2(1.0, 1.0));

    // Smooth Interpolation

    // Cubic Hermine Curve.  Same as SmoothStep()
    vec2 u = f*f*(3.0-2.0*f);
    // u = smoothstep(0.,1.,f);

    // Mix 4 coorners percentages
    return mix(a, b, u.x) + (c - a)* u.y * (1.0 - u.x) + (d - b) * u.x * u.y;
}


// --------------------------------------------------
void main()
{
    // --------------------------------------------------
    // Get coordinates
    vec2 uv = gl_FragCoord.xy / u_resolution;
    vec2 texCoord = vec2(uv.x, 1.0 - uv.y);


    // --------------------------------------------------
    // Calculate position
    
    float maxRadius = max(max(u_clickPos.x, 1.0 - u_clickPos.x), max(u_clickPos.y, 1.0 - u_clickPos.y)) * 1.5;
    float minRadius = 0.0;
    
    vec2 center = u_clickPos;
    float dist = distance(uv, center);
    float angle = atan(uv.y - center.y, uv.x - center.x);
    float radius = minRadius + (u_progress * (maxRadius - minRadius));
    
    
    // --------------------------------------------------
    // Distort circle edges
    
    float noiseFreq = 20.0;
    float noiseAmp = 0.03;
    
    float burnNoise = noise(vec2(angle * noiseFreq, u_time * 2.0));
    float edgeDistortion = burnNoise * noiseAmp;
    
    float distortedRadius = radius + edgeDistortion;
    
    
    // --------------------------------------------------
    // Soften edges
    float edgeSoftness = 0.02;
    float circle = smoothstep(distortedRadius - edgeSoftness, distortedRadius + edgeSoftness, dist);
   
   
    // --------------------------------------------------
    // Set colors
    vec3 screenshotColor = texture(u_screenshot, texCoord).rgb;
    
    float blackEdge = 1.0 - smoothstep(distortedRadius - 0.03, distortedRadius, dist);
    vec3 charredBlack = vec3(0.0, 0.0, 0.0) * blackEdge;
    
    float edgeGlow = smoothstep(distortedRadius, distortedRadius + 0.015, dist) * 
                     (1.0 - smoothstep(distortedRadius + 0.015, distortedRadius + 0.025, dist));
    vec3 glowColor = vec3(1.0, 0.5, 0.0) * edgeGlow;
    
    vec3 finalColor = screenshotColor + charredBlack + glowColor;
    
    
    // --------------------------------------------------
    FragColor = vec4(finalColor, circle);
}