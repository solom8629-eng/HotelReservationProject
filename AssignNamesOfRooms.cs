using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
    internal class AssignNamesOfRooms: Hotel
    {
                public AssignNamesOfRooms(string name, string location, string city, string country, int numberOfRoom, string[] rooms)
            : base(name, location, city, country, numberOfRoom, rooms)
        {
            int roomNumber = 0;
            for (int i = 65; i < 85; i++)
            {
                rooms[roomNumber] = "Room " + (char)i;
                roomNumber++;
            }
        }

       
    }
}
