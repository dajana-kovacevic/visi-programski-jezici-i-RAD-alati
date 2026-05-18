using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public string BrojIndeksa { get; set; }
    public List<int> Ocjene { get; set; }

    public Student(string ime, string prezime, string brojIndeksa)
    {
        Ime = ime;
        Prezime = prezime;
        BrojIndeksa = brojIndeksa;
        Ocjene = new List<int>();
    }

    public double Prosjek()
    {
        if (Ocjene.Count == 0)
            return 0;

        return Ocjene.Average();
    }
}

class Program
{
    static List<Student> studenti = new List<Student>();

    static void Main()
    {
        int izbor;

        do
        {
            PrikaziMeni();

            Console.Write("Unesite izbor (0-6): ");

            if (!int.TryParse(Console.ReadLine(), out izbor))
            {
                Console.WriteLine("Greška: Morate unijeti broj.");
                continue;
            }

            switch (izbor)
            {
                case 1:
                    DodajStudenta();
                    break;

                case 2:
                    DodajOcjenuStudentu();
                    break;

                case 3:
                    PrikaziSveStudente();
                    break;

                case 4:
                    PrikaziProsjecneOcjene();
                    break;

                case 5:
                    ObrisiStudenta();
                    break;

                case 6:
                    PretraziPoIndeksu();
                    break;

                case 0:
                    Console.WriteLine("Izlaz iz programa...");
                    break;

                default:
                    Console.WriteLine("Neispravan izbor.");
                    break;
            }

            Console.WriteLine();

        } while (izbor != 0);
    }

    static void PrikaziMeni()
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("        SISTEM ZA UPRAVLJANJE OCJENAMA");
        Console.WriteLine("===========================================");
        Console.WriteLine();
        Console.WriteLine("1. Dodaj novog studenta");
        Console.WriteLine("2. Dodaj ocjenu studentu");
        Console.WriteLine("3. Prikaži sve studente");
        Console.WriteLine("4. Prikaži prosječne ocjene");
        Console.WriteLine("5. Obriši studenta");
        Console.WriteLine("6. Pretraži po indeksu");
        Console.WriteLine("0. Izlaz iz programa");
        Console.WriteLine();
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine($"Ukupno studenata: {studenti.Count} | Prosječna ocjena: {UkupanProsjek():0.00}");
        Console.WriteLine("-------------------------------------------");
    }

    static void DodajStudenta()
    {
        Console.Write("Unesite ime studenta: ");
        string ime = Console.ReadLine();

        Console.Write("Unesite prezime studenta: ");
        string prezime = Console.ReadLine();

        Console.Write("Unesite broj indeksa: ");
        string indeks = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ime) ||
            string.IsNullOrWhiteSpace(prezime) ||
            string.IsNullOrWhiteSpace(indeks))
        {
            Console.WriteLine("Greška: Sva polja su obavezna.");
            return;
        }

        if (studenti.Any(s => s.BrojIndeksa == indeks))
        {
            Console.WriteLine("Greška: Student sa tim brojem indeksa već postoji.");
            return;
        }

        studenti.Add(new Student(ime, prezime, indeks));

        Console.WriteLine("Student je uspješno dodat.");
    }

    static void DodajOcjenuStudentu()
    {
        Console.Write("Unesite broj indeksa studenta: ");
        string indeks = Console.ReadLine();

        Student student = studenti.FirstOrDefault(s => s.BrojIndeksa == indeks);

        if (student == null)
        {
            Console.WriteLine("Student nije pronađen.");
            return;
        }

        Console.Write("Unesite ocjenu (5-10): ");

        if (!int.TryParse(Console.ReadLine(), out int ocjena))
        {
            Console.WriteLine("Greška: Ocjena mora biti broj.");
            return;
        }

        if (ocjena < 5 || ocjena > 10)
        {
            Console.WriteLine("Greška: Ocjena mora biti u opsegu od 5 do 10.");
            return;
        }

        student.Ocjene.Add(ocjena);

        Console.WriteLine("Ocjena je uspješno dodata.");
    }

    static void PrikaziSveStudente()
    {
        if (studenti.Count == 0)
        {
            Console.WriteLine("Nema unesenih studenata.");
            return;
        }

        Console.WriteLine("Lista studenata:");

        foreach (Student s in studenti)
        {
            Console.WriteLine($"{s.Ime} {s.Prezime} | Indeks: {s.BrojIndeksa}");
        }
    }

    static void PrikaziProsjecneOcjene()
    {
        if (studenti.Count == 0)
        {
            Console.WriteLine("Nema unesenih studenata.");
            return;
        }

        foreach (Student s in studenti)
        {
            Console.WriteLine($"{s.Ime} {s.Prezime} | Indeks: {s.BrojIndeksa} | Prosjek: {s.Prosjek():0.00}");
        }
    }

    static void ObrisiStudenta()
    {
        Console.Write("Unesite broj indeksa studenta kojeg želite obrisati: ");
        string indeks = Console.ReadLine();

        Student student = studenti.FirstOrDefault(s => s.BrojIndeksa == indeks);

        if (student == null)
        {
            Console.WriteLine("Student nije pronađen.");
            return;
        }

        studenti.Remove(student);

        Console.WriteLine("Student je uspješno obrisan.");
    }

    static void PretraziPoIndeksu()
    {
        Console.Write("Unesite broj indeksa: ");
        string indeks = Console.ReadLine();

        Student student = studenti.FirstOrDefault(s => s.BrojIndeksa == indeks);

        if (student == null)
        {
            Console.WriteLine("Student nije pronađen.");
            return;
        }

        Console.WriteLine("Student pronađen:");
        Console.WriteLine($"Ime i prezime: {student.Ime} {student.Prezime}");
        Console.WriteLine($"Broj indeksa: {student.BrojIndeksa}");

        if (student.Ocjene.Count == 0)
            Console.WriteLine("Ocjene: nema unesenih ocjena");
        else
            Console.WriteLine("Ocjene: " + string.Join(", ", student.Ocjene));

        Console.WriteLine($"Prosječna ocjena: {student.Prosjek():0.00}");
    }

    static double UkupanProsjek()
    {
        List<int> sveOcjene = new List<int>();

        foreach (Student s in studenti)
        {
            sveOcjene.AddRange(s.Ocjene);
        }

        if (sveOcjene.Count == 0)
            return 0;

        return sveOcjene.Average();
    }
}