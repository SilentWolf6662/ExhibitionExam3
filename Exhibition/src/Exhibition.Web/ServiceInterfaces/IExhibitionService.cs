using Shared.Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IExhibitionService
    {
        Task<ExhibitionResponse[]?> GetAllExhibitions();
    }
}
