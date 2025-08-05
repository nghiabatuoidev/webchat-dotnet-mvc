using JoyX.Services;

namespace JoyX.BackGroundServices
{
    public class ReelBackGroundService : BackgroundService
    {
        private readonly ReelService _reelService;

        public ReelBackGroundService(ReelService reelService)
        {
            _reelService = reelService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _reelService.CleanupExpiredReelsAsync();
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken); // Chờ 24 giờ trước khi chạy lại
            }
        }
    }
}
