
using System.Diagnostics.Metrics;

namespace VeloMetric.Core;
    public static class MyMeter
    {
        public static readonly Meter Metric = new("MyCompany.MyAwesomeLibrary", "1.0.0");
    }

