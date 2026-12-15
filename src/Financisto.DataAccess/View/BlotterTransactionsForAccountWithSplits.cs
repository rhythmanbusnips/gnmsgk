// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using System.ComponentModel.DataAnnotations.Schema;

namespace Financisto.DataAccess.View
{
    public class BlotterTransactionsForAccountWithSplits : TransactionsView
    {
        [Column("parent_account_id")]
        public int ParentAccountId { get; set; }
    }
}
