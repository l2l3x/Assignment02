
using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1: รับข้อมูล
            Console.Write("Customer name: ");
            string? customerName = Console.ReadLine();

            Console.Write("Previous meter: ");
            string? previousText = Console.ReadLine();

            Console.Write("Current meter: ");
            string? currentText = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            bool validPrevious = int.TryParse(
                previousText, out int previousMeter);

            bool validCurrent = int.TryParse(
                currentText, out int currentMeter);

            if (string.IsNullOrWhiteSpace(customerName)
                || !validPrevious
                || !validCurrent
                || previousMeter < 0
                || currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วย
            int units = currentMeter - previousMeter;

            // TODO 4: เลือกอัตราค่าไฟ
            decimal rate;

            if (units <= 150)
            {
                rate = LowRate;
            }
            else if (units <= 400)
            {
                rate = MediumRate;
            }
            else
            {
                rate = HighRate;
            }

            // TODO 5: คำนวณค่าไฟและภาษี
            decimal electricity = units * rate;

            decimal subtotal = electricity + ServiceFee;

            decimal vat = subtotal * VatRate;

            decimal totalPayment = subtotal + vat;

            // TODO 6: แสดงผลลัพธ์
            Console.WriteLine("=== Electricity Bill ===");
            Console.WriteLine($"Customer : {customerName}");
            Console.WriteLine($"Units used : {units}");
            Console.WriteLine($"Rate per unit : {rate:N2}");
            Console.WriteLine($"Electricity : {electricity:N2}");
            Console.WriteLine($"Service fee : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal : {subtotal:N2}");
            Console.WriteLine($"VAT : {vat:N2}");
            Console.WriteLine($"Total payment : {totalPayment:N2} Baht");
        }
    }
}
