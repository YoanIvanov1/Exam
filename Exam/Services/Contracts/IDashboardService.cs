using Exam.ViewModels;

namespace Exam.Services.Contracts
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetStatisticsAsync();
    }
}
