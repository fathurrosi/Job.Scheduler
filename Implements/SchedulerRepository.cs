using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Job.Scheduler.Implements
{
    public class SchedulerRepository : ISchedulerRepository
    {
        private readonly ISourceExecutor _executor;
        public SchedulerRepository(ISourceExecutor executor)
        {
            _executor = executor;
        }

        public async Task<List<EtdmsScheduler>> GetSchedulers()
        {
            return await _executor.ExecuteListAsync<EtdmsScheduler>("sp_GetSchedulers");
        }         
    }
}
