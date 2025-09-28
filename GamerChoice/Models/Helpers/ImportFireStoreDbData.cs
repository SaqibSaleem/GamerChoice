
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Net;
//using System.Web;
//using System.Linq;
//using Google.Cloud.Firestore;
//using Google.Apis.Auth.OAuth2;
//using System.Drawing;
//using System.Drawing.Imaging;
////using Grpc.Net.Client;


//namespace Sku_scanning_app.Models.Helpers
//{
//    public class ImportFireStoreDbData
//    {

//        public class dataHelper
//        {
//            public DateTime Date { get; set; }
//            public string Title { get; set; }
//            public string Email { get; set; }
//            public string username { get; set; }
//            public List<string> images { get; set; }
//            public List<string> imagesEdited { get; set; }
//        }


//        //private const string project = "sku-testing"; // local
//        private const string project = "scanner-app-tecspine"; // live

//        public async System.Threading.Tasks.Task GetData()
//        {
//            {
//                FirestoreDb db = FirestoreDb.Create(project);
//                var SKUs = db.Collection("SKUs");
//                //var ss = collection.Document().GetSnapshotAsync();

//                //Query SKUs = db.Collection("cities");
//                QuerySnapshot SKUsSnapshot = await SKUs.GetSnapshotAsync();

//                List<dataHelper> dataHelpers = new List<dataHelper>();
//                foreach (DocumentSnapshot documentSnapshot in SKUsSnapshot.Documents)
//                {
//                    Console.WriteLine("Document data for {0} document:", documentSnapshot.Id);
//                    var sku_Documnets_List = documentSnapshot.ToDictionary();
//                    //Dictionary<string, object> city = documentSnapshot.ToDictionary();

//                    foreach (KeyValuePair<string, dynamic> sku in sku_Documnets_List)
//                    {
//                        dataHelper dataHelper = new dataHelper();

//                        var Type = sku.Value.GetType();
//                        //var xxx = Type.Name;
//                        if (Type.Name == "Dictionary`2")
//                        {
//                            Console.WriteLine(sku.Key);
//                            foreach (var temp in sku.Value)
//                            {
//                                var bb = temp;
//                                Console.WriteLine("{0}", temp);
//                                bb = temp.toString();
//                                Console.WriteLine(bb);

//                            }
//                        }
//                        else
//                        {
//                            Console.WriteLine("{0}: {1}", sku.Key, sku.Value);

//                        }
//                    }
//                    Console.WriteLine("");
//                }
//                var x = 0;

//            }
//        }


//    }
//}
