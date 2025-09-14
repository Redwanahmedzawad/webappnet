using System.ComponentModel.DataAnnotations;

namespace MvcFun.Models
{
    public class CalculatorViewModel
    {
        [Required(ErrorMessage = "Enter the first number")]
        public double A { get; set; }

        [Required(ErrorMessage = "Enter the second number")]
        public double B { get; set; }

        [Required]
        public string Operation { get; set; } = "Add";

        public double? Result { get; set; }
        public string? Error { get; set; }
    }
}
