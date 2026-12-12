using System.Net;
using System.Text.Json;
using System.Linq;
using System.Threading.Tasks;
using Soenneker.Tests.Unit;
using System.Threading;

namespace Soenneker.Dtos.Results.Operation.Tests;

public sealed class OperationResultTests : UnitTest
{
    [Test]
    public void TypedAndBaseViewsShareThePayload()
    {
        var typed = OperationResult.Success(42);
        OperationResult view = typed;
        if (!Equals(view.Value, 42))
            throw new System.InvalidOperationException("Upcasting lost the payload.");
        view.Value = 12;
        if (typed.Value != 12)
            throw new System.InvalidOperationException("The typed payload became stale.");
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(view));
        if (document.RootElement.GetProperty("value").GetInt32() != 12)
            throw new System.InvalidOperationException("Serialization lost the payload.");
    }

    [Test]
    public async ValueTask Generic_success_serializes_one_typed_value_with_system_text_json(CancellationToken cancellationToken)
    {
        OperationResult<string> result = OperationResult.Success("ready", HttpStatusCode.Created);

        string systemTextJson = System.Text.Json.JsonSerializer.Serialize(result);

        using JsonDocument document = JsonDocument.Parse(systemTextJson);
        await Assert.That(document.RootElement.GetProperty("value").GetString()).IsEqualTo("ready");
        await Assert.That(document.RootElement.EnumerateObject().Count(property => property.Name == "value")).IsEqualTo(1);

    }
}
