using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Models.Helpers;
using Sku_scanning_app.Models.Shipping;

namespace Sku_scanning_app.Controllers
{
    [Route("webhook")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        [Route("compliance")]
        [HttpGet]
        public object compliance(string challenge_code)
        {
            var url = Microsoft.AspNetCore.Http.Extensions.UriHelper.GetEncodedPathAndQuery(Request);
            challenge_Response challange = new challenge_Response();
            var endpoint = "https://idreamtechnology.io" + url;
            string verificationToken = "queO9DXof6hxr1q0wmWuleLvyXpPR5OFPNhX0y2mTaAMQnBOll";
            IncrementalHash sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            sha256.AppendData(Encoding.UTF8.GetBytes(challenge_code));
            sha256.AppendData(Encoding.UTF8.GetBytes(verificationToken));
            sha256.AppendData(Encoding.UTF8.GetBytes(endpoint));
            byte[] bytes = sha256.GetHashAndReset();
            challange.challengeResponse = BitConverter.ToString(bytes).Replace("-", string.Empty).ToLower();
            return Ok(challange);
        }

        [Route("compliance")]
        [HttpPost]
        public object compliance_POST(challenge_Code obj)
        {
            //var url = Microsoft.AspNetCore.Http.Extensions.UriHelper.GetEncodedPathAndQuery(Request);
            //challenge_Response challange = new challenge_Response();
            //var endpoint = "https://idreamtechnology.io" + url;
            //string verificationToken = "queO9DXof6hxr1q0wmWuleLvyXpPR5OFPNhX0y2mTaAMQnBOll";
            //IncrementalHash sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            //sha256.AppendData(Encoding.UTF8.GetBytes(challenge_code));
            //sha256.AppendData(Encoding.UTF8.GetBytes(verificationToken));
            //sha256.AppendData(Encoding.UTF8.GetBytes(endpoint));
            //byte[] bytes = sha256.GetHashAndReset();
            //challange.challengeResponse = BitConverter.ToString(bytes).Replace("-", string.Empty).ToLower();
 
            return Ok();
        }

        [Route("TestRateWebHook")]
        [HttpPost]
        public object TestRateWebHook(string rateWebHookResponse)
        {

            ConstantHelpers.ApiLogs("RatesWebHook", rateWebHookResponse, true);
            return true;

        }

    }


    class challenge_Response
    {
        public string challengeResponse { get; set; }
    }

    public class challenge_Code
    {
        public string challenge_code { get; set; }
    }
    public class rateWebHookResponse
    {
        public string rateResponse { get; set; }
    }
}
