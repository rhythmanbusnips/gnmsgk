// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using System.ComponentModel;

namespace Financisto.Common.Entities
{
    public enum ExchangeRatesProviders
    {
        None,
        [Description("monobank.ua")]
        Monobank,
        [Description("openexchangerates.org")]
        OpenExchangeRates,
        [Description("freecurrencyrates.com")]
        FreeCurrencyRates,
        [Description("floatrates.com")]
        FloatRates
    }
}
