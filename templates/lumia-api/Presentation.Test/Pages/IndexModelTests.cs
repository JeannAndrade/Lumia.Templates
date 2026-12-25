using LumiaFoundation.Core.TimeService;
using Moq;
using Presentation.Pages;

namespace Presentation.Test.Pages;

public class IndexModelTests
{
    private readonly Mock<IDateTimeProvider> _dateTimeProvider = new();

    public IndexModelTests()
    {

    }
}
