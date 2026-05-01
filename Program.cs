using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static assignment_2.Person;

namespace assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Hotel hotel1= new Hotel("hotel1","Gamaa street", "Mansoura", "Egypt", 20, new string [20] );
            AssignNamesOfRooms assignNamesOfRooms = new AssignNamesOfRooms("hotel1", "Gamaa street", "Mansoura", "Egypt", 20, new string[20]);
            Customer customer1 = new Customer("ISLAM", new DateTime(2026, 5, 11),"Mansoura");
            StandardReservation reservation1 = new StandardReservation(hotel1,customer1, new DateTime(2026, 5, 11),new DateTime(2026, 5, 12),6);
            premiumReservation reservation2 = new premiumReservation(hotel1,customer1, new DateTime(2026, 5, 11),new DateTime(2026, 5, 12),7);
            Console.WriteLine
                ("\n \t\t\t" ,reservation1.GetReservationDetails(),
                "\n \t\t\t", reservation1.CalculateTotalCost(),
                "\n \t\t\t", reservation1.ReserveRoom(6),
                "\n \t\t\t", reservation2.GetReservationDetails(),
                "\n \t\t\t", reservation2.CalculateTotalCost(),
                "\n \t\t\t", reservation2.ReserveRoom(7)
                );
        }
    }
}
