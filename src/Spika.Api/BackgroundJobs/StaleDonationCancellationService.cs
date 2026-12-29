using MediatR;
using Spika.Application.Features.Donations.Commands.CancelStaleDonations;

namespace Spika.Api.BackgroundJobs;

// Her saat çalışır: 30 gün içinde kargoya verilmeyen bağışları otomatik iptal eder
public class StaleDonationCancellationService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StaleDonationCancellationService> _logger;

    public StaleDonationCancellationService(IServiceScopeFactory scopeFactory, ILogger<StaleDonationCancellationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        // İlk çalıştırma açılışta; sonra saatte bir
        do
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                var cancelled = await sender.Send(new CancelStaleDonationsCommand(), stoppingToken);

                if (cancelled > 0)
                {
                    _logger.LogInformation("{Count} bağış süresi içinde kargoya verilmediği için otomatik iptal edildi.", cancelled);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Bir çalıştırmanın hatası görevi durdurmasın; bir sonraki saatte yeniden denenir
                _logger.LogError(ex, "Kargoya verilmeyen bağışların otomatik iptali başarısız oldu.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
