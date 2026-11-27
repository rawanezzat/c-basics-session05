namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region session 05

            #region Q1
            Console.WriteLine("--------Q1--------");

            Book book =new Book();
            //Console.WriteLine(book.password);
            Console.WriteLine("compiler error because password is private cant be accessed from outside the class");
            #endregion


            #region Q2
            Console.WriteLine("--------Q2--------");
            Console.WriteLine(book.copiesInStock);
            Console.WriteLine("it is accessible because it is internal can be accessed from within the same project");
            #endregion


            #region Q3
            Console.WriteLine("--------Q3--------");
            Console.WriteLine(book.title);
            Console.WriteLine("it is accessible because it is public can be accessed from anywhere");
            #endregion


            #region Q4
            Console.WriteLine("--------Q4--------");
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            #endregion


            #region Q5
            Console.WriteLine("--------Q5--------");
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            #endregion


            #region Q6
            Console.WriteLine("--------Q6--------");
            int genrenumber = 1;
            Genre genre = (Genre)genrenumber;
            Console.WriteLine(genre);
            #endregion


            #region Q7
            Console.WriteLine("--------Q7--------");
            Genre genre7 = Genre.Fiction;
            string genartext = genre7.ToString();
            Console.WriteLine(genre7);
            #endregion


            #region Q8
            Console.WriteLine("--------Q8--------");
            string genreText8 = "Science";

            Genre genre8 = (Genre)Enum.Parse(typeof(Genre), genreText8);

            Console.WriteLine(genre8);
            #endregion


            #region Q9
            Console.WriteLine("--------Q9--------");
            string genreText9 = "Mystery";

            if (Enum.TryParse(genreText9, out Genre genre9))
            {
                Console.WriteLine(genre9);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion


            #endregion
        }
    }
}
