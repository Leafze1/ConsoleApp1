using System;

namespace MatteQuiz
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int score = 0;
            int lives = 3;

            Console.WriteLine("MATTEQUIZ");
            Console.WriteLine("Svara på frågorna. Spelet slutar när liven når 0.");

            while (lives > 0)
            {
                // Skapar tal baserat på poäng
                int n1 = rnd.Next(1, 10 + score);
                int n2 = rnd.Next(1, 10 + score);

                // Slumpar räknesätt
                string[] ops = { "+", "-", "*" };
                string op = ops[rnd.Next(ops.Length)];

                int answer = op switch
                {
                    "+" => n1 + n2,
                    "-" => n1 - n2,
                    "*" => n1 * n2,
                    _ => 0
                };

                // Visa status (bara text och siffror)
                Console.WriteLine("\nPoäng: " + score + " | Liv: " + lives);
                Console.Write(n1 + " " + op + " " + n2 + " = ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int userAnswer))
                {
                    if (userAnswer == answer)
                    {
                        Console.WriteLine("Rätt svar.");
                        score++;
                    }
                    else
                    {
                        lives--;
                        Console.WriteLine("Fel svar. Rätt svar var: " + answer);
                    }
                }
                else
                {
                    lives--;
                    Console.WriteLine("Ogiltig inmatning. Du förlorar ett liv.");
                }
            }

            Console.WriteLine("\nGAME OVER");
            Console.WriteLine("Din poäng blev: " + score);
            Console.WriteLine("Tryck på valfri tangent för att stänga...");
            Console.ReadKey();
        }
    }
}