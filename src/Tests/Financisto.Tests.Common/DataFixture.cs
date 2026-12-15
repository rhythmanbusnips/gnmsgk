// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿namespace Financisto.Tests.Common
{
    using System.Linq;
    using AutoFixture;
    using AutoFixture.AutoMoq;

    public class DataFixture : Fixture
    {
        public DataFixture()
        {
            Behaviors.OfType<ThrowingRecursionBehavior>().ToList().ForEach(b => Behaviors.Remove(b));
            Behaviors.Add(new OmitOnRecursionBehavior(1));
            Customize(new AutoMoqCustomization());
        }
    }
}
