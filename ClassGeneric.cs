using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_generic
{
    class EmployeeManeger
    {

        public Dictionary<string, string> maneger;

        public EmployeeManeger()
        {
            maneger = new Dictionary<string, string>();
        }
        public EmployeeManeger(Dictionary<string, string> mg)
        {
            maneger = new Dictionary<string, string>(mg);
        }
        public void Add(string l, string p)
        {
            if (!maneger.ContainsKey(l))
            {
                Console.WriteLine("Add: " + l);
                maneger.Add(l, p);
            }
            else
                Console.WriteLine("Логин уже занят");
        }
        public void Remove(string l)
        {
            if (maneger.ContainsKey(l))
            {
                Console.WriteLine("Remove: " + l);
                maneger.Remove(l);
            }
            else
                Console.WriteLine("Логин не найден");
        }
        public void Redact(string l, string nl, string np)
        {
            if (maneger.ContainsKey(l))
            {
                Console.WriteLine("Redact: " + l);
                maneger.Remove(l);
                maneger.Add(nl, np);
            }
            else
                Console.WriteLine("Логин не найден");
        }
        public void ShowPassword(string l)
        {
            if (maneger.ContainsKey(l))
            {
                Console.WriteLine("Show Password: " + l);
                Console.WriteLine($"login: {l} | password: {maneger[l]}");
            }
            else
                Console.WriteLine("Логин не найден");
        }
        public override string ToString()
        {
            return string.Join("\n", maneger.Select(m => $"login: {m.Key} | password: {m.Value}"));
        }



    }

    class EnglishFrenchDictionary
    {
        Dictionary<string, List<string>> dict;

        public EnglishFrenchDictionary()
        {
            dict = new Dictionary<string, List<string>>();
        }
        public EnglishFrenchDictionary(Dictionary<string, List<string>> dc)
        {
            dict = new Dictionary<string, List<string>>(dc);
        }

        public override string ToString()
        {
            return string.Join("\n", dict.Select(d => $"Word: {d.Key} | Translation: {string.Join(", ", d.Value)}"));
        }

        public void Add(string ew, List<string> fw)
        {
            if (!dict.ContainsKey(ew))
            {
                Console.WriteLine("Add: " + ew);
                dict.Add(ew, new List<string>(fw));
            }
            else
            {
                Console.WriteLine("Added translation: " + ew);

                fw.ForEach(w => dict[ew].Add(w));
            }
        }
        public void Remove(string ew)
        {
            if (dict.ContainsKey(ew))
            {
                Console.WriteLine("Remove: " + ew);
                dict.Remove(ew);
            }
            else
                Console.WriteLine("Word not found");
        }
        public void Redact(string ew, string New, List<string> Nfw)
        {
            if (dict.ContainsKey(ew))
            {
                Console.WriteLine("Redact: " + ew);
                dict.Remove(ew);
                dict.Add(New, new List<string>(Nfw));
            }
            else
                Console.WriteLine("Word not found");
        }
        public void ShowTranslation(string ew)
        {
            if (dict.ContainsKey(ew))
            {
                Console.WriteLine("Show Translation: " + ew);
                Console.WriteLine($"Word: {ew} | Translation: {string.Join(", ", dict[ew])}");
            }
            else
                Console.WriteLine("Word not found");
        }

    }

    class Message
    {
        static public string[] ms_err =
        {
            "Значение находится вне диапазона",
            "Стол с таким номером уже занят",
             "Стола с таким номером не существует",

        };
        static public string[] ms =
        {

            "Посетитель(ли) добавлен(ы) в очередь ",
            "Посетитель(ли) занял(и) столик ",
            "Посетитель(ли) зарезервировали столик ",
            "Посетитель(ли) из очереди занял(и) столик ",
            "Освобождён столик с номером ",
            "Посетители за столиком",
            "Количество зарезервированных столиков",
            "Количество людей в очереди"
        };
    }
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public DateTime VisitTime { get; set; }      


        public Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            VisitTime = DateTime.Now;

        }

        public override string ToString()
        {

            return $"{FirstName} {LastName}, пришёл в {VisitTime:HH:mm:ss}";
        }
    }
    public class Cafe
    {
        private int countTables; // Число столиков
        private int countPerTable; // Число сидячих мест
        private Dictionary<int, List<Person>> Tables = new Dictionary<int, List<Person>>(); // Список пар Номер столика, Список человек
        private Queue<List<Person>> queuePeople = new Queue<List<Person>>(); // Очередь ожидания свободного столика

        public int CountTables { get { return countTables; } private set { 
                if (value > 0 /*&& value <= 6*/) countTables = value;
                else throw new ArgumentOutOfRangeException(Message.ms_err[0]); } }
        public int CountPerTable { get { return countPerTable; } private set { 
                if (value > 0 /*&& value <= 4*/) countPerTable = value; 
                else throw new ArgumentOutOfRangeException(Message.ms_err[0]); } }

        public Cafe()
        {
            CountTables = 6;
            CountPerTable = 4;

        }
        public Cafe(int t , int p)
        {
            CountTables = t;
            CountPerTable = p;

        }
        public void ReserveTable(int numTable)
        {
            if (TryAddPerson(numTable))
            {
                Console.WriteLine(Message.ms[2]);
                return;
            }

            Console.WriteLine(Message.ms_err[1]);

        }
        public void AddToQueue(params Person[] people)
        {
            queuePeople.Enqueue(people.ToList());
            Console.WriteLine(Message.ms[0]);
        }
        public void RemoveTable(int numTable)
        {
            if (queuePeople.Count > 0)
            {
                Tables[numTable] = queuePeople.Dequeue();
                Console.WriteLine(Message.ms[3] + numTable);
                queuePeople.Dequeue();
            }
            else
            {
                if (Tables.ContainsKey(numTable))
                {
                    Tables.Remove(numTable);
                    Console.WriteLine(Message.ms[4] + numTable);
                }
                else
                {
                    Console.WriteLine(Message.ms_err[2]);
                }
            }
        }
        public void AddPerson(int numTable, params Person[] people)
        {
            if(!TryAddPerson(numTable, people))
            {
                AddToQueue(people);
                return;
            }
            Console.WriteLine(Message.ms[1] + numTable);
        }
        public bool TryAddPerson(int numTable, params Person[] people)
        {
            if (people.Length >= countPerTable || numTable >= countTables) 
            {
                Console.WriteLine(Message.ms_err[0]);
                return false; 
            }

            if (Tables.ContainsKey(numTable) && Tables[numTable] == null)
            {
                Tables[numTable] = people.ToList();
                return true;
            }
            if (Tables.ContainsKey(numTable))
            {
                Console.WriteLine(Message.ms_err[1]);
                return false;
            }

            
            Tables.Add(numTable, people.ToList());
            return true;

        }

        public void ShowTable(int numTable)
        {
            if (!Tables.ContainsKey(numTable))
            {
                Console.WriteLine(Message.ms_err[2]);
                return;
            }

            Console.WriteLine($"{Message.ms[5]} {numTable}: " + string.Join(", ", Tables[numTable]));
            
        }

        public int CountReservTable()
        {
            int count = Tables.Count(k => k.Value.Count == 0);
            int res = (count == null) ? 0 : count;
            return res;
        }
        public int CountPeopleInQueue()
        {
            int count = queuePeople.Count();
            int res = (count == null) ? 0 : count;
            return res;
        }
        public void ShowCountReservTable()
        {
            Console.WriteLine($"{Message.ms[6]} " + CountReservTable());
        }

        public void ShowCountPeopleInQueue()
        {
            Console.WriteLine($"{Message.ms[7]} " + CountPeopleInQueue());
        }
        public void ShowAllTables()
        {
            Console.WriteLine(this);
        }
        public override string ToString()
        {

            return string.Join(
                "\n" + new string('-', 50) + "\n",
                Enumerable.Range(0, CountTables).Select(num =>
                {
                    if (!Tables.ContainsKey(num))
                        return $"Столик {num}: свободен";

                    var people = Tables[num];

                    if (people.Count == 0)
                        return $"Столик {num}: зарезервирован";

                    return $"Посетители за столиком {num}:\n" + string.Join("\n", people);
                })
            );
        }
    }


    public class CourseProgress
    {
        public string CourseName { get; set; }
        public double Score { get; set; } // Текущий балл
        public List<string> CompletedTopics { get; set; }
        public string CurrentTopic { get; set; }

        public CourseProgress(string courseName, double score, List<string> completedTopics, string currentTopic)
        {
            CourseName = courseName;
            Score = score;
            CompletedTopics = completedTopics ?? new List<string>();
            CurrentTopic = currentTopic;
        }

        public override string ToString()
        {
            return $"Курс: {CourseName}\n" +
                   $"Текущий балл: {Score}\n" +
                   $"Завершено тем: {CompletedTopics.Count} → {string.Join(", ", CompletedTopics)}\n" +
                   $"Текущая тема: {CurrentTopic}";
        }
    }
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ID { get; set; }
        public string Group { get; set; }
        public Student(string firstName, string lastName, int id, string group)
        {
            FirstName = firstName;
            LastName = lastName;
            ID = id;
            Group = group;
        }

        public override string ToString()
        {
            return $"{LastName} {FirstName} (ID: {ID}, Группа: {Group})";
        }
    }

    class SuccessJournal
    {
        Dictionary<Student, List<CourseProgress>> journal;

        public SuccessJournal()
        {
            journal = new Dictionary<Student, List<CourseProgress>>();
        }
        public SuccessJournal(Dictionary<Student, List<CourseProgress>> journal)
        {
            this.journal = journal;
        }

        public void AddStudent(Student student)
        {
            if (journal.ContainsKey(student))
            {
                Console.WriteLine("Студент уже записан в журнал");
                return;
            }

            Console.WriteLine("Студент записан в журнал");
            journal.Add(student, new List<CourseProgress>());
        }
        public void AddStudent(Student student,List<CourseProgress> courses)
        {
            if (journal.ContainsKey(student))
            {
                Console.WriteLine("Студент уже записан в журнал");
                return;
            }

            Console.WriteLine("Студент записан в журнал");
            journal.Add(student, courses);
        }
        public void UpdateStudent(Student student)
        {

            foreach(var st in journal)
            {
                if (st.Key.FirstName == student.FirstName && st.Key.LastName == student.LastName)
                {
                    journal.Add(student, st.Value);
                    journal.Remove(st.Key);
                    break;
                }
            }

            Console.WriteLine("Обновлена информация о существующем студенте в журнале");

        }
        public void UpdateCourses(Student student, params CourseProgress[] courses)
        {
            if (!journal.ContainsKey(student) || journal[student].Count == 0)
            {
                AddStudent(student, courses.ToList());
                return;
            }

            var studentCourses = journal[student];

            foreach(var course in courses)
            {
                var courseInd = studentCourses.FindIndex(c => c.CourseName == course.CourseName);

                if(courseInd != -1)
                {
                    studentCourses[courseInd] = course;
                }
                else
                {
                    studentCourses.Add(course);
                }
            }


        }
        public void AddCourses(Student student, List<CourseProgress> courses)
        {
            if (!journal.ContainsKey(student))
            {
                AddStudent(student, courses);
            }
            if (journal.ContainsKey(student) && journal[student].Count > 0) 
            {
                Console.WriteLine("У Студента уже внесена информация о курсах в журнале"); 
                return; 
            }

            if(journal.ContainsKey(student) && journal[student].Count == 0)
            {
                courses.ForEach(c => journal[student].Add(c));
                Console.WriteLine("Информация о курсах студента добавлена в журнал");
                return;
            }
            Console.WriteLine("Обновлена информация о курсах студента в журнале");
           
            journal.Add(student, courses);
        }

        public SuccessJournal GetStudentScore(int score,int range = 10)
        {

            Console.WriteLine($"Студенты в журнале по оценке {score} - {score+range}");

            return new SuccessJournal(journal.Where(p => p.Value.Sum(v => v.Score) >= score && p.Value.Sum(v => v.Score) <= score + range).ToDictionary(p => p.Key, p => p.Value));

        }
        public SuccessJournal GetStudentGroup(string group)
        {

            Console.WriteLine("Студенты в журнале по группе " + group);

            return new SuccessJournal(journal.OrderBy(p => p.Key.Group == group).ToDictionary(p => p.Key, p => p.Value));

        }
        public void SortScore(bool desc)
        {
            
            if (desc)
            {
                journal = journal.OrderByDescending(p => p.Value.Sum(v => v.Score)).ToDictionary(p => p.Key, p => p.Value);
            }
            else
            {
                journal = journal.OrderBy(p => p.Value.Sum(v => v.Score)).ToDictionary(p => p.Key, p => p.Value );
            }

            Console.WriteLine("Студенты в журнале отсортированы по оценкам");
        }
        public void SortGroup(bool desc)
        {

            if (desc)
            {
                journal = journal.OrderByDescending(p => p.Key.Group).ToDictionary(p => p.Key, p => p.Value);
            }
            else
            {
                journal = journal.OrderBy(p => p.Key.Group).ToDictionary(p => p.Key, p => p.Value);
            }

            Console.WriteLine("Студенты в журнале отсортированы по группе");
        }

        public void SortCompletedTopics(bool desc)
        {

            if (desc)
            {
                journal = journal.OrderByDescending(p => p.Value.Sum(p => p.CompletedTopics.Count)).ToDictionary(p => p.Key, p => p.Value);
            }
            else
            {
                journal = journal.OrderBy(p => p.Value.Sum( p=> p.CompletedTopics.Count)).ToDictionary(p => p.Key, p => p.Value);
            }

            Console.WriteLine("Студенты в журнале отсортированы по успеваемости");
        }

        public override string ToString()
        {
            return string.Join('\n'+ new string('-',50) + '\n' , journal.Select(j=> j.Key.ToString()+ '\n' + string.Join("\n\n", j.Value)));
        }
    }

}
