using System;
using System.Collections.Generic;

namespace Quizz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Skapa en konsolapplikation som presenterar ett enkelt Quiz med flervalsfrågor. Användaren kommer att svara på frågorna genom att ange motsvarande bokstav(A, B, C eller D).Använd en switch-sats för att avgöra om användarens svar är korrekt eller felaktigt.Instruktioner:
            //Definiera en uppsättning flervalsfrågor(minst 3) med fyra alternativ.
            //Presentera varje fråga för användaren och uppmana dem att ange sitt svar(A, B, C eller D).
            //Använd en switch-sats för att utvärdera svaret för varje fråga:
            //Om svaret är korrekt, visa ett meddelande som säger "Korrekt!".
            //Om svaret är felaktigt, visa ett meddelande som säger "Inkorrekt. Det korrekta svaret är: [rätt svar]."
            //I slutet av frågesporten, visa totalpoängen(antal korrekta svar).

            int totalPoints = 0;


            Question question1 = new Question(
                "What is the capital of France?",
                "A) Berlin",
                "B) Madrid",
                "C) Paris",
                "D) Rome",
                "C"
            );

            question1.DisplayQuestion();
            string userAnswerForQuestion1 = Console.ReadLine().ToUpper();
            question1.CheckAnswer(userAnswerForQuestion1);


            Question question2 = new Question(
                "Which planet is known as the Red Planet?",
                "A) Earth",
                "B) Mars",
                "C) Jupiter",
                "D) Saturn",
                "B"
            );

            question2.DisplayQuestion();
            string userAnswerForQuestion2 = Console.ReadLine().ToUpper();
            question2.CheckAnswer(userAnswerForQuestion2);


            Question question3 = new Question(
                "What is the largest ocean on Earth?",
                "A) Atlantic Ocean",
                "B) Indian Ocean",
                "C) Arctic Ocean",
                "D) Pacific Ocean",
                "D"
            );

            question3.DisplayQuestion();
            string userAnswerForQuestion3 = Console.ReadLine().ToUpper();
            question3.CheckAnswer(userAnswerForQuestion3);


            totalPoints = question1.Points + question2.Points + question3.Points;
            Console.WriteLine($"Congratulations, your total number of points is > {totalPoints}");
        }
    }
}
