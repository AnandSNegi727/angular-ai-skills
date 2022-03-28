using Ati.Buckets.Models.BO.BucketStore;
using System.Collections.Generic;

namespace BUSINESS.DAL.Interface
{
	public interface ISystemSettingsDal
	{
		IList<SystemSettings> GetSystemSettings(string key = null);
	}
}