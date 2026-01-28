namespace ConsoleApp2
{
    internal class Program
    {

        static string[] tomb;


        static void Main(string[] args)
        {
            List<string> sorok = FajlbolOlvas("fuvar.csv");

            Console.WriteLine($"3. feladat - jfds ghsdtf hklgh {FeltetelekeSzerintiUtazasokSzama(sorok)}");


            TaxiFuvarszamaBevetele(6185, sorok);

            double osszkm = MegtettUtHossza(sorok);
            Console.WriteLine($"Az összes km: {osszkm:f2}");

            string maxFuvarHossz = LeghosszabbFuvar(sorok);
            Console.WriteLine(maxFuvarHossz);
        }


        static List<string> FajlbolOlvas(string fajl)
        {
            List<string> temp = new List<string>();
            StreamReader sr = new StreamReader(fajl);
            string a = sr.ReadLine();  // SKIP
            while (!sr.EndOfStream)
            {
                temp.Add(sr.ReadLine());
            }
            sr.Close();
            return temp;
        }

        //1. feladat
        static int FeltetelekeSzerintiUtazasokSzama(List<string> lines)
        {
            int darabSzam = 0;

            foreach (string s in lines)
            {
                if (true)
                    darabSzam++;
            }
            //Megszámolja
            return darabSzam;
        }


        static void TaxiFuvarszamaBevetele(int id, List<string> sorok)
        {
            int osszFuvar = 0;
            double osszKereset = 0;
            //foreach(string item in FajlListaja) tomb = item.Split(';');

            foreach (string item in sorok)
            {
                tomb = item.Split(';');

                if (Convert.ToInt16(tomb[0]) == id)
                {
                    osszFuvar++;
                    osszKereset += Convert.ToDouble(tomb[4]) + Convert.ToDouble(tomb[5]);
                }
            }
            Console.WriteLine($"Az összes fuvarja: {osszFuvar} és az összes bevétele: {osszKereset}");
        }


        static Dictionary<string,int> FizetesiModok(List<string> sorok)
        {
            Dictionary<string, int> fizetesiMod = new Dictionary<string, int>();
            foreach (string line in sorok)
            {
                tomb = line.Split(";");
                if (fizetesiMod.ContainsKey(tomb[6])) fizetesiMod[tomb[6]]++;
                else fizetesiMod.Add(tomb[6], 0);
            }

            return fizetesiMod;
        }


        static double MegtettUtHossza(List<string> sorok)
        {
            double osszKm = 0;
            foreach (string line in sorok)
            {
                tomb = line.Split(";");
                osszKm = osszKm + Convert.ToDouble(tomb[3]) * 1.6;
            }
            return osszKm;
        }


        static string LeghosszabbFuvar(List<string> sorok)
        {
            double legHosszabb = 0;
            string adatok;
            foreach (string line in sorok)
            {
                tomb = line.Split(";");
                if (Convert.ToDouble(tomb[2]) > legHosszabb)
                {
                    legHosszabb = Convert.ToDouble(tomb[2]);
                }
            }
            foreach (string line in sorok)
            {
                tomb = line.Split(";");
                if (Convert.ToDouble(tomb[2]) == legHosszabb)
                {
                    return line;
                }
            }
            return null;

        }


        static void HibakListaja(List<string> sorok)
        {
            StreamWriter sw = new StreamWriter("Hibak.txt");
            foreach (string line in sorok)
            {
                tomb = line.Split(';');
                if (Convert.ToInt16(tomb[2]) > 0 || Convert.ToInt16(tomb[4]) > 0 && Convert.ToInt16(tomb[3])==0)
                {
                    sw.WriteLine("A hubás s");
                    sw.WriteLine(line);
                }
            }
        }
    }
}
