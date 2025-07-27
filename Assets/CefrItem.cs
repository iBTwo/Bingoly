
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bingoly.Models
{
    public partial class CefrItem : ObservableObject
    {
        public string? CEFR { get; set; }
        public string? Color { get; set; }

        [ObservableProperty]
        private bool isSelected;
    }
}
