namespace Basics_C__and_OOP_Exam
{
    using System;
    using System.Collections.Generic;

    #region Base Answer class
    public class Answer : ICloneable, IComparable<Answer>
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        public object Clone() => new Answer(AnswerId, AnswerText);
        public int CompareTo(Answer answer) => AnswerId.CompareTo(answer.AnswerId);
        public override string ToString() => $"{AnswerId}. {AnswerText}";
    }
    #endregion


    #region Base Question class
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public List<Answer> Answers { get; set; }
        public Answer RightAnswer { get; set; }

        protected Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = new List<Answer>();
        }

        public void AddAnswer(Answer answer) => Answers.Add(answer);
        public void SetRightAnswer(Answer answer) => RightAnswer = answer;

        public abstract void DisplayQuestion();
        public abstract void CreateQuestion();

        public object Clone() => MemberwiseClone();
        public int CompareTo(Question other) => Mark.CompareTo(other.Mark);
        public override string ToString() => $"{Header}: {Body} (Mark: {Mark})";
    }
    #endregion


    #region True or False Question
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark) : base(header, body, mark)
        {
            AddAnswer(new Answer(1, "True"));
            AddAnswer(new Answer(2, "False"));
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header} (True/False)");
            Console.WriteLine(Body);
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine("Answers:");
            foreach (var answer in Answers)
                Console.WriteLine(answer);
        }

        public override void CreateQuestion()
        {
            Console.WriteLine("\nCreating True/False Question:");
            Console.Write("Enter question header: ");
            Header = Console.ReadLine();
            Console.Write("Enter question body: ");
            Body = Console.ReadLine();
            Console.Write("Enter mark: ");
            Mark = int.Parse(Console.ReadLine());

            Console.Write("Enter correct answer (1 for True, 2 for False): ");
            int correct = int.Parse(Console.ReadLine());
            SetRightAnswer(Answers[correct - 1]);
        }
    }
    #endregion


    #region MCQ Question
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark) : base(header, body, mark) { }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header} (Multiple Choice)");
            Console.WriteLine(Body);
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine("Answers:");
            foreach (var answer in Answers)
                Console.WriteLine(answer);
        }

        public override void CreateQuestion()
        {
            Console.WriteLine("\nCreating MCQ Question:");
            Console.Write("Enter question header: ");
            Header = Console.ReadLine();
            Console.Write("Enter question body: ");
            Body = Console.ReadLine();
            Console.Write("Enter mark: ");
            Mark = int.Parse(Console.ReadLine());

            Console.Write("How many answers? (2-4): ");
            int answerCount = int.Parse(Console.ReadLine());
            answerCount = Math.Clamp(answerCount, 2, 4);

            for (int i = 0; i < answerCount; i++)
            {
                Console.Write($"Enter answer #{i + 1}: ");
                AddAnswer(new Answer(i + 1, Console.ReadLine()));
            }

            Console.Write("Enter number of correct answer: ");
            int correct = int.Parse(Console.ReadLine());
            SetRightAnswer(Answers[correct - 1]);
        }
    }
    #endregion


    #region Base Exam class
    public abstract class Exam : ICloneable
    {
        public TimeSpan Duration { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; }
        public string ExamType { get; protected set; }

        protected Exam(TimeSpan duration, int numberOfQuestions)
        {
            Duration = duration;
            NumberOfQuestions = numberOfQuestions;
            Questions = new List<Question>();
        }

        public void AddQuestion(Question question) => Questions.Add(question);
        public abstract void ShowExam();
        public abstract void CreateExam();

        public object Clone() => MemberwiseClone();
        public override string ToString() => $"{ExamType} Exam - Duration: {Duration.TotalMinutes} mins, Questions: {NumberOfQuestions}";
    }
    #endregion


    #region Final Exam class
    public class FinalExam : Exam
    {
        public FinalExam(TimeSpan duration, int numberOfQuestions) : base(duration, numberOfQuestions)
        {
            ExamType = "Final";
        }

        public override void ShowExam()
        {
            Console.WriteLine("\n=== Final Exam ===");
            Console.WriteLine($"Duration: {Duration.TotalMinutes} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}\n");

            int totalMarks = 0;
            int earnedMarks = 0;

            foreach (var question in Questions)
            {
                question.DisplayQuestion();
                Console.Write("Your answer: ");
                int userAnswer = int.Parse(Console.ReadLine());

                if (userAnswer == question.RightAnswer.AnswerId)
                {
                    Console.WriteLine("Correct!");
                    earnedMarks += question.Mark;
                }
                else
                {
                    Console.WriteLine($"Incorrect. The correct answer was: {question.RightAnswer.AnswerId}");
                }

                totalMarks += question.Mark;
                Console.WriteLine();
            }

            Console.WriteLine($"=== Exam Results ===");
            Console.WriteLine($"Total Marks: {totalMarks}");
            Console.WriteLine($"Earned Marks: {earnedMarks}");
            Console.WriteLine($"Grade: {(double)earnedMarks / totalMarks * 100}%");
        }

        public override void CreateExam()
        {
            Console.WriteLine("\nCreating Final Exam:");
            Console.Write("Enter exam duration in minutes: ");
            Duration = TimeSpan.FromMinutes(int.Parse(Console.ReadLine()));

            Console.Write("Enter number of questions: ");
            NumberOfQuestions = int.Parse(Console.ReadLine());

            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.WriteLine($"\nQuestion #{i + 1}:");
                Console.WriteLine("1. True/False Question");
                Console.WriteLine("2. MCQ Question");
                Console.Write("Select question type: ");
                int choice = int.Parse(Console.ReadLine());

                Question question = choice switch
                {
                    1 => new TrueFalseQuestion("", "", 0),
                    2 => new MCQQuestion("", "", 0),
                    _ => throw new ArgumentException("Invalid choice")
                };

                question.CreateQuestion();
                AddQuestion(question);
            }
        }
    }
    #endregion


    #region Practical Exam class
    public class PracticalExam : Exam
    {
        public PracticalExam(TimeSpan duration, int numberOfQuestions) : base(duration, numberOfQuestions)
        {
            ExamType = "Practical";
        }

        public override void ShowExam()
        {
            Console.WriteLine("\n=== Practical Exam ===");
            Console.WriteLine($"Duration: {Duration.TotalMinutes} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}\n");

            foreach (var question in Questions)
            {
                question.DisplayQuestion();
                Console.Write("Your answer: ");
                int userAnswer = int.Parse(Console.ReadLine());

                Console.WriteLine($"Correct answer: {question.RightAnswer}");
                Console.WriteLine();
            }
        }

        public override void CreateExam()
        {
            Console.WriteLine("\nCreating Practical Exam:");
            Console.Write("Enter exam duration in minutes: ");
            Duration = TimeSpan.FromMinutes(int.Parse(Console.ReadLine()));

            Console.Write("Enter number of questions: ");
            NumberOfQuestions = int.Parse(Console.ReadLine());

            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.WriteLine($"\nQuestion #{i + 1}:");
                MCQQuestion question = new MCQQuestion("", "", 0);
                question.CreateQuestion();
                AddQuestion(question);
            }
        }
    }
    #endregion


    #region Subject class
    public class Subject : ICloneable
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam()
        {
            Console.WriteLine("\nCreating Exam for Subject:");
            Console.WriteLine("1. Final Exam");
            Console.WriteLine("2. Practical Exam");
            Console.Write("Select exam type: ");
            int choice = int.Parse(Console.ReadLine());

            Exam = choice switch
            {
                1 => new FinalExam(TimeSpan.Zero, 0),
                2 => new PracticalExam(TimeSpan.Zero, 0),
                _ => throw new ArgumentException("Invalid choice")
            };

            Exam.CreateExam();
        }

        public object Clone()
        {
            Subject cloned = new Subject(SubjectId, SubjectName);
            if (Exam != null) cloned.Exam = (Exam)Exam.Clone();
            return cloned;
        }
        public override string ToString() => $"{SubjectId}: {SubjectName} - {Exam?.ToString() ?? "No exam assigned"}";
    }
    #endregion


    class Program
    {
        static void Main(string[] args)
        {
            #region Main Project
            Console.WriteLine("=== Examination System ===");

            // the user will input his data of Subject 
            Console.Write("\nEnter Subject ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Subject Name: ");
            string? name = Console.ReadLine();

            Subject subject = new Subject(id, name);
            subject.CreateExam(); // starting exam by calling fun creatExam

            // Show Exam if you ready to take it
            Console.WriteLine("\nWould you like to take the exam now? (Y/N)");
            if (Console.ReadLine().ToUpper() == "Y")
            {
                subject.Exam.ShowExam();
            }

            Console.WriteLine("\nThank you for using the Examination System!");
            #endregion

        }
    }
}
