// COMPLETELY AI GENERATED SCRIPTS


// crt_feed_ui.gdshader
// CRT screen effect for UI. Usually laid over existing UI (Source Mode 2)
// so the panels, text and icons underneath look like they're on a curved
// phosphor monitor.
//
// Assign via a ShaderMaterial to a ColorRect or Panel sized to the screen
// opening. With more than one overlay on screen, put a BackBufferCopy
// (Copy Mode: Viewport) directly before each overlay, or later overlays
// read a stale copy of the screen.
//
// Distances are in screen pixels, so the same settings look the same on
// any size of panel.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_linear;

// --- Source ----------------------------------------------------------------
group_uniforms Source;
// Where the picture comes from:
//   0 = Feed Texture  — samples feed_texture (e.g. a camera ViewportTexture).
//   1 = Node Texture  — samples the node's own texture (TextureRect,
//                       SubViewportContainer, Panel with a StyleBoxTexture).
//   2 = Screen Behind — samples whatever is already drawn underneath.
uniform int   source_mode : hint_range(0, 2) = 2;
uniform sampler2D feed_texture : source_color;
// Does the colour maths in linear space, the same way the 3D shader does.
// Turn OFF if Project Settings > Rendering > Viewport > HDR 2D is enabled.
uniform bool  match_3d_color = true;
group_uniforms;

// --- Colour ----------------------------------------------------------------
group_uniforms Colour;
// In percent. 100 = original colour, 0 = black and white, above 100 = boosted.
uniform float saturation           : hint_range(0.0, 200.0, 1.0) = 100.0;
// Phosphor colour. Recolours what's underneath by brightness: dark areas stay
// dark, and only the lit parts (text, icons, highlights) take this colour.
// A pixel the same brightness as this colour comes out as exactly this colour.
uniform vec3  tint_color : source_color                       = vec3(0.443, 0.780, 0.306);
// 0 = original colours, 1 = everything in the tint colour
uniform float tint_amount          : hint_range(0.0, 1.0)    = 0.5;
// Overall brightness of the screen. 1.0 = unchanged.
uniform float brightness           : hint_range(0.0, 2.0)    = 1.0;
// 1.0 = fully opaque, 0.0 = invisible.
uniform float opacity              : hint_range(0.0, 1.0)    = 1.0;
// ON: also multiply by the node's own alpha (bg_color alpha, rounded corners).
uniform bool  use_node_alpha = false;
group_uniforms;

// --- Screen shape ----------------------------------------------------------
group_uniforms Shape;
// Bulge of the glass. 0 = flat. The middle magnifies slightly and the
// corners fall away, like a curved CRT tube.
uniform float curvature            : hint_range(0.0, 1.0)    = 0.15;
// Rounded corners of the visible screen, in pixels. Match your bezel.
uniform float corner_radius_px     : hint_range(0.0, 100.0)  = 20.0;
// How wide the fade to transparent is at the screen's border, in pixels
uniform float edge_softness_px     : hint_range(0.5, 30.0)   = 3.0;
// Darkening toward the edges of the glass. 0 = off.
uniform float vignette_strength    : hint_range(0.0, 1.0)    = 0.2;
group_uniforms;

// --- Scanlines -------------------------------------------------------------
group_uniforms Scanlines;
uniform float scanline_strength    : hint_range(0.0, 1.0)    = 0.253;
// Distance between scanlines, in pixels
uniform float scanline_spacing_px  : hint_range(2.0, 12.0)   = 5.8;
group_uniforms;

// --- Rolling band ----------------------------------------------------------
group_uniforms Roll;
uniform float roll_speed           : hint_range(0.0, 2.0)    = 0.023;
// Fraction of the panel height the rolling band covers
uniform float roll_band_width      : hint_range(0.0, 0.5)    = 0.478;
// How far the band pushes the picture down, in pixels
uniform float roll_displacement_px : hint_range(0.0, 40.0)   = 0.6;
// 1.0 = no change, above brightens the band, below darkens it
uniform float roll_brightness      : hint_range(0.0, 2.0)    = 1.267;
// Max sideways wobble inside the band, in pixels
uniform float lateral_drift_px     : hint_range(0.0, 10.0)   = 1.0;
group_uniforms;

