namespace LaGranja.Models
{
    using LaGranja.Interfaces;

    public class Avestruz : IAnimal, IOviparo
    {
        public void Respirar()
        {
            Console.WriteLine("El avestruz está respirando por su pico.");
        }

        public void Comer()
        {
            Console.WriteLine("El avestruz está comiendo hierba.");
        }

        public void Dormir()
        {
            Console.WriteLine("El avestruz duerme de pie.");
        }

        public void Hablar()
        {
            Console.WriteLine("El avestruz hace buh .");
        }

    

        public void PonerHuevos()
        {
            Console.WriteLine("El avestruz está poniendo un huevo.");
        }

        public void HacerNidos()
        {
            Console.WriteLine("El avestruz está haciendo un nido.");
        }
    }
}
