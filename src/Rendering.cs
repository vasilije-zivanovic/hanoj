using Raylib_cs;

namespace Hanoj;

public struct Koordinati
{
    public int x;
    public int y;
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