using ATI.EAPI.Framework.Configuration.Abstractions.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using static ATI.Loyalty.API.Common.Constants;

namespace ATI.Loyalty.UniMergeService.ServiceHost.Helper
{
    [ExcludeFromCodeCoverage]
    public class ServiceSettings
    {
        private List<ConfigurationSetting> _serviceSettings;
        private List<string> _settingNeededForStartUp;
        public ServiceSettings()
        {
            _serviceSettings = new List<ConfigurationSetting>
            {                 
                new ConfigurationSetting("Serilog:MinimumLevel", "UniMergeService", "LogLevel")
                    .AssignGroupIndex(1)
                    .AssignTitleIndex(1)
                    .Required()
                    .AddLookups(new List<LookupValue>()
                    {
                        new LookupValue() { Value = "Verbose", DisplayName = "Verbose" },
                        new LookupValue() { Value = "Debug", DisplayName = "Debug" },
                        new LookupValue() { Value = "Information", DisplayName = "Information" },
                        new LookupValue() { Value = "Warning", DisplayName = "Warning" },
                        new LookupValue() { Value = "Error", DisplayName = "Error" },
                        new LookupValue() { Value = "Fatal", DisplayName = "Fatal" }
                    })
                    .AddDataType(DataType.Lookup)
                    .AddDatabaseValidation(new DatabaseValidation {DataType="Varchar", AllowEmpty=true, AllowNull=true})
                    .SetValueSource(ValueSourcePriority.Service)
                    .SetDefaultValue("Error"),
                new ConfigurationSetting("DBCommandTimeout:USP_UC_PL_PLAYERMERGE_PLAY", "UniMergeService", "DBCommandTimeout")
                    .AssignGroupIndex(5)
                    .AssignTitleIndex(1)
                    .Required()
                    .AddDataType(DataType.Int)
                    .AddDatabaseValidation(new DatabaseValidation {DataType="Integer", AllowEmpty=true, AllowNull=true})
                    .SetValueSource(ValueSourcePriority.Service)
                    .AddValidations(new List<string>{"^[0-9]*$"})
                    .SetDefaultValue("30000"),
            };
            _settingNeededForStartUp = new List<string>()
            {
                EAPIGlobalSettingKeys.RabbitMqHostName,
                EAPIGlobalSettingKeys.RabbitMqHostPort,
                EAPIGlobalSettingKeys.RabbitMqIDSClientId,
                EAPIGlobalSettingKeys.RabbitMqIDSClientSecret,
                EAPIGlobalSettingKeys.RabbitMqUseSsl,
                EAPIGlobalSettingKeys.RabbitMqStartTimeoutInSec,
                EAPIGlobalSettingKeys.RabbitRequestTimeoutInSec,
                EAPIGlobalSettingKeys.AuthIDSAuthority,
                EAPIGlobalSettingKeys.AuthIDSTokenEndpointUrl,
                EAPIGlobalSettingKeys.CacheServerReadHost,
                EAPIGlobalSettingKeys.CacheServerWriteHost,
                EAPIGlobalSettingKeys.CacheReadPort,
                EAPIGlobalSettingKeys.CacheWritePort,
                EAPIGlobalSettingKeys.CachePassword,
                EAPIGlobalSettingKeys.CacheSSLHostName,
                EAPIGlobalSettingKeys.CacheInstanceName,
                LoyaltyStackSettingKeys.CacheDefaultDatabase,
                LoyaltyStackSettingKeys.ExtendedBucketDB
            };
        }
        public List<ConfigurationSetting> SettingsTobeSeeded
        {
            get { return _serviceSettings; }
        }
        public List<string> SettingsNeededForStartUp
        {
            get { return _settingNeededForStartUp; }
        }
        public Dictionary<string, string> RawSettingsTobeSeeded
        {
            get
            {
                Dictionary<string, string> settings = new Dictionary<string, string>();
                foreach (var setting in _serviceSettings)
                {
                    settings.Add(setting.Name, setting.DefaultValue);
                }
                return settings;
            }
        }
    }
}
