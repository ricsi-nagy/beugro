namespace _11_30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Könyv konyv1 = new Könyv();

            Könyv konyv2 = new Könyv("Egy Ropi Naplója");

            Könyv konyv3 = new Könyv("Jókai Mór", "Az arany ember", 350);

            Console.WriteLine("1. könyv:");
            Console.WriteLine(konyv1.Szerzo + " - " + konyv1.Cim + " - " + konyv1.Oldalszam);

            Console.WriteLine("\n2. könyv:");
            Console.WriteLine(konyv2.Szerzo + " - " + konyv2.Cim + " - " + konyv2.Oldalszam);

            Console.WriteLine("\n3. könyv:");
            Console.WriteLine(konyv3.Szerzo + " - " + konyv3.Cim + " - " + konyv3.Oldalszam);
        }
    }
}
