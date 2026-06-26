using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces; 

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncCountry : SchedulerBase<List<EtdmsVaCountry>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncCountry;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncCountry(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaCountry>> ExtractAsync()
        {
            return await _source.GetCountriesAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaCountry> countries)
        {
            if (countries.Count == 0)
            {
                return;
            }

            await _target.SaveCountries(countries);
        }
    }
}
