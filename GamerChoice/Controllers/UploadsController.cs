using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sku_scanning_app.Models.Helpers;
using static Sku_scanning_app.Models.Helpers.ConstantHelpers;

namespace ImageUploadDemo.Controllers
{
    [Route("api/Images")]
    public class ImageController : ControllerBase
    {
        public static IHostingEnvironment _environment;
         
        public ImageController(IHostingEnvironment environment)
        {
            _environment = environment;
            ConstantHelpers.BaseUrl = _environment.WebRootPath;
        }
        string APIName = "api/Images/";
        string LogMessage = "";
        public class FIleUploadAPI
        {
            public IFormFile file { get; set; }
        }
        ReturnMessage returnMessage = new ReturnMessage();
        [HttpPost]
        [Route("PostImages")]
        //public async Task<string> PostImages(FIleUploadAPI files)
        public async Task<string> UploadFile(FIleUploadAPI files, string path,bool? notDeleteDirectory)
        {
            if (files.file.Length > 0)
            {
                try
                {
                    APIName = APIName + "PostImages";
                    LogMessage = ConstantHelpers.AddData;
                    if(notDeleteDirectory == true) 
                    {
                        if (System.IO.File.Exists(_environment.WebRootPath + path + "\\" + files.file.FileName))
                        {
                            System.IO.File.Delete(_environment.WebRootPath + path + "\\" + files.file.FileName);
                        } 

                        using (FileStream filestream = System.IO.File.Create(_environment.WebRootPath + path + "\\" + files.file.FileName))
                        {
                            files.file.CopyTo(filestream);
                            filestream.Flush();
                            ConstantHelpers.ApiLogs(APIName, "Image Uploaded", true);
                            return path + "/" + files.file.FileName;
                        }
                    }
                    if (Directory.Exists(_environment.WebRootPath + path))
                    {
                        Directory.Delete(_environment.WebRootPath + path, true);
                    }
                    Directory.CreateDirectory(_environment.WebRootPath + path);

                    using (FileStream filestream = System.IO.File.Create(_environment.WebRootPath + path + "\\" + files.file.FileName))
                    {
                        files.file.CopyTo(filestream);
                        filestream.Flush();
                        ConstantHelpers.ApiLogs(APIName, "Image Uploaded", true);
                        return path + "/" + files.file.FileName;
                    }
                }
                catch (Exception ex)
                {
                    ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                    var err = ex;
                    return ex.ToString();
                }
            }
            else
            {
                ConstantHelpers.ApiLogs(APIName, "No File found.", true);
                return "Unsuccessful";
            } 
        }
        [HttpGet]
        [Route("DeleteFileOrDirectory")]
        public async Task<object> DeleteFileOrDirectory(string path)
        {
            try
            {
                APIName = APIName + "DeleteFileOrDirectory";
                LogMessage = ConstantHelpers.DeleteData;
                if (Directory.Exists(_environment.WebRootPath + path))
                {
                    Directory.Delete(_environment.WebRootPath + path, true);
                    returnMessage.Message = "Directory deleted successfully.";
                }
                else if ((System.IO.File.Exists(_environment.WebRootPath + path)))
                {
                    System.IO.File.Delete(_environment.WebRootPath + path);
                    returnMessage.Message = "File deleted successfully.";
                }
                else
                {
                    returnMessage.Message = "Invalid Path.";
                } 
                ConstantHelpers.ApiLogs(APIName, returnMessage.Message, true);
                return returnMessage;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }

        }

        [Route("GetFileSize")]
        public object GetFileSize(string path)
        {
            try
            {
                APIName = APIName + "GetFileSize";
                LogMessage = ConstantHelpers.GetData;
                long data = new System.IO.FileInfo(_environment.WebRootPath + path).Length;
                ConstantHelpers.ApiLogs(APIName, LogMessage, true);
                return data;
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs(APIName, ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }
    }
}
