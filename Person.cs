using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
   internal class Person
    {
        private string name;
        private DateTime dateOfBirth;
        private string address;
        public string Name
        {
            get { return name; }
            set 
            {
                if (name!=null)
                {
                    name = value;
                }
            }
        }
        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set 
            {

               
                
                    dateOfBirth = value;
                
            }
        }   
        public string Address
        {
            get { return address; }
            set 
            {
                if (address!=null)
                {
                    address = value;
                }
            }
        }
        public class Customer : Person
        {
            public Customer(string name, DateTime dateOfBirth, string address)
            {
                Name = name;
                DateOfBirth = dateOfBirth;
                Address = address;
            }
        }

    }
}
