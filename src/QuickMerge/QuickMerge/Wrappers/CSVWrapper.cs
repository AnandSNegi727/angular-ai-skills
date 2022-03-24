using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.Wrappers
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="QuickMerge.Wrappers.ICSVWrapper" />
    public class CSVWrapper : ICSVWrapper
    {
        #region Properties       
        /// <summary>
        /// The CSV data
        /// </summary>
        private List<List<string>> _csvData;
        /// <summary>
        /// Gets or sets the CSV data.
        /// </summary>
        /// <value>
        /// The CSV data.
        /// </value>
        public List<List<string>> CSVData
        {
            get { return _csvData; }
            set { _csvData = value; }
        }
       
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExcelWrapper" /> class.
        /// </summary>
        public CSVWrapper()
        {
            CSVData = new List<List<string>>();
        }
        #endregion

        #region Methods
        /// <summary>
        /// Reads the CSV.
        /// </summary>
        /// <param name="fileLocation">The file location.</param>
        /// <returns></returns>
        public List<List<string>> ReadCsv(string fileLocation)
        {
            CSVData = new List<List<string>>();
            using (TextFieldParser parser = new TextFieldParser(fileLocation))
            {
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");

                while (!parser.EndOfData)
                {
                    List<string> row;
                    string[] data = parser.ReadFields();
                    if (data != null)
                    {
                        row = data.Select(x => x.Replace("@@@", ",")).ToList();
                        CSVData.Add(row);
                    }
                }
                parser.Close();
            }
            return CSVData;
        }

        /// <summary>
        /// Gets the CSV row count.
        /// </summary>
        /// <returns></returns>
        public int GetCSVRowCount()
        {
            return CSVData.Count;
        }

        /// <summary>
        /// Gets the CSV column count.
        /// </summary>
        /// <returns></returns>
        public int GetCSVColumnCount()
        {
            return CSVData.Count > 0 ? CSVData.First().Count : 0;
        }

        /// <summary>
        /// Gets the CSV column names.
        /// </summary>
        /// <returns></returns>
        public List<string> GetCSVColumnNames()
        {
            return CSVData.First();
        }

        /// <summary>
        /// Creates the CSV.
        /// </summary>
        /// <param name="csvData">The CSV data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="DirectoryPath"></param>
        /// <returns></returns>
        /// <exception cref="System.Exception"></exception>
        public bool CreateCSV(List<string> csvData, string fileName, string DirectoryPath)
        {
            try
            {
                if (Directory.Exists(@DirectoryPath))
                {
                    if (File.Exists(Path.Combine(@DirectoryPath + "\\" + fileName) + ".csv"))
                    {
                        File.WriteAllLines(@DirectoryPath + "\\" + fileName + ".csv", csvData);
                    }
                    else
                    {
                        using (var fileStream = File.Open(@DirectoryPath + "\\" + fileName + ".csv", FileMode.OpenOrCreate, FileAccess.ReadWrite))
                        {
                        }
                        File.WriteAllLines(@DirectoryPath + "\\" + fileName + ".csv", csvData);

                    }
                }
                else
                {
                    string path = @DirectoryPath;
                    DirectoryInfo di = Directory.CreateDirectory(path);
                    using (var fileStream = File.Open(@DirectoryPath + "\\" + fileName + ".csv", FileMode.Create, FileAccess.ReadWrite))
                    {
                    }
                    File.WriteAllLines(@DirectoryPath + "\\" + fileName + ".csv", csvData);
                }
            }
            catch (Exception ex)
            {
                return false;
                throw new Exception(ex.ToString());
            }
            return true;
        }

        #region Convert Observable Collection to DataTable
        /// <summary>
        /// Converts to data table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentNullException">
        /// list
        /// or
        /// tableName
        /// </exception>
        /// <exception cref="System.Exception"></exception>
        public DataTable ConvertToDataTable<T>(IEnumerable<T> list, string tableName)
        {
            DataTable dt = new DataTable();
            if (list == null)
                throw new ArgumentNullException("list");
            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentNullException("tableName");
            try
            {
                var mergeEnquirySessionDataSet = new DataSet(tableName);
                mergeEnquirySessionDataSet.Tables.Add(NewTable(tableName, list));
                if (mergeEnquirySessionDataSet != null)
                    dt = mergeEnquirySessionDataSet.Tables[0];
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        /// <summary>
        /// News the table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="list">The list.</param>
        /// <returns></returns>
        private DataTable NewTable<T>(string tableName, IEnumerable<T> list)
        {
            System.Reflection.PropertyInfo[] propInfo = typeof(T).GetProperties();
            DataTable table = Table<T>(tableName, list, propInfo);
            IEnumerator<T> enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
                table.Rows.Add(CreateRow<T>(table.NewRow(), enumerator.Current, propInfo));
            return table;
        }

        /// <summary>
        /// Creates the row.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row">The row.</param>
        /// <param name="listItem">The list item.</param>
        /// <param name="propInfo">The property information.</param>
        /// <returns></returns>
        private DataRow CreateRow<T>(DataRow row, T listItem, System.Reflection.PropertyInfo[] propInfo)
        {
            foreach (System.Reflection.PropertyInfo prop in propInfo)
                row[prop.Name.ToString()] = prop.GetValue(listItem, null);
            return row;
        }

        /// <summary>
        /// Tables the specified name.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name">The name.</param>
        /// <param name="list">The list.</param>
        /// <param name="propInfo">The property information.</param>
        /// <returns></returns>
        private DataTable Table<T>(string name, IEnumerable<T> list, System.Reflection.PropertyInfo[] propInfo)
        {
            DataTable table = new DataTable(name);
            foreach (System.Reflection.PropertyInfo prop in propInfo)
                table.Columns.Add(prop.Name, prop.PropertyType);
            return table;
        }
        #endregion

        #endregion
    }
}
