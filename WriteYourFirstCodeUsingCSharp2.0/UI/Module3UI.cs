using System.Text;
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class Module3UI(IModule3Logic logic)
    {
        public void Execute() 
        {
            Console.OutputEncoding = Encoding.UTF8; // Tämä täytyy lisätä jotta japanilaiset kirjaimet näkyvät konsolissa.

            string module3Header = logic.GetModule3Header();
            string characterEscapeSequencesHeader = logic.GetCharacterEscapeSequencesHeader();
            string formatOutputUsingCharacterEscapeSequencesHeader = logic.GetFormatOutputUsingCharacterEscapeSequencesHeader();
            string japaneseInvoiceExampleHeader = logic.GetJapaneseInvoiceExampleHeader();


            Console.WriteLine("========================================");
            Console.WriteLine(module3Header);
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine(characterEscapeSequencesHeader);
            Console.WriteLine();
            PrintLines(logic.GetCharacterEscapeSequences());
            Console.WriteLine();

            Console.WriteLine(formatOutputUsingCharacterEscapeSequencesHeader);
            Console.WriteLine();
            PrintLines(logic.GetFormatOutputUsingCharacterEscapeSequences());
            Console.WriteLine();

            Console.WriteLine(japaneseInvoiceExampleHeader);
            Console.WriteLine();
            PrintLines(logic.GetJapaneseInvoiceExample());
            Console.WriteLine();
        }

        /*Tehty apumetodi esimerkin ja harjoituksen vuoksi.
          Mitä IEnumerable<string> tarkoittaa?
          "Mikä tahansa kokoelma, jonka sisältö voidaan käydä läpi yksi alkio kerrallaan"
          
        Metodin ei tarvitse tietää:
          - onko kyseessä List
          - taulukko (array
          - HashSet
          - joku muu kokoelma)
        
        Se tarvitsee vain mahdollisuuden tehdä: foreach(...)
        
        Metodi ei koskaan:
        - lisää rivejä
        - poista rivejä
        - järjestä rivejä
        - käytä Count-ominaisuutta
        - käytä indeksöintiä
        
        Se vain lukee rivit.
        
        Koska metodi vain lukee dataa, sille riittää IEnumerable<string> */

        private static void PrintLines(IEnumerable<string> lines)
        {
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }
}


