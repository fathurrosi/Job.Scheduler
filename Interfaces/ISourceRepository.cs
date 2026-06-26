using Job.Scheduler.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Job.Scheduler.Interfaces
{
    public interface ISourceRepository
    {
        Task UpdateRunInformation(string schedulerCode, DateTime lastRun, DateTime? nextRun);
        Task<List<EtdmsScheduler>> GetSchedulers();
        Task<List<EtdmsVaCountry>> GetCountriesAsync();
        Task<List<EtdmsVaDiscipline>> GetDisciplinesAsync();
        Task<List<EtdmsVaSector>> GetSectorsAsync();
        Task<List<EtdmsVaDocumentType>> GetDocumentTypesAsync();
        Task<List<EtdmsVaOriginator>> GetOriginatorsAsync();
        Task<List<EtdmsVaSite>> GetSitesAsync();
        Task<List<EtdmsVaPhase>> GetPhasesAsync();
        Task<List<EtdmsVaSystem>> GetSystemsAsync();
        Task<List<EtdmsVaTypeRestriction>> GetTypeRestrictionsAsync();
        Task<List<EtdmsVaUnit>> GetUnitsAsync();
        Task<List<EtdmsMddm>> GetMddmsAsync();

    }
}
