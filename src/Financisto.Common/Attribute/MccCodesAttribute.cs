// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using System.Diagnostics.CodeAnalysis;

namespace Financisto.Common.Attribute
{
    [ExcludeFromCodeCoverage]
    public class MccCodesAttribute : System.Attribute
    {
        public int[] Codes { get; set; }

        public MccCodesAttribute(params int[] codes) => Codes = codes;
    }
}
