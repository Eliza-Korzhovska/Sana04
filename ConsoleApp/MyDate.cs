using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class MyDate
    {
        protected int Year;
        protected int Month;
        protected int Day;
        protected int Hours;
        protected int Minutes;
        public MyDate()
        {
            Year = 2025;
            Month = 12;
            Day = 6;
            Hours = 10;
            Minutes = 17;
        }
        public MyDate(int year, int month, int day, int hours, int minutes)
        {
            Year = year;
            Month = month;
            Day = day;
            Hours = hours;
            Minutes = minutes;
        }

        public MyDate(MyDate other)
        {
            Year = other.Year;
            Month = other.Month;
            Day = other.Day;
            Hours = other.Hours;
            Minutes = other.Minutes;
        }
        public int GetYear()
        {
            return Year;
        }
        public int GetMonth()
        {
            return Month;
        }
        public int GetDay()
        {
            return Day;
        }
        public int GetHours()
        {
            return Hours;
        }
        public int GetMinutes()
        {
            return Minutes;
        }
        public void SetYear(int value)
        {
            Year = value;
        }
        public void SetMonth(int value)
        {
            Month = value;
        }
        public void SetDay(int value)
        {
            Day = value;
        }
        public void SetHours(int value)
        {
            Hours = value;
        }
        public void SetMinutes(int value)
        {
            Minutes = value;
        }
        public DateTime ToDateTime()
        {
            return new DateTime(Year, Month, Day, Hours, Minutes, 0);
        }
    }
}
