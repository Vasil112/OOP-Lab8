using System;

namespace OOPLib
{
    public class Petrol : Liquid
    {
        public int OctaneNumber { get; private set; }

        public Petrol() : base()
        {
            Name = "Невідомий бензин";
            OctaneNumber = 95;
        }

        public Petrol(string name, double density, double surfaceTension, int octaneNumber)
            : base(name, density, surfaceTension)
        {
            OctaneNumber = octaneNumber;
        }

        public Petrol(string name, double density, int octaneNumber)
            : base(name, density, 25)
        {
            OctaneNumber = octaneNumber;
        }

        public Petrol(Petrol other) : base(other)
        {
            OctaneNumber = other.OctaneNumber;
        }

        public void ChangeOctaneNumber(int newValue)
        {
            if (newValue < 60 || newValue > 110)
                throw new ArgumentOutOfRangeException(nameof(newValue));
            OctaneNumber = newValue;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Бензин:");
            Console.WriteLine($"  Назва: {Name}");
            Console.WriteLine($"  Густина: {Density}");
            Console.WriteLine($"  Поверхневий натяг: {SurfaceTension}");
            Console.WriteLine($"  Октанова число: {OctaneNumber}");
        }
    }
}
