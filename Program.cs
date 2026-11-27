
using System.Text;

namespace Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 

            string title = "clean code";
            string upperTitle = title.ToUpper();
            Console.WriteLine(title);
            Console.WriteLine(upperTitle);

            #endregion

            #region Q2 

            string var1 = "Clean Code";
            string var2 = "Clean Code";
            Console.WriteLine(string.ReferenceEquals(var1, var2));

            #endregion

            #region Q3 

            StringBuilder sb = new StringBuilder();
            sb.Append("Book List ");
            sb.Append("- Updated");
            Console.WriteLine(sb);

            #endregion

            #region Q4 

            sb.Replace("Book List ", "Library ");
            Console.WriteLine(sb);

            #endregion

            #region Q5 

            string title1 = "Clean Code";
            int pages = 464;
            Console.WriteLine("Book : " + title1 + " Pages: " + pages);

            #endregion

            #region Q6 

            Console.WriteLine($"Book : {title1} Pages: {pages}");

            #endregion

            #region Q7 

            Console.WriteLine(string.Format("Book : {0} Pages: {1}", title1, pages));

            #endregion

            #region Q8 

            int pages1 = 464;
            if (pages1 > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }

            #endregion

            #region Q9 

            int pages2 = 464;
            bool isAvailable = true;

            if (pages2 > 300 && isAvailable == true)
            {
                Console.WriteLine("You can borrow this book\"");
            }

            #endregion

            #region Q10

            string title2 = "Refactoring";

            switch (title2)
            {
                case "Refactoring":
                    Console.WriteLine("Nice pick");
                    break;
                case "Clean Code":
                    Console.WriteLine("Great choice");
                    break;
                default:
                    Console.WriteLine("Never heard");
                    break;
            }

            #endregion

            #region Q11 

            int pages3 = 464;

            string sizeLabel = pages3 > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);

            #endregion

            #region Q12

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            #endregion

            #region Q13 

            int j = 0;
            while (j < books.Length)
            {
                Console.WriteLine($"{j + 1}. {books[j]}");
                j++;
            }

            #endregion

            #region Q14 

            int counter = 0;

            do
            {
                Console.WriteLine("Checking book...");
                counter++;

            } while (counter < 3);

            #endregion

            #region Q15 

            foreach (string book in books)
            {
                Console.WriteLine(book);
            }

            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == "Refactoring")
                {
                    break;
                }
            }

            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] == "The Pragmatic Programmer")
                {
                    continue;
                }
                Console.WriteLine(books[i]);
            }

            #endregion

            #region Q16 

            PrintFirstBook(books);

            #endregion
        }


        static void PrintFirstBook(string[] books)
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }

    }
}