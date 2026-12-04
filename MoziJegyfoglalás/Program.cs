using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoziJegyfoglalás
{
    internal class Program
    {
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");
            for (int i = 0; i < Foglalt.Length; i++)
            {
                
                
                if (Foglalt[i] == true)
                {
                    Console.WriteLine($"{i+1} hely: X   Ára: {HelyAra(i+1)} Ft");
                    
                }
                else
                {
                    Console.WriteLine($"{i+1} hely: O   Ára: {HelyAra(i + 1)} Ft");
                }
            }
            Console.ReadLine();
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");
            int helyszam = SzamBekeres("Kérem a helyszámot: ");
            if (helyszam > 20 || helyszam < 1)
            {
                Console.WriteLine("Hiba! 1 és 20 közötti számot kell megadni.");
                return;
            }
            if (Foglalt[helyszam - 1] == true)
            {
                Console.WriteLine("Hiba! A hely már foglalt.");
                return;
            }
            else
            {
                Foglalt[helyszam - 1] = true;
                Console.WriteLine($"{helyszam}. hely lefoglalva. A hely ára: {HelyAra(helyszam)} Ft");
            }
            Console.ReadLine();
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            Console.WriteLine("TODO: egy meglévő foglalás lemondása.");
            int helyszam = SzamBekeres("Kérem a helyszámot: ");
            if (helyszam > 20 || helyszam < 1)
            {
                Console.WriteLine("Hiba! 1 és 20 közötti számot kell megadni.");
                return;
            }
            if (Foglalt[helyszam - 1] == false)
            {
                Console.WriteLine("Hiba! A hely még szabad.");
                return;
            }
            else
            {
                Foglalt [helyszam - 1] |= false;
                Console.WriteLine($"{helyszam}. hely sikersen lemondva.");
            }
            Console.ReadLine();

        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
            int sz = 0;
            int f = 0;
            int osszeg = 0;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                
                if (Foglalt[i] == true)
                {
                    f += 1;
                    osszeg += HelyAra(i+1);
                }
                else
                {
                    sz += 1;
                }
            }
            
            Console.WriteLine($"Szabad helyek száma: {sz}    Foglalt helyek száma: {f}");
            Console.WriteLine($"Bevétel: {osszeg} Ft");
            Console.WriteLine($"Kihasználtság: {f/20*100}");
            Console.ReadLine();
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
            bool vanSzabad = false;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i] == false)
                {
                    Console.WriteLine($"Az első szabad hely: {i + 1}");
                    vanSzabad = true;
                    return;
                }
            }
            if (vanSzabad == false)
            {
                Console.WriteLine("Nincs szabad hely.");
            }
            Console.ReadLine();
        }

    }
}
