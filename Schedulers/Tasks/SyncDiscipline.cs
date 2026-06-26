using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces; 

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncDiscipline : SchedulerBase<List<EtdmsVaDiscipline>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
       // public override string TaskCode => SchedulerCode.SyncDiscipline;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncDiscipline(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaDiscipline>> ExtractAsync()
        {
            return await _source.GetDisciplinesAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaDiscipline> disciplines)
        {
            if (disciplines.Count == 0)
            {
                return;
            }

            await _target.SaveDisciplines(disciplines);
        }
    }
}
