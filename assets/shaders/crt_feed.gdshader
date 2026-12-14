// COMPLETELY AI GENERATED SCRIPTS


// crt_feed.gdshader
// 3D CRT screen. Mirrors crt_feed_ui.gdshader: the same effects in the same
// order, plus per-screen randomness, curved glass, rounded corners and a
// vignette.
//
// Distances are fractions of the screen rather than pixels, so they look
// the same from any distance and on any size of screen. The screen's
// proportions are read from the mesh, so the bulge and the corners stay
// round on wide or tall screens.
shader_type spatial;
render_mode unshaded;

uniform sampler2D feed_texture : source_color;
// Multiplies the picture. White = unchanged. With no feed assigned the
// picture is plain white, so this becomes the screen's base colour.
uniform vec3  screen_color : source_color                    = vec3(1.0);

// --- Per-screen randomness -------------------------------------------------
// Keeps screens that share this material from running in lockstep. Each
// screen gets its own seed from where it sits in the world, then starts its
// effects at a different moment, runs them at a slightly different speed,
// and gets slightly different strengths.
// 0 = every screen identical. 1 = up to ±10% speed and ±20% strength.
uniform float variation            : hint_range(0.0, 1.0)    = 0.3;
// Per-mesh override, under Instance Shader Parameters on the MeshInstance3D.
// -1 = seed from the mesh's position. 0 to 1 = use this seed instead. Set it
// on screens that move (a Pip-Boy, say), or their timing jumps as they move.
instance uniform float instance_seed : hint_range(-1.0, 1.0) = -1.0;

// --- Screen shape ----------------------------------------------------------
// Bulge of the glass. 0 = flat. The middle magnifies slightly and the
// corners fall away, like a curved CRT tube.
uniform float curvature            : hint_range(0.0, 1.0)    = 0.15;
// Rounded corners, as a fraction of the screen's height
uniform float corner_radius        : hint_range(0.0, 0.5)    = 0.035;
// Width of the fade into edge_color, as a fraction of the screen's height
uniform float edge_softness        : hint_range(0.0, 0.1)    = 0.005;
// Colour outside the rounded, curved screen. Match it to your bezel.
uniform vec3  edge_color : source_color                      = vec3(0.0);
// Darkening toward the edges of the glass. 0 = off.
uniform float vignette_strength    : hint_range(0.0, 1.0)    = 0.2;

// --- Signal ----------------------------------------------------------------
uniform float grain_strength      : hint_range(0.0, 1.0)    = 0.011;
uniform float flicker_speed       : hint_range(0.0, 20.0)   = 7.117;
uniform float flicker_strength    : hint_range(0.0, 1.0)    = 0.043;
uniform bool  black_and_white                                = true;
uniform float roll_speed          : hint_range(0.0, 5.0)    = 0.012;
// Fraction of the screen height the rolling band covers
uniform float roll_band_width     : hint_range(0.0, 0.5)    = 0.316;
// How far the band pushes the image down, as a fraction of the screen height
uniform float roll_displacement   : hint_range(0.0, 0.3)    = 0.008;
// 1.0 = no change, above brightens the band, below darkens it
uniform float roll_brightness     : hint_range(0.0, 2.0)    = 1.851;
// Max sideways wobble inside the band, as a fraction of the screen width
uniform float lateral_drift       : hint_range(0.0, 0.1)    = 0.06;
// Max sideways jump of the occasional glitch line, as a fraction of the
// screen width (0 = off)
uniform float glitch_offset       : hint_range(0.0, 0.2)    = 0.02;
uniform vec3  overlay_tint                                   = vec3(0.002, 0.009, 0.005);
uniform float overlay_strength    : hint_range(0.0, 1.0)    = 1.0;
// Note: at 0.0 the overlay tint and strength have no effect
uniform float screen_darkness     : hint_range(0.0, 1.0)    = 0.439;
uniform float scanline_strength   : hint_range(0.0, 1.0)    = 0.932;
// Higher = more, thinner scanlines (every 2.0 adds one dark line)
uniform float scanline_density    : hint_range(10.0, 800.0) = 54.248;

