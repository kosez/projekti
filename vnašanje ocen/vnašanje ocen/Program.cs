namespace vnašanje_ocen
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            List <int> seznam = new List<int>();
            
            double vsota=0.0;
            bool i = true;
            while (i)
            {
                Console.WriteLine("Vnesi oceno, od 1 do 5. 0 pomeni konec:");
                int vnos = int.Parse(Console.ReadLine());
                if (vnos > 0)
                {
                    seznam.Add(vnos);
                }

                    if (vnos == 0)
                {
                    int dolzina = seznam.Count;
                    
                    foreach (int stevilo in seznam)
                    {
                        vsota += stevilo;
                    }
                        Console.WriteLine("Povprečje: " +  (vsota/dolzina));
                        Console.WriteLine("Najvišja ocena: " + seznam.Max());
                        Console.WriteLine("Minaimalna ocena: " + seznam.Min());
                        Console.WriteLine("Število vseh vnesenih ocen: " + dolzina);
                        i=false;
                }
                
            }
        }
    }
}
