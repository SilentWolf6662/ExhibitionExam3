using Exhibition.ContractsLib;
using Microsoft.AspNetCore.Components;

namespace Exhibition.Web.Services
{
    /// <summary>
    /// Beder API'et om kladden i stedet for den udgivne udgave, når admin arbejder (sider under /admin)
    /// eller ser en side som gæst ("Se som gæst"). API'et viser kun kladden til en logget ind administrator,
    /// så en almindelig skærm ser altid den udgivne udgave
    /// </summary>
    public class DraftHeaderHandler(AdminPreview preview, NavigationManager navigation) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var isAdminPage = navigation.ToBaseRelativePath(navigation.Uri).StartsWith("admin", StringComparison.OrdinalIgnoreCase);

            if (isAdminPage || preview.IsActive)
                request.Headers.TryAddWithoutValidation(DraftHeader.Name, DraftHeader.Value);

            return base.SendAsync(request, cancellationToken);
        }
    }
}
