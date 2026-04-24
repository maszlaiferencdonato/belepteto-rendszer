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

            //3.feladat)
           
            StreamWriter sw = new StreamWriter("kesok.txt");

            for (int i = 0; i < sorok.Length; i++)
            {
                string[] adatok = sorok[i].Split(' ');
                string kod = adatok[0];
                string ido = adatok[1];
                int esemeny = int.Parse(adatok[2]);

                if (esemeny == 1) 
                {
                  
                    string[] idoReszek = ido.Split(':');
                    int ora = int.Parse(idoReszek[0]);
                    int perc = int.Parse(idoReszek[1]);

                   
                    int osszPerc = ora * 60 + perc;
                    if (osszPerc > 470 && osszPerc <= 495)
                    {
                        sw.WriteLine(ido + " " + kod);
                    }
                }
            }
            sw.Close();

           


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
            //6.feladat)


            //7.feladat)
            Console.WriteLine("7. feladat");
            Console.Write("Egy tanuló azonosítója= ");
            string keresettKod = Console.ReadLine();

            string TanuloBelepes = "";
            string TanuloKilepes = "";

            for (int i = 0; i < sorok.Length; i++)
            {
                string[] adatok = sorok[i].Split(' ');
                if (adatok[0] == keresettKod)
                {
                    if (adatok[2] == "1" && TanuloBelepes == "")
                    {
                        TanuloBelepes = adatok[1];
                    }
                    if (adatok[2] == "2")
                    {
                        TanuloKilepes = adatok[1];
                    }
                }
            }

            if (TanuloBelepes == "" || TanuloKilepes == "")
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
            }
            else
            {
                int BelepesOra = int.Parse(TanuloBelepes.Substring(0, 2));
                int BelepesPerc = int.Parse(TanuloBelepes.Substring(3, 2));
                int KilepesOra = int.Parse(TanuloKilepes.Substring(0, 2));
                int KilepesPerc = int.Parse(TanuloKilepes.Substring(3, 2));

                int BelepesOsszPerc = BelepesOra * 60 + BelepesPerc;
                int KilepesOsszPerc = KilepesOra * 60 + KilepesPerc;
                int kulonbseg = KilepesOsszPerc - BelepesOsszPerc;

                int ElteltOra = kulonbseg / 60;
                int ElteltPerc = kulonbseg % 60;

                Console.WriteLine($"A tanuló érkezése és távozása között {ElteltOra} óra {ElteltPerc} perc telt el.");
            }
            
        }
    }
}
