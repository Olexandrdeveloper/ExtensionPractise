namespace ExtensionPractise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ====== Task 1 ======");
            int number = 5;
            Console.WriteLine($"  {number} is odd: {number.isOdd()}");

            Console.WriteLine(" ====== Task 2 ======");
            Console.WriteLine($"  {number} is even: {number.isEven()}");

            Console.WriteLine(" ====== Task 3 ======");
            Console.WriteLine($"  {number} is prime: {number.isPrime()}");

            Console.WriteLine(" ====== Task 4 ======");
            string text = "Hello World";
            Console.WriteLine($"  Number of vowels in '{text}': {text.CountVowels()}");

            Console.WriteLine(" ====== Task 5 ======");
            Console.WriteLine($"  Number of consonants in '{text}': {text.CountConsonants()}");

            Console.WriteLine(" ====== Task 6 ======");
            string text2 = "This is a sample text. It contains multiple sentences! Does it work? Yes, it does.";
            Console.WriteLine($"  Number of sentences in '{text2}': {text2.CountSentences()}");

            Console.WriteLine(" ====== Task 7 ======");
            Console.WriteLine($"  Original string: {text}");
            Console.WriteLine($"  Reversed string: {text.Reverse()}");
        }
    }
}
