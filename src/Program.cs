using Raylib_cs;

namespace Hanoj;

public struct Koordinati
{
    int x;
    int y;
}

internal static class Program
{
    [System.STAThread]
    public static void Main()
    {
        Raylib.InitWindow(800, 480, "Hanojske kule");

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.White);

            Raylib.DrawText("Hello world!", 12, 12, 20, Color.Black);

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}