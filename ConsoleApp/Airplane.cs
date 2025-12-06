using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp
{
    internal class Airplane
    {
        protected string StartCity;
        protected string FinishCity;
        protected MyDate StartDate;
        protected MyDate FinishDate;
        public Airplane()
        {
            StartCity = "";
            FinishCity = "";
            StartDate = new MyDate();
            FinishDate = new MyDate();
        }
        public Airplane(string start, string finish, MyDate startDate, MyDate finishDate)
        {
            StartCity = start;
            FinishCity = finish;
            StartDate = new MyDate(startDate);
            FinishDate = new MyDate(finishDate);
        }
        public Airplane(Airplane a)
        {
            StartCity = a.StartCity;
            FinishCity = a.FinishCity;
            StartDate = new MyDate(a.StartDate);
            FinishDate = new MyDate(a.FinishDate);
        }

        public string GetStartCity()
        {
            return StartCity;
        }

        public string GetFinishCity()
        {
            return FinishCity;
        }

        public MyDate GetStartDate()
        {
            return StartDate;
        }

        public MyDate GetFinishDate()
        {
            return FinishDate;
        }
        public void SetStartCity(string city)
        {
            StartCity = city;
        }

        public void SetFinishCity(string city)
        {
            FinishCity = city;
        }

        public void SetStartDate(MyDate date)
        {
            StartDate = new MyDate(date);
        }

        public void SetFinishDate(MyDate date)
        {
            FinishDate = new MyDate(date); 
        }
        public int GetTotalTime()
        {
            return (int)(FinishDate.ToDateTime() - StartDate.ToDateTime()).TotalMinutes;
        }
        public bool IsArrivingToday()
        {
            return StartDate.GetYear() == FinishDate.GetYear() && StartDate.GetMonth() == FinishDate.GetMonth() && StartDate.GetDay() == FinishDate.GetDay();
        }
    }
}
