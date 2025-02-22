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
    //public class AddDomainController : ControllerBase
    //{
    //    [HttpPost]
    //    public async Task<string> Post(string Domain)
    //    {
    //        AWSCredentials credentials = new BasicAWSCredentials("AKIA2QRFSZ334OKKUYXK", "4RSSIUHRB39kW6OpNLRajOaLdbleudILETDmdsW9");
    //        AmazonRoute53Client route53Client = new AmazonRoute53Client(credentials, RegionEndpoint.USEast1);

    //        try
    //        {
    //            var createHostedZoneRequest = new CreateHostedZoneRequest(Domain, Guid.NewGuid().ToString());
    //            var createHostedZoneResponse = await route53Client.CreateHostedZoneAsync(createHostedZoneRequest);
    //            Console.WriteLine($"Hosted zone created successfully. ID: {createHostedZoneResponse.HostedZone.Id}");
    //        }
    //        catch (AmazonRoute53Exception ex)
    //        {
    //            Console.WriteLine("Error creating hosted zone: " + ex.Message);
    //        }

    //        return "value";
    //    }
    //}
}