// --- Noise -----------------------------------------------------------------
group_uniforms Noise;
uniform float grain_strength       : hint_range(0.0, 0.3)    = 0.002;
uniform float flicker_speed        : hint_range(0.0, 20.0)   = 0.102;
uniform float flicker_strength     : hint_range(0.0, 0.3)    = 0.013;
// Max sideways jump of the occasional glitch line, in pixels (0 = off)
uniform float glitch_offset_px     : hint_range(0.0, 40.0)   = 10.0;
group_uniforms;

// --- Per-panel randomness --------------------------------------------------
group_uniforms Variation;
// Keeps panels that share this material from running in lockstep. Each panel
// gets its own seed from where it sits on screen, then starts its effects at
// a different moment, runs them at a slightly different speed, and gets
// slightly different strengths.
// 0 = every panel identical. 1 = up to ±10% speed and ±20% strength.
uniform float variation            : hint_range(0.0, 1.0)    = 0.3;
group_uniforms;

const vec3 LUMA = vec3(0.299, 0.587, 0.114);

// One random value per panel, the same for every pixel of that panel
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

// Per-panel random value in 0..1, different for each slot k
float panel_rand(float seed, float k) {
    return hash(seed * 113.0 + k * 17.31);
}

// 1.0 ± amount, different for each panel and each slot k
float panel_vary(float seed, float k, float amount) {
    return 1.0 + (panel_rand(seed, k) - 0.5) * 2.0 * amount;
}

vec3 srgb_to_linear(vec3 c) {
    return mix(pow((c + 0.055) / 1.055, vec3(2.4)), c / 12.92, lessThan(c, vec3(0.04045)));
}

vec3 linear_to_srgb(vec3 c) {
    c = max(c, vec3(0.0));
    return mix(1.055 * pow(c, vec3(1.0 / 2.4)) - 0.055, c * 12.92, lessThan(c, vec3(0.0031308)));
}

void vertex() {
    // Seed from the node's position on the canvas. Every vertex of a node
    // shares the same transform, so the whole panel gets one value.
    v_seed = hash2(MODEL_MATRIX[3].xy * 0.0137);
}

