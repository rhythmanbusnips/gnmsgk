// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using System.ComponentModel;
using Financisto.Common.Attribute;
using Financisto.Common.Converters;

namespace Financisto.Common.Localization;

[TypeConverter(typeof(EnumDescriptionTypeConverter))]
public enum Language
{
    [LocalizedDescription("language_english")]
    English,
    [LocalizedDescription("language_ukrainian")]
    Ukrainian,
    [LocalizedDescription("language_polish")]
    Polish,
}
