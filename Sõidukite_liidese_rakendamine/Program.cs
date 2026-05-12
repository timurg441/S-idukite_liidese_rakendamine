using SõidukiteProjekt;
using System;
using System.Collections.Generic;
using System.IO;

namespace SõidukiteProjekt
{
    class Program
    {
        static void Main(string[] args)
        {
            List<ISõiduk> soidukid = new List<ISõiduk>();

            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       SÕIDUKITE HALDUSSÜSTEEM        ║");
            Console.WriteLine("╚══════════════════════════════════════╝\n");

            Console.Write("Kas soovid laadida sõidukid failist 'soidukid.txt'? (j/e): ");
            string valik = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (valik == "j")
            {
                LaeFailist(soidukid, "soidukid.txt");
            }
            else
            {
                SisetaKasitsi(soidukid);
            }

            KuvaKokkuvote(soidukid);

            Console.WriteLine("\nVajuta Enter programmist väljumiseks...");
            Console.ReadLine();
        }

        // ── Käsitsi sisestamine ─────────────────────────────────────────────────
        static void SisetaKasitsi(List<ISõiduk> soidukid)
        {
            bool jatka = true;

            while (jatka)
            {
                Console.WriteLine("\nVali sõiduki tüüp:");
                Console.WriteLine("  1 – Auto");
                Console.WriteLine("  2 – Jalgratas");
                Console.WriteLine("  3 – Buss");
                Console.WriteLine("  4 – Elektritõukeratas");
                Console.WriteLine("  0 – Lõpeta sisestamine");
                Console.Write("Sinu valik: ");

                string sisend = Console.ReadLine()?.Trim() ?? "";

                switch (sisend)
                {
                    case "1": soidukid.Add(SisetaAuto()); break;
                    case "2": soidukid.Add(SisetaJalgratas()); break;
                    case "3": soidukid.Add(SisetaBuss()); break;
                    case "4": soidukid.Add(SisetaToukeratas()); break;
                    case "0": jatka = false; break;
                    default:
                        Console.WriteLine("Vigane valik! Palun sisesta number 0-4.");
                        break;
                }
            }
        }

        // ── Auto sisestamine ────────────────────────────────────────────────────
        static Auto SisetaAuto()
        {
            Console.WriteLine("\n── Auto andmed ──");
            Console.Write("Auto mark (nt Toyota Corolla): ");
            string mark = LoeString("Auto mark");
            double kytusekulu = LoePositiivneArv("Kutusekulu (L/100km)");
            double vahemaa = LoePositiivneArv("Vahemaa (km)");
            double hind = LoePositiivneArv("Kutuse hind (EUR/L)");
            return new Auto(mark, kytusekulu, vahemaa, hind);
        }

        // ── Jalgratas sisestamine ───────────────────────────────────────────────
        static Jalgratas SisetaJalgratas()
        {
            Console.WriteLine("\n── Jalgrata andmed ──");
            Console.Write("Jalgrata mudel (nt Trek FX3): ");
            string mudel = LoeString("Jalgrata mudel");
            double vahemaa = LoePositiivneArv("Vahemaa (km)");
            return new Jalgratas(mudel, vahemaa);
        }

        // ── Buss sisestamine ────────────────────────────────────────────────────
        static Buss SisetaBuss()
        {
            Console.WriteLine("\n── Bussi andmed ──");
            Console.Write("Bussiliin (nt nr 4): ");
            string liin = LoeString("Bussiliin");
            double kytusekulu = LoePositiivneArv("Kutusekulu (L/100km)");
            double vahemaa = LoePositiivneArv("Vahemaa (km)");
            double hind = LoePositiivneArv("Kutuse hind (EUR/L)");
            int reisijaid = (int)LoePositiivneArv("Reisijate arv");
            return new Buss(liin, kytusekulu, vahemaa, hind, reisijaid);
        }

        // ── Elektritoukeratas sisestamine ───────────────────────────────────────
        static ElektriToukeratas SisetaToukeratas()
        {
            Console.WriteLine("\n── Elektritoukeratta andmed ──");
            Console.Write("Mudel (nt Xiaomi Pro 2): ");
            string mudel = LoeString("Mudel");
            double tarbimine = LoePositiivneArv("Tarbimine (kWh/100km)");
            double vahemaa = LoePositiivneArv("Vahemaa (km)");
            double elektrihind = LoePositiivneArv("Elektri hind (EUR/kWh)");
            return new ElektriToukeratas(mudel, tarbimine, vahemaa, elektrihind);
        }

