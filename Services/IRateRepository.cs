using CurrencyCoverter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCoverter.Services
{
    internal interface IRateRepository
    {
     SortedList<string, RateData> LoadAll();
      bool ImportFile(string filePath, out string message);
    }
    

}

