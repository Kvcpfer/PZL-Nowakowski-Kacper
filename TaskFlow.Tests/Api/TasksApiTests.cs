using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TaskFlow.Api.Integrations.Calendar;
using TaskFlow.Tests.Support;

namespace TaskFlow.Tests.Api;

[Trait("Category", "Api")]
public class TasksApiTests
{
    [Theory]
    [InlineData("/api/tasks/1")]
    [InlineData("/api/controller/tasks/1")]
    [InlineData("/tasks/1")]
    public async Task GetTask_ExistingId_ReturnsDto(string path)
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, task.GetProperty("id").GetInt32());
        Assert.Equal("Sprawdź strukturę bazy", task.GetProperty("title").GetString());
        Assert.Equal("Todo", task.GetProperty("status").GetString());
        Assert.EndsWith("Z", task.GetProperty("createdAt").GetString());
    }

    [Fact]
    public async Task GetTask_MissingId_ReturnsProblemDetails()
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient();

        using var response = await client.GetAsync("/api/tasks/999");

        var problem = await AssertProblem(response, HttpStatusCode.NotFound, "TASK_NOT_FOUND");
        Assert.Equal("/api/tasks/999", problem.GetProperty("instance").GetString());
    }

    [Fact]
    public async Task CreateTask_ValidData_ReturnsLocationAndPersists()
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient();
        var request = new { title = "  Zadanie HTTP  ", projectId = 1 };

        using var response = await client.PostAsJsonAsync("/api/tasks", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<JsonElement>();
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal("/api/tasks/" + task.GetProperty("id").GetInt32(), location.OriginalString);
        var saved = await client.GetFromJsonAsync<JsonElement>(location);
        Assert.Equal("Zadanie HTTP", saved.GetProperty("title").GetString());
    }

    [Fact]
    public async Task CreateTask_EmptyTitle_Returns400WithoutSave()
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient();

        using var response = await client.PostAsJsonAsync("/api/tasks", new { title = " ", projectId = 1 });

        await AssertProblem(response, HttpStatusCode.BadRequest, "INVALID_TASK_DATA");
        Assert.Equal(2, (await client.GetFromJsonAsync<JsonElement>("/api/tasks")).GetArrayLength());
    }

    [Fact]
    public async Task CreateTask_InvalidJson_Returns400()
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient();
        using var content = new StringContent("{", Encoding.UTF8, "application/json");

        using var response = await client.PostAsync("/api/tasks", content);

        await AssertProblem(response, HttpStatusCode.BadRequest, "INVALID_REQUEST");
    }

    [Fact]
    public async Task ChangeStatus_DoneToTodo_Returns409WithoutChange()
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient("Manager", canWrite: true);
        using var completed = await client.PatchAsJsonAsync("/api/tasks/1/status", new { status = "Done" });
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);

        using var response = await client.PatchAsJsonAsync("/api/tasks/1/status", new { status = "Todo" });

        await AssertProblem(response, HttpStatusCode.Conflict, "TASK_ALREADY_COMPLETED");
        var saved = await client.GetFromJsonAsync<JsonElement>("/api/tasks/1");
        Assert.Equal("Done", saved.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("User", HttpStatusCode.Forbidden)]
    [InlineData("Manager", HttpStatusCode.NoContent)]
    [InlineData("Admin", HttpStatusCode.NoContent)]
    public async Task DeleteTask_EnforcesRole(string? role, HttpStatusCode expected)
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient(role);

        using var response = await client.DeleteAsync("/api/tasks/1");

        Assert.Equal(expected, response.StatusCode);
        if (expected == HttpStatusCode.Unauthorized)
            await AssertProblem(response, expected, "UNAUTHORIZED");
        if (expected == HttpStatusCode.Forbidden)
            await AssertProblem(response, expected, "FORBIDDEN");
        using var reader = factory.UserClient();
        using var read = await reader.GetAsync("/api/tasks/1");
        Assert.Equal(expected == HttpStatusCode.NoContent ? HttpStatusCode.NotFound : HttpStatusCode.OK, read.StatusCode);
    }

    [Theory]
    [InlineData("Admin", false, HttpStatusCode.Forbidden)]
    [InlineData("User", true, HttpStatusCode.OK)]
    public async Task ChangeStatus_RequiresWriteClaimIndependentlyOfRole(string role, bool canWrite, HttpStatusCode expected)
    {
        using var factory = new TaskFlowFactory();
        using var client = factory.UserClient(role, canWrite);

        using var response = await client.PatchAsJsonAsync("/api/tasks/1/status", new { status = "Done" });

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Calendar_HolidayFromFake_ReturnsHoliday()
    {
        using var factory = new TaskFlowFactory();
        factory.Calendar.Holidays = [new(new DateOnly(2026, 12, 1), "Święto testowe", "PL")];
        using var client = factory.UserClient();

        using var response = await client.GetAsync("/api/tasks/1/deadline-info");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(result.GetProperty("isHoliday").GetBoolean());
        Assert.Equal("Święto testowe", result.GetProperty("holidayName").GetString());
        Assert.Equal(1, factory.Calendar.Calls);
    }

    [Theory]
    [InlineData(CalendarFailure.RateLimited, HttpStatusCode.ServiceUnavailable, "CALENDAR_RATE_LIMITED")]
    [InlineData(CalendarFailure.Timeout, HttpStatusCode.GatewayTimeout, "CALENDAR_TIMEOUT")]
    [InlineData(CalendarFailure.InvalidResponse, HttpStatusCode.BadGateway, "CALENDAR_INVALID_RESPONSE")]
    public async Task Calendar_Failure_ReturnsSafeProblem(CalendarFailure failure, HttpStatusCode expected, string code)
    {
        using var factory = new TaskFlowFactory();
        factory.Calendar.Failure = failure;
        using var client = factory.UserClient();

        using var response = await client.GetAsync("/api/tasks/1/deadline-info");

        await AssertProblem(response, expected, code);
    }

    [Fact]
    public async Task Calendar_UnexpectedException_DoesNotExposeMessage()
    {
        using var factory = new TaskFlowFactory();
        factory.Calendar.Error = new InvalidOperationException("PRYWATNE_DANE_TESTOWE");
        using var client = factory.UserClient();

        using var response = await client.GetAsync("/api/tasks/1/deadline-info");

        await AssertProblem(response, HttpStatusCode.InternalServerError, "INTERNAL_ERROR");
        Assert.DoesNotContain("PRYWATNE_DANE_TESTOWE", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Factories_HaveIndependentData()
    {
        using var first = new TaskFlowFactory();
        using var second = new TaskFlowFactory();
        using var firstClient = first.UserClient();
        using var secondClient = second.UserClient();

        using var created = await firstClient.PostAsJsonAsync("/api/tasks", new { title = "Tylko pierwsza baza", projectId = 1 });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(3, (await firstClient.GetFromJsonAsync<JsonElement>("/api/tasks")).GetArrayLength());
        Assert.Equal(2, (await secondClient.GetFromJsonAsync<JsonElement>("/api/tasks")).GetArrayLength());
    }

    [Fact]
    public async Task RealBearer_DoesNotAcceptTestHeadersOrMalformedToken()
    {
        using var factory = new TaskFlowFactory(useTestAuth: false);
        using var client = factory.UserClient("Admin", canWrite: true);
        client.DefaultRequestHeaders.Authorization = new("Bearer", "invalid-test-token");

        using var response = await client.GetAsync("/api/tasks/1");

        await AssertProblem(response, HttpStatusCode.Unauthorized, "UNAUTHORIZED");
    }

    private static async Task<JsonElement> AssertProblem(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.Equal(code, problem.GetProperty("errorCode").GetString());
        Assert.Equal("urn:taskflow:error:" + code, problem.GetProperty("type").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("title").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("detail").GetString()));
        Assert.Equal(response.Headers.GetValues("X-Trace-Id").Single(), problem.GetProperty("traceId").GetString());
        Assert.False(problem.TryGetProperty("exception", out _));
        return problem;
    }
}
