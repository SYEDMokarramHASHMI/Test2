using System;

namespace Api.Dtos.Employee;


 public class GetPaycheckDto
    {
        /// <summary>
        /// Employee ID for which the paycheck was calculated.
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Full name of the employee.
        /// </summary>
        public string EmployeeName { get; set; } = string.Empty;

        /// <summary>
        /// The gross (pre-deduction) amount per paycheck.
        /// </summary>
        public decimal GrossPerPaycheck { get; set; }

        /// <summary>
        /// Total benefit deduction per paycheck.
        /// </summary>
        public decimal DeductionPerPaycheck { get; set; }

        /// <summary>
        /// Net (take-home) pay per paycheck after deductions.
        /// </summary>
        public decimal NetPerPaycheck { get; set; }

        /// <summary>
        /// Total annual benefit cost for the employee and dependents.
        /// </summary>
        public decimal AnnualBenefitCost { get; set; }

        /// <summary>
        /// Optional breakdown of calculation components (for debugging or display).
        /// </summary>
        public PaycheckBreakdown? Breakdown { get; set; }
    }

    /// <summary>
    /// Provides optional details about the cost structure for transparency.
    /// </summary>
    public class PaycheckBreakdown
    {
        public decimal BaseEmployeeCostPerYear { get; set; }
        public decimal DependentCostPerYear { get; set; }
        public decimal AdditionalDependentCostPerYear { get; set; }
        public decimal HighEarnerSurcharge { get; set; }

        public decimal TotalBenefitCost =>
            BaseEmployeeCostPerYear +
            DependentCostPerYear +
            AdditionalDependentCostPerYear +
            HighEarnerSurcharge;
    }