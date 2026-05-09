using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.ViewModel
{
    public class AltContext
    {
        public string SearchResultsPageHeader { get; set; }
        public AlternateSoftwareRequest AlternateSoftwareRequest { get; set; }
        public List<BaseDetailModel> AltSoftwares { get; set; }
        public SoftwareDetail SelectedSoftware { get; set; }
        public bool HasReturnedFromDetailsPage { get; set; }
        public string NoAlternatesFound { get; set; }
    }
}
