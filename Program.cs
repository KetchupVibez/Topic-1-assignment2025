namespace Topic_1_The_Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string firstName = "Bailey";
            string favMovie = "The Matrix";
            Console.WriteLine("My name is " + firstName.ToLower() + " and my favourite movie is " + favMovie.ToLower());
            favMovie = favMovie.ToUpper();
            Console.WriteLine("My name is " + firstName + " and my favourite movie is " + favMovie);
            Console.WriteLine(favMovie.Contains("THE"));
            favMovie = favMovie.Replace("A", "@");
            favMovie = favMovie.Replace("E", "3");
            Console.WriteLine("My name is " + firstName + " and my favourite movie is " + favMovie);

            string favMovieQuote = "We're in the matrix now";
            favMovieQuote = favMovieQuote.Replace("a", "");
            favMovieQuote = favMovieQuote.Replace("e", "");
            favMovieQuote = favMovieQuote.Replace("i", "");
            favMovieQuote = favMovieQuote.Replace("o", "");
            Console.WriteLine(favMovieQuote.ToUpper());
            Console.WriteLine("   _____,,;;;`;       ;';;;,,_____");
            Console.WriteLine(",~(  )  , )~~\\|       |/~~( ,  (  )~;");
            Console.WriteLine("' / / --`--,             .--'-- \\ `");
            Console.WriteLine(" /  \\    | '             ` |    /  \\");
        }
    }
}
