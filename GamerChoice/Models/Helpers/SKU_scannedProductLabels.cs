using iTextSharp.text;
using iTextSharp.text.pdf;
using Sku_scanning_app.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.Helpers
{
    public class SKU_scannedProductLabels
    {
        public List<string> GenerateLabelsFromSKUs(string SKUsList, ApplicationDbContext dbContext, int dpi, string Condition = null, string ProductName = null, string UPC = null, string Category = null)
        {
            List<string> UPC_List = new List<string>();
            List<string> pathList = new List<string>();

            var list = SKUsList.Split(",");
            if (list != null)
            {
                int Count = 0;
                int TotalCount = 0;
                foreach (var item in list)
                {
                    Count++;
                    var data = dbContext.Logs.Where(x => x.SKU == item && x.IsDeleted != true).OrderByDescending(x => x.Id).FirstOrDefault();
                    if(data == null)
                    {
                        data = new Logs();
                        data.SKU = item;
                        data.UPC = UPC;
                        data.ProductName = ProductName;
                        data.Condition = Condition;
                        data.Category = Category;
                    }
                    if (data != null)
                    {
                        if(ProductName != null)
                        {
                            data.ProductName = ProductName;
                        }
                        var ScannedProductsLabels = dbContext.ScannedProductsLabels.Where(x => x.UPC == data.UPC && x.SKU == item).FirstOrDefault();
                        if (ScannedProductsLabels != null)
                        {
                            if (File.Exists(ConstantHelpers.BaseUrl + ScannedProductsLabels.ImagePath) == true)
                            {
                                pathList.Add(ScannedProductsLabels.ImagePath);
                                continue;
                            }
                            else
                            {
                                ConstantHelpers.ApiLogs("PRINT TESTING", "File not exist in directory", false);
                            }
                        }
                        string str = "";
                        if (dpi == 300)
                        {
                            string tempName = "";
                            string tempNameParam = "";
                            var ProductNameCounter = 0;
                            int ProductNameMaxLength = 50;
                            int Y_axis_value = 25;

                            int ProductNameFontSize = 18;
                            int ProductNameLines = 4;

                            // break product name to 2 lines
                            if (data.ProductName.Length > ProductNameMaxLength)
                            {
                                var ProductNameList = data.ProductName.Split(" ");
                                foreach (var Product in ProductNameList)
                                {
                                    if ((tempName.Length + Product.Length) >= ProductNameMaxLength)
                                    {
                                        if (ProductNameCounter <= 3)
                                        {
                                            int yAxisValue = (ProductNameCounter * Y_axis_value) + 15;
                                            tempNameParam = tempNameParam + "^FO10," + yAxisValue + "^FD" + tempName + " ^FS \r\n";
                                            tempName = "";
                                            ProductNameCounter++;
                                        }
                                    }
                                    if ((tempName.Length + Product.Length) < ProductNameMaxLength)
                                    {
                                        tempName = tempName + " " + Product;
                                    }
                                }
                                if (ProductNameCounter <= 3)
                                {
                                    int yAxisValue = (ProductNameCounter * Y_axis_value) + 25;

                                    tempNameParam = tempNameParam + "^FO10," + yAxisValue + "^FD" + tempName + " ^FS \r\n";
                                    tempName = "";
                                    ProductNameCounter++;
                                }
                            }
                            else
                            {
                                tempNameParam = tempNameParam + "^FO10,10^FD" + data.ProductName + " ^FS \r\n";
                            }

                            // break category to adjust in 4 lines 
                            string tempCategory = "";
                            string tempCategoryParam = "";
                            var CategoryCounter = 0;
                            int CategoryMaxLength = 25;
                            int Initial_Y_axis_value = 150;
                            int Y_axis_Increament = 20;
                            int CategoryLines = 4;
                            int CategoryFontSize = 15;

                            if (data.Category.Length > CategoryMaxLength)
                            { 
                                var CategoryList = data.Category.Split(" ");
                                foreach (var CategoryItem in CategoryList)
                                {
                                    if ((tempCategory.Length + CategoryItem.Length) >= CategoryMaxLength)
                                    {
                                        if (CategoryCounter <= 3)
                                        {
                                            int yAxisValue = Initial_Y_axis_value + (Y_axis_Increament * CategoryCounter);
                                            tempCategoryParam = tempCategoryParam + "^FO10," + yAxisValue + "^FD" + tempCategory + " ^FS \r\n";
                                            tempCategory = "";
                                            CategoryCounter++;
                                        }
                                    }
                                    if ((tempCategory.Length + CategoryItem.Length) < CategoryMaxLength)
                                    {
                                        tempCategory = tempCategory + " " + CategoryItem;
                                    }
                                }
                                if (CategoryCounter <= 3)
                                {
                                    int yAxisValue = Initial_Y_axis_value + (Y_axis_Increament * CategoryCounter);

                                    tempCategoryParam = tempCategoryParam + "^FO10," + yAxisValue + "^FD" + tempCategory + " ^FS \r\n";
                                    tempName = "";
                                    CategoryCounter++;
                                }
                            }
                            else
                            {
                                tempCategoryParam = tempCategoryParam + "^FO10," + Initial_Y_axis_value + "^FD " + data.Category + " ^FS\r\n";
                            }

                            //string tempUPC = "";
                            string tempUPCParam = "";
                            Initial_Y_axis_value = 260;
                            Y_axis_Increament = 25;
                            int UPCCounter = 0;
                            // break UPC name to 3 lines

                            //if (data.UPC.Contains("|") == true)
                            //{
                            //    var UpcList = data.UPC.Split("|");
                            //    foreach (var UPC in UpcList)
                            //    {
                            //        int yAxisValue = Initial_Y_axis_value + (Y_axis_Increament * UPCCounter);
                            //        var temp = UPC;
                            //        if (UPCCounter < 2)
                            //        {
                            //            temp = temp + "|";
                            //        }
                            //        tempUPCParam = tempUPCParam + "^FO10," + yAxisValue + "^CFD,27,15^FD" + temp + "^FS \r\n";
                            //        UPCCounter++;
                            //    }
                            //}
                            //else
                            //{
                            Initial_Y_axis_value = 260;
                            tempUPCParam = tempUPCParam + "^FO10," + Initial_Y_axis_value + "^CFD,27,15^FD" + data.UPC + "^FS \r\n";
                            //}

                            str = "^XA \r\n^CFD," + ProductNameFontSize + "\r\n" + tempNameParam +
                                 "^CF0,25\r\n^FO10,120^FD " + data.Condition + "^FS \r\n^CFD," + CategoryFontSize + "\r\n" + tempCategoryParam +
                                 "^CF0,25\r\n" + tempUPCParam +
                                 "^BY2,3,120\r\n^FO350,150^BC^FD" + data.SKU + "^FS\r\n^XZ";
                        }
                        else //if (dpi == 203)
                        {
                            dpi = 203;
                            if (data.ProductName == null)
                            {
                                data.ProductName = "";
                            }
                            if (data.ProductName.Length > 130 && data.ProductName!=null)
                            {
                                string tempString = data.ProductName.Substring(0, 130);
                                data.ProductName = tempString + "...";
                            }
                            if (data.Category.Length > 63)
                            {
                                string tempString = data.Category.Substring(0, 63);
                                data.Category = tempString + "...";
                            }
                            var ConditionFontSize = 20;
                            if (data.Condition.Length > 15)
                            {
                                ConditionFontSize = 17;
                            }
                            str = "^XA " +
                                "^FB390,3,3,L " +
                                "^CFJ,15 " +
                                "^FO10,15^FD" + data.ProductName + "^FS" +
                                "^CF0," + ConditionFontSize + "^" +
                                "^FO10,80 ^FD" + data.Condition + "^FS " +
                                "^FB150,4,3,L " +
                                "^CFJ,15 " +
                                "^FO10,100 ^FD" + data.Category + "^FS" +
                                "^CF0,20" +
                                "^FO10,180 " +
                                "^FD" + data.UPC +
                                "^FS ^BY2,3,105 ^FO170,75 ^BC ^FD" + data.SKU + "^FS ^XZ";
                        }
                        ZPL_Labelary zPL_Labelary = new ZPL_Labelary();
                        var Path = zPL_Labelary.GetLabel(str, data.UPC, dpi, Count, data.SKU, TotalCount++);

                        if (Path != null)
                        {
                            pathList.Add(Path);
                            var ScannedProductsLabel = dbContext.ScannedProductsLabels.Where(x => x.UPC == data.UPC && x.SKU == item).FirstOrDefault();
                            if (ScannedProductsLabel == null)
                            {
                                ScannedProductsLabel = new ScannedProductsLabels
                                {
                                    ImagePath = Path.ToString(),
                                    UPC = data.UPC,
                                    SKU = item
                                };
                                dbContext.ScannedProductsLabels.Add(ScannedProductsLabel);
                                dbContext.SaveChanges();
                            }
                            else
                            {
                                ScannedProductsLabel.ImagePath = Path.ToString();
                                dbContext.SaveChanges();
                            }
                            //UPC_List.Add(data.UPC);
                        }
                        else
                        {
                            ConstantHelpers.ApiLogs("PRINT TESTING", "PATH IS NULL", false);
                        }
                    }
                    else
                    {
                        ConstantHelpers.ApiLogs("PRINT TESTING", "log IS NULL", false);
                    }
                }
            }
            var CompiledPdfPath = MergePDF(pathList);
            UPC_List.Add(CompiledPdfPath);
            return UPC_List;
        }

        public static string MergePDF(List<string> fileArray)
        {
            //try
            //{
            PdfReader reader = null;
            Document sourceDocument = null;
            PdfCopy pdfCopyProvider = null;
            PdfImportedPage importedPage;
            //string outputPdfPath = @"E:/newFile.pdf";
            Random rnd = new Random();
            int num = rnd.Next();
            string FileName = "/ScannedProductLabels/"+num + DateTime.Now.ToString("yyyyMMddHHmmssms") + "CompiledPDF.pdf";
            string outputPdfPath = ConstantHelpers.BaseUrl + FileName;

            sourceDocument = new Document();
            pdfCopyProvider = new PdfCopy(sourceDocument, new System.IO.FileStream(outputPdfPath, System.IO.FileMode.Create));

            //output file Open  
            sourceDocument.Open();

            if (fileArray != null && fileArray.Count > 0)
            {
                //files list wise Loop  
                for (int f = fileArray.Count - 1; f >= 0; f--)
                {
                    fileArray[f] = ConstantHelpers.BaseUrl + fileArray[f];
                    var ext = new FileInfo(fileArray[f]).Extension;
                    if (ext != ".pdf")
                    {

                    }
                    int pages = TotalPageCount(fileArray[f]);

                    reader = new PdfReader(fileArray[f]);
                    //Add pages in new file  
                    for (int i = 1; i <= pages; i++)
                    {
                        importedPage = pdfCopyProvider.GetImportedPage(reader, i);
                        pdfCopyProvider.AddPage(importedPage);
                    }

                    reader.Close();
                }
            }
            //save the output file  
            sourceDocument.Close();
            return FileName;
            //}
            //catch(Exception ex)
            //{
            //    return "";
            //}
        }

        private static int TotalPageCount(string file)
        {
            using (StreamReader sr = new StreamReader(System.IO.File.OpenRead(file)))
            {
                Regex regex = new Regex(@"/Type\s*/Page[^s]");
                MatchCollection matches = regex.Matches(sr.ReadToEnd());

                return matches.Count;
            }
        }

        private void WaitMethod()
        {
            //do what you want here
            System.Threading.Thread.Sleep(1500);
            ConstantHelpers.ApiLogs("PRINT TESTING", "testing await", false);
        }

        public List<ScannedProductsLabels> PrintLabelsHelper(string SKUsList, ApplicationDbContext dbContext, int dpi, string Condition = null, string ProductName = null, string UPC = null, string Category = null)
        {
            List<ScannedProductsLabels> ScannedProductsLabels = new List<ScannedProductsLabels>();
            if (SKUsList != null)
            {
                var Upc = GenerateLabelsFromSKUs(SKUsList, dbContext, dpi, Condition, ProductName, UPC, Category);
                if (Upc != null && Upc.Count > 0)
                {
                    ScannedProductsLabels scannedProductsLabelsObj = new ScannedProductsLabels();
                    scannedProductsLabelsObj.Id = 0;
                    scannedProductsLabelsObj.ImagePath = Upc[0];
                    scannedProductsLabelsObj.UPC = "";
                    ScannedProductsLabels.Add(scannedProductsLabelsObj);
                }
            }
            return ScannedProductsLabels;
        }
    }
}
