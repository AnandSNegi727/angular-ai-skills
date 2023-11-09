using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Reflection;
using System.IO;
using System.Text;
using NPOI.HSSF.UserModel;
using NPOI.HPSF;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;
using System.Data;
using NPOI.HSSF.Util;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp.Utils
{
    /// <summary>
    /// 
    /// </summary>
    public class ExcelHandler
    {
        /// <summary>
        /// Pays the plus export to excel.
        /// </summary>
        /// <param name="ds">The ds.</param>
        /// <returns></returns>
        public MemoryStream Pay_Plus_ExportToExcel(DataSet ds)
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
            string imageURL = "~/Images/Loyalty 2.png";
            string path = HttpContext.Current.Server.MapPath(imageURL);

            byte[] bytes = System.IO.File.ReadAllBytes(path);

            int pictureIdx = hssfworkbook.AddPicture(bytes, PictureType.PNG);

            HSSFPatriarch patriarch = (HSSFPatriarch)sheet.CreateDrawingPatriarch();

            //add a picture

            HSSFClientAnchor anchor = new HSSFClientAnchor(0, 0, 1023, 0, 5, 0, 7, 3);

            HSSFPicture pict = (HSSFPicture)patriarch.CreatePicture(anchor, pictureIdx);

            DataTable dt = ds.Tables[0];
            int numberOfRows = dt.Rows.Count;
            int numberOfColumns = dt.Columns.Count;

            //Create Style
            HSSFCellStyle headerCellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
            headerCellStyle.FillForegroundColor = HSSFColor.Grey25Percent.Index;
            headerCellStyle.FillPattern = FillPattern.SolidForeground;
            headerCellStyle.Alignment = HorizontalAlignment.Center;
            HSSFFont boldFont = (HSSFFont)hssfworkbook.CreateFont();
            boldFont.IsBold = true;
            headerCellStyle.SetFont(boldFont);
            CreateExcelHeaderRow(sheet, dt, headerCellStyle);

            HSSFCellStyle styleRows = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
            styleRows.BorderRight = NPOI.SS.UserModel.BorderStyle.Hair;
            styleRows.BorderBottom = NPOI.SS.UserModel.BorderStyle.Hair;
            styleRows.BorderLeft = NPOI.SS.UserModel.BorderStyle.Hair;
            styleRows.BorderTop = NPOI.SS.UserModel.BorderStyle.Hair;

            CreateExcelDataRows(sheet, dt, numberOfRows, numberOfColumns, 12, styleRows, false);

            MemoryStream file = new MemoryStream();
            hssfworkbook.Write(file);
            return file;
        }

        #region Private constants
        /// <summary>
        /// The sheet
        /// </summary>
        private const string SHEET = "Sheet1";
        /// <summary>
        /// The image
        /// </summary>
        private const string IMAGE = "~/Images/Loyalty 2.png";
        #endregion


        /// <summary>
        /// Exports to excel.
        /// </summary>
        /// <param name="ds">The ds.</param>
        /// <returns></returns>
        public MemoryStream ExportToExcel(DataSet ds)
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            ISheet sheet = hssfworkbook.CreateSheet(SHEET);
            string imageURL = IMAGE;
            string path = HttpContext.Current.Server.MapPath(imageURL);

            byte[] bytes = System.IO.File.ReadAllBytes(path);

            int pictureIdx = hssfworkbook.AddPicture(bytes, PictureType.PNG);

            HSSFPatriarch patriarch = (HSSFPatriarch)sheet.CreateDrawingPatriarch();

            //add a picture

            HSSFClientAnchor anchor = new HSSFClientAnchor(0, 0, 512, 0, 7, 0, 9, 4);

            HSSFPicture pict = (HSSFPicture)patriarch.CreatePicture(anchor, pictureIdx);

            DataTable dtCommonDetails = ds.Tables[0];

            DataTable dt = ds.Tables[1];
            int numberOfRows = dt.Rows.Count;
            int numberOfColumns = dt.Columns.Count;

            HSSFCellStyle styleItalicsRow = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
            HSSFFont italicsFont = (HSSFFont)hssfworkbook.CreateFont();
            italicsFont.IsItalic = true;
            italicsFont.IsBold = true;
            styleItalicsRow.SetFont(italicsFont);
            CreateExcelDataRows(sheet, ds.Tables[0], ds.Tables[0].Rows.Count, ds.Tables[0].Columns.Count, 4, styleItalicsRow, false);

            // Create Style
            HSSFCellStyle headerCellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
            headerCellStyle.FillForegroundColor = HSSFColor.Grey25Percent.Index;
            headerCellStyle.FillPattern = FillPattern.SolidForeground;
            headerCellStyle.Alignment = HorizontalAlignment.Center;
            HSSFFont boldFont = (HSSFFont)hssfworkbook.CreateFont();
            boldFont.IsBold = true;
            headerCellStyle.SetFont(boldFont);
            CreateExcelHeaderRow(sheet, dt, headerCellStyle);

            HSSFCellStyle styleRows = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
            styleRows.BorderRight = NPOI.SS.UserModel.BorderStyle.Hair;
            styleRows.BorderBottom = NPOI.SS.UserModel.BorderStyle.Hair;
            styleRows.BorderLeft = NPOI.SS.UserModel.BorderStyle.Hair;
            styleRows.BorderTop = NPOI.SS.UserModel.BorderStyle.Hair;

            CreateExcelDataRows(sheet, dt, numberOfRows, numberOfColumns, 12, styleRows, false);

            HSSFCellStyle boldFirstRowCellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
            boldFirstRowCellStyle.SetFont(boldFont);
            //Notes:
            CreateExcelDataRows(sheet, ds.Tables[2], 6, 2, numberOfRows + 26, boldFirstRowCellStyle, true);

            //Definitions:
            CreateExcelDataRows(sheet, ds.Tables[3], 18, 2, numberOfRows + 33, boldFirstRowCellStyle, true);

            MemoryStream file = new MemoryStream();
            hssfworkbook.Write(file);
            return file;
        }

        /// <summary>
        /// Creates the excel data rows.
        /// </summary>
        /// <param name="sheet">The sheet.</param>
        /// <param name="dt">The dt.</param>
        /// <param name="numberOfRows">The number of rows.</param>
        /// <param name="numberOfColumns">The number of columns.</param>
        /// <param name="startingRows">The starting rows.</param>
        /// <param name="style">The style.</param>
        /// <param name="boldFirstRow">if set to <c>true</c> [bold first row].</param>
        private static void CreateExcelDataRows(ISheet sheet, DataTable dt, int numberOfRows, int numberOfColumns, int startingRows, HSSFCellStyle style, bool boldFirstRow)
        {

            for (int rowCounter = 0; rowCounter < numberOfRows; rowCounter++)
            {
                if (rowCounter != 0 && boldFirstRow)
                {
                    style = null;
                }
                IRow row = sheet.CreateRow(rowCounter + startingRows);
                for (int columnCounter = 0; columnCounter < numberOfColumns; columnCounter++)
                {
                    var cell = row.CreateCell(columnCounter);
                    cell.SetCellValue(dt.Rows[rowCounter][columnCounter].ToString());
                    if (style != null)
                    {
                        cell.CellStyle = style;
                    }
                    sheet.AutoSizeColumn(rowCounter);
                }
            }
        }

        /// <summary>
        /// Creates the excel header row.
        /// </summary>
        /// <param name="sheet">The sheet.</param>
        /// <param name="dt">The dt.</param>
        /// <param name="style">The style.</param>
        private static void CreateExcelHeaderRow(ISheet sheet, DataTable dt, HSSFCellStyle style, int startIndex = 11)
        {
            IRow row = sheet.CreateRow(startIndex);

            for (int columnHeader = 0; columnHeader < dt.Columns.Count; columnHeader++)
            {
                var cell = row.CreateCell(columnHeader);
                cell.SetCellValue(dt.Columns[columnHeader].ColumnName);
                cell.CellStyle = style;
                sheet.AutoSizeColumn(columnHeader);
            }
        }

        /// <summary>
        /// Exports the data to excel.
        /// </summary>
        /// <param name="ds">The ds.</param>
        /// <returns></returns>
        public MemoryStream ExportDataToExcel(DataSet ds)
        {
            MemoryStream file = new MemoryStream();
            try
            {
                HSSFWorkbook hssfworkbook = new HSSFWorkbook();
                ISheet sheet = hssfworkbook.CreateSheet(SHEET);
                DataTable data = ds.Tables[0];

                HSSFCellStyle headerCellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
                headerCellStyle.FillForegroundColor = HSSFColor.Grey25Percent.Index;
                headerCellStyle.FillPattern = FillPattern.SolidForeground;
                headerCellStyle.Alignment = HorizontalAlignment.Center;
                HSSFFont boldFont = (HSSFFont)hssfworkbook.CreateFont();
                boldFont.IsBold = true;
                headerCellStyle.SetFont(boldFont);
                CreateExcelHeaderRow(sheet, data, headerCellStyle, 0);

                CreateExcelDataRows(sheet, data, data.Rows.Count, data.Columns.Count, 1, null, true);
                hssfworkbook.Write(file);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return file;
        }

        /// <summary>
        /// Exports the data to excel.
        /// </summary>
        /// <param name="ds">The ds.</param>
        /// <returns></returns>
        public MemoryStream ExportMultiDataToExcel(DataSet ds)
        {
            MemoryStream file = new MemoryStream();
            try
            {
                HSSFWorkbook hssfworkbook = new HSSFWorkbook();
                ISheet sheet = hssfworkbook.CreateSheet(SHEET);
                int counter = 0;
                foreach(DataTable data in ds.Tables)
                {
                    HSSFCellStyle headerCellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
                    headerCellStyle.FillForegroundColor = HSSFColor.Grey25Percent.Index;
                    headerCellStyle.FillPattern = FillPattern.SolidForeground;
                    headerCellStyle.Alignment = HorizontalAlignment.Center;
                    HSSFFont boldFont = (HSSFFont)hssfworkbook.CreateFont();
                    boldFont.IsBold = true;
                    headerCellStyle.SetFont(boldFont);
                    CreateExcelHeaderRow(sheet, data, headerCellStyle, counter);
                    CreateExcelDataRows(sheet, data, data.Rows.Count, data.Columns.Count, counter + 1, null, true);
                    counter = counter + data.Rows.Count + 2;
                }
                
                hssfworkbook.Write(file);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return file;
        }

    }
}