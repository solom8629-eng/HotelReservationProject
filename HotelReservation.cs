using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
    internal abstract class HotelReservation
    {
        private Hotel hotel;
        private Person.Customer customer;
        private DateTime checkInDate;
        private DateTime checkOutDate;
        private int roomnumber;
        
        public Hotel Hotel
        {
            get { return hotel; }
            set { hotel = value; }
        }
        public Person.Customer Customer
        {
            get { return customer; }
            set { customer = value; }
        }
        public DateTime CheckInDate
        {
            get { return checkInDate; }
            set { checkInDate = value; }
        }
        public DateTime CheckOutDate
        {
            get { return checkOutDate; }
            set { checkOutDate = value; }
        }
        public int Roomnumber
        {
            
            get { return roomnumber; }
            set
            {
                if (value >= 0 && value < 20)
                {
                    roomnumber = value;

                }
                else
                {
                    Console.WriteLine("EORR : the room number must between 0 and 19");
                }
            }
        }
        public string this[int index]
        {
            get { return hotel[index]; }
            set { hotel[index] = value; }
        }
        public HotelReservation(Hotel hotel, Person.Customer customer, DateTime checkInDate, DateTime checkOutDate, int roomnumber)
        {
            Hotel = hotel;
            Customer = customer;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            Roomnumber = roomnumber;
        }
        public abstract string GetReservationDetails();
        public abstract double CalculateTotalCost();
        public abstract string ReserveRoom(int roomNumber);
        public abstract string ReserveRoomByDate(int roomNumber, DateTime CheckInDate,DateTime CheckOutDate);
        public abstract string ReserveRoom(int roomNumber, Person.Customer customer);
        public abstract string SearchRoom(int roomnumber);
        public static bool operator ==(HotelReservation r1, HotelReservation r2)
        {
            if (r1.Customer == r2.Customer && r1.Hotel == r2.Hotel && r1.CheckInDate == r2.CheckInDate && r1.CheckOutDate == r2.CheckOutDate)
            {
                return true;
            }
            return false;
        }
        public static bool operator !=(HotelReservation r1, HotelReservation r2)
        {
            if (!(r1.Customer == r2.Customer && r1.Hotel == r2.Hotel && r1.CheckInDate == r2.CheckInDate && r1.CheckOutDate == r2.CheckOutDate))
            {
                return false;
            }
            return true;
        }
       
    }
}
