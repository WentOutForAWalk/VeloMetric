using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using VeloMetric.Core;

namespace VeloMetric.Metrics
{
    public class SystemMetricsWorker : BackgroundService
    {
        private long _totalApplicationSizeInBytes;

        public SystemMetricsWorker()
        {
            // MyMeter.Metric.CreateObservableGauge<long>(
            //     "app_managed_memory_bytes",
            //     () => GC.GetTotalMemory(false)
            // );
            MyMeter.Metric.CreateObservableGauge<long>(
                "app_process_memory_bytes", 
                () => _totalApplicationSizeInBytes
            );  
        }
          protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var currentProcess = Process.GetCurrentProcess();
            
            while (!stoppingToken.IsCancellationRequested)
            {
                currentProcess.Refresh();
                _totalApplicationSizeInBytes = currentProcess.WorkingSet64;
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

            }
        }
    }
}
