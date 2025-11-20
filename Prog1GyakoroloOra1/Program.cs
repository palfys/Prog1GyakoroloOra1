using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



/* Fájlbeolvasás, Metódusok, Classok, */
namespace Prog1GyakoroloOra1
{
    //class kreáció
    class Movies 
    {
        public string name;
        public int megjelenes;
        public string mufaj;
        public double ertekeles;
    }


    internal class Program
    {
        //Kiiratas metódus - Mivel metódus, ezért nincs visszatérési értéke, Ő csak rendez, formáz
        public static void Kiir(List<Movies> filmek)
        {
            foreach (var film in filmek)
            {
                Console.WriteLine($"{film.name} {film.megjelenes} {film.mufaj} {film.ertekeles}");
                //Console.WriteLine(film.name + " " + film.megjelenes + " "); igy is lehet.
            }
        }
        //metodusokra 3 példa: 1. Csak adott mufajba tartozo filmek kiiratasa (Kiválasztás)
        public static void NemHorror(List<Movies> filmek) //mert mondjuk nem szereti 
        {
            foreach (var film in filmek) //iteráció megjegyzés foreach és a for loop ekvivalens mukodésukben minden foreach felirható egy for loopként is
            {
                if (film.mufaj != "Horror") //szelekció
                    Console.WriteLine($"{film.name} {film.megjelenes} {film.mufaj} {film.ertekeles}");

            }
        }
        //2. Adott mufajba(Drama) és adott értékelés feletti(felhasználói input) filmek kiiratasa (Szures)
        public static void JoDrama(List<Movies> filmek, double pont)
        {
            for (int i = 0; i < filmek.Count(); i++)
            {
                if (filmek[i].mufaj == "Drama" && filmek[i].ertekeles >= pont)
                    Console.WriteLine($"{filmek[i].name} {filmek[i].megjelenes} {filmek[i].mufaj} {filmek[i].ertekeles}");
                /*megjegyzés:Ezért érdemesebb foreacht használni ilyen tipusu feladatokon(amikor tudom hogy végigmegyek minden lista/tombbeli elemen, mert indexek jönnek elő kiiataskor is, illetve foreachhel a kod rovidebb */
            }
        }

        // 3. Véletlenszeru elem kiválasztása ( Random() )
        public static void VeletlenFilm(List<Movies> filmek) //WE NETFLIX OUT HERE
        {
            Random rnd = new Random();  // Fix seed
            int index = rnd.Next(filmek.Count());
            Movies valasztottfilm = filmek[index];
            Console.WriteLine("A véletlenszeruen választott film:  ");
            Console.WriteLine($"{valasztottfilm.name} {valasztottfilm.megjelenes} {valasztottfilm.mufaj} {valasztottfilm.ertekeles}");

        }
        // Függvényekre pár példa
        // 1. Összegzési tétel: Számuljuk ki a fájlunkban szereplő filmek összpontszámát!
        public static double OsszPont(List<Movies> filmek)
        {
            double osszeg = 0;
            foreach (var film in filmek)
            {
                osszeg += film.ertekeles;
            }
            return osszeg;
        }
        // 2. Rendezési tétel --> Készitsuk el az eredeti listánk segitségével egy új rendezett listát adott szempont szerint(legyen pontszám szerint növekvő pl)
        public static List<Movies> Rendezunk(List<Movies> filmek)
        {
            List<Movies> eredeti = new List<Movies>(filmek); //Átmásoltuk az eredeti listánkat egy újba amit rendezünk.
            List<Movies> rendezett = new List<Movies>();

            while (eredeti.Count > 0)
            {
                int min = 0;
                for (int i = 1; i < eredeti.Count(); i++)
                {
                    if (eredeti[i].ertekeles < eredeti[min].ertekeles)
                    {
                        min = i;
                 
                    }
                }
                rendezett.Add(eredeti[min]);
                Console.WriteLine(min);
                Console.WriteLine($"{eredeti[min].name}{eredeti[min].ertekeles}");
                eredeti.RemoveAt(min);
            
            }
            return rendezett;
        }
        /* Gyakorló példák: 
        Irjunk egy fuggvenyt ami visszaadja a legrégebbi filmünket a listában, és irjuk ki a film nevét illetve mufaját
        */
        public static string RegiFilm(List<Movies> filmek)
        {
            int OldMegjelenes = filmek[0].megjelenes;
            foreach (var film in filmek)
            {
                if (OldMegjelenes > film.megjelenes)
                {
                    OldMegjelenes = film.megjelenes;
                }
            }
            foreach (var film in filmek)
            {
                if (OldMegjelenes == film.megjelenes)
                {
                    return $"{film.name} {film.mufaj}";
                }
            }
            return "valami nem oké";
        }

