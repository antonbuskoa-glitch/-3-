using System.Drawing;
using System.Numerics;

abstract class ZhiviOrganizm
{
    public double energy { get; protected set; }
    public int age { get; protected set; }
    public double size { get; protected set; }
    protected ZhiviOrganizm(double energy, double size)
    {
        this.energy = energy;
        this.size = size;
        this.age = 0;
    }
    public void smert()
    {
        energy = 0;
    }
    public virtual void zroslinya()
    {
        age++;
        energy -= 1;
    }
    public bool isAlive => energy > 0;
}
interface IReproducible
{
    ZhiviOrganizm reproduce();
}
interface IPredator
{
    void hizhak(ZhiviOrganizm prey);
}
class roslina : ZhiviOrganizm, IReproducible
{
    public double PhotosynthesisRate { get; }

    public roslina(double energy, double size, double rate)
        : base(energy, size)
    {
        PhotosynthesisRate = rate;
    }

    public void Photosynthesize()
    {
        energy += PhotosynthesisRate;
    }

    public ZhiviOrganizm reproduce()
    {
        return new roslina(energy / 2, size / 2, PhotosynthesisRate);
    }
}
    class tvarina : ZhiviOrganizm, IReproducible, IPredator
    {
        public double speed { get; }

        public tvarina(double energy, double size, double speed)
            : base(energy, size)
        {
            speed = speed;
        }

        public void hizhak(ZhiviOrganizm prey)
        {
            if (prey.isAlive)
            {
                energy += prey.energy;
                prey.smert();            
            }
        }

        public ZhiviOrganizm reproduce()
        {
            return new tvarina(energy / 2, size / 2, speed);
        }
    }
    class microOrganism : ZhiviOrganizm, IReproducible
    {
        public double dilinya { get; }

        public microOrganism(double energy, double size, double rate)
            : base(energy, size)
        {
        dilinya = rate;
        }

        public ZhiviOrganizm reproduce()
        {
            return new microOrganism(energy / 2, size / 2, dilinya);
        }
    }
class Ecosistema
{
    private List<ZhiviOrganizm> organisms = new List<ZhiviOrganizm>();

    public void AddOrganism(ZhiviOrganizm organism)
    {
        organisms.Add(organism);
    }
    public void SimulateKrok()
    {
        foreach (var org in organisms)
        {
            org.zroslinya();

            if (org is roslina plant)
                plant.Photosynthesize();
        }
        foreach (var predator in organisms.OfType<IPredator>())
        {
            var prey = organisms.FirstOrDefault(o => o != predator && o.isAlive);
            if (prey != null)
                predator.hizhak(prey);
        }
        organisms.RemoveAll(o => !o.isAlive);
    }

    public void ShowStatic()
    {
        Console.WriteLine($"організмів в екосистемі: {organisms.Count}");
    }
}
class Program
{
    static void Main()
    {
        Ecosistema ecosystem = new Ecosistema();

        ecosystem.AddOrganism(new roslina(10, 2, 3));
        ecosystem.AddOrganism(new tvarina(20, 5, 10));
        ecosystem.AddOrganism(new microOrganism(5, 0.5, 2));

        ecosystem.ShowStatic();
        ecosystem.SimulateKrok();
        ecosystem.ShowStatic();
    }
}