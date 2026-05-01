using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
    internal class premiumReservation: HotelReservation
    {
        public premiumReservation(Hotel hotel, Person.Customer customer, DateTime checkInDate, DateTime checkOutDate, int roomnumber) : base(hotel, customer, checkInDate, checkOutDate, roomnumber)
        {


        }
        public override string GetReservationDetails()
        {
          return $"Premium Reservation:\nHotel: {Hotel.Name}\nCustomer: {Customer.Name}\nCheck-In Date: {CheckInDate.ToShortDateString()}\nCheck-Out Date: {CheckOutDate.ToShortDateString()}\nRoom Number: {Roomnumber}";
        }

        public override double CalculateTotalCost()
        {
            double baseCost = 200;
            double totalCost=baseCost*((CheckInDate - CheckOutDate).TotalDays);
            return totalCost;
        }
        public override string ReserveRoom(int roomNumber)
        {
            if (roomNumber>=0&&roomNumber<=9)
            {
                Roomnumber = roomNumber;
                this[Roomnumber] = $"Room {Roomnumber} has been reserved.";
                return this[Roomnumber];
            }
            else
            {
                return "Invalid room number. Premium rooms are numbered from 0 to 9.";
            }
        }
        public override string ReserveRoomByDate(int roomNumber, DateTime CheckInDate, DateTime CheckOutDate)
        {
            return $"Room {roomNumber} has been reserved from {CheckInDate.ToShortDateString()} to {CheckOutDate.ToShortDateString()}.";
        }
        public override string ReserveRoom(int roomNumber, Person.Customer customer)
        {
            if ((roomNumber >= 0 && roomNumber <= 9))
            {
                Roomnumber = roomNumber;
                this[Roomnumber] = $"Room {Roomnumber} has been reserved for \n{Customer.Name}\n{Customer.Address}\n{Customer.DateOfBirth}";
                return this[Roomnumber];
            }
            else
            {
                return "Invalid room number. Premium rooms are numbered from 0 to 9.";
            }
        }//By Customer
        public override string SearchRoom(int roomNumber)
        {
            Roomnumber = roomNumber;
            if (roomNumber >= 0 && roomNumber < 10)
            {
                for (int i = 0; i < 20; i++)
                {
                    if (this[Roomnumber] != null)
                    {
                        return this[Roomnumber];
                    }
                }
            }

            return "Invalid Room:\n the room must between 0 and 9";
        }
    }
}
