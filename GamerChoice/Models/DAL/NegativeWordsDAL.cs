using Sku_scanning_app.Data;
using Sku_scanning_app.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sku_scanning_app.Models.DAL
{
    public class NegativeWordsDAL
    {
        public string AddOrUpdateNegativeWords(Models.NegativeWordsHelper Obj,ApplicationDbContext dbContext)
        {
            try
            {
                string returnString = " Word(s) already exist in the negative words list.";
                string wordsString = "";
                if(Obj != null && Obj.IdList != null && Obj.IdList.Count > 0)
                {
                    int temp = 0;
                    for(int i = 0; i < Obj.IdList.Count; i++)
                    {
                        var isAlreadyExist = dbContext.NegativeWords.Where(x => x.Id == Obj.IdList[i]).FirstOrDefault();
                        if (isAlreadyExist == null)
                        {
                            var words = new Models.NegativeWords
                            {
                                NegativeWord = Obj.NegativeWordsList[i],
                                AddedDateTime = DateTime.UtcNow
                            };
                            dbContext.NegativeWords.Add(words);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            isAlreadyExist.NegativeWord = Obj.NegativeWordsList[i];
                            dbContext.SaveChanges();
                            if (temp == 0)
                            {
                                wordsString += Obj.NegativeWordsList[i];
                            }
                            else
                            {
                                wordsString += " , " + Obj.NegativeWordsList[i];
                            }
                        }
                        temp++;
                    }
                }
                else  if (Obj != null && Obj.NegativeWordsList != null && Obj.NegativeWordsList.Count > 0)
                {
                    int temp = 0;
                    foreach (var NegativeWord in Obj.NegativeWordsList)
                    {
                        var isAlreadyExist = dbContext.NegativeWords.Where(x => x.NegativeWord.ToLower() == NegativeWord.ToLower()).FirstOrDefault();
                        if (isAlreadyExist == null)
                        {
                            var words = new Models.NegativeWords
                            {
                                NegativeWord = NegativeWord,
                                AddedDateTime = DateTime.UtcNow
                            };
                            dbContext.NegativeWords.Add(words);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            if (temp == 0)
                            {
                                wordsString += NegativeWord;
                            }
                            else
                            {
                                wordsString += " , " + NegativeWord;
                            }
                        }
                        temp++;
                    }
                }
                if (wordsString == "")
                {
                    return "Words added successfully.";
                }
                else
                {
                    return wordsString + returnString;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("Negative words", ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        public string AddOrUpdateNegativeWordsScrapData(Models.NegativeWordsScrapHelper Obj, ApplicationDbContext dbContext)
        {
            try
            {
                var upc = Regex.Match(Obj.UPC, @"\d+").Value;
                UPCScrapedData obj = dbContext.UPCScrapedData.Where(x => x.UPC == upc).FirstOrDefault();
                var categsiresname = dbContext.CategorySpecifics.Where(x => x.EbayCategoryID == obj.CategoryID).FirstOrDefault();



                string returnString = " Word(s) already exist in the negative words list.";
                string wordsString = "";
                if (Obj != null && Obj.IdListGene != null && Obj.IdListGene.Count > 0)
                {
                    int temp = 0;
                    for (int i = 0; i < Obj.IdListGene.Count; i++)
                    {
                        var isAlreadyExist = dbContext.NegativeWordScrapData.Where(x => x.Id == Obj.IdListGene[i]).FirstOrDefault();
                        if (isAlreadyExist == null)
                        {
                            var words = new Models.NegativeWordScrapData
                            {
                                NegativeWord = Obj.NegativeWordsListGene[i],
                                AddedDateTime = DateTime.Now,
                                TypeOfWord = "general"
                            };
                            dbContext.NegativeWordScrapData.Add(words);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            isAlreadyExist.NegativeWord = Obj.NegativeWordsListGene[i];
                            dbContext.SaveChanges();
                            if (temp == 0)
                            {
                                wordsString += Obj.NegativeWordsListGene[i];
                            }
                            else
                            {
                                wordsString += " , " + Obj.NegativeWordsListGene[i];
                            }
                        }
                        temp++;
                    }
                }
                //else if (Obj != null && Obj.NegativeWordsListGene != null && Obj.NegativeWordsListGene.Count > 0)
                //{
                //    int temp = 0;
                //    foreach (var NegativeWord in Obj.NegativeWordsListGene)
                //    {
                //        var isAlreadyExist = dbContext.NegativeWordScrapData.Where(x => x.NegativeWord.ToLower() == NegativeWord.ToLower()).FirstOrDefault();
                //        if (isAlreadyExist == null)
                //        {
                //            var words = new Models.NegativeWordScrapData
                //            {
                //                NegativeWord = NegativeWord,
                //                AddedDateTime = DateTime.UtcNow
                //            };
                //            dbContext.NegativeWordScrapData.Add(words);
                //            dbContext.SaveChanges();
                //        }
                //        else
                //        {
                //            if (temp == 0)
                //            {
                //                wordsString += NegativeWord;
                //            }
                //            else
                //            {
                //                wordsString += " , " + NegativeWord;
                //            }
                //        }
                //        temp++;
                //    }
                //}

                ////////

                if (Obj != null && Obj.IdListSpecific != null && Obj.IdListSpecific.Count > 0)
                {
                    int temp = 0;
                    for (int i = 0; i < Obj.IdListSpecific.Count; i++)
                    {
                        var isAlreadyExist = dbContext.NegativeWordScrapData.Where(x => x.Id == Obj.IdListSpecific[i]).FirstOrDefault();
                        if (isAlreadyExist == null)
                        {
                            var dateadd = DateTime.Now;
                            var words = new Models.NegativeWordScrapData();
                            if (categsiresname != null)
                            {
                                words = new Models.NegativeWordScrapData
                                {

                                    NegativeWord = Obj.NegativeWordsListSpecific[i],
                                    AddedDateTime = dateadd,
                                    TypeOfWord = categsiresname.InternalCategory
                                };
                            }
                            else
                            {
                                words = new Models.NegativeWordScrapData
                                {

                                    NegativeWord = Obj.NegativeWordsListSpecific[i],
                                    AddedDateTime = dateadd,
                                    TypeOfWord = obj.Category
                                };
                            }
                            dbContext.NegativeWordScrapData.Add(words);
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            isAlreadyExist.NegativeWord = Obj.NegativeWordsListSpecific[i];
                            dbContext.SaveChanges();
                            if (temp == 0)
                            {
                                wordsString += Obj.NegativeWordsListSpecific[i];
                            }
                            else
                            {
                                wordsString += " , " + Obj.NegativeWordsListSpecific[i];
                            }
                        }
                        temp++;
                    }
                }



                if (wordsString == "")
                {
                    return "Words added successfully.";
                }
                else
                {
                    return wordsString + returnString;
                }
            }
            catch (Exception ex)
            {
                ConstantHelpers.ApiLogs("Negative words", ex.ToString(), false);
                var err = ex;
                return ex.ToString();
            }
        }


        public void UpdateMenifestDbSwitch(bool MenifestDbSwitch,ApplicationDbContext dbContext)
        {
            var settings = dbContext.Settings.FirstOrDefault();
            if(settings != null)
            {
                settings.MenifestDbSwitch = MenifestDbSwitch;
                dbContext.SaveChanges();
            }
        }
    }
}
