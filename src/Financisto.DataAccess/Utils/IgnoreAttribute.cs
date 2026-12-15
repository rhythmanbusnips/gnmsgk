// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using System;

namespace Financisto.DataAccess.Utils
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class IgnoreAttribute : Attribute
    {
    }
}
