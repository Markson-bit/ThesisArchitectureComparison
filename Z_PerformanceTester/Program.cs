using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;

var totalRequests = args.Length > 0 && int.TryParse(args[0], out var parsedRequests) ? parsedRequests : 50;
var concurrency = args.Length > 1 && int.TryParse(args[1], out var parsedConcurrency) ? parsedConcurrency : 1;
var outputPath = args.Length > 2 ? args[2] : args.Length > 1 && !int.TryParse(args[1], out _) ? args[1] : "performance-results.csv";

if (totalRequests <= 0)
{
    throw new ArgumentException("The number of requests must be greater than 0.");
}

if (concurrency <= 0)
{
    throw new ArgumentException("Concurrency must be greater than 0.");
}

var scenarios = new List<TestScenario>
{
    new("Monolith", "UsersData", "http://localhost:5000/api/users?take=5000"),
    new("Microservices", "UsersData", "http://localhost:5001/api/users?take=5000"),

    //new("Monolith", "OrdersData", "http://localhost:5000/api/orders?take=10000"),
    //new("Microservices", "OrdersData", "http://localhost:5003/api/orders?take=10000"),

    new("Monolith", "AllDataCombined", "http://localhost:5000/api/dashboard?take=1000"),
    new("Microservices", "AllDataParallelHttp", "http://localhost:5005/api/reports/dashboard-http?take=1000"),

    //new("Monolith", "SalesSummary", "http://localhost:5000/api/reports/sales?take=100"),
    //new("Microservices", "SalesSummaryParallelHttp", "http://localhost:5005/api/reports/sales-http?take=5000")
};

using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromMinutes(10)
};

var results = new List<TestResult>();

Console.WriteLine($"Starting performance tests. Total requests per scenario: {totalRequests}. Concurrency: {concurrency}");

foreach (var scenario in scenarios)
{
    Console.WriteLine($"Testing {scenario.Architecture} / {scenario.Name}");

    await ExecuteRequestAsync(httpClient, scenario.Url);

    var (measurements, totalElapsed) = await ExecuteScenarioAsync(
        httpClient,
        scenario.Url,
        totalRequests,
        concurrency);

    results.Add(CreateResult(
        scenario.Architecture,
        scenario.Name,
        totalRequests,
        concurrency,
        measurements,
        totalElapsed));
}

Console.WriteLine("Testing Monolith / IndependentServicesParallel");

await ExecuteParallelWarmupAsync(
    httpClient,
    new[]
    {
        "http://localhost:5000/api/users?take=1000",
        "http://localhost:5000/api/orders?take=1000",
        "http://localhost:5000/api/payments?take=1000"
    });

var (monolithParallelMeasurements, monolithParallelTotalElapsed) = await ExecuteParallelScenarioAsync(
    httpClient,
    new[]
    {
        "http://localhost:5000/api/users?take=1000",
        "http://localhost:5000/api/orders?take=1000",
        "http://localhost:5000/api/payments?take=1000"
    },
    totalRequests,
    concurrency);

results.Add(CreateResult(
    "Monolith",
    "IndependentServicesParallel",
    totalRequests,
    concurrency,
    monolithParallelMeasurements,
    monolithParallelTotalElapsed));

Console.WriteLine("Testing Microservices / IndependentServicesParallel");

await ExecuteParallelWarmupAsync(
    httpClient,
    new[]
    {
        "http://localhost:5001/api/users?take=1000",
        "http://localhost:5003/api/orders?take=1000",
        "http://localhost:5004/api/payments?take=1000"
    });

var (microservicesParallelMeasurements, microservicesParallelTotalElapsed) = await ExecuteParallelScenarioAsync(
    httpClient,
    new[]
    {
        "http://localhost:5001/api/users?take=1000",
        "http://localhost:5003/api/orders?take=1000",
        "http://localhost:5004/api/payments?take=1000"
    },
    totalRequests,
    concurrency);

results.Add(CreateResult(
    "Microservices",
    "IndependentServicesParallel",
    totalRequests,
    concurrency,
    microservicesParallelMeasurements,
    microservicesParallelTotalElapsed));

await WriteCsvAsync(outputPath, results);

Console.WriteLine($"Finished. Results saved to: {Path.GetFullPath(outputPath)}");

static async Task<(List<long> measurements, long totalElapsed)> ExecuteScenarioAsync(
    HttpClient httpClient,
    string url,
    int totalRequests,
    int concurrency)
{
    using var semaphore = new SemaphoreSlim(concurrency);
    var measurements = new ConcurrentBag<long>();
    var tasks = new List<Task>();

    var totalStopwatch = Stopwatch.StartNew();

    for (var i = 0; i < totalRequests; i++)
    {
        await semaphore.WaitAsync();

        tasks.Add(Task.Run(async () =>
        {
            try
            {
                var elapsed = await ExecuteRequestAsync(httpClient, url);
                measurements.Add(elapsed);
            }
            finally
            {
                semaphore.Release();
            }
        }));
    }

    await Task.WhenAll(tasks);

    totalStopwatch.Stop();

    return (measurements.ToList(), totalStopwatch.ElapsedMilliseconds);
}

