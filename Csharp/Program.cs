using System;

namespace Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Q01 ----------
            {
                Console.WriteLine("--- Q01 ---");
                Book book = new Book
                {
                    Title = "Clean Code",
                    Pages = 464
                };

                object obj = book;

                Console.WriteLine(obj);
            }

            // ---------- Q02 ----------
            {
                Console.WriteLine("--- Q02 ---");
                Book book = new Book
                {
                    Title = "Clean Code",
                    Pages = 464
                };

                Console.WriteLine(book.ToString());
                Console.WriteLine(book.Equals(book));
                Console.WriteLine(book.GetHashCode());
                Console.WriteLine(book.GetType());
            }

            // ---------- Q03 ----------
            {
                Console.WriteLine("--- Q03 ---");
                // int pages = "464";   // COMPILE-TIME ERROR: cannot convert string to int
                int pages = 464;        // Fix: assign an int (or use int.Parse("464"))
                Console.WriteLine(pages);
            }

            // ---------- Q04 ----------
            {
                Console.WriteLine("--- Q04 ---");
                try
                {
                    int zero = 0; // variable used because the compiler rejects a literal 10 / 0
                    int result = 10 / zero;
                    Console.WriteLine(result);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Cannot divide by zero");
                }
                finally
                {
                    Console.WriteLine("Done");
                }
            }

            // ---------- Q05 ----------
            {
                Console.WriteLine("--- Q05 ---");
                int pages = 300;
                double pagesDouble = pages; // implicit conversion, no cast
                Console.WriteLine(pagesDouble);
            }

            // ---------- Q06 ----------
            {
                Console.WriteLine("--- Q06 ---");
                double price = 49.99;
                int priceInt = (int)price; // explicit cast, truncates to 49
                Console.WriteLine(priceInt);
            }

            // ---------- Q07 ----------
            {
                Console.WriteLine("--- Q07 ---");
                string pagesText = "464";
                int pages = Convert.ToInt32(pagesText);
                Console.WriteLine(pages);
            }

            // ---------- Q08 ----------
            {
                Console.WriteLine("--- Q08 ---");
                string yearText = "2023";
                int year = int.Parse(yearText);
                Console.WriteLine(year);

                string badText = "abc";
                if (int.TryParse(badText, out int number))
                {
                    Console.WriteLine(number);
                }
                else
                {
                    Console.WriteLine("Invalid number");
                }
            }

            // ---------- Q09 ----------
            {
                Console.WriteLine("--- Q09 ---");
                int pages = 464;
                string pagesString = pages.ToString();
                Console.WriteLine(pagesString.GetType()); // System.String
            }

            // ---------- Q10 ----------
            {
                Console.WriteLine("--- Q10 ---");
                int copies = 100;
                object boxed = copies;      // boxing
                int unboxed = (int)boxed;   // unboxing
                Console.WriteLine(boxed);
                Console.WriteLine(unboxed);
            }

            // ---------- Q11 ----------
            {
                Console.WriteLine("--- Q11 ---");
                int? year = null;
                Console.WriteLine(year.HasValue); // False
                year = 2023;
                Console.WriteLine(year.Value);    // 2023
            }

            // ---------- Q12 ----------
            {
                Console.WriteLine("--- Q12 ---");
                string? reviewer = null;
                Console.WriteLine(reviewer == null); // True
            }

            // ---------- Q13 ----------
            {
                Console.WriteLine("--- Q13 ---");
                Book? book = null;
                string? title = book?.Title; // null instead of a crash
                Console.WriteLine(title == null ? "Title is null" : title);

                // ---------- Q14 ----------
                Console.WriteLine("--- Q14 ---");
                Console.WriteLine(title ?? "Untitled"); // prints Untitled
                title ??= "Untitled";                   // assigns only because title is still null
                Console.WriteLine(title);
            }

            // ---------- Q15 ----------
            {
                Console.WriteLine("--- Q15 ---");
                string? name = "Ahmed";
                string confirmedName = name!; // null-forgiving operator
                Console.WriteLine(confirmedName);
            }
        }
    }

    class Book
    {
        public string Title { get; set; }
        public int Pages { get; set; }
    }
}
