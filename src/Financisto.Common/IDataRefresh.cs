// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿namespace Financisto.Common
{
    public interface IDataRefresh
    {
        IAsyncCommand RefreshDataCommand { get; }
    }
}
