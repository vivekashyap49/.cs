using System;
using System.Globalization;

namespace IPA8
{
    public class Solution
    {
        public static void Main(string[] args)
        {
            Hotel[] hotels = new Hotel[4];
            for (int i = 0; i < hotels.Length; i++)
            {
                int id = int.Parse(Console.ReadLine());
                string name = Console.ReadLine();
                string date = Console.ReadLine();
                int rooms = int.Parse(Console.ReadLine());
                string wifi = Console.ReadLine();
                double bill = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                hotels[i] = new Hotel(id, name, date, rooms, wifi, bill);
            }

            string month = Console.ReadLine();
            string wifiOption = Console.ReadLine();

            int roomsBooked = noOfRoomsBookedInGivenMonth(hotels, month);
            Console.WriteLine(roomsBooked > 0 ? roomsBooked.ToString() : "No rooms booked in the given month");

            Hotel result = searchHotelByWifiOption(hotels, wifiOption);
            if (result != null)
                Console.WriteLine(result.HotelId);
            else
                Console.WriteLine("No such option available");
        }

        public static int noOfRoomsBookedInGivenMonth(Hotel[] hotels, string month)
        {
            int total = 0;
            foreach (Hotel hotel in hotels)
            {
                if (hotel.DateOfBooking.IndexOf(month, StringComparison.OrdinalIgnoreCase) >= 0)
                    total += hotel.NoOfRoomsBooked;
            }
            return total;
        }

        public static Hotel searchHotelByWifiOption(Hotel[] hotels, string wifi)
        {
            Hotel[] matching = Array.FindAll(hotels, h =>
                string.Equals(h.WifiFacility, wifi, StringComparison.OrdinalIgnoreCase));

            Array.Sort(matching, (a, b) => b.TotalBill.CompareTo(a.TotalBill));
            return matching.Length >= 2 ? matching[1] : null;
        }
    }

    public class Hotel
    {
        private int hotelId;
        private string hotelName;
        private string dateOfBooking;
        private int noOfRoomsBooked;
        private string wifiFacility;
        private double totalBill;

        public Hotel(int hotelId, string hotelName, string dateOfBooking,
            int noOfRoomsBooked, string wifiFacility, double totalBill)
        {
            this.hotelId = hotelId;
            this.hotelName = hotelName;
            this.dateOfBooking = dateOfBooking;
            this.noOfRoomsBooked = noOfRoomsBooked;
            this.wifiFacility = wifiFacility;
            this.totalBill = totalBill;
        }

        public int HotelId { get { return hotelId; } set { hotelId = value; } }
        public string HotelName { get { return hotelName; } set { hotelName = value; } }
        public string DateOfBooking { get { return dateOfBooking; } set { dateOfBooking = value; } }
        public int NoOfRoomsBooked { get { return noOfRoomsBooked; } set { noOfRoomsBooked = value; } }
        public string WifiFacility { get { return wifiFacility; } set { wifiFacility = value; } }
        public double TotalBill { get { return totalBill; } set { totalBill = value; } }
    }
}
