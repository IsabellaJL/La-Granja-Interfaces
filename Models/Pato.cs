namespace LaGranja.Models
{
    using LaGranja.Interfaces;

    public class Pato : IAnimal, IOviparo, INadador, IVolador
    {
        public void Respirar()
        {
            Console.WriteLine("El pato está respirando por su pico.");
        }

        public void Comer()
        {
            Console.WriteLine("El pato está comiendo semillas.");
        }

        public void Dormir()
        {
            Console.WriteLine("El pato ya no está durmiendo.");
        }

        public void Hablar()
        {
            Console.WriteLine("El pato hace quack.");
        }

        public void Volar()
        {
            Console.WriteLine("El pato está volando sobre el lago.");
        }

        public void PonerHuevos()
        {
            Console.WriteLine("El pato está poniendo un huevo.");
        }

        public void HacerNidos()
        {
            Console.WriteLine("El pato está haciendo un nido.");
        }

        public void Nadar()
        {
            Console.WriteLine("El pato está nadando.");
        }
    }
}