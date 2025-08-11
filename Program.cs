using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ProgrammingLanguages
{
    class Program
    {
        static void Main()
        {
            List<Language> languages = File.ReadAllLines("./languages.tsv")
                  .Skip(1)
                  .Select(line => Language.FromTsv(line))
                  .ToList();

            Console.WriteLine("=== Programming Languages LINQ Queries ===\n");

            // Your existing queries (cleaned up)
            Console.WriteLine("C# Languages:");
            var CSharp = from language in languages
                         where language.Name.Contains("C#")
                         select language;
            foreach (var csharp in CSharp)
            {
                Console.WriteLine(csharp.Prettify()); // Fixed: was printing collection instead of item
            }
            Console.WriteLine();

            Console.WriteLine("Microsoft Languages:");
            var microsoft = languages.Where(language => language.ChiefDeveloper.Contains("Microsoft"));
            PrettyPrintAll(microsoft); // Using new method
            Console.WriteLine();

            //  Find all languages that descend from Lisp
            Console.WriteLine("Languages that descend from Lisp:");
            var lisp = languages.Where(language => language.Predecessors.Contains("Lisp"));
            PrettyPrintAll(lisp);
            Console.WriteLine();

            //  Find language names containing "Script" (capital S)
            Console.WriteLine(" Languages containing 'Script':");
            var scriptLanguages = languages
                .Where(l => l.Name.Contains("Script"))
                .Select(l => l.Name); // Only select the name
            PrintAll(scriptLanguages);
            Console.WriteLine();

            //  How many languages are in the list?
            Console.WriteLine(" Total number of languages:");
            int totalLanguages = languages.Count();
            Console.WriteLine(totalLanguages);
            Console.WriteLine();

            //  How many languages were launched between 1995 and 2005?
            Console.WriteLine(" Languages launched between 1995 and 2005:");
            int millenniumLanguagesCount = languages
                .Where(l => l.Year >= 1995 && l.Year <= 2005)
                .Count();
            Console.WriteLine(millenniumLanguagesCount);
            Console.WriteLine();

            // Print formatted string for millennium languages
            Console.WriteLine(" Near-millennium languages:");
            var millenniumLanguagesFormatted = languages
                .Where(l => l.Year >= 1995 && l.Year <= 2005)
                .Select(l => $"{l.Name} was invented in {l.Year}");
            PrintAll(millenniumLanguagesFormatted);
            Console.WriteLine();

            // Extension tasks
            Console.WriteLine();

            Console.WriteLine("Explanation of File.ReadAllLines() chain:");
            Console.WriteLine("- Skip(1): Skips the first line (header row)");
            Console.WriteLine("- Select(line => Language.FromTsv(line)): Transforms each string line into a Language object");
            Console.WriteLine("- ToList(): Converts the IEnumerable result to a concrete List<Language>");
            Console.WriteLine();

            // Sort alphabetically by name
            Console.WriteLine("Languages sorted alphabetically (first 10):");
            var alphabeticalLanguages = languages
                .OrderBy(l => l.Name)
                .Take(10);
            PrettyPrintAll(alphabeticalLanguages);
            Console.WriteLine();

            // Find oldest language using Min()
            Console.WriteLine("Oldest language in the list:");
            var oldestYear = languages.Min(l => l.Year);
            var oldestLanguage = languages.First(l => l.Year == oldestYear);
            Console.WriteLine(oldestLanguage.Prettify());
        }

        //  Method to pretty print all languages
        static void PrettyPrintAll(IEnumerable<Language> languages)
        {
            foreach (var language in languages)
            {
                Console.WriteLine(language.Prettify());
            }
        }

        //  Method to print all objects
        static void PrintAll(IEnumerable<Object> objects)
        {
            foreach (var obj in objects)
            {
                Console.WriteLine(obj);
            }
        }
    }
}