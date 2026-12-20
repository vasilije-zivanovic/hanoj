using Raylib_cs;

namespace Hanoj;

public class Igra
{
    public Disk? IzabranDisk;
    public Kula? zadnjaKula;
    public int potez;
    public List<Kula> kule = new List<Kula>();
    public bool pobeda;

    private int brojDiska;
    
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