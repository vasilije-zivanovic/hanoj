namespace Hanoj;

public class Disk
{
    int Velicina {get;}
    public Kula Kula;

    public Disk(int v, Kula k)
    {
        Velicina = v;
        Kula = k;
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
    Koordinati pos {get;}

    public Kula(Koordinati p)
    {
        pos = p;
    }

    public bool DodajDisk(Disk disk)
    {
        if (disk > Diskovi.Peek()) return false;
        Diskovi.Push(disk);
        return true;
    }

    public Disk UzmiDisk(Disk disk)
    {
        // proveri da li vec ima disk u buducnosti
        return Diskovi.Pop();
    }
}