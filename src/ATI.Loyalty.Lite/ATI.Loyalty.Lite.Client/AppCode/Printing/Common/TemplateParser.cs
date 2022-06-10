

/*
 * Created By                         : Lakshmy
 * Created On                         : 03/12/2012
 * Last updated On                    : 
 * ModifiedBy                         : 
 * Purpose                            : Card Printing
 * Remark                             : 
 * Copyright                          : Copyright © House Advantage 2012
             
 */
using System;
using System.Linq;
using System.Xml.Linq;


namespace ATI.Loyalty.Lite.Printing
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
    }
}
