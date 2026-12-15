// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Financisto.Common.Converters
{
    public class InverseBooleanConverter : BooleanConverter<bool>
    {
        public InverseBooleanConverter() :
            base(false, true)
        { }
    }
}
