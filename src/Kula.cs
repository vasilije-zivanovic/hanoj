using Raylib_cs;

namespace Hanoj;

public class Disk
{
    public int Velicina {get;}
    public Kula? Kula;
    public Color boja;

    public Disk(int v, Kula k)
    {
        Velicina = v;
        Kula = k;
    }

    public Disk(int v)
    {
        Velicina = v;
        boja = Rendering.RandBoja();
    }

    public static bool operator >(Disk jedan, Disk dva)=>jedan.Velicina>dva.Velicina;
    public static bool operator <(Disk jedan, Disk dva)=>jedan.Velicina>dva.Velicina;

    public bool Equals(Disk disk)
    {
        return Velicina == disk.Velicina;
    }
} 

public class Kula
{
    public Stack<Disk> Diskovi = new Stack<Disk>();
    public Koordinati pos {get;}
    public Rectangle povrsina;
    private Igra igra;

    public Kula(Koordinati p, Igra i)
    {
        pos = p; igra = i;

        int pov_startX = p.x-Rendering.VELICINA_KULE.x/2-100;
        int pov_krajX = Rendering.VELICINA_KULE.x+200;
        Rectangle pov = new Rectangle(pov_startX,p.y-Rendering.VELICINA_KULE.y/2,pov_krajX,Rendering.VELICINA_KULE.y);
        povrsina = pov;
    }

    public bool DodajDisk(Disk disk)
    {
        if (Diskovi.Count > 0 && disk > Diskovi.Peek()) return false;

        disk.Kula = this;
        Diskovi.Push(disk);
        return true;
    }

    public Disk? UzmiDisk()
    {
        if (Diskovi.Count < 1) return null;
        if (igra.zadnjaKula != this) igra.potez++;
        return Diskovi.Pop();
    }
}