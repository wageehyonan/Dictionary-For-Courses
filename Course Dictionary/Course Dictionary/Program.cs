
namespace Course_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Students> St_list = [new Students(1,"Ali","email@.com","1234566",1),
                                      new Students(2,"Hessin","email@.com","1234566", 3),
                                      new Students(3,"Khaled","email@.com","1234566", 1),
                                      new Students(4,"Shreef","email@.com","1234566",2),
                                      new Students(5,"Mahmoude","email@.com","1234566",3),
                                      new Students(6,"Mohamed","email@.com","1234566",2),
                                     ];

            List<Courses> CS_Llist = [new Courses(1,"Html","Dis","web"),
                                      new Courses(2,"Java","Dis","Prog"),
                                      new Courses(3,"Algorith","Dis","DataScience")
                                       ];

            Dictionary<Courses, List<Students>> course_student = new Dictionary<Courses, List<Students>>();
            foreach (Courses csl in  CS_Llist) 
            {      List<Students> st_temp=new List<Students>();
                foreach(Students st in St_list)
                {
                    if (csl.C_ID == st.C_ID)
                    {
                        st_temp.Add(st);
                    }

                }
                course_student.Add(csl, st_temp);
            }

            foreach(KeyValuePair<Courses,List<Students>> kstcs  in course_student)
            {
                Console.WriteLine(kstcs.Key);
                Console.WriteLine("---------------------");
                foreach (Students st in kstcs.Value)
                {
                    Console.WriteLine(st);
                }
                Console.WriteLine("---------------------");
            }

        }


    }
}