static async Task<(List<long> measurements, long totalElapsed)> ExecuteParallelScenarioAsync(
    HttpClient httpClient,
    string[] urls,
    int totalRequests,
    int concurrency)
{
    using var semaphore = new SemaphoreSlim(concurrency);
    var measurements = new ConcurrentBag<long>();
    var tasks = new List<Task>();

    var totalStopwatch = Stopwatch.StartNew();

    for (var i = 0; i < totalRequests; i++)
    {
        await semaphore.WaitAsync();

        tasks.Add(Task.Run(async () =>
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();

                var responseTasks = urls
                    .Select(url => httpClient.GetAsync(url))
                    .ToArray();

                var responses = await Task.WhenAll(responseTasks);

                try
                {
                    var contentTasks = responses
                        .Select(response => response.Content.ReadAsStringAsync())
                        .ToArray();

                    var contents = await Task.WhenAll(contentTasks);

                    stopwatch.Stop();

                    for (var index = 0; index < responses.Length; index++)
                    {
                        if (!responses[index].IsSuccessStatusCode)
                        {
                            throw new HttpRequestException(
                                $"Request failed: {(int)responses[index].StatusCode} {responses[index].ReasonPhrase}. Url: {urls[index]}. Response: {contents[index]}");
                        }
                    }

                    measurements.Add(stopwatch.ElapsedMilliseconds);
                }
                finally
                {
                    foreach (var response in responses)
                    {
                        response.Dispose();
                    }
                }
            }
            finally
            {
                semaphore.Release();
            }
        }));
    }

    await Task.WhenAll(tasks);

    totalStopwatch.Stop();

    return (measurements.ToList(), totalStopwatch.ElapsedMilliseconds);
}

static async Task ExecuteParallelWarmupAsync(HttpClient httpClient, string[] urls)
{
    var responses = await Task.WhenAll(urls.Select(url => httpClient.GetAsync(url)));

    try
    {
        var contents = await Task.WhenAll(responses.Select(response => response.Content.ReadAsStringAsync()));

        for (var index = 0; index < responses.Length; index++)
        {
            if (!responses[index].IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Warm-up request failed: {(int)responses[index].StatusCode} {responses[index].ReasonPhrase}. Url: {urls[index]}. Response: {contents[index]}");
            }
        }
    }
    finally
    {
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }
}

static TestResult CreateResult(
    string architecture,
    string scenario,
    int totalRequests,
    int concurrency,
    List<long> measurements,
    long totalElapsed)
{
    var sortedMeasurements = measurements.OrderBy(x => x).ToList();
    var p95Index = Math.Max(0, (int)Math.Ceiling(sortedMeasurements.Count * 0.95) - 1);

    return new TestResult(
        architecture,
        scenario,
        totalRequests,
        concurrency,
        Math.Round(measurements.Average(), 2),
        measurements.Min(),
        measurements.Max(),
        sortedMeasurements[p95Index],
        totalElapsed);
}

static async Task<long> ExecuteRequestAsync(HttpClient httpClient, string url)
{
    var stopwatch = Stopwatch.StartNew();

    using var response = await httpClient.GetAsync(url);
    var content = await response.Content.ReadAsStringAsync();

    stopwatch.Stop();

    if (!response.IsSuccessStatusCode)
    {
        throw new HttpRequestException(
            $"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}. Url: {url}. Response: {content}");
    }

    return stopwatch.ElapsedMilliseconds;
}

static async Task WriteCsvAsync(string path, IEnumerable<TestResult> results)
{
    var lines = new List<string>
    {
        "architecture,scenario,total_requests,concurrency,average_ms,min_ms,max_ms,p95_ms,total_elapsed_ms"
    };

    lines.AddRange(results.Select(x => string.Join(',',
        x.Architecture,
        x.Scenario,
        x.TotalRequests.ToString(CultureInfo.InvariantCulture),
        x.Concurrency.ToString(CultureInfo.InvariantCulture),
        x.AverageMs.ToString(CultureInfo.InvariantCulture),
        x.MinMs.ToString(CultureInfo.InvariantCulture),
        x.MaxMs.ToString(CultureInfo.InvariantCulture),
        x.P95Ms.ToString(CultureInfo.InvariantCulture),
        x.TotalElapsedMs.ToString(CultureInfo.InvariantCulture))));

    await File.WriteAllLinesAsync(path, lines);
}

public record TestScenario(string Architecture, string Name, string Url);

public record TestResult(
    string Architecture,
    string Scenario,
    int TotalRequests,
    int Concurrency,
    double AverageMs,
    long MinMs,
    long MaxMs,
    long P95Ms,
    long TotalElapsedMs);