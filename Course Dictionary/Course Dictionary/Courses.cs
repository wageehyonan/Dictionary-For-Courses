using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_Dictionary
{
    public class Courses
    {
        private int c_id;
        private string c_name;
        private string c_description;
        private string c_type;

        

        public int C_ID
        { get { return c_id; } set { c_id = value; } }
        public string C_NAME
            { get { return c_name; } set { c_name = value; } }
        public string Description
            { get { return c_description; } set { c_description = value; } }
        public string Type  
            { get { return c_type; } set { c_type = value; } }

        public Courses(int c_ID, string c_NAME, string description, string type)
        {
            C_ID = c_ID;
            C_NAME = c_NAME;
            Description = description;
            Type = type;
     
        }

        public override string ToString()
        {
            return $"Course ID {C_ID} Course Name {C_NAME} Course Discription {Description}  Course Type {Type}";
        }
    }
}