void fragment() {
    // Derivatives must be taken outside any branch.
    // Size of this node in pixels (how many pixels one unit of UV spans).
    vec2 px_size = 1.0 / vec2(abs(dFdx(UV.x)), abs(dFdy(UV.y)));
    // Screen Behind mode: how much screen UV one unit of this node's UV covers.
    vec2 uv_to_screen = vec2(dFdx(SCREEN_UV.x) / dFdx(UV.x),
                             dFdy(SCREEN_UV.y) / dFdy(UV.y));
    float node_alpha = COLOR.a;

    // Per-panel clock — starts at a different moment and runs at a slightly
    // different speed on each panel, so they drift apart over time
    float t = TIME * panel_vary(v_seed, 1.0, 0.1 * variation)
            + panel_rand(v_seed, 2.0) * 1000.0 * variation;

    // Per-panel strengths
    float amt         = 0.2 * variation;
    float grain_amt   = grain_strength       * panel_vary(v_seed, 3.0, amt);
    float flicker_amt = flicker_strength     * panel_vary(v_seed, 4.0, amt);
    float disp_amt    = roll_displacement_px * panel_vary(v_seed, 5.0, amt);
    float drift_amt   = lateral_drift_px     * panel_vary(v_seed, 6.0, amt);
    float bright_amt  = (roll_brightness - 1.0) * panel_vary(v_seed, 7.0, amt);
    float band_amt    = roll_band_width      * panel_vary(v_seed, 8.0, amt);
    float scan_amt    = scanline_strength    * panel_vary(v_seed, 9.0, amt);

    // Screen curvature — done first so every other effect sits on the
    // curved glass. Measured against the longer side so the bulge stays
    // round on non-square panels, and normalised so the long edges stay
    // flush with the panel while the corners fall away.
    vec2 centered = UV - 0.5;
    vec2 p        = centered * px_size / max(px_size.x, px_size.y);
    vec2 curved   = 0.5 + centered * (1.0 + curvature * dot(p, p)) / (1.0 + curvature * 0.25);

    // Screen border — rounded-rectangle mask in pixels, soft at the edge
    float radius    = min(corner_radius_px, 0.5 * min(px_size.x, px_size.y));
    vec2  edge_q    = abs((curved - 0.5) * px_size) - 0.5 * px_size + radius;
    float edge_dist = length(max(edge_q, 0.0)) + min(max(edge_q.x, edge_q.y), 0.0) - radius;
    float edge_mask = 1.0 - smoothstep(-edge_softness_px, 0.0, edge_dist);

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
    float drift_px = (drift_noise * 0.7 + drift_noise2 * 0.3) * band_influence * drift_amt;
    drift_px = clamp(drift_px, -drift_amt, drift_amt);
    uv.x += drift_px / px_size.x;

    // Vertical displacement — wrap with fract so the picture loops cleanly
    // instead of freezing at the top/bottom edge
    float disp_noise = noise(t * 0.5 + 3.3) * 0.5 + 0.75;
    uv.y = fract(uv.y + band_influence * disp_amt * disp_noise / px_size.y);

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
            uv.x += (hash2(vec2(glitch_time, uv.y)) - 0.5) * 2.0 * glitch_offset_px / px_size.x;
        }
    }

    // Clamp x only — y is already wrapped cleanly by fract above
    uv.x = clamp(uv.x, 0.0, 1.0);

    vec4 color;
    if (source_mode == 1) {
        color = texture(TEXTURE, uv);
    } else if (source_mode == 2) {
        color = texture(screen_texture, SCREEN_UV + (uv - UV) * uv_to_screen);
    } else {
        color = texture(feed_texture, uv);
    }

    if (match_3d_color) {
        color.rgb = srgb_to_linear(color.rgb);
    }

    // Saturation — blend between greyscale and the original colour,
    // or push past it when above 100%
    float luma = dot(color.rgb, LUMA);
    color.rgb  = max(mix(vec3(luma), color.rgb, saturation * 0.01), 0.0);

    // Scanlines — one dark line every scanline_spacing_px pixels, following
    // the rolled picture and the curve of the glass
    float scanline = sin(uv.y * px_size.y * TAU / scanline_spacing_px) * 0.5 + 0.5;
    color.rgb *= 1.0 - scan_amt * scanline;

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

    // Tint — recolour as a single-colour phosphor picture. Done after the
    // scanlines, grain and roll so they take the tint too. The tint is
    // scaled by each pixel's brightness, so black stays black and only
    // the lit parts turn the tint colour.
    vec3 tint = match_3d_color ? srgb_to_linear(tint_color) : tint_color;
    tint /= max(dot(tint, LUMA), 0.0001);
    float lit = dot(max(color.rgb, vec3(0.0)), LUMA);
    color.rgb = mix(color.rgb, lit * tint, tint_amount);

    color.rgb *= brightness;

    // Glass shape — vignette darkens toward the edges
    color.rgb *= vignette;

    if (match_3d_color) {
        color.rgb = linear_to_srgb(color.rgb);
    }

    // Outside the rounded, curved screen border fades to transparent,
    // so whatever is underneath (the bezel) shows through
    float alpha = opacity * edge_mask * (use_node_alpha ? node_alpha : 1.0);
    COLOR = vec4(color.rgb, alpha);
}