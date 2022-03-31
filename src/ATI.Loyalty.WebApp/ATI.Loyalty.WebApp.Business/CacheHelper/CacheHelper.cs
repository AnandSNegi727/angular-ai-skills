using CacheManager;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS
{
	public static class CacheHelper
	{
		private static ICacheManager _cacheManager;

		internal static ICacheManager CacheManager
		{
			get
			{
				if (_cacheManager != null)
				{
					return _cacheManager;
				}
				MemoryCacheOptions cacheOptions = new MemoryCacheOptions();
				IOptions<MemoryCacheOptions> entryOption = new OptionsWrapper<MemoryCacheOptions>(cacheOptions);

				MemoryCache _memoryCache = new MemoryCache(entryOption);
				_cacheManager = new CacheManager.CacheManager(_memoryCache, LoggingManagerSerilog.Log);
				return _cacheManager;
			}
			private set { _cacheManager = value; }
		}
	}
}