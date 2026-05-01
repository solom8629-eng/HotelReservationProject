using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
    internal class Hotel
    {
        private string name;
        private string location;
        private string city;
        private string country;
        private string[] rooms = new string[20];
        private int NumberOfRoomsCount;
        public string Country
        {
            get { return country; }
            set { country = value; }
        }
        public int numberofrooms
        {
            get { return NumberOfRoomsCount; }
            set { NumberOfRoomsCount = value; }
        }
        public string this[int index]
        {
            get { return rooms[index]; }
            set
            {
                  rooms[index] = value;
               

            }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Location
        {
            get { return location; }
            set { location = value; }
        }
        public string City
        {
            get { return city; }
            set { city = value; }
        }
        public Hotel(string name, string location, string city, string country, int numberOfRoom, string[] rooms)
        {
            Name = name;
            Location = location;
            City = city;
            Country = country;
            numberofrooms = numberOfRoom;
            this.rooms = rooms;
        }
       
    }
}
