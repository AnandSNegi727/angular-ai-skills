using BUSINESS.Enums;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ReportFilterHelper
{
    public class ReportFilterCommandFactory
    {
        public static ICommandExecuter GetInstance(ReportCommandJsonModel reportCommandJsonModel, SessionInfo sessionInfo = null)
        {
            string commandExecuterType = reportCommandJsonModel.Type;
            ICommandExecuter commandExecuter=null;
            switch(Enum.Parse(typeof(CommandExecuterType), commandExecuterType))
            {
                case CommandExecuterType.API:
                    commandExecuter = new ApiCommandExecuter(reportCommandJsonModel, sessionInfo);
                    break;
                case CommandExecuterType.NonQuerySQL:
                    commandExecuter = new NonQuerySQLCommandExecuter(reportCommandJsonModel);
                    break;
                case CommandExecuterType.SQL:
                default:
                    commandExecuter = new DataSetSQLCommandExecuter(reportCommandJsonModel);
                    break;
               
            }                                    

            return commandExecuter;
        }


        //Generic Json Serialization
        public static string JsonSerializer<T>(T t)
        {
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(T));
            MemoryStream ms = new MemoryStream();
            ser.WriteObject(ms, t);
            string jsonString = Encoding.UTF8.GetString(ms.ToArray());
            ms.Close();
            return jsonString;
        }

        //Generic Json Deserialization
        public static T JsonDeserialize<T>(object jsonString)
        {
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(T));
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(jsonString.ToString()));
            T obj = (T)ser.ReadObject(ms);
            return obj;
        }


    }
}
