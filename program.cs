using System;

namespace GuessTheNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int SecretNumber = random.Next(1, 101);

            int proposition = 0;
            int essais = 0;

            Console.WriteLine("===================TROUVER LE NOMBRE=============");
            Console.WriteLine("");
            Console.WriteLine("Trouvez le nombre secret: Il se trouve entre 1 et 100: ");
            Console.WriteLine("");


            while (proposition != SecretNumber)
            {
                Console.WriteLine("Veuillez entrer votre proposition:");
                proposition = int.Parse(Console.ReadLine()); 

                essais++;

                if (proposition < SecretNumber)
                {
                    Console.WriteLine("Le nombre Secret est plus grand");
                }

                else if (proposition > SecretNumber)
                {
                    Console.WriteLine("Le nombre Secret est plus petit");
                }

            }


            Console.WriteLine("Bravo! Le nombre secret etait effectivement  " + SecretNumber);
            Console.WriteLine("Tu l'as trouvé en " + essais + " essais");

        }
    }
}