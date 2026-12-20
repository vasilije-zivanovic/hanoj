using System.Runtime.InteropServices;
using Raylib_cs;

namespace Hanoj;

public struct Koordinati
{
    public int x;
    public int y;
}

public class Igra
{
    public Disk? IzabranDisk;
    public Kula? zadnjaKula;
    public int potez;
    public List<Kula> kule = new List<Kula>();
    private int brojDiska;
    public bool pobeda;
    public Igra(int k)
    {
        brojDiska = k;
        kule.Add(new Kula(new Koordinati{x=150,y=220},this));
        kule.Add(new Kula(new Koordinati{x=Rendering.VELICINA_EKRANA.x/2,y=220}, this));
        kule.Add(new Kula(new Koordinati{x=Rendering.VELICINA_EKRANA.x-150,y=220}, this));

        for (int i = 0; i < k; i++)
        {
            kule[0].DodajDisk(new Disk(k-i));
        }
    }

    public bool ProveriPobedu()
    {
        int i = 0;
        foreach (Kula kula in kule)
        {
            if (i==0) { i++; continue; }
            if (kula.Diskovi.Count == brojDiska) {return true;}
            i++;
        }
        return false;
    }
}   

public static class Rendering
{
    static readonly int RASTOJANJE_DISKA = 10;
    static readonly int DEBLJINA_DISKA = 25;
    public static readonly Koordinati VELICINA_EKRANA = new Koordinati {x = 800, y = 400};
    public static readonly Koordinati VELICINA_KULE = new Koordinati {x=10,y=300};

    public static Color RandBoja()
    {
        Random random = new Random();

        return new Color(
            random.Next(256),
            random.Next(256),
            random.Next(256),
            255
        );
    }

    // centriran na pos, sa velicinom vel
    static void Kvadrat(Koordinati pos, Koordinati vel, Color boja)
    {
        Raylib.DrawRectangle(pos.x-vel.x/2,pos.y - vel.y/2,vel.x,vel.y,boja);
    }

    static void CrtajDisk(Disk disk,Koordinati start,int broj)
    {
        Koordinati pos = start;
        pos.y -= broj * (DEBLJINA_DISKA + RASTOJANJE_DISKA);

        Koordinati velicina = new Koordinati{x = disk.Velicina*50,y=DEBLJINA_DISKA};
        Kvadrat(pos,velicina,disk.boja);
    }

    static void CrtajKulu(Kula kula)
    {
        Kvadrat(kula.pos,VELICINA_KULE,Color.Black);
        //Raylib.DrawRectangle((int)kula.povrsina.X,(int)kula.povrsina.Y,(int)kula.povrsina.Width,(int)kula.povrsina.Height,Color.DarkPurple);

        Koordinati start = kula.pos;
        start.y += VELICINA_KULE.y/2;

        int i = 0;
        foreach (Disk disk in kula.Diskovi.Reverse())
        {
            CrtajDisk(disk,start,i);
            i++;
        }
    }

    public static void Frame(Igra igra)
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.White);

        if (igra.pobeda) 
        {
            Raylib.DrawText("pobeda",VELICINA_EKRANA.x/2-200,VELICINA_EKRANA.y/2-60,60,Color.Green);
            Raylib.DrawText($"u {igra.potez} poteza",VELICINA_EKRANA.x/2-200,VELICINA_EKRANA.y/2+65,30,Color.Black);
        } 
        else
        {
            Raylib.DrawText($"potez: {igra.potez}", 12, 12, 20, Color.Black);
            if (igra.IzabranDisk is not null) CrtajDisk(igra.IzabranDisk,new Koordinati{x=Rendering.VELICINA_EKRANA.x/2,y=30},0);
            foreach (Kula kula in igra.kule)
            {
                CrtajKulu(kula);
            }
        }

        Raylib.EndDrawing();
    }
}

internal static class Program
{
    static Dictionary<KeyboardKey,int> brojevi = new Dictionary<KeyboardKey, int>()
        {
            {KeyboardKey.Two,2},
            {KeyboardKey.Three,3},
            {KeyboardKey.Four,4},
            {KeyboardKey.Five,5},
            {KeyboardKey.Six,6},
            {KeyboardKey.Seven,7},
            {KeyboardKey.Eight,8},
            {KeyboardKey.Nine,9}
        };
    [System.STAThread]
    public static void Main()
    {
        Raylib.InitWindow(Rendering.VELICINA_EKRANA.x, Rendering.VELICINA_EKRANA.y, "Hanojske kule");

        int brojDiska = 4;
        Igra igra = new Igra(brojDiska);

        while (!Raylib.WindowShouldClose())
        {
            // da li je pretisnut broj
            foreach (var broj in brojevi)
            {
                if (Raylib.IsKeyPressed(broj.Key))
                {
                    brojDiska = broj.Value;
                    igra = new Igra(brojDiska);
                    break;
                }
            }

            // da li je kliknuta neka kula
            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                if (igra.pobeda) {igra = new Igra(brojDiska);}
                foreach (Kula kula in igra.kule)
                {
                    if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(),kula.povrsina))
                    {
                        if (igra.IzabranDisk is null)
                        {
                            igra.IzabranDisk = kula.UzmiDisk();
                        } else
                        {
                            if (kula.DodajDisk(igra.IzabranDisk)) igra.IzabranDisk = null;
                        }
                        igra.zadnjaKula = kula;
                        
                        break;
                    }
                }    
            }

            igra.pobeda = igra.ProveriPobedu();

            Rendering.Frame(igra);
        }

        Raylib.CloseWindow();
    }
}