using CurrencyCoverter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCoverter.Services
{
    public class CurrencyConverter
    {
        public decimal Convert(
              decimal amount,
              string fromCurrency,
              string toCurrency,
              RateData rates)
        {
            // التحقق من المبلغ
            if (amount < 0)
                throw new ArgumentException(
                    "Amount cannot be negative.");

            // التحقق من وجود البيانات
            if (rates == null || rates.Rates == null)
                throw new ArgumentException(
                    "Exchange rates are not available.");

            // التحقق من وجود العملة المصدر
            if (!rates.Rates.ContainsKey(fromCurrency))
                throw new ArgumentException(
                    "Source currency not found.");

            // التحقق من وجود العملة الهدف
            if (!rates.Rates.ContainsKey(toCurrency))
                throw new ArgumentException(
                    "Target currency not found.");

            // الحصول على أسعار العملات
            decimal fromRate = rates.Rates[fromCurrency];
            decimal toRate = rates.Rates[toCurrency];

            // حساب سعر الصرف
            decimal exchangeRate = toRate / fromRate;

            // حساب المبلغ بعد التحويل
            decimal result = amount * exchangeRate;

            return result;
        }

        public decimal GetExchangeRate(
            string fromCurrency,
            string toCurrency,
            RateData rates)
        {
            if (rates == null || rates.Rates == null)
                throw new ArgumentException(
                    "Exchange rates are not available.");

            if (!rates.Rates.ContainsKey(fromCurrency) ||
                !rates.Rates.ContainsKey(toCurrency))
                throw new ArgumentException(
                    "Currency not found.");

            return rates.Rates[toCurrency] /
                   rates.Rates[fromCurrency];
        }
    }
}
