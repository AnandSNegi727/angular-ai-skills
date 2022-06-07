using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using Entity;
using ATI.Loyalty.WebApp.Business;

namespace BUSINESS.Manager
{
	public class EnrollmentManager
	{
		#region Property Declaration

		/// <summary>
		/// The enroll player dal
		/// </summary>
		private EnrollPlayerDAL _enrollPlayerDAL;

		/// <summary>
		/// Gets or sets the enroll player dal.
		/// </summary>
		/// <value>
		/// The enroll player dal.
		/// </value>
		public EnrollPlayerDAL EnrollPlayerDAL
		{
			get { return _enrollPlayerDAL == null ? new EnrollPlayerDAL() : _enrollPlayerDAL; }
			set { _enrollPlayerDAL = value; }
		}

		#endregion Property Declaration

		#region Method Declaration

		/// <summary>
		/// Adds the player dominant property.
		/// </summary>
		/// <param name="playerID">The player identifier.</param>
		/// <param name="propertyID">The property identifier.</param>
		/// <param name="createdBy">The created by.</param>
		/// <param name="createdDate">The created date.</param>
		/// <param name="updatedBy">The updated by.</param>
		/// <param name="updatedDate">The updated date.</param>
		/// <returns></returns>
		public long AddPlayerDominantProperty(long playerID, long propertyID, string createdBy, DateTime createdDate, string updatedBy, DateTime updatedDate)
		{
			long domPropertyIdentity = 0;
			domPropertyIdentity = EnrollPlayerDAL.AddPlayerDominantProperty(playerID, propertyID, createdBy, createdDate, updatedBy, updatedDate);
			return domPropertyIdentity;
		}

		#endregion Method Declaration

		private DataSet dsEnrollment = new DataSet();

		public DataSet GetDuplicateAccount(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string address, string typeId, string identificationId)
		{
			dsEnrollment = EnrollmentDAL.GetDuplicateAccount(firstName, lastName, birthDate, gender, city, state, address,typeId,identificationId);
			return dsEnrollment;
		}
	}
}