        public static Movies JobbFilm(Movies film1,Movies film2)
        {
            if (film1.ertekeles > film2.ertekeles)
            {
                return film1;
            }
                return film2;
        }
        
        static void Main(string[] args)
        {
            List<Movies> Filmek = new List<Movies>();
            StreamReader sr = new StreamReader("filmek.csv"); // Fájlbeolvasáshoz 
            sr.ReadLine(); // Beolvassa a fájlunk első sorát, ez nekünk egy fejléc amire nincs most szükség.
            while (!sr.EndOfStream) // Addig "olvas" a StreamReaderünk amig NEM éri el az EoF karaktert ctrl + D asszem windowson
            {
                Movies film = new Movies(); // adunk a Movies classnak egy új "placeholder"(ideiglenes) membert, mert később lesz feltöltve.
                string[] sor = sr.ReadLine().Split(';'); // Separator "Elválasztó" karakter
                if (sor.Length < 4) continue; // csak akkor dolgozzuk fel, ha van 4 mező
                // Vesz egy String tipusu tömböt, az sr által beolvasott sorral feltölti a [0]-dik elemét(etc.), elválasztókarakter pedig ;"
                film.name = sor[0]; // a filmünk neve itt kerül az első class membernek átadásra;ű
                film.megjelenes = int.Parse(sor[1]); // Tipuskonverzió kell "Parseolni kell", mert a megjelenes int amit alapesetben átadnánk neki az pedig egy string
                film.mufaj = sor[2];
                film.ertekeles = double.Parse(sor[3]); // szintén tipuskonverzió ertekeles(double) <-- sor[3] (string)
                Filmek.Add(film);//elhelyezi a beolvasott filmünket a Filmek nevu listában.
            }
            Kiir(Filmek);
            NemHorror(Filmek);
            JoDrama(Filmek, 9.0); // Nincs ilyen a listánkban okésak vagyunk.
            JoDrama(Filmek, 8.1);
            VeletlenFilm(Filmek);
            double osszeg = 0; // A függvényemben is van egy összeg szintén double, ugyanaz a név és mégis jó lesz a végeredményem!
            osszeg = OsszPont(Filmek); // ez csak kiszámolja még példa a változók hatáskörnyezetére például ÉRTÉKET KAPÓ (LEFT HAND SIDE) = ÉRTÉKÉT ÁTADÓ (RIGHT HAND SIDE) forditva nem jó!
            Console.WriteLine(osszeg);
            Rendezunk(Filmek);
            Kiir(Rendezunk(Filmek));
            Console.WriteLine(RegiFilm(Filmek));
            int film1, film2 = 0;
            do
            {
                Console.WriteLine("Kérlek add meg az első összehasonlitando film számát a listában! (1-10)!!!");
                film1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Kérlek add meg a második összehasonlitando film számát a listában! (1-10)!!!");
                film2 = int.Parse(Console.ReadLine());
            }
            while (!((film1 >= 1 && film1 <= 10) && (film2 >= 1 && film2 <= 10))); // EXTRA GAGYI "KIVÉTELKEZELÉS" mi van,ha valaki sajtot ir például?
            Console.WriteLine(JobbFilm(Filmek[film1], Filmek[film2]).name + " " + JobbFilm(Filmek[film1], Filmek[film2]).megjelenes);
            
            }
    }
}
