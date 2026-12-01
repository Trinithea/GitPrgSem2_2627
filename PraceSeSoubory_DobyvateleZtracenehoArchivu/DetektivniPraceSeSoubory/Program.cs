using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Text;

namespace PraceSTextovymiSoubory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*/ // <-- stačí když jednu ze dvou * smažete a celá studijní část se zakomentuje (a naopak)
            #region Studijní část
            // 1. OTEVŘENÍ SOUBORU
            // 1.1 Adresa k souboru (File PATH):
            //  - RELATIVNÍ vzhledem k EXE souboru (ve složce ...\Váš projekt\bin\Debug\netX.Y\)
            //      - př. "vstupni_soubor.txt" 
            //      - př. @"napovedy\01_stopa_A.txt" -> použijeme zavináč, abychom nemuseli zdvojovat zpětná lomítka
            //      - př. @"..\napovedy\01_stopa_A.txt" -> jdeme o složku zpět a v ní hledáme složku "napovedy"
            //  - ABSOLUTNÍ adresa: 
            //      - př. @"C:\Users\student\Documents\PrgSem2\vstup.txt"

            // 1.2 Blok using
            //  - soubor otevíráme vždy v rámci bloku "using", který zajišťuje uzavření souboru vždy (i kdyby program spadl)
            //  - syntaktická zkratka za try - finally blok (bez catch!) - ve finally se soubor uzavře a odemkne

            // 2. ČTENÍ ZE SOUBORU
            // 2.1 File
            //  - vhodný pro menší až střední soubory, které přečteme celé najednou (vejdou se celé do paměti)
            //  - nemusí být v using bloku (uzavření si hlídá sám)
            string text = File.ReadAllText("data.txt");
            string[] lines = File.ReadAllLines("data.txt");

            // 2.2 StreamReader 
            //  - vhodný pro větší soubory a čtení po částech (pokračuje od místa, kde se skončilo)
            using (StreamReader sr = new StreamReader(@"napovedy\01_stopa_A.txt"))
            {
                char prvniZnak = (char)sr.Read(); // přečte 1 znak, vrací int (-1, když je konec souboru)
                string zbytekPrvniRadky = sr.ReadLine(); // dočte zbytek řádky až do oddělovače řádku
                string zbytekSouboru = sr.ReadToEnd(); // přečte zbytek souboru od místa, kde se skončilo
            }

            // 2.3 Kódování a parsování CSV
            //  - starší české soubory bývají v kódování Windows-1250; v moderním .NET je nutné nejprve zaregistrovat providera:
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            string staryText = File.ReadAllText("stary_soubor.txt", Encoding.GetEncoding(1250));

            //  - rozsekání řádku CSV podle oddělovače (v ČR nejčastěji středník ';')
            string radekCsv = "Karel Čapek;R.U.R.;1920;100";
            string[] casti = radekCsv.Split(';'); // casti[0] -> "Karel Čapek", casti[2] -> "1920" (nutno převést na int!)

            // 3. ZÁPIS DO SOUBORU
            // 3.1 File
            //  - rozlišujeme mezi WRITE (přepsání) a APPEND (připsání)
            File.WriteAllText("vystup.txt", "Ahoj světe!\nToto je nový soubor.");
            File.AppendAllText("vystup.txt", "Přidáváme další řádku.\n");
            string[] radky = { "První řádek", "Druhý řádek", "Třetí řádek" };
            File.WriteAllLines("vystup.txt", radky); // PŘEPÍŠE soubor polem řádků
            string[] dalsiRadky = { "Čtvrtý řádek", "Pátý řádek" };
            File.AppendAllLines("vystup.txt", dalsiRadky);

            // 3.2 StreamWriter
            using (StreamWriter sw = new StreamWriter("vystup.txt", false)) // false -> PŘEPISOVÁNÍ, true -> PŘIPISOVÁNÍ
            {
                // Upozornění: pokud soubor s takovým jménem neexistoval, vytvoří ho
                sw.Write("Ahoj"); // píše se tam, kde se skončilo
                sw.WriteLine("Toto je nová řádka"); // přidá oddělovač řádku
                // TODO: Kuknout se na výsledný soubor ve VS Code pomocí extension Hex Editor
            }

            // 4. PROBLÉMY A VÝJIMKY
            try
            {
                using (StreamReader sr = new StreamReader(@"napovedy\01_stopa_A.txt"))
                {
                    // čtení
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Soubor nebyl nalezen: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Nemáš oprávnění k souboru: " + ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Chyba vstupu/výstupu (soubor může být otevřený jinde): " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nastala neočekávaná chyba, " + ex.Message);
            }
            #endregion
            /**/

            #region Praktická část - DOBYVATELÉ ZTRACENÉHO ARCHIVU
            // Pan archivář už měl všeho dost a odjel na dovolenou na Filipíny.
            // Jeho archiv je uzamčen ale uzamčen heslem.
            // Zjistěte je dle následujích nápověd a pomozte dostat data ven z archivu.

            // PŘÍPRAVA:
            // 1. Pro důkladnější pátrání si do VS Code nainstalujte rozšíření "Hex Editor".
            // 2. Výsledky vypisujte do konzole a odpovědi na otázky pište přímo sem do komentářů.


            // --- NÁPOVĚDA 1 k PIN1 ---
            using (StreamWriter sw = new StreamWriter(@"..\..\..\napovedy\01_stopa_B.txt"))
            {
                sw.WriteLine("Ahoj \tsvěte!");
            }
            // Na první pohled vypadají soubory "01_stopa_A.txt" a "02_stopa_B.txt" podobně.
            // 1. Jaký je přesný počet znaků v souboru "01_stopa_A.txt" a jaký v "02_stopa_B.txt"?
            // Určete jej pomocí VS Code i pomocí počtu znaků zde ve Visual Studiu.
            // Zkontrolujte oba soubory ve VS Code a vysvětlete, kde se vzal rozdíl.
            // Tip: Při debugování (Breakpoint) uvidíte v proměnné všechny neviditelné znaky.
            // *** Počet znaků souboru 01_stopa_B.txt je první částí hesla. ***
           
            // --- NÁPOVĚDA 2 k PIN1 ---
            // 2. Kolik nebílých znaků obsahuje "01_stopa_A.txt"? 
            // Tip: Struktura char má statickou metodu char.IsWhiteSpace(zkoumanyZnak).
            // *** Toto číslo je druhou částí hesla. ***

            // --- NÁPOVĚDA 3 k PIN1 ---
            using (StreamWriter sw = new StreamWriter(@"..\..\..\napovedy\02_log_B.txt"))
            {
                sw.WriteLine("1");
                sw.WriteLine("2");
                sw.WriteLine("3");
            }
            using (StreamWriter sw = new StreamWriter(@"..\..\..\napovedy\02_log_C.txt"))
            {
                sw.Write("1\r2\r3");
            }
            // Pachatel po sobě zanechal log "02_log_A.txt". Potřebujeme zjistit, z jakého OS pochází.
            // 3. Jaké znaky (vypište jejich číselné hodnoty - int) jsou použity pro oddělení řádků v "02_log.txt"?
            // Porovnejte ho ve VS Code se soubory "02_log_B.txt" a "02_log_C.txt", které vytvoříte spuštěním předchozího kódu.
            // Jakým znakům odpovídají v ASCII tabulce? --> https://www.ascii-code.com/
            // *** Windowsový soubor je ten, co používá pro odřádkování 2 znaky. Má písmeno A/B/C? ASCII decimální kód správného písmena je třetí částí hesla. ***


            // --- NÁPOVĚDA 1 k PIN2 ---
            // V souboru "03_hobit.txt" je ukrytý text. Počet slov v něm určuje klíč k dalšímu kroku.
            // 4. Kolik slov má soubor "03_hobit.txt"? (Za slovo považujeme souvislou posloupnost nebílých znaků).
            // Tip: Metoda Split() bez parametrů odděluje podle bílých znaků, ale je v ní jeden zákeřný háček...
            // Vizuálně je v souboru 52 slov. Pokud vám pomocí Split() vyjde jiné číslo, zjistěte proč a opravte to!
            // *** O kolik se liší výsledek Splitu od reality? ... to je další část hesla. *** 
            

            // --- NÁPOVĚDA 2 k PIN2 ---
            // 5. Zapište do souboru "04_heslo.txt" tajné heslo "řeřicha". Povedlo se to správně?
            // A povede se k němu připsat i 🌱 (emoji řeřichy)?
            // Přečtěte soubor zpět a vypište heslo do konzole. V čem je u konzole problém a jak ho v kódu opravit?
            // Jaké kódování používá C# pro typ string, pro zápis do souboru a kolik bytů zabírá jeden znak?
            // *** Poslední část hesla je počet bytů, které zabírá slovo řeřicha v textovém souboru ***



            // --- Záchrana knihovního katalogu ---
            // 7. Načtěte odemknutý soubor "04_databaze_knih.csv", vytvořte z řádků objekty třídy Kniha (definována níže),
            // uložte je do List<Kniha> a všechny platné knihy vypište do konzole.
            // Pozor na:
            //   a) Hlavičku souboru (první řádek nejsou data, ale názvy sloupců).
            //   b) Prázdný řádek na konci souboru (bez ošetření program spadne na IndexOutOfRangeException).
            //   c) Kódování souboru – soubor pochází ze starého systému (Windows-1250). Bez správného nastavení
            //      kódování uvidíte místo českých znaků otazníky.
            //   d) Špinavá data – u jedné knihy chybí rok vydání (použijte int.TryParse, poškozený záznam přeskočte
            //      a vypište o něm varování). Zároveň očistěte texty od přebytečných mezer (.Trim()).



            // --- Export pro centrálu ---
            // 8. Vypište knihy do konzole seřazené podle roku vydání.


            
            #endregion
        }
    }

    class Kniha
    {
        public string Autor { get; set; }
        public string Nazev { get; set; }
        public int RokVydani { get; set; }
        public int PocetStran { get; set; }

        public override string ToString()
        {
            return $"{Nazev} ({Autor}, {RokVydani}) - {PocetStran} stran";
        }
    }
}