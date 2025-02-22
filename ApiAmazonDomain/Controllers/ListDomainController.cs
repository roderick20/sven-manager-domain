using Amazon;
using Amazon.Route53;
using Amazon.Route53.Model;
using Amazon.Runtime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAmazonDomain.Controllers
{
    //public class Domain
    //{
    //    public String Name { get; set; }
    //    public String Type { get; set; }
    //    public String Values { get; set; }
    //}

    //[Route("api/[controller]")]
    //[ApiController]
    //public class ListDomainController : ControllerBase
    //{
    //    [HttpPost]
    //    public async Task<List<Domain>> Post(string value)
    //    {
    //        List<Domain> domains = new List<Domain>();

    //        AWSCredentials credentials = new BasicAWSCredentials("AKIA2QRFSZ334OKKUYXK", "4RSSIUHRB39kW6OpNLRajOaLdbleudILETDmdsW9");
    //        AmazonRoute53Client route53Client = new AmazonRoute53Client(credentials, RegionEndpoint.USEast1);

    //        var listHostedZonesRequest = new ListHostedZonesRequest();
    //        var listHostedZonesResponse = await route53Client.ListHostedZonesAsync(listHostedZonesRequest);

    //        // Extract the hosted zone ID(s) you're interested in
    //        var hostedZoneIds = listHostedZonesResponse.HostedZones.Select(z => z.Id).ToList();

    //        foreach (var hostedZoneId in hostedZoneIds) // Or replace with a specific zone ID
    //        {
    //            var listResourceRecordSetsRequest = new ListResourceRecordSetsRequest
    //            {
    //                HostedZoneId = hostedZoneId
    //            };

    //            var listResourceRecordSetsResponse = await route53Client.ListResourceRecordSetsAsync(listResourceRecordSetsRequest);

    //            // Process the list of ResourceRecordSets (subdomain records)
    //            foreach (var recordSet in listResourceRecordSetsResponse.ResourceRecordSets)
    //            {
    //                domains.Add(new Domain()
    //                {
    //                    Name = recordSet.Name,
    //                    Type = recordSet.Type,
    //                    Values = string.Join(", ", recordSet.ResourceRecords.Select(r => r.Value))
    //                });                    
    //            }
    //        }






    //        return domains;
    //    }
    //}
}
