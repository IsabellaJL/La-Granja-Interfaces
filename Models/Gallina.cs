namespace LaGranja.Models
{
    using LaGranja.Interfaces;

    public class Gallina : IAnimal, IOviparo, IVolador
    {
        public void Respirar()
        {
            Console.WriteLine("La gallina está respirando por su pico.");
        }

        public void Comer()
        {
            Console.WriteLine("La gallina está comiendo granos.");
        }

        public void Dormir()
        {
            Console.WriteLine("La gallina duerme en el gallinero.");
        }

        public void Hablar()
        {
            Console.WriteLine("La gallina hace cluck.");
        }

        public void Volar()
        {
            Console.WriteLine("La gallina puede volar cortas distancias.");
        }

        public void PonerHuevos()
        {
            Console.WriteLine("La gallina está poniendo un huevo.");
        }

        public void HacerNidos()
        {
            Console.WriteLine("La gallina está haciendo un nido.");
        }
    }
}