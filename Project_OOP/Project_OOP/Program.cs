namespace Project_OOP
{
    internal class Program
    {
        static DataStorage storage = new DataStorage();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Examination System =====");
                Console.WriteLine("1. Add Course");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Add Instructor");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Create Exam for Course");
                Console.WriteLine("6. Manage Exam Questions (Add/Remove)");
                Console.WriteLine("7. Duplicate Exam to Another Course");
                Console.WriteLine("8. Start Exam (lock edits)");
                Console.WriteLine("9. Take Exam (as Student)");
                Console.WriteLine("10. Show Exam Report");
                Console.WriteLine("11. Compare Two Students by Exam Score");
                Console.WriteLine("12. List Data (Courses/Students/Instructors/Exams)");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1": AddCourse(); break;
                        case "2": AddStudent(); break;
                        case "3": AddInstructor(); break;
                        case "4": EnrollStudent(); break;
                        case "5": CreateExam(); break;
                        case "6": ManageExamQuestions(); break;
                        case "7": DuplicateExam(); break;
                        case "8": StartExam(); break;
                        case "9": TakeExam(); break;
                        case "10": ShowExamReport(); break;
                        case "11": CompareTwoStudents(); break;
                        case "12": ListAll(); break;
                        case "0": return;
                        default: Console.WriteLine(" Invalid choice."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error: {ex.Message}");
                }
            }
        }

        
        static void AddCourse()
        {
            Console.Write("Enter Course Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Description: ");
            string desc = Console.ReadLine();
            Console.Write("Enter Max Mark: ");
            int mark = int.Parse(Console.ReadLine());

            Course c = new Course(name, desc, mark);
            storage.AddCourse(c);

            Console.WriteLine(" Course added successfully.");
        }

        
        static void AddStudent()
        {
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Student s = new Student(name, email);
            storage.AddStudent(s);

            Console.WriteLine(" Student added successfully.");
        }

        
        static void AddInstructor()
        {
            Console.Write("Enter Instructor Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Department: ");
            string dept = Console.ReadLine();

            Instructor i = new Instructor(name, dept);
            storage.AddInstructor(i);

            Console.WriteLine(" Instructor added successfully.");
        }

       
        static void EnrollStudent()
        {
            Console.Write("Enter Student Name: ");
            string sName = Console.ReadLine();
            Console.Write("Enter Course Name: ");
            string cName = Console.ReadLine();

            Student student = storage.Students.Find(s => s.Name == sName);
            Course course = storage.Courses.Find(c => c.Title == cName);

            if (student != null && course != null)
            {
                student.courses.Add(course);
                Console.WriteLine(" Student enrolled successfully.");
            }
            else Console.WriteLine(" Student or Course not found.");
        }

        static void CreateExam()
        {
            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Course Name: ");
            string cName = Console.ReadLine();

            Course course = storage.Courses.Find(c => c.Title == cName);
            if (course == null) { Console.WriteLine(" Course not found."); return; }

            Exam exam = new Exam(title, course);
            storage.AddExam(exam);

            Console.WriteLine(" Exam created successfully.");
        }

        
        static void ManageExamQuestions()
        {
            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();

            Exam exam = storage.Exams.Find(e => e.Title == title);
            if (exam == null) { Console.WriteLine(" Exam not found."); return; }

            Console.WriteLine("1. Add Question   2. Remove Question");
            Console.Write("Choose: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    Console.WriteLine("a) MCQ  b) True/False  c) Essay");
                    string type = Console.ReadLine();

                    Console.Write("Enter Question Text: ");
                    string text = Console.ReadLine();
                    Console.Write("Enter Marks: ");
                    int mark = int.Parse(Console.ReadLine());

                    if (type == "a")
                    {
                        Console.Write("Enter Options (comma separated): ");
                        var options = Console.ReadLine().Split(',');
                        Console.Write("Enter Correct Answer: ");
                        string ans = Console.ReadLine();
                        exam.AddQuestion(new MultipleChoiceQuestion(text, mark, new List<string>(options), ans));
                    }
                    else if (type == "b")
                    {
                        Console.Write("Enter Correct Answer (true/false): ");
                        bool ans = bool.Parse(Console.ReadLine());
                        exam.AddQuestion(new TrueFalseQuestion(text, mark, ans));
                    }
                    else if (type == "c")
                    {
                        exam.AddQuestion(new EssayQuestion(text, mark));
                    }
                    Console.WriteLine(" Question added.");
                    break;

                case "2":
                    Console.Write("Enter Question Index: ");
                    int idx = int.Parse(Console.ReadLine());
                    if (idx >= 0 && idx < exam.Questions.Count)
                    {
                        exam.Questions.RemoveAt(idx);
                        Console.WriteLine(" Question removed.");
                    }
                    else Console.WriteLine(" Invalid index.");
                    break;
            }
        }

       
        static void DuplicateExam()
        {
            Console.Write("Enter Exam Title to Duplicate: ");
            string title = Console.ReadLine();
            Exam exam = storage.Exams.Find(e => e.Title == title);

            Console.Write("Enter Target Course Name: ");
            string cName = Console.ReadLine();
            Course course = storage.Courses.Find(c => c.Title == cName);

            if (exam == null || course == null) { Console.WriteLine(" Exam or Course not found."); return; }

            Exam newExam = new Exam($"{exam.Title}_Copy", course);
            foreach (var q in exam.Questions) newExam.Questions.Add(q);

            storage.AddExam(newExam);
            Console.WriteLine(" Exam duplicated.");
        }

        
        static void StartExam()
        {
            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();
            Exam exam = storage.Exams.Find(e => e.Title == title);
            if (exam != null) exam.StartExam();
        }

        
        static void TakeExam()
        {
            Console.Write("Enter Student Name: ");
            string sName = Console.ReadLine();
            Student student = storage.Students.Find(s => s.Name == sName);

            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();
            Exam exam = storage.Exams.Find(e => e.Title == title);

            if (student == null || exam == null) { Console.WriteLine(" Not found."); return; }

            int score = 0;
            foreach (var q in exam.Questions)
            {
                q.Display();
                Console.Write("Answer: ");
                string ans = Console.ReadLine();
                if (q.CheckAnswer(ans)) score += q.Marks;
            }

            ExamResult result = new ExamResult(student, exam, score, score >= 50);
            exam.Results.Add(result);
            Console.WriteLine(" Exam submitted.");
        }

        
        static void ShowExamReport()
        {
            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();
            Exam exam = storage.Exams.Find(e => e.Title == title);

            if (exam == null) { Console.WriteLine(" Exam not found."); return; }

            foreach (var r in exam.Results) r.DisplayReport();
        }

        
        static void CompareTwoStudents()
        {
            Console.Write("Enter Exam Title: ");
            string title = Console.ReadLine();
            Exam exam = storage.Exams.Find(e => e.Title == title);

            if (exam == null) { Console.WriteLine(" Exam not found."); return; }

            Console.Write("Enter Student1 Name: ");
            string s1 = Console.ReadLine();
            Console.Write("Enter Student2 Name: ");
            string s2 = Console.ReadLine();

            Student st1 = storage.Students.Find(s => s.Name == s1);
            Student st2 = storage.Students.Find(s => s.Name == s2);

            if (st1 != null && st2 != null) exam.CompareStudents(st1, st2);
        }

       
        static void ListAll()
        {
            storage.DisplaySummary();
        }
    }
}
