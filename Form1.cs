using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateTimeWinForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dateTimePicker1.CustomFormat = "yyyy";
        }

        DateTime dateTime = new DateTime();

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTime = dateTimePicker1.Value;
        }
        private int GetDaysInYear()
        {
            int DaysInYear = 0;
            for(int i = 1; i <= 12; i++)
            {
                DaysInYear += DateTime.DaysInMonth(dateTime.Year, i);
            }
            return DaysInYear;
        }
        private int GetHoursInYear()
        {
            return 24 * GetDaysInYear();
        }
        private int GetMinInYear()
        {
            return 60 * GetHoursInYear();
        }
        private int GetSecInYear()
        {
            return 60 * GetMinInYear();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            LblDay.Text = GetDaysInYear().ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LblHour.Text = GetHoursInYear().ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LblMin.Text = GetMinInYear().ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LblSec.Text = GetSecInYear().ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblLeap.Text = DateTime.IsLeapYear(dateTime.Year).ToString();
        }

        DateTime dateTimeBirth = new DateTime();
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            dateTimeBirth = dateTimePicker2.Value;
        }

        private int CalculateYearsAge()
        {
            return DateTime.Now.Year - dateTimeBirth.Year;
        }
        private int CalculateMonthsAge()
        {
            int Months =  DateTime.Now.Month - dateTimeBirth.Month;
            int Years = CalculateYearsAge();
            if (Months < 0)
            {
                Months += 12;
                Years--;
            }
            return Years * 12 + Months;
        }
        private int CalculateDaysAge()
        {
            return (DateTime.Now.Date - dateTimeBirth.Date).Days;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            LblYearsAge.Text = CalculateYearsAge().ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LblDaysAge.Text = CalculateDaysAge().ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            LblMonthsAge.Text = CalculateMonthsAge().ToString();
        }

        private int[] CalculateExactAge()
        {
            int[] Arr = new int[3];
            int Years = CalculateYearsAge();
            int Months = DateTime.Now.Month - dateTimeBirth.Month;
            int Days = DateTime.Now.Day - dateTimeBirth.Day;
            if (Months < 0)
            {
                Months += 12;
                Years--;
                Arr[0] = Years;
                Arr[1] = Months;
                Arr[2] = Days;
            }
            return Arr;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int[] Arr = CalculateExactAge();
            LblExactAge.Text = Arr[0].ToString() + " Years\n";
            LblExactAge.Text += Arr[1].ToString() + " Months\n";
            LblExactAge.Text += Arr[2].ToString() + " Days";
        }
    }
}
