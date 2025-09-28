using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.IO;
using System.Net;

namespace Sku_scanning_app.Models.Helpers
{
    public class UPCtoBarcodeHelper
    {
        public object GetBarCodea(string UPC)
        {
            try
            {
                var client = new RestClient("http://api.labelary.com/v1/printers/8dpmm/labels/4x6/0/");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Accept", "image/png");
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                //var body = @"^XA
                //" + "\n" +
                //                @"^FX Third section with bar code.
                //" + "\n" +
                //                @"^BY3,3,250
                //" + "\n" +

                //@"^FO120,80^BC^FD"+UPC+"^FS " + "\n" + @"^XZ";
                var body = @"^XA^FX Third section with bar code.^BY3,3,250^FO120,80^BC^FD002900533732^FS^XZ";



                request.AddParameter("application/x-www-form-urlencoded", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                return response.RawBytes;
            }
            catch (System.Exception ex)
            {

                return ex.ToString();
            }
        }
        //public object GetBarCode(string UPC)
        //{
        //    byte[] zpl = System.Text.Encoding.UTF8.GetBytes("^XA^FX Third section with bar code.^BY3,3,250^FO120,80^BC^FD002900533732^FS^XZ");

        //    // adjust print density (8dpmm), label width (4 inches), label height (6 inches), and label index (0) as necessary
        //    var request = (HttpWebRequest)WebRequest.Create("http://api.labelary.com/v1/printers/8dpmm/labels/4x6/0/");
        //    request.Method = "POST";
        //    request.Accept = "application/pdf"; // omit this line to get PNG images back
        //    request.ContentType = "application/x-www-form-urlencoded";
        //    request.ContentLength = zpl.Length;

        //    var requestStream = request.GetRequestStream();
        //    requestStream.Write(zpl, 0, zpl.Length);
        //    requestStream.Close();

        //    try
        //    {
        //        var response = (HttpWebResponse)request.GetResponse();
        //        var responseStream = response.GetResponseStream();
        //        var fileStream = File.Create("BarCode.pdf"); // change file name for PNG images
        //        responseStream.CopyTo(fileStream);
        //        responseStream.Close();
        //        fileStream.Close();
        //    }
        //    catch (WebException e)
        //    {
        //        Console.WriteLine("Error: {0}", e.Status);
        //    }
        //    return true;
        //}
        //
        public string GetBarCode(string UPC)
        {
            var client = new RestClient("https://barcode.tec-it.com/barcode.ashx?data=002900533732&code=&translate-esc=true");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            string base64String = Convert.ToBase64String(response.RawBytes);
            return response.Content;
        }
    }
}
