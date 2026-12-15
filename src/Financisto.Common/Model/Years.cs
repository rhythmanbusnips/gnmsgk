// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Financisto.Common.Model
{
    [ExcludeFromCodeCoverage]
    public class Years : BaseModel
    {
        [Column("year")]
        public int? Year { get; set; }
    }
}