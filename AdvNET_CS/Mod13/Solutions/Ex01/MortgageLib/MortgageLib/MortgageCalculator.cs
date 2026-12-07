using System;
using System.Collections.Generic;
using System.Text;

namespace MortgageLib
{
    public class MortgageCalculator
    {
        // Private data members
        private decimal _principal;
        private float _interestRate;
        private short _loanLength;

        // Public properties
        public decimal Principal
        {
            get { return _principal; }
            set { _principal = value; }
        }
        public float InterestRate
        {
            get { return _interestRate; }
            set { _interestRate = value; }
        }
        public short LoanLength
        {
            get { return _loanLength; }
            set { _loanLength = value; }
        }

        // Public methods
        public decimal CalculateMonthlyPayment()
        {
            // MIR = Monthly Interest Rate
            float MIR = _interestRate / 1200;

            // NP = Number of Payments
            short NP = (short)(_loanLength * 12);

            decimal pmt = (decimal)(
                ((double)_principal * MIR) /
                (1 - Math.Pow(1 + MIR, -NP))
                );
            return decimal.Round(pmt, 2);
        }
        public decimal CalculateInterestCost()
        {
            // pmt = Monthly Payment
            decimal pmt = CalculateMonthlyPayment();

            // NP = Number of Payments
            short NP = (short)(_loanLength * 12);

            decimal cost = (pmt * NP) - _principal;
            return decimal.Round(cost, 2);
        }
    }
}
