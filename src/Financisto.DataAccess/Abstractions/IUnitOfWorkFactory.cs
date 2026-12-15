// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Financisto.DataAccess.Abstractions
{
    public interface IUnitOfWorkFactory
    {
        public IUnitOfWork CreateUnitOfWork();
    }
}
