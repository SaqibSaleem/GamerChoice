using RestSharp;
using System.Drawing;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class ZPL_Labelary
    {
        public string GetLabel(string str, string UPC, int dpi, int Count, string SKU, int TotalCount)
        {
            try
            {
            HitAPIAgain:
                if (Count % 5 == 0)
                {
                    WaitMethod(); 
                }
                ConstantHelpers.ApiLogs("PRINT TESTING", "API call UPC = " + UPC + " SKU = " + SKU + " Count = " + Count + " Total Count = " + TotalCount, false);

                string dpmm = "12";
                if (dpi == 203)
                {
                    dpmm = "8";
                }
                var client = new RestClient("http://api.labelary.com/v1/printers/" + dpmm + "dpmm/labels/2x1/0/");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                //request.AddHeader("Accept", "image/png");
                request.AddHeader("Accept", "application/pdf");
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("application/x-www-form-urlencoded", str, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Console.WriteLine(response.Content);
                    var byteArrayIn = response.RawBytes;
                    if (UPC.Contains("|"))
                    {
                        UPC = UPC.Replace("|", "-");
                    }
                    // download label in png
                    //var path = ConstantHelpers.BaseUrl + "/ScannedProductLabels/" + DateTime.UtcNow.ToString("yyyy-MM-dd-mm-ss") + UPC + ".png";
                    //System.IO.File.WriteAllBytes(path, byteArrayIn);

                    // download label in pdf
                    var path = "/ScannedProductLabels/" + DateTime.UtcNow.ToString("yyyy-MM-dd-HH-mm-ss.fff-") + UPC +"-" + SKU + ".pdf";
                    var fileName = ConstantHelpers.BaseUrl + path;
                    System.IO.File.WriteAllBytes(fileName, byteArrayIn);

                    return path;
                }
                ConstantHelpers.ApiLogs("PRINT TESTING", "ZPL API status code fail. UPC = " + UPC + " Status Code: " + response.StatusCode + " " + response.Content, false);
                WaitMethod();

                goto HitAPIAgain;
                return null;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("PRINT TESTING", "ZPL API exception", false);

                return null;
            }
        }

        private void WaitMethod()
        {
            //do what you want here
            System.Threading.Thread.Sleep(500);
            ConstantHelpers.ApiLogs("PRINT TESTING", "testing await", false);
        }
    }
}