// One random value per screen, the same for every pixel of that screen
varying flat float v_seed;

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

// Per-screen random value in 0..1, different for each slot k
float screen_rand(float seed, float k) {
    return hash(seed * 113.0 + k * 17.31);
}

// 1.0 ± amount, different for each screen and each slot k
float screen_vary(float seed, float k, float amount) {
    return 1.0 + (screen_rand(seed, k) - 0.5) * 2.0 * amount;
}

void vertex() {
    // Seed from the mesh's position in the world, unless the mesh sets
    // its own. Every vertex shares the same transform, so the whole
    // screen gets one value.
    vec3 origin = MODEL_MATRIX[3].xyz;
    v_seed = instance_seed >= 0.0
        ? instance_seed
        : hash(dot(origin, vec3(12.9898, 78.233, 37.719)));
}

void fragment() {
    // --- Things that need derivatives, which must be outside any branch ---

    // Screen proportions from the mesh: how far the surface stretches per
    // unit of UV in each direction. shape is the screen's size with its
    // height scaled to 1.
    vec3  dp_dx  = dFdx(VERTEX);
    vec3  dp_dy  = dFdy(VERTEX);
    vec2  duv_dx = dFdx(UV);
    vec2  duv_dy = dFdy(UV);
    float len_u  = length(dp_dx * duv_dy.y - dp_dy * duv_dx.y);
    float len_v  = length(dp_dy * duv_dx.x - dp_dx * duv_dy.x);
    float aspect = len_v > 0.0 ? clamp(len_u / len_v, 0.1, 10.0) : 1.0;
    vec2  shape  = vec2(aspect, 1.0);

    // Screen curvature — done first so every other effect sits on the
    // curved glass. Measured against the longer side so the bulge stays
    // round, and normalised so the long edges stay flush with the screen
    // while the corners fall away.
    vec2 centered = UV - 0.5;
    vec2 p        = centered * shape / max(shape.x, shape.y);
    vec2 curved   = 0.5 + centered * (1.0 + curvature * dot(p, p)) / (1.0 + curvature * 0.25);

    // Screen border — rounded rectangle, never sharper than about a pixel
    // so it stays smooth from a distance
    float radius    = min(corner_radius, 0.5 * min(shape.x, shape.y));
    vec2  edge_q    = abs((curved - 0.5) * shape) - 0.5 * shape + radius;
    float edge_dist = length(max(edge_q, 0.0)) + min(max(edge_q.x, edge_q.y), 0.0) - radius;
    float softness  = max(edge_softness, fwidth(edge_dist));
    float edge_mask = 1.0 - smoothstep(-softness, 0.0, edge_dist);

    // Scanlines fade to an even darkening once they get thinner than the
    // pixels they're drawn on, so they don't shimmer at a distance
    float scan_cycles = fwidth(curved.y) * scanline_density * 0.5;
    float scan_fade   = 1.0 - smoothstep(0.25, 0.5, scan_cycles);

    // --- Per-screen variation ---

    // Per-screen clock — starts at a different moment and runs at a
    // slightly different speed on each screen, so they drift apart
    float t = TIME * screen_vary(v_seed, 1.0, 0.1 * variation)
            + screen_rand(v_seed, 2.0) * 1000.0 * variation;

    // Per-screen strengths
    float amt         = 0.2 * variation;
    float grain_amt   = grain_strength    * screen_vary(v_seed, 3.0, amt);
    float flicker_amt = flicker_strength  * screen_vary(v_seed, 4.0, amt);
    float disp_amt    = roll_displacement * screen_vary(v_seed, 5.0, amt);
    float drift_amt   = lateral_drift     * screen_vary(v_seed, 6.0, amt);
    float bright_amt  = (roll_brightness - 1.0) * screen_vary(v_seed, 7.0, amt);
    float band_amt    = roll_band_width   * screen_vary(v_seed, 8.0, amt);
    float scan_amt    = scanline_strength * screen_vary(v_seed, 9.0, amt);

    // Vignette — darker toward the edges of the glass
    vec2  vc       = clamp(curved, 0.0, 1.0);
    float vignette = pow(max(16.0 * vc.x * vc.y * (1.0 - vc.x) * (1.0 - vc.y), 0.0001), vignette_strength);

    vec2 uv = curved;

    // Jitter roll speed over time using noise
    float speed_noise = noise(t * 0.3) * 0.8 + 0.4;
    float band_pos    = fract(t * roll_speed * speed_noise);

    // Jitter band width per cycle
    float width_noise    = noise(floor(t * roll_speed) + 7.3) * 0.2 + band_amt;
    float dist           = fract(uv.y - band_pos);
    float band_influence = max(0.0, 1.0 - dist / width_noise);
    band_influence       = pow(band_influence, 2.0);

    // Lateral drift — zero-centred, clamped so it can't compound
    float drift_noise  = noise(t * 1.1) * 2.0 - 1.0;
    float drift_noise2 = noise(t * 2.7 + 5.1) * 2.0 - 1.0;
    float drift = (drift_noise * 0.7 + drift_noise2 * 0.3) * band_influence * drift_amt;
    drift = clamp(drift, -drift_amt, drift_amt);
    uv.x += drift;

    // Vertical displacement — wrap with fract so the image loops cleanly
    // instead of freezing at the top/bottom edge
    float disp_noise = noise(t * 0.5 + 3.3) * 0.5 + 0.75;
    uv.y = fract(uv.y + band_influence * disp_amt * disp_noise);

    // Occasional horizontal glitch burst
    float glitch_time   = floor(t * 4.0);
    float glitch_chance = hash(glitch_time);
    // Gate on a per-frame hash so the glitch fires for only ~1 frame
    // inside the 0.25s bucket rather than the whole bucket
    float glitch_frame  = hash(glitch_time + fract(t * 60.0) + 99.0);
    if (glitch_chance > 0.88 && glitch_frame > 0.96) {
        float glitch_band = hash(glitch_time + 1.0);
        float glitch_dist = abs(uv.y - glitch_band);
        if (glitch_dist < 0.025) {
            uv.x += (hash2(vec2(glitch_time, uv.y)) - 0.5) * 2.0 * glitch_offset;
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

    // Scanlines — following the rolled image and the curve of the glass.
    // Up close they're lines; far away they blend into their average.
    float scanline = sin(uv.y * scanline_density * PI) * 0.5 + 0.5;
    color.rgb *= 1.0 - scan_amt * mix(0.5, scanline, scan_fade);

    // Grain — seeded on both UV and a per-frame value so it varies
    // spatially per pixel AND changes every frame
    float noise_grain = hash2(uv + vec2(floor(t * 60.0) * 0.001));
    color.rgb += (noise_grain - 0.5) * grain_amt;

    // Flicker — noise driven
    float flicker = 1.0 - noise(t * flicker_speed) * flicker_amt;
    color.rgb *= flicker;

    // Brightness at roll front — guard against negative multiply when
    // roll_brightness < 1.0 on a strong band_influence
    float bright_noise  = noise(floor(t * roll_speed) + 13.7) * 0.6 + 0.7;
    float bright_factor = max(0.0, 1.0 + band_influence * bright_amt * bright_noise);
    color.rgb *= bright_factor;

    // Monitor overlay — lerp toward tint instead of adding, so it
    // can never compound or blow out across multiple evaluations
    color.rgb *= (1.0 - screen_darkness);
    float tint_blend = overlay_strength * screen_darkness;
    color.rgb = mix(color.rgb, overlay_tint, tint_blend);

    // Glass shape — vignette, then the rounded, curved border
    color.rgb *= vignette;
    color.rgb  = mix(edge_color, color.rgb, edge_mask);

    ALBEDO = color.rgb;
}