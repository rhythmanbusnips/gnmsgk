// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Financisto.DataAccess.Data
{
    public interface IIdentity
    {
        int Id { get; set; }

        long UpdatedOn { get; set; }
    }
}
