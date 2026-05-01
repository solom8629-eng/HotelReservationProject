using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
    internal class StandardReservation : HotelReservation
    {
        public StandardReservation(Hotel hotel, Person.Customer customer, DateTime checkInDate, DateTime checkOutDate, int roomnumber) : base(hotel, customer, checkInDate, checkOutDate, roomnumber) 
        {
        
        
        
        }
        public override string GetReservationDetails()
        {
            return $"Standard Reservation:\nHotel: {Hotel.Name}\nCustomer: {Customer.Name}\nCheck-In Date: {CheckInDate.ToShortDateString()}\nCheck-Out Date: {CheckOutDate.ToShortDateString()}\nRoom Number: {Roomnumber}";
        }

        public override double CalculateTotalCost()
        {
            double baseCost = 100; 
            double totalCost = baseCost * (CheckOutDate - CheckInDate).TotalDays;
            return totalCost;
        }
        public override string ReserveRoom(int roomNumber)
        {
            if (!(roomNumber >= 0 && roomNumber <= 9))
            {
                Roomnumber= roomNumber;
                this[roomNumber] = $"the room {Roomnumber} is reserved ";
                return this[roomNumber];
            }
            else
            {
                return "Invalid room number. Standard rooms are numbered from 10 to 19.";
            }
        }
        public override string ReserveRoomByDate(int roomNumber, DateTime CheckInDate, DateTime CheckOutDate)
        {
            if (roomNumber >= 0 && roomNumber < 20)
            {
                Roomnumber = roomNumber;
                return $"Room {Roomnumber} has been reserved from {CheckInDate.ToShortDateString()} to {CheckOutDate.ToShortDateString()}.";
            }
            else 
            {
                return "Invalid room number. Standard rooms are numbered from 10 to 19.";
            }
        }
        public override string ReserveRoom(int roomNumber, Person.Customer customer)
        {
            if (!(roomNumber >= 0 && roomNumber <= 9))
            {
                Roomnumber = roomNumber;
                this[Roomnumber] = $"Room {Roomnumber} has been reserved for {Customer.Name},{Customer.Address},{Customer.DateOfBirth}";
                return this[Roomnumber];
            }
            else
            {
                return "Invalid room number. Standard rooms are numbered from 10 to 19.";
            }
        }//By Customer
        public override string SearchRoom(int roomNumber)
        {
            Roomnumber=roomNumber;
            if (roomNumber>=10&&roomNumber<20)
            {
                for (int i = 0;  i < 20;  i++)
                {
                    if (this[Roomnumber] !=null)
                    {
                        return this[Roomnumber];
                    }
                }
            }
            
            return "Invalid Room:\n the room must between 10 and 19";
        }
        public static bool operator +(Hotel hotel, StandardReservation reservation)
        {
            if (hotel != null && reservation != null)
            {
                
                hotel.Name += reservation.GetReservationDetails();
                return true; 
            }
            return false;
        }
    }
}
