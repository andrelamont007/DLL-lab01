using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDL_lab01
{
        public class DDL
        {
            private const double tax = 0.14975;

            public static double CalculateTax(double amount)
            {
                return amount * tax;
            }

            public static double AddTax(double amount)
            {
                return amount + (amount * tax);
            }

        public static double[] CalculateTaxes(double[] amounts)
        {
            double[] taxes = new double[amounts.Length];
            for (int i = 0; i < amounts.Length; i++)
            {
                taxes[i] = amounts[i] * tax;
            }
            return taxes;
        }

        public static double[] AddTaxes(double[] amounts)
        {
            double[] totals = new double[amounts.Length];
            for (int i = 0; i < amounts.Length; i++)
            {
                totals[i] = amounts[i] + (amounts[i] * tax);
            }
            return totals;
        }


    }
    }
