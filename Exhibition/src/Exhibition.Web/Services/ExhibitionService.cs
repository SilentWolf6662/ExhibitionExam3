using Exhibition.Web.ServiceInterfaces;
using Shared.Exhibition.ContractsLib.Responses;
using System.Net.Http.Json;
namespace Exhibition.Web.Services
{
    public class ExhibitionService : IExhibitionService
    {
        private readonly HttpClient httpClient;
        private readonly string baseUrl = "https://localhost:7077/";

        public ExhibitionService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        // Hent alle Exhibitions
        public Task<ExhibitionResponse[]?> GetAllExhibitions()
        {
            var result = httpClient.GetFromJsonAsync<ExhibitionResponse[]>(baseUrl + "api/exhibition");
            return result;
        }
    }
}
