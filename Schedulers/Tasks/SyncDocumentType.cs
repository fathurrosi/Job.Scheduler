using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces; 

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncDocumentType : SchedulerBase<List<EtdmsVaDocumentType>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncDocumentType;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncDocumentType(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaDocumentType>> ExtractAsync()
        {
            return await _source.GetDocumentTypesAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaDocumentType> documentTypes)
        {
            if (documentTypes.Count == 0)
            {
                return;
            }

            await _target.SaveDocumentTypes(documentTypes);
        }
    }
}
