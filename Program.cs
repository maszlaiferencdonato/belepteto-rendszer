namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1.feladat)
            string[] sorok = File.ReadAllLines("bedat.txt");


            //2.feladat)
            string elsoIdo = "";
            for (int i = 0; i < sorok.Length; i++)
            {
                string[] adatok = sorok[i].Split(' ');
                if (adatok[2] == "1") 
                {
                    elsoIdo = adatok[1];
                    break; 
                }
            }

            string utolsoIdo = "";
            for (int i = sorok.Length - 1; i >= 0; i--)
            {
                string[] adatok = sorok[i].Split(' ');
                if (adatok[2] == "2") 
                {
                    utolsoIdo = adatok[1];
                    break; 
                }
            }

            Console.WriteLine("2. feladat");
            Console.WriteLine($"Az első tanuló {elsoIdo}-kor lépett be a főkapun.");
            Console.WriteLine($"Az utolsó tanuló {utolsoIdo}-kor lépett ki a főkapun.");


            //4.feladat)
            int ebedelokSzamlalo = 0;

            for (int i = 0; i < sorok.Length; i++)
            {
                string[] adatok = sorok[i].Split(' ');
                
                if (adatok[2] == "3")
                {
                    ebedelokSzamlalo++;
                }
            }

            Console.WriteLine("4. feladat");
            Console.WriteLine($"A menzán aznap {ebedelokSzamlalo} tanuló ebédelt.");


            //5.feladat)
            List<string> kolcsonzok = new List<string>();

            for (int i = 0; i < sorok.Length; i++)
            {
                string[] adatok = sorok[i].Split(' ');
                if (adatok[2] == "4") 
                {
                    string aktTanulo = adatok[0];
                    
                    if (!kolcsonzok.Contains(aktTanulo))
                    {
                        kolcsonzok.Add(aktTanulo);
                    }
                }
            }

            int kolcsonzesekSzama = kolcsonzok.Count;

            Console.WriteLine("5. feladat");
            Console.WriteLine($"Aznap {kolcsonzesekSzama} tanuló kölcsönzött a könyvtárban.");

            
            if (kolcsonzesekSzama > ebedelokSzamlalo)
            {
                Console.WriteLine("Többen voltak, mint a menzán.");
            }
            else
            {
                Console.WriteLine("Nem voltak többen, mint a menzán.");
            }
        }
    }
}
