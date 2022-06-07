using System;
using System.Data;
using System.Web;
using System.Web.UI;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ATI.Loyalty.WebApp
{
    public partial class Profitability : BasePage
    {
     
        #region Private Methods
        private GroupPermissionInfo groupPermission = null;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && groupPermission.TM_TRANPROFITABILITY)
            {
                if (Session["WasProfitabilityTourSearched"] != null && bool.TryParse(Session["WasProfitabilityTourSearched"].ToString(), out bool isSearchedResult) && isSearchedResult)
                {
                    string[] splittedString = null;
                    if (Session["Profitability1"] != null)
                    {
                        splittedString = SplittedValues(Session["Profitability1"].ToString());
                        txtTour1Value.Text = splittedString[0];
                        txtTourSearch1.Text = splittedString[1];
                    }
                    if (Session["Profitability2"] != null)
                    {
                        splittedString = SplittedValues(Session["Profitability2"].ToString());
                        txtTour2Value.Text = splittedString[0];
                        txtTourSearch2.Text = splittedString[1];
                    }
                    Session["WasProfitabilityTourSearched"] = false;
                }

                BindGrid();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            else
            {
                Response.Redirect("Error.aspx");
            }
        }

        protected void btnTourSearch_Click(object sender, EventArgs e)
        {
            Session["ToPage"] = "Profitability1";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('SEARCH');", true);
        }


        #region Private Methods
        private string[] SplittedValues(string stringToSplit)
        {
            return stringToSplit.Split('-');
        }

        /// <summary>
        /// Tours the search data.
        /// </summary>
        /// <returns></returns>
        private DataTable InitializeGrid()
        {
            DataTable dtCompare = null;
            dtCompare = new DataTable();
            if (ViewState["source"] == null)
            {
                dtCompare.Columns.Add("Heading");
                dtCompare.Columns.Add("Tour#1");
                dtCompare.Columns.Add("Tour#2");

                DataRow rowScheduleName = dtCompare.NewRow();
                rowScheduleName["Heading"] = Localize("ScheduleName");
                dtCompare.Rows.Add(rowScheduleName);

                DataRow rowOperator = dtCompare.NewRow();
                rowOperator["Heading"] = Localize("Operator");
                dtCompare.Rows.Add(rowOperator);

                DataRow rowCarrier = dtCompare.NewRow();
                rowCarrier["Heading"] = Localize("Carrier");
                dtCompare.Rows.Add(rowCarrier);

                DataRow rowStartDate = dtCompare.NewRow();
                rowStartDate["Heading"] = Localize("ArrivalTime");
                dtCompare.Rows.Add(rowStartDate);

                DataRow rowEndDate = dtCompare.NewRow();
                rowEndDate["Heading"] = Localize("DepartTime");
                dtCompare.Rows.Add(rowEndDate);

                DataRow rowSlotCoinIn = dtCompare.NewRow();
                rowSlotCoinIn["Heading"] = Localize("SlotCoinIn");
                dtCompare.Rows.Add(rowSlotCoinIn);

                DataRow rowSlotJackpots = dtCompare.NewRow();
                rowSlotJackpots["Heading"] = Localize("SlotJackpots");
                dtCompare.Rows.Add(rowSlotJackpots);

                DataRow rowSlotTheoWin = dtCompare.NewRow();
                rowSlotTheoWin["Heading"] = Localize("SlotTheoWin");
                dtCompare.Rows.Add(rowSlotTheoWin);

                DataRow rowSlotActualWin = dtCompare.NewRow();
                rowSlotActualWin["Heading"] = Localize("SlotActualWin");
                dtCompare.Rows.Add(rowSlotActualWin);

                DataRow rowTableBuyIn = dtCompare.NewRow();
                rowTableBuyIn["Heading"] = Localize("TableBuyIn");
                dtCompare.Rows.Add(rowTableBuyIn);

                DataRow rowTableTheoWin = dtCompare.NewRow();
                rowTableTheoWin["Heading"] = Localize("TableTheoWin");
                dtCompare.Rows.Add(rowTableTheoWin);

                DataRow rowTableActualWin = dtCompare.NewRow();
                rowTableActualWin["Heading"] = Localize("TableActualWin");
                dtCompare.Rows.Add(rowTableActualWin);

                DataRow rowNonGamingSpend = dtCompare.NewRow();
                rowNonGamingSpend["Heading"] = Localize("NonGamingSpend");
                dtCompare.Rows.Add(rowNonGamingSpend);

                DataRow rowTotalValueOfOffersRedeemed = dtCompare.NewRow();
                rowTotalValueOfOffersRedeemed["Heading"] = Localize("ValueOfOffersRedeemed");
                dtCompare.Rows.Add(rowTotalValueOfOffersRedeemed);

                DataRow rowTotalValueOfAwardsRedeemed = dtCompare.NewRow();
                rowTotalValueOfAwardsRedeemed["Heading"] = Localize("ValueOfBucketAwardsRedeemed");
                dtCompare.Rows.Add(rowTotalValueOfAwardsRedeemed);

                DataRow rowTotalValueOfCompsRedeemed = dtCompare.NewRow();
                rowTotalValueOfCompsRedeemed["Heading"] = Localize("ValueOfCompsRedeemed");
                dtCompare.Rows.Add(rowTotalValueOfCompsRedeemed);

                DataRow rowCommissionPayableToOperator = dtCompare.NewRow();
                rowCommissionPayableToOperator["Heading"] = Localize("CommissionPayableToOperator");
                dtCompare.Rows.Add(rowCommissionPayableToOperator);

                DataRow rowGamingTax = dtCompare.NewRow();
                rowGamingTax["Heading"] = Localize("GamingTax");
                dtCompare.Rows.Add(rowGamingTax);
                
                DataRow rowPromoIssued = dtCompare.NewRow();
                rowPromoIssued["Heading"] = Localize("PromoIssued");
                dtCompare.Rows.Add(rowPromoIssued);

                DataRow rowPromoRedeemed = dtCompare.NewRow();
                rowPromoRedeemed["Heading"] = Localize("PromoRedeemed");
                dtCompare.Rows.Add(rowPromoRedeemed);

                DataRow rowPromoExpired = dtCompare.NewRow();
                rowPromoExpired["Heading"] = Localize("PromoExpired");
                dtCompare.Rows.Add(rowPromoExpired);
            }
            else
            {
                dtCompare = (DataTable)ViewState["source"];
            }

            return dtCompare;
        }

        private DataTable PopulateProfitabilityValues()
        {
            DataTable dtCompare = InitializeGrid();
            string tourID = string.Empty;
            long tourIDValue = -1;
            if (!string.IsNullOrEmpty(txtTour1Value.Text))
            {
                tourID = txtTour1Value.Text;
                if (long.TryParse(tourID, out tourIDValue))
                {
                    PopulateTour(dtCompare, 1, tourIDValue);
                }
            }

            if (!string.IsNullOrEmpty(txtTour2Value.Text))
            {
                tourID = txtTour2Value.Text;
                if (long.TryParse(tourID, out tourIDValue))
                {
                    PopulateTour(dtCompare, 2, tourIDValue);
                }
            }

            ViewState["source"] = dtCompare;
            return dtCompare;
        }

        private void PopulateTour(DataTable dtCompare, int columnIndex, long tourID)
        {
            ProfitabilityDetails profitabilityDetails = GetTourInformation(tourID);
            if (profitabilityDetails != null)
            {
                dtCompare.Rows[(int)RowName.ScheduleName][columnIndex] = profitabilityDetails.ScheduleName;
                dtCompare.Rows[(int)RowName.Operator][columnIndex] = profitabilityDetails.Operator;
                dtCompare.Rows[(int)RowName.Carrier][columnIndex] = profitabilityDetails.Carrier;
                dtCompare.Rows[(int)RowName.StartDateArrivalTime][columnIndex] = profitabilityDetails.StartDateArrivalTime;
                dtCompare.Rows[(int)RowName.EndDateDepartTime][columnIndex] = profitabilityDetails.EndDateDepartTime;
                dtCompare.Rows[(int)RowName.SlotCoinIn][columnIndex] = profitabilityDetails.SlotCoinIn;
                dtCompare.Rows[(int)RowName.SlotJackpots][columnIndex] = profitabilityDetails.SlotJackpots;
                dtCompare.Rows[(int)RowName.SlotTheoWin][columnIndex] = profitabilityDetails.SlotTheoWin;
                dtCompare.Rows[(int)RowName.SlotActualWin][columnIndex] = profitabilityDetails.SlotActualWin;
                dtCompare.Rows[(int)RowName.TableBuyIn][columnIndex] = profitabilityDetails.TableBuyIn;
                dtCompare.Rows[(int)RowName.TableTheoWin][columnIndex] = profitabilityDetails.TableTheoWin;
                dtCompare.Rows[(int)RowName.TableActualWin][columnIndex] = profitabilityDetails.TableActualWin;
                dtCompare.Rows[(int)RowName.NonGamingSpend][columnIndex] = profitabilityDetails.NonGamingSpend;
                dtCompare.Rows[(int)RowName.TotalValueOfOffersRedeemed][columnIndex] = profitabilityDetails.TotalValueOfOffersRedeemed;
                dtCompare.Rows[(int)RowName.TotalValueOfAwardsRedeemed][columnIndex] = profitabilityDetails.TotalValueOfAwardsRedeemed;
                dtCompare.Rows[(int)RowName.TotalValueOfCompsRedeemed][columnIndex] = profitabilityDetails.TotalValueOfCompsRedeemed;
                dtCompare.Rows[(int)RowName.CommissionPayableToOperator][columnIndex] = profitabilityDetails.CommissionPayableToOperator;
                dtCompare.Rows[(int)RowName.GamingTax][columnIndex] = profitabilityDetails.GamingTax;
                dtCompare.Rows[(int)RowName.PromoIssued][columnIndex] = profitabilityDetails.PromoIssued;
                dtCompare.Rows[(int)RowName.PromoRedeemed][columnIndex] = profitabilityDetails.PromoRedeemed;
                dtCompare.Rows[(int)RowName.PromoExpired][columnIndex] = profitabilityDetails.PromoExpired;
            }
        }

        private ProfitabilityDetails GetTourInformation(long tourID)
        {
            ProfitabilityDAL dal = new ProfitabilityDAL();
            return dal.GetProfitabilityDetailForTour(tourID);
        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid()
        {
            gdTourSearch.DataSource = InitializeGrid();
            gdTourSearch.DataBind();
        }
        #endregion

        protected void btnTourSearch2_Click(object sender, EventArgs e)
        {
            Session["ToPage"] = "Profitability2";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('SEARCH');", true);
        }

        private enum RowName
        {
            ScheduleName = 0,
            Operator,
            Carrier,
            StartDateArrivalTime,
            EndDateDepartTime,
            SlotCoinIn,
            SlotJackpots,
            SlotTheoWin,
            SlotActualWin,
            TableBuyIn,
            TableTheoWin,
            TableActualWin,
            NonGamingSpend,
            TotalValueOfOffersRedeemed,
            TotalValueOfAwardsRedeemed,
            TotalValueOfCompsRedeemed,
            CommissionPayableToOperator,
            GamingTax,
            PromoIssued,
            PromoRedeemed,
            PromoExpired
        }
        private void CompareTwoTours()
        {
            DataTable dt = PopulateProfitabilityValues();
            gdTourSearch.DataSource = dt;
            gdTourSearch.DataBind();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            ExcelHandler handler = new ExcelHandler();
            if (ViewState["source"] != null)
            {
                //handler.ExportToExcel((DataTable)ViewState["source"]);
                ExportToPdf((DataTable)ViewState["source"]);
            }
        }

        public void ExportToPdf(System.Data.DataTable dt)
        {
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Profitability.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            using (Document document = new Document())
            {
                //PdfWriter writer = PdfWriter.GetInstance(document, new FileStream("c://sample.pdf", FileMode.Create));
                using (PdfWriter writer = PdfWriter.GetInstance(document, Response.OutputStream))
                {
                    document.Open();
                    iTextSharp.text.Font headerFont = iTextSharp.text.FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    iTextSharp.text.Font rowFont = iTextSharp.text.FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    PdfPTable table = new PdfPTable(dt.Columns.Count);
                    float[] widths = new float[] { 4f, 4f, 4f };

                    table.SetWidths(widths);

                    table.WidthPercentage = 100;
                    PdfPCell cell = new PdfPCell(new Phrase(Localize("TourComparison")));

                    cell.Colspan = dt.Columns.Count;

                    foreach (System.Data.DataColumn c in dt.Columns)
                    {

                        table.AddCell(new Phrase(c.ColumnName, headerFont));
                    }

                    foreach (System.Data.DataRow r in dt.Rows)
                    {

                        table.AddCell(new Phrase(r[0].ToString(), rowFont));
                        table.AddCell(new Phrase(r[1].ToString(), rowFont));
                        table.AddCell(new Phrase(r[2].ToString(), rowFont));

                    }
                    document.Add(table);
                    document.Close();
                    Response.Write(document);
                    Response.End();
                }
            }
        }

        protected void btnRun_Click(object sender, EventArgs e)
        {
            CompareTwoTours();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Hide Progress Bar", "hideProgressBar();", true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            CompareTwoTours();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Hide Progress Bar", "hideProgressBar();", true);
        }

    }

    public class TourSearch
    {
        public string EventName { get; set; }
        public string FirstTour { get; set; }
        public string SecondTour { get; set; }
    }
}