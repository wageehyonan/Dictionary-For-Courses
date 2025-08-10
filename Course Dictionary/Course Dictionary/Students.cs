using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_Dictionary
{
    public class Students
    {
        private int s_id;
        private string s_name;
        private string s_email;
        private string s_phone;
        private int c_id;

       

        public int S_ID
            { get { return s_id; } set { s_id = value; } }
        public string S_Name    
            { get { return s_name; } set { s_name = value; } }
        public string S_Email
            { get { return s_email; } set { s_email = value; } }

        public string S_phone   
            { get { return s_phone; } set { s_phone = value; } }
        public int C_ID
        { get { return c_id; } set {  c_id = value; } }
        
        public Students(int iD, string name, string email, string phone,int crs)
        {
            S_ID = iD;
            S_Name = name;
            S_Email = email;
            S_phone = phone;
           C_ID = crs;
        }

        public override string ToString()
        {
            return $"Student ID {S_ID}  Student Name {S_Name}   Student Email{S_Email}    Student phone{S_phone}  ";
        }
    }
}
