using System;
using System.Collections.Generic;
using System.Text;

namespace dp2_hudeccihula
{
    public class AnalyticsAdapter : ILogger
    {
        private readonly ModernAnalyticsLibrary _analytics;

        public AnalyticsAdapter(ModernAnalyticsLibrary analytics)
        {
            _analytics = analytics;
        }

        public void Log(string message)
        {
            _analytics.TrackEvent(message, 1);
        }
    }
}
