namespace LaGranja.Models
{
    using LaGranja.Interfaces;

    public class Ornitorrinco : IAnimal, IOviparo, INadador
    {
        public void Respirar()
        {
            Console.WriteLine("El ornitorrinco está respirando por su pico.");
        }

        public void Comer()
        {
            Console.WriteLine("El ornitorrinco está comiendo insectos.");
        }

        public void Dormir()
        {
            Console.WriteLine("El ornitorrinco duerme en su madriguera.");
        }

        public void Hablar()
        {
            Console.WriteLine("El ornitorrinco hace un sonido peculiar.");
        }

        public void PonerHuevos()
        {
            Console.WriteLine("El ornitorrinco está poniendo un huevo.");
        }

        public void HacerNidos()
        {
            Console.WriteLine("El ornitorrinco está haciendo un nido.");
        }

        public void Nadar()
        {
            Console.WriteLine("El ornitorrinco está nadando.");
        }
    }
}

