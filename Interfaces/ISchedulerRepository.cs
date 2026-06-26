using Job.Scheduler.Entities;

namespace Job.Scheduler.Interfaces
{
    public interface ISchedulerRepository
    {
        Task<List<EtdmsScheduler>> GetSchedulers();
    }
}
