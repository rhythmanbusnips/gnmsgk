// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using Financisto.DataAccess.Abstractions;

namespace Financisto.DataAccess
{
    public class FinancistoDatabaseFactory : IFinancistoDatabaseFactory
    {
        public IFinancistoDatabase CreateDatabase() => new FinancistoDatabase();
    }
}
