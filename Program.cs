using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace task3
{
    class Student(int studentId, string name, int age)
    {
        public int studentId = studentId;
        public string name = name;
        public int age = age;
        public List<Course> courses = new List<Course>();

        public bool Enrooll(Course course)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId == course.courseId)
                    return false;
            }
            courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            string courseNames = "";

            if (courses.Count == 0)
                courseNames = "NO courses";

            else
            {
                for(int i = 0;i < courses.Count; i++)
                {
                    courseNames += courses[i].title;
                    if(i < courses.Count - 1)
                        courseNames += ", ";
                }

            }

            return "ID: " + studentId +
               ", Name: " + name +
               ", Age: " + age +
               ", Courses: " + courseNames;
        }










    }
    class Instructor(int instructorId, string name, string specialization)
    {
        public int instructorId = instructorId;
        public string name = name;
        public string specialization = specialization;

        public string PrintDetails()
        {
            return "ID: " + instructorId +
               ", Name: " + name +
               ", Specialization: " + specialization;
        }
    }

    class Course(int courseId, string title)
    {
        public int courseId = courseId;
        public string title = title;
        public string PrintDetails()
        {
            return "ID: " + courseId +
                   ", Title: " + title;

        }

    }
    class StudentManager()
    {
        public List<Student> students = new List<Student>();
        public List<Course> courses = new List<Course>();
        public List<Instructor> instructors = new List<Instructor>();

        public bool Addstudent(Student student)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].studentId == student.studentId)
                    return false;


            }
            students.Add(student);
            return true;

        }
        public bool AddInstructor(Instructor instructor)
        {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].instructorId == instructor.instructorId)
                    return false;
            }
            instructors.Add(instructor);
            return true;
        }
        public bool AddCourse(Course course)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId == course.courseId)
                    return false;
            }
            courses.Add(course);
            return true;
        }
        public Student FindStudent(int id)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].studentId == id)
                    return students[i];
            }
            return null;
        }

        public Course FindCourse(int id)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId == id)
                    return courses[i];
            }
            return null;


        }
        public Instructor FindInstructor(int id)
        {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].instructorId == id)
                    return instructors[i];
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student s = FindStudent(studentId);
            Course c = FindCourse(courseId);

            if (s == null || c == null)
                return false;


            return s.Enrooll(c);



        }
        public Course FindCourseByName(string name)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].title == name)
                    return courses[i];
            }

            return null;





        }

    }





    internal class Program
    {
        static void Main(string[] args)
        {
            int selection;
            StudentManager manager = new StudentManager();

            do
            {
                Console.WriteLine("1.Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Instructors");
                Console.WriteLine("7. Find the student by id ");
                Console.WriteLine("8. Fine the course by id or name ");
                Console.WriteLine("9. Exit");

                Console.WriteLine("Enter Your selection");
                 selection = Convert.ToInt32(Console.ReadLine());


                switch (selection)
                {
                    case 1:
                        {
                            Console.WriteLine("Enter Student ID");
                            int id = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter Student Name");
                            string name = Console.ReadLine();

                            Console.WriteLine("Enter Student Age");
                            int age = Convert.ToInt32(Console.ReadLine());

                            manager.Addstudent(new Student(id, name, age));

                            Console.WriteLine("Student Added Successfuly");



                        }
                        break;
                    case 2:
                        {
                            Console.WriteLine("Enter Instructor ID");
                            int id = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter Instructor Name");
                            string name = Console.ReadLine();

                            Console.WriteLine("Enter Specialization");
                            string specialization = Console.ReadLine();

                            manager.AddInstructor(new Instructor(id, name, specialization));


                            Console.WriteLine("Instructor Added Successfully");


                        }
                        break;
                    case 3:
                        {
                            Console.WriteLine("Enter Course ID");
                            int courseId = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter Course Title");
                            string title = Console.ReadLine();

                            Console.WriteLine("Enter Instructor ID");
                            int instructorId = Convert.ToInt32(Console.ReadLine());

                            Instructor instructor = manager.FindInstructor(instructorId);

                            if (instructor == null)
                            {
                                Console.WriteLine("Instructor Not Found");
                            }
                            else
                            {
                                manager.AddCourse(new Course(courseId, title));
                                Console.WriteLine("Course Added Successfully");


                            }



                        }
                        break;
                    case 4:
                        {
                            Console.WriteLine("Enter Student ID");
                            int studentId = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Enter Course ID");
                            int courseId = Convert.ToInt32(Console.ReadLine());

                            bool enrolled = manager.EnrollStudentInCourse(studentId, courseId);

                            if (enrolled)
                                Console.WriteLine("Student Enrolled Successfully");
                            else
                                Console.WriteLine("Enrollment Failed");


                        }
                        break;
                        case 5:
                        {

                            Console.WriteLine("\n--- Students List ---");

                            for(int i = 0; i < manager.students.Count; i++)
                            {
                                Console.WriteLine(manager.students[i].PrintDetails());
                            }


                        }
                        break;
                        case 6:
                        {
                            if (manager.instructors.Count == 0)
                            {
                                Console.WriteLine("No instructors found");
                            }
                            else
                            {
                                for (int i =0;i< manager.instructors.Count; i++)
                                {
                                    Console.WriteLine(manager.instructors[i].PrintDetails());
                                }
                            }

                        }
                        break ;
                        case 7:
                        {
                            Console.WriteLine("Enter Student ID");
                            int id = Convert.ToInt32(Console.ReadLine());

                            Student student= manager.FindStudent(id);

                            if(student==null)
                                Console.WriteLine("Student Not Found");
                            else
                                Console.WriteLine(student.PrintDetails());


                        }
                        break; 
                        case 8:
                        {
                            Console.WriteLine("1. Search by ID");
                            Console.WriteLine("2. Search by Name");
                            int choice = Convert.ToInt32(Console.ReadLine());

                            if (choice == 1)
                            {
                                Console.WriteLine("Enter Course ID");
                                int id = Convert.ToInt32(Console.ReadLine());
                                Course course = manager.FindCourse(id);
                                if(course==null)
                                    Console.WriteLine("Course not found");
                                else
                                    Console.WriteLine(course.PrintDetails());

                                   

                            }
                            else if (choice == 2)
                            {
                                Console.WriteLine("Enter Course Name");
                                string name = Console.ReadLine();

                                Course course =manager.FindCourseByName(name);
                                if (course == null)
                                    Console.WriteLine("Course not found");
                                else
                                    Console.WriteLine(course.PrintDetails());

                            }


                        }
                        break;
                        case 9:
                        {
                            Console.WriteLine("Program Ended ");
                            
                        }
                        break ;
                        default:
                        {
                            Console.WriteLine("Invalid choice");
                            break;
                        }

                       







                }



            } while (selection!=9);














        }
    }
}
