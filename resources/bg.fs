#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform float zoom;
uniform float time; // Once I let users change the background shader this should be useful. Don't abuse this.
uniform vec2 cameraPosition;

out vec4 finalColour;

// Add this to your bg shader if you want to keep the same dot effect
float CalculateDots(float dotStrength, float dotSize)
{
    // Weird aliasing artefacts start occuring, so this makes it look nicer
    if (zoom < 1.0)
        return 0.0;

    vec2 worldPosition = vec2(
        cameraPosition.x + gl_FragCoord.x / zoom,
        cameraPosition.y - gl_FragCoord.y / zoom
    );

    vec2 cellCenter = round(worldPosition / 8.0) * 8.0;
    if (distance(worldPosition, cellCenter) < dotSize)
        return dotStrength;

    return 0.0;
}

void main()
{
    vec4 colour = texture(texture0, fragTexCoord);

    colour += CalculateDots(0.4, 0.4);

    finalColour = colour * colDiffuse * fragColor;
}
