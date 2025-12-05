using System;
using System.Collections.Generic;
using System.Linq;

namespace CourseManagement
{
    // Модели
    public class Student 
    { 
        public int Id { get; set; } 
        public string? Name { get; set; } 
    } 

    public class Teacher 
    { 
        public int Id { get; set; } 
        public string? Name { get; set; } 
    }

    // Abstract class Course
    public abstract class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Teacher? AssignedTeacher { get; set; }
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();
        public abstract void DisplayInfo();
    }

    public class OnlineCourse : Course
    {
        public string Platform { get; set; } = string.Empty;

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"[Онлайн] Id: {Id}, Название: {Name}, " +
                $"Преподаватель: {AssignedTeacher?.Name ?? "Нет"}, " +
                $"Платформа: {Platform}, Студентов: {EnrolledStudents.Count}");
        }
    }

    public class OfflineCourse : Course
    {
        public string Location { get; set; } = string.Empty;

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"[Офлайн] Id: {Id}, Название: {Name}, " +
                $"Преподаватель: {AssignedTeacher?.Name ?? "Нет"}, " +
                $"Место: {Location}, Студентов: {EnrolledStudents.Count}");
        }
    }

    // Логика системы
    public class CourseManager
    {
        private readonly List<Student> _students = new List<Student>();
        private readonly List<Teacher> _teachers = new List<Teacher>();
        private readonly List<Course> _courses = new List<Course>();

        private int _nextStudentId = 1;
        private int _nextTeacherId = 1;
        private int _nextCourseId = 1;

        public void AddStudent(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            _students.Add(new Student { Id = _nextStudentId++, Name = name });
        }

        public void AddTeacher(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            _teachers.Add(new Teacher { Id = _nextTeacherId++, Name = name });
        }

        public bool AddCourse(string name, string type, string param)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(param))
                return false;

            Course course = type switch
            {
                "online"  => new OnlineCourse
                {
                    Id = _nextCourseId++,
                    Name = name,
                    Platform = param
                },
                "offline" => new OfflineCourse
                {
                    Id = _nextCourseId++,
                    Name = name,
                    Location = param
                },
                _ => null!
            };

            if (course == null) return false;

            _courses.Add(course);
            return true;
        }

        public bool RemoveCourse(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course is null) return false;

            _courses.Remove(course);
            return true;
        }

        public bool AssignTeacher(int courseId, int teacherId)
        {
            var course = _courses.FirstOrDefault(c => c.Id == courseId);
            var teacher = _teachers.FirstOrDefault(t => t.Id == teacherId);

            if (course is null || teacher is null)
                return false;

            course.AssignedTeacher = teacher;
            return true;
        }

        public bool EnrollStudent(int courseId, int studentId)
        {
            var course = _courses.FirstOrDefault(c => c.Id == courseId);
            var student = _students.FirstOrDefault(s => s.Id == studentId);

            if (course is null || student is null)
                return false;

            if (course.EnrolledStudents.Contains(student))
                return false;

            course.EnrolledStudents.Add(student);
            return true;
        }

        public List<Course> GetCoursesByTeacher(int teacherId) =>
            _courses.Where(c => c.AssignedTeacher?.Id == teacherId).ToList();

        public List<Student> GetStudentsInCourse(int courseId) =>
            _courses.FirstOrDefault(c => c.Id == courseId)?.EnrolledStudents ?? new List<Student>();

        public List<Course> GetAllCourses() => _courses;
        public List<Student> GetStudents() => _students;
        public List<Teacher> GetTeachers() => _teachers;
    }

    // Основная консольная программа
    class Program
    {
        static CourseManager manager = new CourseManager();

        static void Main()
        {
            SeedData();

            while (true)
            {
                Console.WriteLine("\n--- Система управления курсами ---");
                Console.WriteLine("1. Добавить курс");
                Console.WriteLine("2. Удалить курс");
                Console.WriteLine("3. Назначить преподавателя");
                Console.WriteLine("4. Записать студента");
                Console.WriteLine("5. Показать все курсы");
                Console.WriteLine("6. Курсы преподавателя");
                Console.WriteLine("7. Студенты на курсе");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                switch (Console.ReadLine())
                {
                    case "1": AddCourse(); break;
                    case "2": RemoveCourse(); break;
                    case "3": AssignTeacher(); break;
                    case "4": EnrollStudent(); break;
                    case "5": ShowAllCourses(); break;
                    case "6": ShowCoursesByTeacher(); break;
                    case "7": ShowStudentsInCourse(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); break;
                }
            }
        }

        static void SeedData()
        {
            manager.AddTeacher("Алиса");
            manager.AddTeacher("Боб");
            manager.AddTeacher("Марина");
            manager.AddTeacher("Иван");

            manager.AddStudent("Джон");
            manager.AddStudent("Мария");
            manager.AddStudent("Кира");
            manager.AddStudent("Лиза");

            manager.AddCourse("Математика", "online", "Zoom");
            manager.AddCourse("Физика", "offline", "Аудитория 101");
            manager.AddCourse("Программирование", "online", "Teams");

            manager.AssignTeacher(1, 1);
            manager.AssignTeacher(2, 2);
            manager.AssignTeacher(3, 1);

            manager.EnrollStudent(1, 1);
            manager.EnrollStudent(1, 2);
            manager.EnrollStudent(2, 1);
            manager.EnrollStudent(3, 2);
        }

        static void AddCourse()
        {
            Console.Write("Название курса: ");
            var name = Console.ReadLine();

            Console.WriteLine("Тип курса: 1. Онлайн  2. Офлайн");
            Console.Write("Введите номер: ");
            var type = Console.ReadLine() switch
            {
                "1" => "online",
                "2" => "offline",
                _ => ""
            };

            if (string.IsNullOrWhiteSpace(type))
            {
                Console.WriteLine("Неверный тип!");
                return;
            }

            Console.Write(type == "online" ? "Платформа: " : "Место: ");
            var param = Console.ReadLine();

            if (manager.AddCourse(name!, type, param!))
            {
                Console.WriteLine("Курс добавлен!");
                manager.GetAllCourses().Last().DisplayInfo();
            }
            else Console.WriteLine("Ошибка добавления.");
        }

        static void RemoveCourse()
        {
            Console.Write("Id курса: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                Console.WriteLine(manager.RemoveCourse(id) ? "Удалено." : "Курс не найден.");
        }

        static void AssignTeacher()
        {
            Console.Write("Id курса: ");
            int.TryParse(Console.ReadLine(), out int courseId);

            Console.WriteLine("Преподаватели:");
            foreach (var t in manager.GetTeachers())
                Console.WriteLine($"{t.Id}: {t.Name}");

            Console.Write("Id преподавателя: ");
            int.TryParse(Console.ReadLine(), out int teacherId);

            Console.WriteLine(manager.AssignTeacher(courseId, teacherId)
                ? "Назначено."
                : "Ошибка.");
        }

        static void EnrollStudent()
        {
            Console.Write("Id курса: ");
            int.TryParse(Console.ReadLine(), out int courseId);

            Console.WriteLine("Студенты:");
            foreach (var s in manager.GetStudents())
                Console.WriteLine($"{s.Id}: {s.Name}");

            Console.Write("Id студента: ");
            int.TryParse(Console.ReadLine(), out int studentId);

            Console.WriteLine(manager.EnrollStudent(courseId, studentId)
                ? "Студент записан."
                : "Ошибка записи.");
        }

        static void ShowAllCourses()
        {
            foreach (var c in manager.GetAllCourses()) c.DisplayInfo();
        }

        static void ShowCoursesByTeacher()
        {
            Console.WriteLine("Преподаватели:");
            foreach (var t in manager.GetTeachers())
                Console.WriteLine($"{t.Id}: {t.Name}");

            Console.Write("Введите Id: ");
            int.TryParse(Console.ReadLine(), out int teacherId);

            var list = manager.GetCoursesByTeacher(teacherId);

            if (list.Count == 0) Console.WriteLine("Нет курсов.");
            else foreach (var c in list) c.DisplayInfo();
        }

        static void ShowStudentsInCourse()
        {
            Console.Write("Введите Id курса: ");
            int.TryParse(Console.ReadLine(), out int courseId);

            var students = manager.GetStudentsInCourse(courseId);
            if (students.Count == 0)
            {
                Console.WriteLine("Нет студентов.");
                return;
            }

            Console.WriteLine("Студенты:");
            foreach (var s in students) Console.WriteLine($"{s.Id}: {s.Name}");
        }
    }
}
