using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDDProject
{
    public class Deposit
    {
        public double Amount { get; set; }
        public double MinBalance { get; set; }
        public double Percent { get; set; }

        public bool Withdraw(double sum)
        {
            if (Amount - sum >= MinBalance)
            {
                Amount -= sum;
                return true;
            }
            return false;
        }

        public void Add(double sum)
        {
            Amount += sum;
        }

        public void AddPercent()
        {
            Amount += Amount * (Percent / 100);
        }
    }
}
