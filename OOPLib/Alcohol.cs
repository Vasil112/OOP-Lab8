using System;

namespace OOPLib
{
    public class Alcohol : Liquid
    {
        public double Strength { get; private set; }

        public Alcohol() : base()
        {
            Name = "Невідомий спирт";
            Strength = 40;
        }

        public Alcohol(string name, double density, double surfaceTension, double strength)
            : base(name, density, surfaceTension)
        {
            Strength = strength;
        }

        public Alcohol(string name, double density, double strength)
            : base(name, density, 25)   
        {
            Strength = strength;
        }

        public Alcohol(Alcohol other) : base(other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Strength = other.Strength;
        }

        public void ChangeStrength(double newStrength)
        {
            if (newStrength < 0 || newStrength > 100)
                throw new ArgumentOutOfRangeException(nameof(newStrength), "Міцність повинна бути в діапазоні 0–100%.");
            Strength = newStrength;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Спирт:");
            Console.WriteLine($"  Назва: {Name}");
            Console.WriteLine($"  Густина: {Density} кг/м³");
            Console.WriteLine($"  Поверхневий натяг: {SurfaceTension} мН/м");
            Console.WriteLine($"  Міцність: {Strength} %");
        }
    }
}
