using System.Collections.Generic;

namespace Composition_App.ViewModels
{
    public class ReportsViewModel
    {
        public int Days { get; set; }

        public List<string> DailyLabels { get; set; } = new();

        public List<int> DailyIncomingCounts { get; set; } = new();
        public List<int> DailyOutgoingCounts { get; set; } = new();
        public List<int> DailyWriteOffCounts { get; set; } = new();
        public List<int> DailyAdjustmentCounts { get; set; } = new();

        public int TopLimit { get; set; }
        public List<string> TopProductLabels { get; set; } = new();
        public List<decimal> TopProductQuantities { get; set; } = new();
    }
}
