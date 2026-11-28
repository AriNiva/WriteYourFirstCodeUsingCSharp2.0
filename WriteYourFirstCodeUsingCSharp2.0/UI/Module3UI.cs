using System.Text;
using WriteYourFirstCodeUsingCSharp2._0.Interfaces;

namespace WriteYourFirstCodeUsingCSharp2._0.UI
{
    internal class Module3UI(IModule3Logic logic)
    {
        /* Module3UI:ssa metodikutsut tehdään suoraan tulostuksen yhteydessä
           väliaikaisten muuttujien sijaan.
           Aiemmissa moduuleissa arvot tallennettiin ensin muuttujiin ennen
           tulostamista. Tässä moduulissa kokeillaan suoraviivaisempaa
           toteutustapaa. */

        public void Execute() 
        {
            Console.OutputEncoding = Encoding.UTF8; // Tämä täytyy lisätä jotta japanilaiset kirjaimet näkyvät konsolissa.

            Console.WriteLine("========================================");
            Console.WriteLine(logic.GetModule3Header());
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine(logic.GetCharacterEscapeSequencesHeader());
            Console.WriteLine();
            PrintLines(logic.GetCharacterEscapeSequences());
            Console.WriteLine();

            Console.WriteLine(logic.GetFormatOutputUsingCharacterEscapeSequencesHeader());
            Console.WriteLine();
            PrintLines(logic.GetFormatOutputUsingCharacterEscapeSequences());
            Console.WriteLine();

            Console.WriteLine(logic.GetJapaneseInvoiceExampleHeader());
            Console.WriteLine();
            PrintLines(logic.GetJapaneseInvoiceExample());
            Console.WriteLine();

            Console.WriteLine(logic.GetVerbatimStringLiteralHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetVerbatimStringLiteral());
            Console.WriteLine();

            Console.WriteLine(logic.GetUnicodeEscapeCharactersHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetUnicodeEscapeCharacters());
            Console.WriteLine();

            Console.WriteLine(logic.GetConcatenateLiteralStringAndVariableHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetConcatenateLiteralStringAndVariable());
            Console.WriteLine();

            Console.WriteLine(logic.GetConcatenateMultipleVariablesAndLiteralStringsHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetConcatenateMultipleVariablesAndLiteralStrings());
            Console.WriteLine();

            Console.WriteLine(logic.GetAvoidIntermediateVariablesConcatenateHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetAvoidIntermediateVariablesConcatenate());
            Console.WriteLine();

            Console.WriteLine(logic.GetCombineStringsUsingStringInterpolationHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetCombineStringsUsingStringInterpolation());
            Console.WriteLine();

            Console.WriteLine(logic.GetUseStringInterpolationToCombineLiteralStringAndVariableValueHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetUseStringInterpolationToCombineLiteralStringAndVariableValue());
            Console.WriteLine();

            Console.WriteLine(logic.GetUseStringInterpolationWithMultipleVariablesAndLiteralStringsHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetUseStringInterpolationWithMultipleVariablesAndLiteralStrings());
            Console.WriteLine();

            Console.WriteLine(logic.GetAvoidIntermediateVariablesStringInterpolationHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetAvoidIntermediateVariablesStringInterpolation());
            Console.WriteLine();

            Console.WriteLine(logic.GetCombineVerbatimLiteralsAndStringInterpolationHeader());
            Console.WriteLine();
            Console.WriteLine(logic.GetCombineVerbatimLiteralsAndStringInterpolation());
            Console.WriteLine();

            Console.WriteLine(logic.GetChallenge3Header());
            Console.WriteLine();
            PrintLines(logic.GetChallenge3());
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


