namespace LaGranja.Models
{
    using LaGranja.Interfaces;

    public class Perro : IAnimal
    {
        public void Respirar()
        {
            Console.WriteLine("El perro está respirando por su nariz.");
        }

        public void Comer()
        {
            Console.WriteLine("El perro está comiendo croquetas.");
        }

        public void Dormir()
        {
            Console.WriteLine("El perro duerme 6 horas.");
        }

        public void Hablar()
        {
            Console.WriteLine("El perro está ladrando.");
        }
    }
}