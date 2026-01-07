using System;
using System.Collections.Generic;
using System.Text;

namespace dp2_hudeccihula
{
    public class ModernAnalyticsLibrary
    {
        public void TrackEvent(string eventName, int severity)
        {
            Console.WriteLine($"[ModernAnalytics] Event: '{eventName}' | Severity: {severity}");
        }
    }
}
