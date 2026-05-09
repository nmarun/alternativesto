using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.ViewModel
{
    public class AlternateSoftwareRequest
    {
        public string SearchText { get; set; }
        public bool IsRecent { get; set; }
        public bool IsPopular { get; set; }
        public string Platform { get; set; }
        public string License { get; set; }
    }
}
