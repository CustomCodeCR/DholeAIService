namespace Dhole.AI.Worker.EmailAnalysis;

internal static class DataExtractionMachineCredentials
{
    internal const string ReadHeader = "X-DataExtraction-Ai-Email-Read-Key";
    internal const string ReconcileHeader = "X-DataExtraction-Ai-Email-Reconcile-Key";
    internal static string? Read(IConfiguration configuration, bool read)
    {
        var value = configuration[read ? "DataExtraction:Internal:AiEmailReadKey" : "DataExtraction:Internal:AiEmailReconcileKey"];
        var other = configuration[read ? "DataExtraction:Internal:AiEmailReconcileKey" : "DataExtraction:Internal:AiEmailReadKey"];
        if (string.IsNullOrWhiteSpace(value) || value.Length < 32 || value.Any(char.IsControl) ||
            new[] { other, configuration["INTERNAL_SERVICE_KEY"], configuration["InternalServices:ServiceKey"] }
                .Any(key => string.Equals(value, key, StringComparison.Ordinal)))
            return null;
        return value;
    }

    internal static void Attach(HttpRequestMessage request, IConfiguration configuration, bool read)
    {
        var key = Read(configuration, read);
        if (key is null)
            throw new AiEmailJobException("AI.DataExtractionCredentialMissing",
                "No se configuró una credencial interna independiente de DataExtraction.", isTransient: true);
        request.Headers.Add(read ? ReadHeader : ReconcileHeader, key);
    }
}
