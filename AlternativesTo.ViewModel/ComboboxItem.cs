using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlternativesTo.ViewModel
{
    public class ComboboxItem
    {
        public string Name { get; set; }
        public string Identifier { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
