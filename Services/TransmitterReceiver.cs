using System.Text;
using System.Text.Json;

namespace OrbitNet_NetCore.Services;

public class TransmitterReceiver
{
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IConfiguration configuration;

    public TransmitterReceiver(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        this.httpClientFactory = httpClientFactory;
        this.configuration = configuration;
    }

    public async Task<RelayDispatchStatus> SendToSiblingInstanceAsync(RelayMessageDto message)
    {
        try
        {
            string currentInstance = configuration["ORBITNET_INSTANCE"] ?? "NORTE";
            string targetUrl = currentInstance == "NORTE"
                ? "http://localhost:5001/api/v1/space/relay"
                : "http://localhost:5000/api/v1/space/relay";

            HttpClient client = httpClientFactory.CreateClient();
            string json = JsonSerializer.Serialize(message);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, targetUrl);
            request.Content = content;
            request.Headers.TryAddWithoutValidation(
                "Authorization",
                "Basic b3JiaXRuZXRfYWRtaW46VVNBQ19FQ1lTXzIwMjY="
            );
            request.Headers.TryAddWithoutValidation("X-OrbitNet-Forwarded", "true");

            HttpResponseMessage response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return RelayDispatchStatus.AcceptedBySibling;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return RelayDispatchStatus.DestinationMissingEverywhere;
            }

            return RelayDispatchStatus.CommunicationFailure;
        }
        catch
        {
            return RelayDispatchStatus.CommunicationFailure;
        }
    }
}

public enum RelayDispatchStatus
{
    AcceptedBySibling,
    DestinationMissingEverywhere,
    CommunicationFailure
}

public class RelayMessageDto
{
    public string CodigoHex { get; set; } = string.Empty;
    public string EmisorId { get; set; } = string.Empty;
    public string DestinoIp { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public string Contenido { get; set; } = string.Empty;
}
