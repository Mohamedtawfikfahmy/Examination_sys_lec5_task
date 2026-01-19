namespace Examination_sys_lec5_task
{
    abstract class Question
    {
        public string Header;
        public int Marks;
        public int Level;   // 1-Easy , 2-Medium , 3-Hard

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }

    class TrueFalseQuestion : Question
    {
        public int CorrectAnswer; // 1 = True , 2 = False

        public override void Display()
        {
            Console.WriteLine(Header);
            Console.WriteLine("1) True");
            Console.WriteLine("2) False");
        }

        public override bool CheckAnswer(string answer)
        {
            if (answer == Convert.ToString(CorrectAnswer))
                return true;
            else
                return false;
        }
    }

    class ChooseOneQuestion : Question
    {
        public string[] Choices = new string[4];
        public int CorrectChoice;

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < 4; i++)
                Console.WriteLine((i + 1) + ") " + Choices[i]);
        }

        public override bool CheckAnswer(string answer)
        {
            if (answer == Convert.ToString(CorrectChoice))
                return true;
            else
                return false;
        }
    }

    class MultipleChoiceQuestion : Question
    {
        public string[] Choices = new string[4];
        public string CorrectAnswer;

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < 4; i++)
                Console.WriteLine((i + 1) + ") " + Choices[i]);
        }

        public override bool CheckAnswer(string answer)
        {
            if (answer == CorrectAnswer)
                return true;
            else
                return false;
        }
    }




    class Program
    {
        static List<Question> QuestionBank = new List<Question>();

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Doctor Mode");
                Console.WriteLine("2. Student Mode");
                Console.WriteLine("3. Exit");

                string choice = Console.ReadLine();

                if (choice == "1")
                    DoctorMode();
                else if (choice == "2")
                    StudentMode();
                else
                    break;
            }
        }


        static void DoctorMode()
        {
            Console.Write("Number of questions: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("1- True/False  2- Choose One  3- Multiple Choice");
                int type = Convert.ToInt32(Console.ReadLine());

                Console.Write("Level (1-Easy 2-Medium 3-Hard): ");
                int level = Convert.ToInt32(Console.ReadLine());

                Console.Write("Header: ");
                string header = Console.ReadLine();

                Console.Write("Marks: ");
                int marks = Convert.ToInt32(Console.ReadLine());

                if (type == 1)
                {
                    TrueFalseQuestion q = new TrueFalseQuestion();
                    q.Header = header;
                    q.Marks = marks;
                    q.Level = level;

                    Console.Write("Correct answer (1-True 2-False): ");
                    q.CorrectAnswer = Convert.ToInt32(Console.ReadLine());

                    QuestionBank.Add(q);
                }
                else if (type == 2)
                {
                    ChooseOneQuestion q = new ChooseOneQuestion();
                    q.Header = header;
                    q.Marks = marks;
                    q.Level = level;

                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write("Choice " + (j + 1) + ": ");
                        q.Choices[j] = Console.ReadLine();
                    }

                    Console.Write("Correct choice: ");
                    q.CorrectChoice = Convert.ToInt32(Console.ReadLine());

                    QuestionBank.Add(q);
                }
                else
                {
                    MultipleChoiceQuestion q = new MultipleChoiceQuestion();
                    q.Header = header;
                    q.Marks = marks;
                    q.Level = level;

                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write("Choice " + (j + 1) + ": ");
                        q.Choices[j] = Console.ReadLine();
                    }

                    Console.Write("Correct answer: ");
                    Console.WriteLine("Note Enter the answers with  , between each other ");
                    q.CorrectAnswer = Console.ReadLine();
                    

                    QuestionBank.Add(q);
                }
            }
        }


        static void StudentMode()
        {
            Console.WriteLine("1- Practical  2- Final");
            int examType = Convert.ToInt32(Console.ReadLine());

            Console.Write("Level (1-Easy 2-Medium 3-Hard): ");
            int level = Convert.ToInt32(Console.ReadLine());

            int totalMarks = 0;
            int result = 0;

            int count = 0;
            for (int i = 0; i < QuestionBank.Count; i++)
            {
                if (QuestionBank[i].Level == level)
                    count++;
            }

            int limit = count;
            if (examType == 1)
                limit = count / 2;

            int asked = 0;
            for (int i = 0; i < QuestionBank.Count && asked < limit; i++)
            {
                if (QuestionBank[i].Level == level)
                {
                    Question q = QuestionBank[i];
                    q.Display();

                    Console.Write("Your Answer: ");
                    string ans = Console.ReadLine();

                    totalMarks += q.Marks;
                    if (q.CheckAnswer(ans))
                        result += q.Marks;

                    asked++;
                    Console.WriteLine("--------------------");
                }
            }

            Console.WriteLine("Your Result: " + result + " / " + totalMarks);
            Console.ReadKey();
        }


    }
}