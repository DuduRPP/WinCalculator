using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCalculator.Models
{
    public record class CalculatorButton(
      string Label, string CommandName
    );
}
