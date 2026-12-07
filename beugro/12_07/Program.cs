namespace _12_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dino dino1 = new Dino();

            Dino dino2 = new Dino("T-Rex");

            Dino dino3 = new Dino("Triceratops", 10, false);

            Console.WriteLine("1. dinoszaurusz:");
            Console.WriteLine(dino1.Nev);
            Console.WriteLine(dino1.Eletkor);
            Console.WriteLine(dino1.Ragadozo);

            Console.WriteLine("2. dinoszaurusz:");
            Console.WriteLine(dino2.Nev);
            Console.WriteLine(dino2.Eletkor);
            Console.WriteLine(dino2.Ragadozo);

            Console.WriteLine("3. dinoszaurusz:");
            Console.WriteLine(dino3.Nev);
            Console.WriteLine(dino3.Eletkor);
            Console.WriteLine(dino3.Ragadozo);
        }
    }
}
