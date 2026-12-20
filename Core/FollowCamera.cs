using System.Numerics;
using Raylib_cs;

namespace WastelandKnight.Core;

public class FollowCamera
{
    public Camera2D Camera;

    public FollowCamera(int screenWidth, int screenHeight)
    {
        Camera = new Camera2D
        {
            Offset = new Vector2(screenWidth / 2f, screenHeight * 0.65f),
            Target = new Vector2(200, 450),
            Rotation = 0f,
            Zoom = 1.5f
        };
    }

    public void Update(Vector2 playerPos, float dt)
    {
        Vector2 desired = new(playerPos.X + 80f, playerPos.Y - 40f);
        Camera.Target = Vector2.Lerp(Camera.Target, desired, 8f * dt);
    }

    public Vector2 ScreenToWorld(Vector2 screenPos) => Raylib.GetScreenToWorld2D(screenPos, Camera);
}
