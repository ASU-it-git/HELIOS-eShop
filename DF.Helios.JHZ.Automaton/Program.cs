using Azure.Identity;
using Microsoft.Graph;
namespace DF.Helios.JHZ.Automaton;

/// <summary>
/// Test app for Sharepoint and helios integration.
/// </summary>
public class Program
{
    private static async Task Main(string[] args)
    {
        try
        {
            var credential = new ClientSecretCredential(
                tenantId: "b4be1392-146b-4a7b-81f5-2eec87313863",
                clientId: "fde6c665-b66a-42d4-917d-a7ab4442869d",
                clientSecret: "~uV8Q~xEa-wE9z0lIcJSvSOeh~HxNFjl4UlYqaAQ"
            );

            var graphClient = new GraphServiceClient(credential);

            // Potřebuješ siteId a listId
            // siteId získáš např. takto:
            var site = await graphClient.Sites["ambtn-my.sharepoint.com:/personal/spservisjhm_aseta_cz"]
                .GetAsync();

            var items = await graphClient.Sites[site.Id]
                .Lists["Osobní dotazník"]
                .Items
                .GetAsync(requestConfig =>
                {
                    requestConfig.QueryParameters.Expand = ["fields"];
                });

            foreach (var item in items.Value)
            {
                var fields = item.Fields.AdditionalData;
                //Console.WriteLine(fields["Title"]);
                Dictionary<string, object> allData = new Dictionary<string, object>();

                foreach (var field in fields.Select(q => q.Key))
                {
                    allData.Add(field, fields[field]);
                }

                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(allData));
            }
        }
        catch (Exception generalEx)
        {
            Console.WriteLine("General Error");
            Console.WriteLine(generalEx.Message);
            Console.WriteLine();
            Console.WriteLine(generalEx.ToString());
        }
    }
}