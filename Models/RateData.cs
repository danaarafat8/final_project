using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCoverter.Models
{
    public class RateData
    {
       
            public string Date { get; set; }
            public string Base { get; set; }
            public Dictionary<string, decimal> Rates { get; set; }
        
    }

}
