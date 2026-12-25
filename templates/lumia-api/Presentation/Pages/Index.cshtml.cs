using LumiaFoundation.Core.TimeService;
using LumiaFoundation.Http.Client.Exceptions;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages;

public class IndexModel(IDateTimeProvider dateTimeProvider) : PageModel
{
    private readonly IDateTimeProvider _dateTimeProvider = dateTimeProvider;

    public string? ErrorMessage { get; private set; }

    public string? ProximosVencimentosErrorMessage { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {


        try
        {
            // ProximosVencimentos = await movimentoApi.GetProximosVencimentosAsync(cancellationToken);
        }
        catch (ApiException)
        {
            ProximosVencimentosErrorMessage = "Não foi possível carregar os próximos vencimentos agora.";
        }
    }
}
