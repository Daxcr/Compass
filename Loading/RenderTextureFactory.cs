using Raylib_cs;

namespace Compass.Loading;

public static class RenderTextureFactory
{
    public static unsafe RenderTexture2D LoadColourOnly(int width, int height)
    {
        uint framebufferId = Rlgl.LoadFramebuffer();
        Rlgl.EnableFramebuffer(framebufferId);

        uint textureId = Rlgl.LoadTexture(null, width, height, PixelFormat.UncompressedR8G8B8A8, 1);
        Rlgl.FramebufferAttach(framebufferId, textureId, FramebufferAttachType.ColorChannel0, FramebufferAttachTextureType.Texture2D, 0);

        Rlgl.DisableFramebuffer();

        return new RenderTexture2D
        {
            Id = framebufferId,
            Texture = new Texture2D
            {
                Id = textureId,
                Width = width,
                Height = height,
                Mipmaps = 1,
                Format = PixelFormat.UncompressedR8G8B8A8
            }
        };
    }
}
