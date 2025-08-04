namespace DZ_generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            //Создайте приложение для менеджмента сотрудников и паролей.Необходимо хранить следующую информацию:
            //Логины сотрудников;
            //Пароли сотрудников.
            //Для хранения информации используйте Dictionary<T>.
            //
            //Приложение должно предоставлять такую функциональность:
            //Добавление логина и пароля сотрудника;
            //Удаление логина сотрудника;
            //Изменение информации о логине и пароле сотрудника;
            //Получение информации о пароле по логину сотрудника.

            //EmployeeManeger emmg = new EmployeeManeger(
            //    new Dictionary<string, string>{ 
            //        {"pavel442", "go002f" },
            //        {"Ulian026", "Hd@$24g" }
            //    }
            //    );

            //Console.WriteLine(emmg);
            //emmg.ShowPassword("pavel442");
            //emmg.Redact("pavel442","Pav","2304hpr");
            //emmg.Add("Mari", "9345pool");
            //Console.WriteLine();
            //Console.WriteLine(emmg);
            //Console.WriteLine();
            //emmg.Remove("Ulian026");
            //Console.WriteLine();
            //Console.WriteLine(emmg);
            //Console.WriteLine();

            //Задание 2
            //Создайте приложение «Англо - французский словарь». Необходимо хранить следующую информацию:
            //Слово на английском языке;
            //Варианты перевода на французский.
            //Для хранения информации используйте Dictionary<T>.
            //Приложение должно предоставлять такую функциональность:
            //Добавление слова и вариантов перевода;
            //Удаление слова;
            //Удаление варианта перевода;
            //Изменение слова;
            //Изменение варианта перевода;
            //Поиск перевода слова.

            //EnglishFrenchDictionary dc = new EnglishFrenchDictionary(
            //    new Dictionary<string, List<string>>
            //    {
            //        { "hello", new List<string> { "bonjour", "salut" } },
            //        { "goodbye", new List<string> { "au revoir", "adieu" } },
            //        { "please", new List<string> { "s'il vous plaît", "je vous en prie" } },
            //        { "thank you", new List<string> { "merci", "je vous remercie" } },
            //        { "cat", new List<string> { "chat", "minou" } },
            //        { "dog", new List<string> { "chien", "toutou" } }
            //    });
            //Console.WriteLine(dc);
            //dc.ShowTranslation("cat");
            //dc.Redact("goodbye", "elephan", new List<string> { "éléphante" });
            //Console.WriteLine();
            //Console.WriteLine(dc);

            //Задание 3
            //Создайте приложение, эмулирующее очередь в популярное кафе. Посетители кафе приходят и попадают в очередь, если нет свободного места. 
            //При освобождении столика в кафе, первый посетитель очереди занимает его.
            //Если приходит клиент, который резервировал столик на определенное время, он получает зарезервированный столик вне очереди.
            //При разработке приложения используйте класс Queue<T>.

            Cafe cafe = new Cafe(6, 4);

            // Создаем людей
            Person p1 = new Person("Артем", "Сидоров");
            Person p2 = new Person("Оля", "Литвин");
            Person p3 = new Person("Юрий", "Журавель");
            Person p4 = new Person("Катя", "Мельник");
            Person p5 = new Person("Саша", "Смирнов");
            Person p6 = new Person("Игорь", "Сенцов");

            Console.WriteLine("\n--- Попытка посадить 2-х человек за столик #0 ---");
            cafe.AddPerson(0, p1, p2); // Должно сработать

            Console.WriteLine("\n--- Попытка посадить 2-х человек за уже занятый столик #0 ---");
            cafe.AddPerson(0, p3, p4); // Должно уйти в очередь

            Console.WriteLine("\n--- Резервирование столика #1 ---");
            cafe.ReserveTable(1); // Стол #1 зарезервирован

            Console.WriteLine("\n--- Попытка посадить 1 человека за зарезервированный столик #1 ---");
            cafe.AddPerson(1, p5); // Столик зарезервирован → ошибка

            Console.WriteLine("\n--- Удаляем столик #0 (люди уходят) и сажаем из очереди ---");
            cafe.RemoveTable(0); // Освобождается #0, из очереди сажаются p3 и p4

            Console.WriteLine("\n--- Попытка посадить 1 человека за свободный столик #2 ---");
            cafe.AddPerson(2, p6); // Должно сработать

            Console.WriteLine("\n--- Показать конкретный столик #2 ---");
            cafe.ShowTable(2);

            Console.WriteLine("\n--- Показать число зарезервированных столов ---");
            cafe.ShowCountReservTable();

            Console.WriteLine("\n--- Показать число людей в очереди ---");
            cafe.ShowCountPeopleInQueue();

            Console.WriteLine("\n--- Показать все столики ---");
            cafe.ShowAllTables();


            //Задание 4
            //Разработайте систему управления учебными курсами и студентами.В системе необходимо:
            //Хранить данные о студентах и их прогрессе в рамках различных курсов с помощью класса Dictionary<Student, List<CourseProgress>>, где:
            //Student — класс, содержащий информацию о студенте(ФИО, ID, группа).
            //CourseProgress — класс, отражающий прогресс студента в конкретном курсе(название курса, текущий балл, завершенные темы, текущая тема).
            //Реализовать функциональность:
            //Добавления нового студента или обновления информации о существующем студенте.
            //Добавления курса к студенту и обновления его прогресса.
            //Поиска и фильтрации студентов по различным критериям(например, по группе, статусу прогресса в курсе, текущему баллу).
            //Сортировки студентов в зависимости от их успеваемости.


            SuccessJournal journal = new SuccessJournal();

            // Создаём студентов
            var student1 = new Student("Никита", "Петров", 1, "A");
            var student2 = new Student("Аня", "Сидорова", 2, "B");
            var student3 = new Student("Богдан", "Иванов", 3, "A");

            // Добавляем студентов
            journal.AddStudent(student1);
            journal.AddStudent(student2);

            // Добавим курсы студенту
            var courses1 = new List<CourseProgress>
        {
            new CourseProgress("Математика", 85, new List<string>{"Алгебра", "Геометрия"}, "Тригонометрия"),
            new CourseProgress("Физика", 70, new List<string>{"Механика"}, "Оптика")
        };

            var courses2 = new List<CourseProgress>
        {
            new CourseProgress("Биология", 90, new List<string>{"Клетка"}, "Генетика")
        };

            journal.AddCourses(student1, courses1);
            journal.AddCourses(student2, courses2);

            // Обновим информацию о студенте (например, изменилась группа)
            var updatedStudent1 = new Student("Никита", "Петров", 1, "B"); // новая группа
            journal.UpdateStudent(updatedStudent1);

            // Добавим ещё одного студента сразу с курсами
            var student3Courses = new List<CourseProgress>
        {
            new CourseProgress("История", 60, new List<string>{"Древний мир"}, "Средние века")
        };

            journal.AddStudent(student3, student3Courses);

            // Обновим курс студенту: добавим курс или изменим существующий
            journal.UpdateCourses(student3,
                new CourseProgress("История", 75, new List<string> { "Древний мир", "Средние века" }, "Новое время"),
                new CourseProgress("Литература", 80, new List<string> { "Поэзия" }, "Проза"));

            // 🔎 Фильтрация по группе
            var groupB = journal.GetStudentGroup("B");
            Console.WriteLine(groupB);
            // 🔎 Фильтрация по баллам: от 150 до 160
            var scoreRange = journal.GetStudentScore(150, 10);

            // 🔃 Сортировка
            journal.SortScore(desc: true);              // По убыванию суммы баллов
            Console.WriteLine(journal);

            journal.SortGroup(desc: false);             // По возрастанию групп
            Console.WriteLine(journal);

            journal.SortCompletedTopics(desc: true);    // По числу завершённых тем
            Console.WriteLine(journal);

            Console.WriteLine("\nЖурнал после всех операций:");
             // просто вывести всех

            // Выводим всех студентов и их курсы

            Console.WriteLine(journal);

        }
    }
}
