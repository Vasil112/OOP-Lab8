using System;

namespace OOPLib
{
    public class Liquid : IComparable<Liquid>
    {
        public string Name { get; set; }
        public double Density { get; private set; }           
        public double SurfaceTension { get; private set; }     

        public Liquid()
        {
            Name = "Невідома рідина";
            Density = 1000;          
            SurfaceTension = 72;   
        }

        public Liquid(string name, double density, double surfaceTension)
        {
            Name = name;
            Density = density;
            SurfaceTension = surfaceTension;
        }

        public Liquid(double density, double surfaceTension)
            : this("Невідома рідина", density, surfaceTension)
        {
        }

        public Liquid(Liquid other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Name = other.Name;
            Density = other.Density;
            SurfaceTension = other.SurfaceTension;
        }

        public void ChangeDensity(double newDensity)
        {
            if (newDensity <= 0)
                throw new ArgumentOutOfRangeException(nameof(newDensity), "Густина повинна бути більшою за нуль.");
            Density = newDensity;
        }

        public void ChangeSurfaceTension(double newSurfaceTension)
        {
            if (newSurfaceTension <= 0)
                throw new ArgumentOutOfRangeException(nameof(newSurfaceTension), "Поверхневий натяг повинен бути більшим за нуль.");
            SurfaceTension = newSurfaceTension;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("Рідина:");
            Console.WriteLine($"  Назва: {Name}");
            Console.WriteLine($"  Густина: {Density} кг/м³");
            Console.WriteLine($"  Поверхневий натяг: {SurfaceTension} мН/м");
        }

        public int CompareTo(Liquid other)
        {
            if (other == null) return 1;
            return Density.CompareTo(other.Density);
        }

        public static int CompareBySurfaceTension(Liquid a, Liquid b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;
            return a.SurfaceTension.CompareTo(b.SurfaceTension);
        }

        public override bool Equals(object obj)
        {
            if (obj is not Liquid other) return false;
            return Name == other.Name &&
                   Density.Equals(other.Density) &&
                   SurfaceTension.Equals(other.SurfaceTension);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Density, SurfaceTension);
        }
    }
}
