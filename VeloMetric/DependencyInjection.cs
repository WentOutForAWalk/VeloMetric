using Microsoft.Extensions.DependencyInjection;
using VeloMetric.Metrics;

namespace VeloMetric;

public static class DependencyInjection
{
    private static SystemMetricsWorker? _worker;

    public static void Start()
    {
        // Защита, чтобы не запустить воркер дважды
        if (_worker != null) return;

        // Просто создаем объект класса
        _worker = new SystemMetricsWorker();

        // Запускаем его внутренний цикл в фоне "в один клик"
        _ = _worker.StartAsync(CancellationToken.None);
    }

}