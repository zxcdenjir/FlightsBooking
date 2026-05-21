using System;
using System.Collections.Generic;
using System.Text;

namespace FlightsBookingX.Core;

public static class Platform
{
    public static bool IsBrowser => OperatingSystem.IsBrowser();

    public static bool IsAndroid => OperatingSystem.IsAndroid();

    public static bool IsDesktop =>
        OperatingSystem.IsWindows() ||
        OperatingSystem.IsLinux() ||
        OperatingSystem.IsMacOS();
}
