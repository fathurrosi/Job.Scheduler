using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;
using System.Data;

namespace Job.Scheduler.Implements
{
    public sealed class SourceRepository : ISourceRepository
    {
        private readonly ISourceExecutor _executor;
        public SourceRepository(ISourceExecutor executor)
        {
            _executor = executor;
        }

        public async Task UpdateRunInformation(
    string schedulerCode,
    DateTime lastRun,
    DateTime? nextRun)
        {
            const string sql = @"
        UPDATE ETDMS_SCHEDULER
        SET
            LAST_RUN = @LastRun,
            NEXT_RUN = @NextRun,
            UPDATED_DATE = GETDATE()
        WHERE SCHEDULER_CODE = @SchedulerCode";

            await _executor.ExecuteNonQueryAsync(
                sql, CommandType.Text,
                new
                {
                    SchedulerCode = schedulerCode,
                    LastRun = lastRun,
                    NextRun = nextRun
                });
        }

        public async Task<List<EtdmsScheduler>> GetSchedulers()
        {
            return await _executor.ExecuteListAsync<EtdmsScheduler>("sp_GetSchedulers");
        }
        public async Task<List<EtdmsVaCountry>> GetCountriesAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaCountry>("sp_GetCountries");
        }
        public async Task<List<EtdmsVaDiscipline>> GetDisciplinesAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaDiscipline>("sp_GetDisciplines");
        }
        public async Task<List<EtdmsVaSector>> GetSectorsAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaSector>("sp_GetSectors");
        }
        public async Task<List<EtdmsVaDocumentType>> GetDocumentTypesAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaDocumentType>("sp_GetDocumentTypes");
        }
        public async Task<List<EtdmsVaOriginator>> GetOriginatorsAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaOriginator>("sp_GetOriginators");
        }
        public async Task<List<EtdmsVaSite>> GetSitesAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaSite>("sp_GetSites");
        }
        public async Task<List<EtdmsVaPhase>> GetPhasesAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaPhase>("sp_GetPhases");
        }
        public async Task<List<EtdmsVaSystem>> GetSystemsAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaSystem>("sp_GetSystems");
        }
        public async Task<List<EtdmsVaTypeRestriction>> GetTypeRestrictionsAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaTypeRestriction>("sp_GetTypeRestrictions");
        }
        public async Task<List<EtdmsVaUnit>> GetUnitsAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsVaUnit>("sp_GetUnits");
        }
        public async Task<List<EtdmsMddm>> GetMddmsAsync()
        {
            return await _executor.ExecuteListAsync<EtdmsMddm>("sp_GetMddms");
        }
    }
}
