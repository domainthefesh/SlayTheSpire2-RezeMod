shader_type canvas_item;

uniform sampler2D pattern_texture : source_color, repeat_enable, filter_nearest;
uniform float tiling = 6.0;

void fragment() {
    COLOR = texture(pattern_texture, UV * tiling);
}
