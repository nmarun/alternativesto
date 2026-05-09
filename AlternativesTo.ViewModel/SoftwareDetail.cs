using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.ViewModel
{
    public class BaseDetailModel { }

    public class AdvertModel : BaseDetailModel { }

    public class SoftwareDetail : BaseDetailModel
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string VoteCount { get; set; }
        public string IconUrl { get; set; }
        public string Licence { get; set; }
        public string ShortDescription { get; set; }
        public string AvailableOnPlatforms { get; set; }
    }
}