        // ── Lae soidukid TXT failist ────────────────────────────────────────────
        static void LaeFailist(List<ISõiduk> soidukid, string failinimi)
        {
            if (!File.Exists(failinimi))
            {
                Console.WriteLine($"Faili '{failinimi}' ei leitud!");
                return;
            }

            int lisatud = 0;
            string[] read = File.ReadAllLines(failinimi);

            foreach (string rida in read)
            {
                string trimRida = rida.Trim();
                if (trimRida.StartsWith("#") || string.IsNullOrWhiteSpace(trimRida))
                    continue;

                string[] osad = trimRida.Split(';');

                try
                {
                    string tyup = osad[0].ToLower().Trim();

                    if (tyup == "auto" && osad.Length >= 5)
                    {
                        soidukid.Add(new Auto(
                            osad[1].Trim(),
                            double.Parse(osad[2].Trim()),
                            double.Parse(osad[3].Trim()),
                            double.Parse(osad[4].Trim())
                        ));
                        lisatud++;
                    }
                    else if (tyup == "jalgratas" && osad.Length >= 3)
                    {
                        soidukid.Add(new Jalgratas(
                            osad[1].Trim(),
                            double.Parse(osad[2].Trim())
                        ));
                        lisatud++;
                    }
                    else if (tyup == "buss" && osad.Length >= 6)
                    {
                        soidukid.Add(new Buss(
                            osad[1].Trim(),
                            double.Parse(osad[2].Trim()),
                            double.Parse(osad[3].Trim()),
                            double.Parse(osad[4].Trim()),
                            int.Parse(osad[5].Trim())
                        ));
                        lisatud++;
                    }
                    else if (tyup == "toukeratas" && osad.Length >= 5)
                    {
                        soidukid.Add(new ElektriToukeratas(
                            osad[1].Trim(),
                            double.Parse(osad[2].Trim()),
                            double.Parse(osad[3].Trim()),
                            double.Parse(osad[4].Trim())
                        ));
                        lisatud++;
                    }
                    else
                    {
                        Console.WriteLine($"Tundmatu rida: {trimRida}");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine($"Vigane rida failis: {trimRida}");
                }
            }

            Console.WriteLine($"Laaditud {lisatud} soidukit failist '{failinimi}'.");
        }

        static void KuvaKokkuvote(List<ISõiduk> soidukid)
        {
            if (soidukid.Count == 0)
            {
                Console.WriteLine("\nUhtegi soidukit ei lisatud.");
                return;
            }

            Console.WriteLine("\n==============================================================");
            Console.WriteLine("                  SOIDUKITE KOKKUVOTE");
            Console.WriteLine("==============================================================");

            double koguKulu = 0;
            double koguVahemaa = 0;

            for (int i = 0; i < soidukid.Count; i++)
            {
                ISõiduk s = soidukid[i];
                Console.WriteLine($"  {i + 1}. {s}");   // kasutab ToString()
                koguKulu += s.ArvutaKulu();
                koguVahemaa += s.ArvutaVahemaa();
            }

            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine($"  Soidukeid kokku:  {soidukid.Count}");
            Console.WriteLine($"  Kogu vahemaa:     {koguVahemaa:F1} km");
            Console.WriteLine($"  Kogu kulu:        {koguKulu:F2} EUR");
            Console.WriteLine("==============================================================");
        }

        // Loeb positiivse arvu, kordab kusimust kuni sisend on korrektne
        static double LoePositiivneArv(string kysimus)
        {
            while (true)
            {
                Console.Write($"{kysimus}: ");
                string sisend = Console.ReadLine()?.Trim().Replace(",", ".") ?? "";

                if (double.TryParse(sisend,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double tulemus) && tulemus > 0)
                {
                    return tulemus;
                }

                Console.WriteLine("  Vigane sisend! Sisesta positiivne arv (nt 7.5).");
            }
        }

        // Loeb mittetuhja stringi
        static string LoeString(string valiNimi)
        {
            while (true)
            {
                string sisend = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(sisend))
                    return sisend;

                Console.Write($"  {valiNimi} ei tohi olla tuhi. Proovi uuesti: ");
            }
        }
    }
}