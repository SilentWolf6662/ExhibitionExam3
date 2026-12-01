using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IAnswerOptionService
    {
        Task<IReadOnlyList<AnswerOptionResponse>> GetAnswerOptionsAsync();
    }
}
