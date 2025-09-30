using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

        [RelayCommand]
        public void Append(string value)
        {
            Debug.WriteLine($"Append {value}");
            if (Display == "0")
            {
                Display = value;
            }
            else
            {
                Display += value;
            }
            Debug.WriteLine($"Display {Display}");
        }

        [RelayCommand]
        public void Clear()
        {
            Display = "0";
        }
    }
}
