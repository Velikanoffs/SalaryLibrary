using System;

namespace SalaryLibrary
{
    public class SalaryService
    {
        public decimal CalculateSalary(decimal hourlyRate, int hoursWorked, int bonus, int taxPercent)
        {
            if (hourlyRate < 0)
                throw new ArgumentException("Почасовая ставка не может быть отрицательной");
            if (hoursWorked < 0)
                throw new ArgumentException("Количество часов не может быть отрицательным");
            if (bonus < 0)
                throw new ArgumentException("Премия не может быть отрицательной");
            if (taxPercent < 0 || taxPercent > 100)
                throw new ArgumentException("Налог должен быть в диапазоне от 0 до 100");

            decimal salary;
            if (hoursWorked <= 160)
                salary = hourlyRate * hoursWorked;
            else
            {
                int overtime = hoursWorked - 160;
                salary = (hourlyRate * 160) + (overtime * hourlyRate * 1.5m);
            }

            salary += bonus;
            decimal tax = salary * taxPercent / 100;
            return salary - tax;
        }
    }
}