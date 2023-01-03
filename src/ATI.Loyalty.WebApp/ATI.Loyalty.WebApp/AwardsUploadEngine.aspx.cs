using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared.Helpers;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardsUploadEngine : BasePage
    {
        readonly AwardsPrizeDetailDAL _dal = new AwardsPrizeDetailDAL();
        private readonly LogDAL _logger;
        private List<EbBucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["BucketsViews"] != null)
                    ? (List<EbBucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            }
            set
            {
                ViewState["BucketsViews"] = value;
            }
        }
        private const string XLSX = ".xlsx";
        private const string CSV = ".csv";
        private const string FulFillmentType = "FulFillmentType";
        private const string Name = "Name";
        private const string PrizeType = "PrizeType";

        public AwardsUploadEngine()
        {
            _logger = new LogDAL();
        }

        #region Web Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
            {
                UploadDetail Upload = (UploadDetail)this.Session["UploadDetail"];
                if (Upload != null)
                {
                    //Let the webservie know that we are not yet ready
                    Upload.IsReady = false;
                    if (this.fileUpload.PostedFile != null && this.fileUpload.PostedFile.ContentLength > 0)
                    {
                        //build the local path where upload all the files
                        string path = this.Server.MapPath(@"Uploads");
                        string fileName = Path.GetFileName(this.fileUpload.PostedFile.FileName);
                        string strExtension = Path.GetExtension(fileName);

                        if (strExtension.Equals(XLSX, StringComparison.InvariantCultureIgnoreCase) || strExtension.Equals(CSV, StringComparison.InvariantCultureIgnoreCase))
                        {
                            //Build the strucutre and stuff it into session
                            Upload.ContentLength = this.fileUpload.PostedFile.ContentLength;
                            Upload.FileName = fileName;
                            Upload.UploadedLength = 0;
                            //Let the polling process know that we are done initializing ...
                            Upload.IsReady = true;

                            //set the buffer size to something larger.
                            //the smaller the buffer the longer it will take to download, 
                            //but the more precise your progress bar will be.
                            int bufferSize = 1;
                            byte[] buffer = new byte[bufferSize];

                            //Writing the byte to disk
                            using (FileStream fs = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                            {
                                //Aslong was we haven't written everything ...
                                while (Upload.UploadedLength < Upload.ContentLength)
                                {
                                    //Fill the buffer from the input stream
                                    int bytes = this.fileUpload.PostedFile.InputStream.Read(buffer, 0, bufferSize);
                                    //Writing the bytes to the file stream
                                    fs.Write(buffer, 0, bytes);
                                    //Update the number the webservice is polling on to the session
                                    Upload.UploadedLength += bytes;
                                }
                            }
                            var response = ValidateFile(fileName);
                            var message = response.Item1;
                            if (message.Length == 0)
                            {
                                var dsFileContent = response.Item2;
                                DataTable dtManagePrizes = dsFileContent.Tables.Count > 0 ? dsFileContent.Tables[0] : null;

                                if (dtManagePrizes != null && dtManagePrizes.Rows.Count > 0)
                                {
                                    long timeout = GetTimeout(dtManagePrizes.Rows.Count);                                   
                                    var prizeList = ReadFileData(dtManagePrizes, ref message).ToDataTable();
                                    
                                    if (message.Length > 0)
                                    {
                                        string js =
                                        "window.parent.onComplete(4, '" + message + "','','0 of 0 Bytes');";
                                        ScriptManager.RegisterStartupScript(this, typeof(AwardsUploadEngine), Localize("PROGRESS"), js, true);
                                    }
                                    else
                                    {
                                        try
                                        {
                                            string js1 = "window.parent.onProgress('Prizes are getting save. Please wait...','" + timeout + "');";
                                            ScriptManager.RegisterStartupScript(this, typeof(AwardsUploadEngine), Localize("PROGRESS"), js1, true);
                                            _dal.InsertPrizeDetailsInBulk(prizeList);
                                        }
                                        catch (Exception ex)
                                        {
                                            string js =
                                               "window.parent.onComplete(4, '" + ex.Message + "','','0 of 0 Bytes');";
                                            ScriptManager.RegisterStartupScript(this, typeof(AwardsUploadEngine), Localize("PROGRESS"), js, true);
                                        }
                                    }

                                }
                            }
                            else
                            {
                                message.Append(Localize("PLEASE_CHECK"));
                                //Call parent page know we have processed the uplaod
                                string js =
                                   "window.parent.onComplete(4, '" + message + "','','0 of 0 Bytes');";
                                ScriptManager.RegisterStartupScript(this, typeof(AwardsUploadEngine), Localize("PROGRESS"), js, true);
                            }
                        }
                        else
                        {
                            //Call parent page know we have processed the uplaod
                            string js =
                              "window.parent.onComplete(4, '" + Localize("FILE_FORMAT_MSG") + "','','0 of 0 Bytes');";
                            ScriptManager.RegisterStartupScript(this, typeof(AwardsUploadEngine), Localize("PROGRESS"), js, true);
                        }
                        //Let webservie know that we are not yet ready
                        Upload.IsReady = false;
                    }
                }
                
            }
        }

       
        private long GetTimeout(int rows)
        {
            long ms = 1000;
            int second = 60;
            if (rows < 1000 )
            {
                ms = ms * second;
            }
            else if (rows > 1000 && rows < 5000)
            {
                ms = ms * second * 10;
            }
            else if (rows > 5000 && rows < 10000)
            {
                ms = ms * second * 20;
            }
            else if(rows > 10000 && rows < 20000)
            {
                ms = ms * second * 30;
            }
            else if (rows > 20000 && rows < 30000)
            {
                ms = ms * second * 40;
            }
            else if (rows > 30000 && rows < 40000)
            {
                ms = ms * second * 60;
            }
            else if (rows > 40000 && rows < 50000)
            {
                ms = ms * second * 80;
            }
            else
            {
                ms = ms * second * 100;
            }
            return ms;
        }

        
        /// <summary>
        /// Read and validate data is correct or incorrect with proper message.
        /// </summary>
        /// <param name="dtManagePrizes"></param>
        /// <param name="errorList"></param>
        /// <returns></returns>
        private List<PrizeDetailEntity> ReadFileData(DataTable dtManagePrizes, ref StringBuilder errorList)
        {

            List<PrizeDetailEntity> prizeDetailEntities = new List<PrizeDetailEntity>();
            int count = 0;
            foreach (DataColumn c in dtManagePrizes.Columns)
            {
                c.ColumnName = c.ColumnName.Trim();
            }

            try
            {
                foreach (DataRow row in dtManagePrizes.Rows)
                {
                    count += 1;

                    PrizeDetailEntity prizeDetailEntity = new PrizeDetailEntity();
                    prizeDetailEntity.Name = Convert.ToString(row["Name"]).Trim();
                    prizeDetailEntity.Description = Convert.ToString(row["Description"]).Trim();
                    prizeDetailEntity.PrizeTypeName = row["PrizeType"].ToString();
                    prizeDetailEntity.FulfillmentTypeName = row[FulFillmentType].ToString();

                    if (!string.IsNullOrEmpty(prizeDetailEntity.PrizeTypeName))
                    {
                        prizeDetailEntity.PrizeType = GetPrizeTypeId(prizeDetailEntity.PrizeTypeName);
                        if (prizeDetailEntity.PrizeType == 0)
                        {
                            errorList.Append(Localize("PRIZE_TYPE_ERROR"));
                        }
                    }
                    else
                    {
                        errorList.Append(Localize("PRIZE_TYPE_ERROR"));
                    }

                    if (!string.IsNullOrEmpty(prizeDetailEntity.FulfillmentTypeName))
                    {
                        prizeDetailEntity.FulfillmentType = GetFulfillmentType(prizeDetailEntity.FulfillmentTypeName);
                        if (prizeDetailEntity.FulfillmentType == 0)
                        {
                            errorList.Append(Localize("FULFILLMENT_TYPE_ERROR"));
                        }
                    }
                    else
                    {
                        errorList.Append(Localize("FULFILLMENT_TYPE_ERROR"));
                    }
                    
                    prizeDetailEntity.MaxRedeemPerEvent = Int64.TryParse(row["MaxRedeemPerEvent"].ToString(), out long maxRedeemPerEvent) ? maxRedeemPerEvent : 0;
                    prizeDetailEntity.Value = decimal.TryParse(row["Value"].ToString(), out decimal value) ? value : 0;
                    prizeDetailEntity.ExternalItemID = row["ExternalItemID"].ToString().Trim();
                    prizeDetailEntity.RequiredCost = decimal.TryParse(row["RequiredCost"].ToString(), out decimal requiredCost) ? requiredCost : 0;
                    prizeDetailEntity.ActualCost = decimal.TryParse(row["ActualCost"].ToString(), out decimal actualCost) ? actualCost : 0;
                    prizeDetailEntity.ReqCostBucketViewName = Convert.ToString(row["RequiredBucketViewName"]);
                    prizeDetailEntity.ActCostBucketViewName = Convert.ToString(row["ActualBucketViewName"]);
                    if (!string.IsNullOrEmpty(prizeDetailEntity.ReqCostBucketViewName) && !string.IsNullOrEmpty(prizeDetailEntity.ActCostBucketViewName))
                    {
                        prizeDetailEntity.ActualBucketViewId = short.TryParse(GetBucketViewId(prizeDetailEntity.ActCostBucketViewName).ToString(), out short actualBVId) ? actualBVId : default(short);
                        prizeDetailEntity.RequiredBucketViewId = short.TryParse(GetBucketViewId(prizeDetailEntity.ReqCostBucketViewName).ToString(), out short requiredBVId) ? requiredBVId : default(short);
                    }

                    if (prizeDetailEntity.ActualBucketViewId == 0 || prizeDetailEntity.RequiredBucketViewId == 0)
                    {
                        errorList.Append(Localize("BUCKET_VIEW_NAME_ERROR"));
                    }
                    if (!string.IsNullOrEmpty(row["OnHandNoLimit"].ToString()))
                    {
                        prizeDetailEntity.OnHandNoLimit = row["OnHandNoLimit"].ToString() == "1" ? true : false;
                    }

                    if (!string.IsNullOrEmpty(row["DropShipNoLimit"].ToString()))
                    {
                        prizeDetailEntity.DropShipNoLimit = row["DropShipNoLimit"].ToString() == "1" ? true : false;
                    }

                    if (!string.IsNullOrEmpty(row["CanSplit"].ToString()))
                    {
                        prizeDetailEntity.CanSplit = row["CanSplit"].ToString() == "1" ? true : false;
                    }

                    if (!string.IsNullOrEmpty(row["CanReturn"].ToString()))
                    {
                        prizeDetailEntity.CanReturn = row["CanReturn"].ToString() == "1" ? true : false;
                    }

                    if (!string.IsNullOrEmpty(row["Active"].ToString()))
                    {
                        prizeDetailEntity.Active = row["Active"].ToString() == "1" ? true : false;
                    }

                    if (!string.IsNullOrEmpty(row["PinValidate"].ToString()))
                    {
                        prizeDetailEntity.PinValidate = row["PinValidate"].ToString() == "1" ? true : false;
                    }
                    prizeDetailEntity.OnHandCount = Int64.TryParse(row["OnHandCount"].ToString(), out long onHandCount) ? onHandCount : 0;
                    prizeDetailEntity.DropShipCount = Int64.TryParse(row["DropShipCount"].ToString(), out long dropShipCount) ? dropShipCount : 0;
                    prizeDetailEntity.SplitCount = Int64.TryParse(row["SplitCount"].ToString(), out long splitCount) ? splitCount : 0;
                    prizeDetailEntity.CreatedBy = Convert.ToString(row["CreatedBy"]).Trim();
                    prizeDetailEntity.CreatedDate = DateTime.Now;

                    if (string.IsNullOrEmpty(prizeDetailEntity.Name) || prizeDetailEntity.MaxRedeemPerEvent == 0 || prizeDetailEntity.RequiredCost == 0
                        || prizeDetailEntity.ActualCost == 0 || !string.IsNullOrEmpty(errorList.ToString())
                        )
                    {
                        errorList.Append(Localize("PLEASE_CHECK"));

                    }

                    if (string.IsNullOrEmpty(errorList.ToString()))
                    {
                        prizeDetailEntities.Add(new PrizeDetailEntity
                        {
                            Name = prizeDetailEntity.Name,
                            Description = prizeDetailEntity.Description,
                            PrizeType = prizeDetailEntity.PrizeType,
                            FulfillmentType = prizeDetailEntity.FulfillmentType,
                            MaxRedeemPerEvent = prizeDetailEntity.MaxRedeemPerEvent,
                            Value = prizeDetailEntity.Value,
                            ExternalItemID = prizeDetailEntity.ExternalItemID,
                            RequiredCost = prizeDetailEntity.RequiredCost,
                            RequiredBucketViewId = prizeDetailEntity.RequiredBucketViewId,
                            ActualCost = prizeDetailEntity.ActualCost,
                            ActualBucketViewId = prizeDetailEntity.ActualBucketViewId,
                            OnHandNoLimit = prizeDetailEntity.OnHandNoLimit,
                            OnHandCount = prizeDetailEntity.OnHandCount,
                            DropShipNoLimit = prizeDetailEntity.DropShipNoLimit,
                            DropShipCount = prizeDetailEntity.DropShipCount,
                            SplitCount = prizeDetailEntity.SplitCount,
                            CanSplit = prizeDetailEntity.CanSplit,
                            CanReturn = prizeDetailEntity.CanReturn,
                            Active = prizeDetailEntity.Active,
                            CreatedBy = prizeDetailEntity.CreatedBy,
                            CreatedDate = prizeDetailEntity.CreatedDate,
                            PinValidate = prizeDetailEntity.PinValidate
                        });
                    }
                    else
                    {
                        _logger.InsertLog(LogType.Error, MethodBase.GetCurrentMethod().Name, this.GetType().Name, $"Error in Rows : {count} for prize {prizeDetailEntity.Name}");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsUploadEngine", "ReadFileData", ex);
                throw ex;
            }

            return prizeDetailEntities;
        }



        // Validate Excel and CSV files
        private Tuple<StringBuilder, DataSet> ValidateFile(string filePath)
        {

            StringBuilder message = new StringBuilder();
            StringBuilder validHeader = new StringBuilder();
            DataSet dsFileContent = new DataSet();
            string strExtension = Path.GetExtension(filePath);

            if (strExtension.Equals(XLSX, StringComparison.InvariantCultureIgnoreCase))
            {
                string path = Server.MapPath(@"Uploads");
                string actualFileName = Path.GetFileName(filePath);
                string saveFileName = Guid.NewGuid().ToString();
                string completeFilePath = Path.Combine(path, saveFileName + strExtension);

                try
                {
                    fileUpload.SaveAs(completeFilePath);
                    dsFileContent = ExcelAsDataSet(completeFilePath);
                    File.Delete(completeFilePath);
                    // Check file is correct or not

                    if (dsFileContent == null)
                    {
                        message.Append(Localize("ONLY_UPLOAD_CSV_OR_XLSX_FILE"));
                        return Tuple.Create(message, dsFileContent);
                    }
                    else
                    {

                        // Check header is valid or not
                        validHeader = validateHeader(dsFileContent.Tables[0]);

                        // Check prize name is different or not
                        var distinctValues = dsFileContent.Tables[0].AsEnumerable()
                             .Select(row => new
                             {
                                 attribute1_name = row.Field<string>("Name")
                             })
                             .Distinct();
                        int a = distinctValues.Count();

                        // Check data is valid or not
                        string dataErrorMessage = _dal.IsPrizeDataValid(dsFileContent.Tables[0]);

                        if (!string.IsNullOrEmpty(validHeader.ToString()))
                        {
                            message.Append(validHeader);
                            return Tuple.Create(message, dsFileContent);
                        }
                        else if (a < dsFileContent.Tables[0].Rows.Count)
                        {
                            message.Append(Localize("DUPLICATE_PRIZE_NAME"));
                            return Tuple.Create(message, dsFileContent);
                        }
                        else if (!string.IsNullOrEmpty(dataErrorMessage))
                        {
                            message.Append(dataErrorMessage);
                            return Tuple.Create(message, dsFileContent);
                        }

                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    message.Append(Localize("ONLY_UPLOAD_CSV_OR_XLSX_FILE"));
                }

            }
            else if (strExtension.Equals(CSV, StringComparison.InvariantCultureIgnoreCase))
            {
                try
                {
                    DataTable dt = _dal.CsvToDataTableNoHeader(Server.MapPath("~/Uploads/" + filePath));
                    dsFileContent.Tables.Add(dt);

                    var distinctValues = dsFileContent.Tables[0].AsEnumerable()
                         .Select(row => new
                         {
                             attribute1_name = row.Field<string>("Name")
                         })
                         .Distinct();
                    int a = distinctValues.Count();
                    if (a < dsFileContent.Tables[0].Rows.Count)
                    {
                        message.Append(Localize("DUPLICATE_PRIZE_NAME"));
                        return Tuple.Create(message, dsFileContent);
                    }

                    // Check data is valid or not
                    string dataErrorMessage = _dal.IsPrizeDataValid(dsFileContent.Tables[0]);
                    if (!string.IsNullOrEmpty(dataErrorMessage))
                    {
                        message.Append(Localize("INVALID_DATA") + " " + dataErrorMessage);
                        return Tuple.Create(message, dsFileContent);
                    }

                }
                catch (Exception ex)
                {
                    message.Append(ex.Message);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add", "PumaMessage('" + (string)Localize("ONLY_UPLOAD_CSV_OR_XLSX_FILE") + "','" + (string)Localize("UPLOAD_MANAGE_PRIZE") + "');", true);
            }
            return Tuple.Create(message, dsFileContent);
        }

        private StringBuilder validateHeader(DataTable dataTable)
        {
            StringBuilder message = new StringBuilder();
            if (dataTable == null || dataTable.Rows.Count == 0)
            {
                message.Append((string)Localize("INVALID_UPLOADED_FILE"));
            }
            else if (dataTable.Columns.Count != 22)
            {
                message.Append((string)Localize("NUMBER_OF_COLUMNS_ARE_INVALID"));
            }
            else if (dataTable.Columns[0].ColumnName.Trim() != "Name")
            {
                message.Append((string)Localize("NAME_MISSING"));
            }
            else if (dataTable.Columns[1].ColumnName.Trim() != "Description")
            {
                message.Append((string)Localize("DESCRIPTION_MISSING"));
            }
            else if (dataTable.Columns[2].ColumnName.Trim() != "PrizeType")
            {
                message.Append((string)Localize("PRIZE_TYPE_MISSING"));
            }
            else if (dataTable.Columns[3].ColumnName.Trim() != "FulfillmentType")
            {
                message.Append((string)Localize("FULFILLMENT_TYPE_MISSING"));
            }
            else if (dataTable.Columns[4].ColumnName.Trim() != "MaxRedeemPerEvent")
            {
                message.Append((string)Localize("MAX_REDEEM_PER_EVENT"));
            }
            else if (dataTable.Columns[5].ColumnName.Trim() != "Value")
            {
                message.Append((string)Localize("VALUE_MISSING"));
            }
            else if (dataTable.Columns[6].ColumnName.Trim() != "ExternalItemID")
            {
                message.Append((string)Localize("EXTERNAL_ITEM_ID_MISSING"));
            }
            else if (dataTable.Columns[7].ColumnName.Trim() != "RequiredCost")
            {
                message.Append((string)Localize("REQ_COST_MISSING"));
            }
            else if (dataTable.Columns[8].ColumnName.Trim() != "RequiredBucketViewName")
            {
                message.Append((string)Localize("REQ_BUCKET_VIEW_ID_MISSING"));
            }
            else if (dataTable.Columns[9].ColumnName.Trim() != "ActualCost")
            {
                message.Append((string)Localize("ACTUAL_COST_MISSING"));
            }
            else if (dataTable.Columns[10].ColumnName.Trim() != "ActualBucketViewName")
            {
                message.Append((string)Localize("ACTUAL_BUCKET_VIEW_ID_MISSING"));
            }
            else if (dataTable.Columns[11].ColumnName.Trim() != "OnHandNoLimit")
            {
                message.Append((string)Localize("ON_HAND_NO_LIMIT_MISSING"));
            }
            else if (dataTable.Columns[12].ColumnName.Trim() != "OnHandCount")
            {
                message.Append((string)Localize("ON_HAND_COUNT_MISSING"));
            }
            else if (dataTable.Columns[13].ColumnName.Trim() != "DropShipNoLimit")
            {
                message.Append((string)Localize("DROP_SHIP_NO_LIMIT_MISSING"));
            }
            else if (dataTable.Columns[14].ColumnName.Trim() != "DropShipCount")
            {
                message.Append((string)Localize("DROP_SHIP_COUNT_MISSING"));
            }
            else if (dataTable.Columns[15].ColumnName.Trim() != "SplitCount")
            {
                message.Append((string)Localize("SPLIT_COUNT_MISSING"));
            }
            else if (dataTable.Columns[16].ColumnName.Trim() != "CanSplit")
            {
                message.Append((string)Localize("CAN_SPLIT_MISSING"));
            }
            else if (dataTable.Columns[17].ColumnName.Trim() != "CanReturn")
            {
                message.Append((string)Localize("CAN_RETURN_MISSING"));
            }
            else if (dataTable.Columns[18].ColumnName.Trim() != "Active")
            {
                message.Append((string)Localize("ACTIVE_MISSING"));
            }
            else if (dataTable.Columns[19].ColumnName.Trim() != "CreatedBy")
            {
                message.Append((string)Localize("CREATEDBY_MISSING"));
            }
            else if (dataTable.Columns[20].ColumnName.Trim() != "CreatedDate")
            {
                message.Append((string)Localize("CREATED_DATE__MISSING"));
            }
            else if (dataTable.Columns[21].ColumnName.Trim() != "PinValidate")
            {
                message.Append((string)Localize("PIN_VALIDATE_MISSING"));
            }

            return message;
        }

        /// <summary>
        /// Converts Excel To DataSet.
        /// </summary>
        /// <param name="fileName">Excel File Name</param>
        /// <returns>DataSet</returns>
        private DataSet ExcelAsDataSet(string fileName)
        {
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(XLSX))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            DataSet result = null;

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }

            if (result != null)
            {
                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            return result;
        }

        private long GetPrizeTypeId(string prizeName)
        {
            long prizeTypeId = 0;
            if (Session[PrizeType] != null)
            {
                DataSet dtPrizeType = (DataSet)Session[PrizeType];
                prizeTypeId = dtPrizeType.Tables[0].AsEnumerable().Where(s => s.Field<string>(Name).Equals(prizeName, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.Field<long>("ID")).FirstOrDefault();
            }
            return prizeTypeId;
        }

        private long GetFulfillmentType(string fulfillmentTypeName)
        {
            long fulfillmentTypeId = 0;
            if (Session[FulFillmentType] != null)
            {
                DataSet dtfulfillmentType = (DataSet)Session[FulFillmentType];
                fulfillmentTypeId = dtfulfillmentType.Tables[0].AsEnumerable().Where(s => s.Field<string>(Name).Equals(fulfillmentTypeName, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.Field<long>("ID")).FirstOrDefault();
            }
            return fulfillmentTypeId;
        }

        private int GetBucketViewId(string bucketName)
        {
            int bucketViewId = 0;
            List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();
            _bucketViewCollection = extendedBucketViewList;

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                bucketViewId = lstValidBucketViews.Where(x => x.Name.Equals(bucketName)).Select(x => x.Id).FirstOrDefault();
            }
            return bucketViewId;
        }
        
        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }
        
        #endregion
    }
}