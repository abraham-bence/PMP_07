using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMP_07
{

    enum GradeEnum
    {
        Jeles,
        Jó,
        Közepes,
        Megfelelt,
        Nemfeleltmeg

    }
    internal class ExamResult
    {
        private string neptunCode;
        private int score;

        static Random rnd = new Random();


        public ExamResult(string neptunCode, int score)
        {
            this.NeptunCode = neptunCode;
            this.Score = score;
        }

        public ExamResult()
        {

            this.NeptunCode = RandomNeptunCode();
            this.Score = RandomScore();
        }

        private int RandomScore()
        {
            return rnd.Next(0, 101);
        }

        private string RandomNeptunCode()
        {

            string randomCode = "";

            for (int i = 0; i < 6; i++)
            {
                if (rnd.Next(2) == 0)
                {
                    randomCode += (char)rnd.Next(65, 91);
                }
                else
                {
                    randomCode += rnd.Next(10);
                }
            }
            return randomCode;
        }

        public GradeEnum Grade(int[] scoreLimit)
        {
            if (score < scoreLimit[1]) { return GradeEnum.Nemfeleltmeg; }
            if (score < scoreLimit[2]) { return GradeEnum.Megfelelt; }
            if (score < scoreLimit[3]) { return GradeEnum.Közepes; }
            if (score < scoreLimit[4]) { return GradeEnum.Jó; }
            else { return GradeEnum.Jeles; }
        }

        public bool Passed()
        {
            return this.score >= 50;
        }


        public string NeptunCode
        {
            get { return this.neptunCode; }
            set
            {
                if (value.Length == 6)
                {
                    this.neptunCode = value;
                }
            }
        }

        public int Score
        {
            get { return this.score; }

            set
            {
                if (value > 0 && value <= 100)
                {
                    this.score = value;
                }
            }
        }

        public override string ToString()
        {
            return $"{this.neptunCode} Score: {this.score}";
        }

    }
}
