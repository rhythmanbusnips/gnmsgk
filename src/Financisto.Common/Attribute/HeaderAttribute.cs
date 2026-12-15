// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using System;
using System.Diagnostics.CodeAnalysis;

namespace Financisto.Common.Attribute
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class)]
    public class HeaderAttribute : System.Attribute
    {
        public string Header { get; set; }

        public HeaderAttribute(string header) => Header = header;
    }
}
