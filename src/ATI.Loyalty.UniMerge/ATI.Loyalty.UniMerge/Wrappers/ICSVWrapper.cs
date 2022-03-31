using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.Wrappers
{
    public interface ICSVWrapper
    {
        /// <summary>
        /// Reads the CSV.
        /// </summary>
        /// <param name="fileLocation">The file location.</param>
        /// <returns></returns>
        List<List<string>> ReadCsv(string fileLocation);
        /// <summary>
        /// Gets the CSV row count.
        /// </summary>
        /// <returns></returns>
        int GetCSVRowCount();
        /// <summary>
        /// Gets the CSV column count.
        /// </summary>
        /// <returns></returns>
        int GetCSVColumnCount();
        /// <summary>
        /// Gets the CSV column names.
        /// </summary>
        /// <returns></returns>
        List<string> GetCSVColumnNames();
        /// <summary>
        /// Creates the CSV.
        /// </summary>
        /// <param name="csvData">The CSV data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="DirectoryPath">The directory path.</param>
        /// <returns></returns>
        bool CreateCSV(List<string> csvData, string fileName, string DirectoryPath);
        /// <summary>
        /// Converts to data table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        DataTable ConvertToDataTable<T>(IEnumerable<T> list, string tableName);

    }
}
