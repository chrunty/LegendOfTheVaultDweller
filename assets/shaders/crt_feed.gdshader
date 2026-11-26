// crt_feed.gdshader
shader_type spatial;
render_mode unshaded;

uniform sampler2D feed_texture : source_color;
// Multiplies the picture. White = unchanged. With no feed assigned the
// picture is plain white, so this becomes the screen's base colour.
uniform vec3  screen_color : source_color                    = vec3(1.0);
uniform float grain_strength      : hint_range(0.0, 1.0)    = 0.12;
uniform float flicker_speed       : hint_range(0.0, 20.0)   = 6.0;
uniform float flicker_strength    : hint_range(0.0, 1.0)    = 0.07;
uniform bool  black_and_white                                = true;
uniform float roll_speed          : hint_range(0.0, 5.0)    = 0.5;
uniform float roll_band_width     : hint_range(0.0, 0.5)    = 0.15;
uniform float roll_displacement   : hint_range(0.0, 0.3)    = 0.06;
uniform float roll_brightness     : hint_range(0.0, 2.0)    = 1.4;
uniform float lateral_drift       : hint_range(0.0, 0.1)    = 0.012;
uniform vec3  overlay_tint                                   = vec3(0.002, 0.024, 0.005);
uniform float overlay_strength    : hint_range(0.0, 1.0)    = 0.45;
uniform float screen_darkness     : hint_range(0.0, 1.0)    = 0.15;
uniform float scanline_strength   : hint_range(0.0, 1.0)    = 0.34;
uniform float scanline_density    : hint_range(10.0, 800.0) = 60.0;

float hash(float n) {
    return fract(sin(n) * 43758.5453);
}

float hash2(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(float t) {
    float i = floor(t);
    float f = fract(t);
    float u = f * f * (3.0 - 2.0 * f);
    return mix(hash(i), hash(i + 1.0), u);
}

void fragment() {
    vec2 uv = UV;

    // Jitter roll speed over time using noise
    float speed_noise = noise(TIME * 0.3) * 0.8 + 0.4;
    float band_pos    = fract(TIME * roll_speed * speed_noise);

    // Jitter band width per cycle
    float width_noise    = noise(floor(TIME * roll_speed) + 7.3) * 0.2 + roll_band_width;
    float dist           = fract(uv.y - band_pos);
    float band_influence = max(0.0, 1.0 - dist / width_noise);
    band_influence       = pow(band_influence, 2.0);

    // Lateral drift — zero-centred, clamped so it can't compound
    float drift_noise  = noise(TIME * 1.1) * 2.0 - 1.0;
    float drift_noise2 = noise(TIME * 2.7 + 5.1) * 2.0 - 1.0;
    float drift = (drift_noise * 0.7 + drift_noise2 * 0.3) * band_influence * lateral_drift;
    drift = clamp(drift, -lateral_drift, lateral_drift);
    uv.x += drift;

    // Vertical displacement — wrap with fract so the image loops cleanly
    // instead of freezing at the top/bottom edge
    float disp_noise = noise(TIME * 0.5 + 3.3) * 0.5 + 0.75;
    uv.y = fract(uv.y + band_influence * roll_displacement * disp_noise);

    // Occasional horizontal glitch burst
    float glitch_time   = floor(TIME * 4.0);
    float glitch_chance = hash(glitch_time);
    // Gate on a per-frame hash so the glitch fires for only ~1 frame
    // inside the 0.25s bucket rather than the whole bucket
    float glitch_frame  = hash(glitch_time + fract(TIME * 60.0) + 99.0);
    if (glitch_chance > 0.88 && glitch_frame > 0.96) {
        float glitch_band = hash(glitch_time + 1.0);
        float glitch_dist = abs(uv.y - glitch_band);
        if (glitch_dist < 0.025) {
            uv.x += (hash2(vec2(glitch_time, uv.y)) - 0.5) * 0.04;
        }
    }

    // Clamp x only — y is already wrapped cleanly by fract above
    uv.x = clamp(uv.x, 0.0, 1.0);

    vec4 color = texture(feed_texture, uv);

    // Black and white
    if (black_and_white) {
        float luma = dot(color.rgb, vec3(0.299, 0.587, 0.114));
        color.rgb  = vec3(luma);
    }

    // Screen colour — applied after black and white so a mono feed
    // becomes a tinted phosphor picture
    color.rgb *= screen_color;

    // Scanlines — dark gaps fall between lines, not on top of them.
    // scanline near 1.0 = bright line centre, near 0.0 = dark gap
    float scanline = sin(uv.y * scanline_density * PI) * 0.5 + 0.5;
    color.rgb *= 1.0 - scanline_strength * scanline;

    // Grain — seeded on both UV and a per-frame value so it varies
    // spatially per pixel AND changes every frame
    float noise_grain = hash2(uv + vec2(floor(TIME * 60.0) * 0.001));
    color.rgb += (noise_grain - 0.5) * grain_strength;

    // Flicker — noise driven
    float flicker = 1.0 - noise(TIME * flicker_speed) * flicker_strength;
    color.rgb *= flicker;

    // Brightness at roll front — guard against negative multiply when
    // roll_brightness < 1.0 on a strong band_influence
    float bright_noise  = noise(floor(TIME * roll_speed) + 13.7) * 0.6 + 0.7;
    float bright_factor = max(0.0, 1.0 + band_influence * (roll_brightness - 1.0) * bright_noise);
    color.rgb *= bright_factor;

    // Monitor overlay — lerp toward tint instead of adding, so it
    // can never compound or blow out across multiple evaluations
    color.rgb *= (1.0 - screen_darkness);
    float tint_blend = overlay_strength * screen_darkness;
    color.rgb = mix(color.rgb, overlay_tint, tint_blend);

    ALBEDO = color.rgb;
}