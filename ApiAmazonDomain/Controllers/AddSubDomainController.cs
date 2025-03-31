using Amazon;
using Amazon.Route53;
using Amazon.Route53.Model;
using Amazon.Runtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAmazonDomain.Controllers
{
    public class SubDomainRequest
    {
        public string SubSite { get; set; }
    }

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AddSubDomainController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SubDomainRequest request)
        {
            try
            {
                AWSCredentials credentials = new BasicAWSCredentials("AKIA2QRFSZ334OKKUYXK", "4RSSIUHRB39kW6OpNLRajOaLdbleudILETDmdsW9");
                AmazonRoute53Client route53Client = new AmazonRoute53Client(credentials, RegionEndpoint.USEast1);
                ResourceRecordSet recordSet = new ResourceRecordSet
                {
                    Name = request.SubSite.ToLower() + ".sven.pe",
                    TTL = 60L,
                    Type = RRType.A,
                    ResourceRecords = new List<ResourceRecord>
            {
                new ResourceRecord
                {
                    Value = "3.134.70.171"
                }
            }
                };
                Change change1 = new Change
                {
                    ResourceRecordSet = recordSet,
                    Action = ChangeAction.CREATE
                };
                ChangeBatch changeBatch = new ChangeBatch
                {
                    Changes = new List<Change>
            {
                change1
            }
                };
                ChangeResourceRecordSetsRequest recordsetRequest = new ChangeResourceRecordSetsRequest
                {
                    HostedZoneId = "Z02693822U7BJ1R675G6",
                    ChangeBatch = changeBatch
                };
                ChangeResourceRecordSetsResponse recordsetResponse = await route53Client.ChangeResourceRecordSetsAsync(recordsetRequest);
                GetChangeRequest changeRequest = new GetChangeRequest
                {
                    Id = recordsetResponse.ChangeInfo.Id
                };
                while (true)
                {
                    var change = await route53Client.GetChangeAsync(changeRequest);
                    if (change.ChangeInfo.Status == ChangeStatus.PENDING)
                    {
                        Thread.Sleep(15000);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                //return ex.Message;
                return BadRequest(ex.Message);
            }
            return Ok(new { status = true });
        }
    }
}
