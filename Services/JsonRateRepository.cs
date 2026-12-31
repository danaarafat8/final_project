using CurrencyCoverter.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCoverter.Services
{
    public class JsonRateRepository:IRateRepository
    

     
    {
       
            private readonly string folderPath;

            public JsonRateRepository(string path)
            {
                folderPath = path;
            }

            public SortedList<string, RateData> LoadAll()
            {
                SortedList<string, RateData> archive = new SortedList<string, RateData>();
                JavaScriptSerializer serializer = new JavaScriptSerializer();

                if (!Directory.Exists(folderPath))
                    return archive;

                string[] files = Directory.GetFiles(folderPath, "*.json");

                foreach (string file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        RateData data = serializer.Deserialize<RateData>(json);

                        if (data == null || data.Rates == null || data.Base != "USD")
                            continue;

                        DateTime date;
                        if (!DateTime.TryParseExact(
                            data.Date,
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out date))
                            continue;

                        if (!data.Rates.ContainsKey("USD") || data.Rates["USD"] != 1m)
                            continue;

                        bool valid = true;
                        foreach (var rate in data.Rates)
                        {
                            if (rate.Value <= 0)
                            {
                                valid = false;
                                break;
                            }
                        }

                        if (!valid)
                            continue;

                        archive[data.Date] = data;
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }

                return archive;
            }

            public bool ImportFile(string filePath, out string message)
            {
                try
                {
                    if (!File.Exists(filePath))
                    {
                        message = "الملف غير موجود.";
                        return false;
                    }

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string destFile = Path.Combine(folderPath, Path.GetFileName(filePath));
                    File.Copy(filePath, destFile, true);
                    message = "تم استيراد الملف بنجاح.";
                    return true;
                }
                catch (Exception ex)
                {
                    message = "حدث خطأ أثناء الاستيراد: " + ex.Message;
                    return false;
                }
            }
        
    }

}

