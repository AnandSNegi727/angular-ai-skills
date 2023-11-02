using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Shared.Entities;
using System;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using ILogger = Serilog.ILogger;

namespace OasisLoyalty.UniMergeService.Business.ConfigProvider
{
    /// <summary>
    /// Service Config Provider.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.IServiceConfigProvider" />
    public class ServiceConfigProvider : IServiceConfigProvider
    {
        #region Private variables
        private IUniMergeServiceDAL _uniMergeServiceDal = null;
        private ILogger _logger = null;
		#endregion

		#region Constructor
		/// <summary>
		/// Initializes a new instance of the <see cref="ServiceConfigProvider"/> class.
		/// </summary>
		public ServiceConfigProvider(ILogger logger)
		{
			_uniMergeServiceDal = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = logger.ForContext<ServiceConfigProvider>();

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceConfigProvider"/> class.
        /// </summary>
        /// <param name="uniMergeServiceDal">The uni merge service dal.</param>
        /// <param name="logger">The logger.</param>
        public ServiceConfigProvider(IUniMergeServiceDAL uniMergeServiceDal, ILogger logger)
        {
            _uniMergeServiceDal = uniMergeServiceDal;
            _logger = logger.ForContext<ServiceConfigProvider>();
        }
        #endregion

        #region Methods
        /// <summary>
        /// Gets the service configuration.
        /// </summary>
        /// <param name="serviceName">Name of the service.</param>
        /// <returns></returns>
        public ServiceConfig GetServiceConfig(string serviceName)
        {
            ServiceConfig serviceConfig = new ServiceConfig();
            try
            {
                serviceConfig = _uniMergeServiceDal.GetServiceConfigValues(serviceName);
            }
            catch(Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            return serviceConfig;
        }
        #endregion
    }
}
