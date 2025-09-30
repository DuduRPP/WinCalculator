using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinCalculator.Models;

namespace WinCalculator
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial string Display { get; set; } = "0";


        [ObservableProperty]
        public partial List<CalculatorButton> Buttons { get; set; }

        public MainViewModel()
        {
            Buttons =
            [
                new("C", "Clear"),
                new("( )", "Paren"),
                new("%", "Percent"),
                new("÷", "Divide"),
                new("7", "Number"),
                new("8", "Number"),
                new("9", "Number"),
                new("×", "Multiply"),
                new("4", "Number"),
                new("5", "Number"),
                new("6", "Number"),
                new("-", "Minus"),
                new("1", "Number"),
                new("2", "Number"),
                new("3", "Number"),
                new("+", "Plus"),
                new("+/-", "Sign"),
                new("0", "Number"),
                new(".", "Dot"),
                new("=", "Equals")
            ];
        }
    }
}
