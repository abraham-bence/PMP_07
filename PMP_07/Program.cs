using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PMP_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //GameLoop();
            //FlightSimulator();
            ExamSimulator();
        }

        static void ExamSimulator ()
        {
            Console.Write("Adjon meg egy n számot: ");
            int number = int.Parse(Console.ReadLine());

            ExamResult[] examResults = new ExamResult[number];
            for (int i = 0; i < number; i++)
            {
                examResults[i] = new ExamResult();
            }
            int count = 0;
            double sum = 0;
            int maxScore = examResults[0].Score;
            ExamResult maxReslt = examResults[0];
            foreach (ExamResult result in examResults)
            {
                Console.WriteLine(result.ToString());
                count++;
                sum += result.Score;

                if (result.Score > maxScore)
                {
                    maxScore = result.Score;
                    maxReslt = result;
                }
            }
            Console.WriteLine($"Átlag: {Math.Round(sum / count, 2)}");
            Console.WriteLine($"A legjobb eredmény: {maxReslt}");
        }

        static void FlightSimulator()
        {
            GroundControl groundControl = new GroundControl();

            groundControl.AddFlight(new Flight("LH1337", "STD", DateTime.Parse("2024. 10. 20. 11:10:00"), 20));
            groundControl.AddFlight(new Flight("W62221", "STD", DateTime.Parse("2024. 10. 20. 11:50:00"), 30));
            groundControl.AddFlight(new Flight("FR3586", "STD", DateTime.Parse("2024. 10. 20. 16:05:00"), 10));

            groundControl.DisplayFlightData();


        }

        static void GameLoop()
        {

            Mole mole = new Mole(5, 5);
            int inputX = 0;
            int inputY = 0;
            do
            {

                Console.Write("X: ");
                inputX = int.Parse(Console.ReadLine());
                Console.Clear();

                Console.Write("Y: ");
                inputY = int.Parse(Console.ReadLine());
                Console.Clear();

                mole.Hide(5, 5);
                mole.TurnUp();

                Console.ReadKey();
                Console.Clear();
            } while (mole.getX() != inputX || mole.getY() != inputY);
            Console.WriteLine("Ön nyert!");
            Console.WriteLine($"Mole: ({mole.getX()}; {mole.getY()})\ninput: ({inputX}; {inputY})");
        }
    }
}
