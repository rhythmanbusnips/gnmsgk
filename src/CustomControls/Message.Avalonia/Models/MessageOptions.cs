// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using System;

namespace Message.Avalonia.Models;

public struct MessageOptions
{
    /// <summary>
    /// Automatically close the message after a certain duration.
    /// </summary>
    public TimeSpan? Duration { get; set; }
}
