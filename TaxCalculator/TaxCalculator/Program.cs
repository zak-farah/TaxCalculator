// See https://aka.ms/new-console-template for more information
using System;


class TaxCalculator
{
   
    static void Main(string[] args)
    {
        while (true)
        {

            Console.Write("Enter your annual income: ");
            string income_input = Console.ReadLine();
            Console.Write("Enter your Country: ");
            string country = Console.ReadLine();

            if (string.IsNullOrEmpty(country))

            {
                Console.WriteLine("Invalid input. Please enter a valid country.");
                continue;



            }

            if (decimal.TryParse(income_input, out decimal income) && income >= 0)
            {
                decimal totalTax = CalculateProgressiveTax(income, country);
                Console.WriteLine($"\nTotal Tax Owed: {totalTax:C2}");
                decimal netIncome = income - totalTax;
                Console.WriteLine($"Net Income: {netIncome:C2}");
                decimal effectiveTaxRate = (totalTax / income);
                Console.WriteLine($"Effective Tax Rate: { effectiveTaxRate:P2}");
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a positive number.");
                continue;
            }
        }
       
    }


    public static decimal CalculateProgressiveTax(decimal income, string country)
    {
       
        decimal[] brackets;
        decimal[] rates;

        if (string.Equals(country, "Canada", StringComparison.OrdinalIgnoreCase))

        {
            brackets = new decimal[]
          { 0M, 53359M, 106717M, 165430M, 235675M, decimal.MaxValue };

            rates = new decimal[]
           { 0.15M, 0.205M, 0.26M, 0.29M, 0.33M };
        }
        else if (
            string.Equals(country, "United States", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(country, "USA", StringComparison.OrdinalIgnoreCase)
)
        {
            brackets = new decimal[]
            { 0M, 11000M, 44725M, 95375M, 182100M, 231250M, 578125M, decimal.MaxValue };

            rates = new decimal[]
           { 0.10M, 0.12M, 0.22M, 0.24M, 0.32M, 0.35M, 0.37M }; 
        }

        else
        {
            throw new ArgumentException("Unsupported country");
          

        }


        decimal totalTax = 0M;


        for (int i = 0; i < rates.Length; i++)
        {
        
            decimal lowerBound = brackets[i];
           
            decimal upperBound = brackets[i + 1];
           
            decimal rate = rates[i];


         
            if (income <= lowerBound)
            {
                break;
            }


            decimal taxableInThisBracket;
            if (income < upperBound)
            {
                taxableInThisBracket = income - lowerBound;
                Console.WriteLine($"Tax paid in this tax bracket: {taxableInThisBracket:C2}");
                Console.WriteLine($"Tax rate in this tax bracket: {rate:P2}");


            }
            else
            {
                taxableInThisBracket = upperBound - lowerBound;
                Console.WriteLine($"Tax paid in this tax bracket: {taxableInThisBracket:C2}");
                Console.WriteLine($"Tax rate in this tax bracket: {rate:P2}");
            }


            totalTax += taxableInThisBracket * rate;
        }


        return totalTax;
    }
}


