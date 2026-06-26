using Job.Scheduler.Entities; 

namespace Job.Scheduler.Interfaces
{
    public interface ITargetRepository
    {
        Task<bool> SaveCountries(List<EtdmsVaCountry> countries);
        Task<bool> SaveDisciplines(List<EtdmsVaDiscipline> disciplines);
        Task<bool> SaveSectors(List<EtdmsVaSector> sectors);
        Task<bool> SaveDocumentTypes(List<EtdmsVaDocumentType> documentTypes);
        Task<bool> SaveOriginators(List<EtdmsVaOriginator> originators);
        Task<bool> SaveSites(List<EtdmsVaSite> sites);
        Task<bool> SavePhases(List<EtdmsVaPhase> phases);
        Task<bool> SaveSystems(List<EtdmsVaSystem> systems);
        Task<bool> SaveTypeRestrictions(List<EtdmsVaTypeRestriction> typeRestrictions);
        Task<bool> SaveUnits(List<EtdmsVaUnit> units); 
        Task<bool> SaveMddms(List<EtdmsMddm> mddms);
    }
}
