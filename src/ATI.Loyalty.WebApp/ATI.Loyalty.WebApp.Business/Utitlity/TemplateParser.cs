using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Utitlity;
namespace ATI.Loyalty.WebApp.Utitlity
{
    public class TemplateParser
    {
         /// <summary>
        /// Parses the specified XML template.
        /// </summary>
        /// <param name="xmlTemplate">The XML template.</param>
        /// <returns></returns>
        public static PrintTemplate Parse(string xmlTemplate)
        {
            if (string.IsNullOrEmpty(xmlTemplate))
            {
                throw new ArgumentException("Template should not be a null value");
            }

            return ParseTemplate(xmlTemplate);
        }


        public static string ParseCardTemplate(string xmlTemplate, CardPrintInfo objCardPrintInfo)
        {
            string ReturnString = string.Empty;
            XDocument xmlDoc = XDocument.Parse(xmlTemplate);
            var printDateQuery = from data in xmlDoc.Descendants("Data")
                                 select new printDataInfo()
                                 {
                                     DataItem = data.Attribute("DataItem").Value,
                                     DataItemValue = data.Attribute("Value").Value,
                                     SpaceValue = data.Attribute("Space").Value,
                                     NewLineYN = data.Attribute("Newline").Value
                                 };

            ReturnString = "&lt;";
            foreach (printDataInfo objdata in printDateQuery)
            {
                if (string.Compare("BlankLine", objdata.DataItem, true) == 0)
                {
                    for (int i = 0; i < Convert.ToInt32(objdata.DataItemValue); ++i)
                    {
                        ReturnString = ReturnString + "*";
                    }
                }
                if (string.Compare("Name", objdata.DataItem, true) == 0)
                {
                    if (objdata.NewLineYN.ToString().ToUpper() == "N")
                    {
                        //if (ReturnString.Substring(ReturnString.Length - 5, 5).CompareTo("</tr>") > 0)
                        //{
                        //ReturnString = ReturnString.Substring(0, ReturnString.Length - 10);
                        //}
                        ReturnString = ReturnString + getSpace(Convert.ToInt32(objdata.SpaceValue)) + objCardPrintInfo.FirstName + " " + objCardPrintInfo.LastName;
                    }
                    else
                    {
                        ReturnString = ReturnString + "*" + objCardPrintInfo.FirstName + " " + objCardPrintInfo.LastName;
                    }

                }
                if (string.Compare("Account", objdata.DataItem, true) == 0)
                {
                    if (objdata.NewLineYN.ToString().ToUpper() == "N")
                    {
                        //if (ReturnString.Substring(ReturnString.Length - 5, 5).CompareTo("</tr>") > 0)
                        //{
                        //ReturnString = ReturnString.Substring(0, ReturnString.Length - 10);
                        //}
                        ReturnString = ReturnString + getSpace(Convert.ToInt32(objdata.SpaceValue)) + "(" + objCardPrintInfo.PlayerId + ")";
                    }
                    else
                    {
                        ReturnString = ReturnString + "*(" + objCardPrintInfo.PlayerId + ")";
                    }

                }
                if (string.Compare("ExpirationDate", objdata.DataItem, true) == 0)
                {
                    if (objdata.NewLineYN.ToString().ToUpper() == "N")
                    {
                        //if (ReturnString.Substring(ReturnString.Length - 5, 5).CompareTo("</tr>") > 0)
                        //{
                        //ReturnString = ReturnString.Substring(0, ReturnString.Length - 10);
                        //}
                        ReturnString = ReturnString + getSpace(Convert.ToInt32(objdata.SpaceValue)) + objCardPrintInfo.EXPDate;
                    }
                    else
                    {
                        ReturnString = ReturnString + "*" + objCardPrintInfo.EXPDate;
                    }
                }
                if (string.Compare("Track2", objdata.DataItem, true) == 0)
                {
                    if (objdata.NewLineYN.ToString().ToUpper() == "N")
                    {
                        //if (ReturnString.Substring(ReturnString.Length - 5, 5).CompareTo("</tr>") > 0)
                        //{
                        //ReturnString = ReturnString.Substring(0, ReturnString.Length - 10);
                        //}
                        ReturnString = ReturnString + getSpace(Convert.ToInt32(objdata.SpaceValue)) + ";" + objCardPrintInfo.Track2.Trim() + "?";
                    }
                    else
                    {
                        ReturnString = ReturnString + "*;" + objCardPrintInfo.Track2.Trim() + "?";
                    }
                }
                if (string.Compare("Track1", objdata.DataItem, true) == 0)
                {
                    if (objdata.NewLineYN.ToString().ToUpper() == "N")
                    {
                        //if (ReturnString.Substring(ReturnString.Length - 5, 5).CompareTo("</tr>") > 0)
                        //{
                        //ReturnString = ReturnString.Substring(0, ReturnString.Length - 10);
                        //}
                        ReturnString = ReturnString + getSpace(Convert.ToInt32(objdata.SpaceValue)) + "\"%" + objCardPrintInfo.Track1.Trim() + "?";
                    }
                    else
                    {
                        ReturnString = ReturnString + "*\"%" + objCardPrintInfo.Track1.Trim() + "?";
                    }
                }
                if (string.Compare("Close", objdata.DataItem, true) == 0)
                {
                    if (objdata.NewLineYN.ToString().ToUpper() == "N")
                    {
                        
                       
                    }
                    else
                    {
                        ReturnString = ReturnString + "*";
                    }
                }
            }
            ReturnString = ReturnString + "&gt;";
            return ReturnString;
        }

