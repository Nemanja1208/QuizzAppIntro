using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizz
{
    public class Question
    {
        public string QuestionText { get; set; }

        public string Option1 { get; set; }

        public string Option2 { get; set; }

        public string Option3 { get; set; }

        public string Option4 { get; set; }

        public string CorrectAnswer { get; set; }

        public int Points { get; set; } = 0;

        // Constructor - är ju som ett REGEL att när vi skapar ett objekt av klassen Question så måste vi skicka in dessa värden
        public Question(string questionText, string option1, string option2, string option3, string option4, string correctAnswer)
        {
            QuestionText = questionText;
            Option1 = option1;
            Option2 = option2;
            Option3 = option3;
            Option4 = option4;
            CorrectAnswer = correctAnswer;
        }

        public void DisplayQuestion()
        {
            Console.WriteLine(QuestionText);
            Console.WriteLine(Option1);
            Console.WriteLine(Option2);
            Console.WriteLine(Option3);
            Console.WriteLine(Option4);
        }

        public bool CheckAnswer(string userAnswer)
        {
            switch (userAnswer)
            {
                case "A" when CorrectAnswer == "A":
                case "B" when CorrectAnswer == "B":
                case "C" when CorrectAnswer == "C":
                case "D" when CorrectAnswer == "D":
                    Console.WriteLine("Korrekt!");
                    Points = 1;
                    return true;

                default:
                    Console.WriteLine($"Inkorrekt. Det korrekta svaret är: {CorrectAnswer}");
                    return false;
            }
        }
    }
}
