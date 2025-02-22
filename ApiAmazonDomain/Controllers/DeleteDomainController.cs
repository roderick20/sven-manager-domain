using Amazon;
using Amazon.Route53;
using Amazon.Route53.Model;
using Amazon.Runtime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAmazonDomain.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    //public class DeleteDomainController : ControllerBase
    //{
    //    [HttpPost]
    //    public async Task<string> Post(string value)
    //    {
    //        AWSCredentials credentials = new BasicAWSCredentials("AKIA2QRFSZ334OKKUYXK", "4RSSIUHRB39kW6OpNLRajOaLdbleudILETDmdsW9");
    //        AmazonRoute53Client route53Client = new AmazonRoute53Client(credentials, RegionEndpoint.USEast1);

    //        String ZoneID = "";
    //        try
    //        {
    //            var listHostedZonesRequest = new ListHostedZonesRequest();
    //            var listHostedZonesResponse = await route53Client.ListHostedZonesAsync(listHostedZonesRequest);

    //            foreach (var hostedZone in listHostedZonesResponse.HostedZones)
    //            {
    //                if (hostedZone.Name == "yourdomain.com.") // Replace with your domain name
    //                {
    //                    ZoneID = hostedZone.Id;
    //                    break;
    //                }
    //            }
    //        }
    //        catch (AmazonRoute53Exception ex)
    //        {
    //            Console.WriteLine("Error listing hosted zones: " + ex.Message);
    //        }

    //        try
    //        {
                

    //            var deleteHostedZoneRequest = new DeleteHostedZoneRequest(ZoneID);
    //            await route53Client.DeleteHostedZoneAsync(deleteHostedZoneRequest);
    //            Console.WriteLine("Hosted zone deleted successfully.");
    //        }
    //        catch (AmazonRoute53Exception ex)
    //        {
    //            Console.WriteLine("Error deleting hosted zone: " + ex.Message);
    //        }

    //        return "value";
    //    }
    //}
}