        /// <summary>
        /// Parses the template.
        /// </summary>
        /// <param name="xmlTemplate">The XML template.</param>
        /// <returns></returns>
        private static PrintTemplate ParseTemplate(string xmlTemplate)
        {
           PrintTemplate template = new PrintTemplate();

            XDocument xmlDoc = XDocument.Parse(xmlTemplate);

            if (xmlDoc.Descendants("PrintSettings") != null)
            {
                var itemVal = from item in xmlDoc.Descendants("PrintSettings")
                              select item.Value;

                if (itemVal.Count() > 0)
                {
                    string strOrientation = itemVal.First();

                    template.Settings.Orientation = (string.Compare(strOrientation, "Landscape", true) == 0) ?
                                                      PrintSettings.OrientationType.LandScape :
                                                      PrintSettings.OrientationType.Portrait;
                }
            }

            var printDateQuery = from data in xmlDoc.Descendants("Data")
                                 select new PrintData()
                                 {
                                     X = int.Parse(data.Attribute("X").Value),
                                     Y = int.Parse(data.Attribute("Y").Value),
                                     Font = data.Attribute("Font").Value,
                                     Size = int.Parse(data.Attribute("Size").Value),
                                     Italics = int.Parse(data.Attribute("Italics").Value) > 0 ? true : false,
                                     Bold = int.Parse(data.Attribute("Bold").Value) > 0 ? true : false,
                                     ColorName = data.Attribute("ColorName").Value,
                                     ContentType = string.Compare(data.Attribute("Type").Value, "Database", true) == 0 ? ContentType.Database : ContentType.Static,
                                     DataItem = data.Attribute("DataItem").Value,
                                     Text = data.Attribute("Text").Value
                                 };

            template.PrintData.AddRange(printDateQuery.ToArray<PrintData>());

            int i = printDateQuery.Count<PrintData>();
            // datas.ToList<PrintData>();

            return template;
        }

        //Code modified on Mar 28 2012- Code base MGM Kiosk 3.0
        private static PrintTemplate ParseTemplateModified(string xmlTemplate)
        {
            PrintTemplate template = new PrintTemplate();

            XDocument xmlDoc = XDocument.Parse(xmlTemplate);

            if (xmlDoc.Descendants("PrintSettings") != null)
            {
                var itemVal = from item in xmlDoc.Descendants("Orientation")
                              select item.Value;

                if (itemVal.Count() > 0)
                {
                    string strOrientation = itemVal.First();

                    template.Settings.Orientation = (string.Compare(strOrientation, "Landscape", true) == 0) ?
                                                      PrintSettings.OrientationType.LandScape :
                                                      PrintSettings.OrientationType.Portrait;


                }
                var itemVal2 = from item in xmlDoc.Descendants("FormSize")
                               select item.Value;
                if (itemVal2.Count() > 0)
                {
                    template.Settings.FormSize = Convert.ToInt32(itemVal2.First());
                }
            }

            var printDateQuery = from data in xmlDoc.Descendants("Data")
                                 select new PrintData()
                                 {
                                     X = int.Parse(data.Attribute("X").Value),
                                     Y = int.Parse(data.Attribute("Y").Value),
                                     Font = data.Attribute("Font").Value,
                                     Size = int.Parse(data.Attribute("Size").Value),
                                     Italics = int.Parse(data.Attribute("Italics").Value) > 0 ? true : false,
                                     Bold = int.Parse(data.Attribute("Bold").Value) > 0 ? true : false,
                                     ColorName = data.Attribute("ColorName").Value,
                                     ContentType = string.Compare(data.Attribute("Type").Value, "Database", true) == 0 ? ContentType.Database : ContentType.Static,
                                     DataItem = data.Attribute("DataItem").Value,
                                     Text = data.Attribute("Text").Value,
                                     Underline = int.Parse(data.Attribute("Underline").Value) > 0 ? true : false
                                 };

            template.PrintData.AddRange(printDateQuery.ToArray<PrintData>());

            int i = printDateQuery.Count<PrintData>();
            // datas.ToList<PrintData>();

            return template;
        }

        //Code modified on Mar 28 2012- Code base MGM Kiosk 3.0
        public static PrintTemplate ParseModified(string xmlTemplate)
        {
            if (string.IsNullOrEmpty(xmlTemplate))
            {
                throw new ArgumentException("Template should not be a null value");
            }

            return ParseTemplateModified(xmlTemplate);
        }
        private static string getSpace(int intSpaceLength)
        {
            string returnString = string.Empty;
            returnString = new String('+', intSpaceLength);
            returnString = returnString.Replace("+", " ");
            return returnString;
        }


        

    }

    }
