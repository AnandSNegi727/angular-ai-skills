using ATI.Loyalty.Common.Authentication.Interfaces;
using ATI.Loyalty.Common.Shared;
using Novell.Directory.Ldap;
using System.Globalization;
using ILogger = Serilog.ILogger;

namespace ATI.Loyalty.UniMergeService.Business
{
    /// <summary>
    /// Active Directory Helper class for fetching user details on Windows or linux systems 
    /// </summary>
    public class ADHelper
    {
        #region Constants

        public const string Title = "title";
        public const string Company = "company";
        public const string GivenName = "givenName";
        public const string Sn = "sn";
        public const string Department = "department";
        public const string UserAccountControl = "userAccountControl";
        public const string IsAccountLock = "IsAccountLocked";
        public const string WhenCreated = "whenCreated";
        public const string PwdLastSet = "pwdLastSet";
        public const string LockoutTime = "lockoutTime";
        public const string MemberOf = "memberOf";

        #endregion
        
        public ILogger _logger { get; set; }

        public ADHelper(ILogger logger)
        {
            _logger = logger.ForContext<ADHelper>();
        }        

        public void ProcessDirectorySearch(UserLoginDataStore user, IADSHelper adsHelper)
        {
            _logger.Information("Starting ProcessDirectorySearch()");
            int ldapPort = 3268;
            String ldapHost = adsHelper.DirectoryPath.Replace(@"LDAP://", string.Empty);
            int index = ldapHost.IndexOf('/');
            ldapHost = ldapHost.Remove(index, ldapHost.Length - index);
            String loginDN = $"{adsHelper.UserName}@{adsHelper.DomainName}";
            String password1 = adsHelper.Password;
            LdapConnection ldapConnection = new LdapConnection();

            LdapUrl ldapUrl = new LdapUrl(adsHelper.DirectoryPath);

            string baseDistinguishedName = ldapUrl.GetDn();

            LdapSearchConstraints cons = ldapConnection.SearchConstraints;
            cons.ReferralFollowing = true;
            ldapConnection.Constraints = cons;

            try
            {
                // connect to the server
                ldapConnection.Connect(ldapHost, ldapPort);

                ldapConnection.Bind(loginDN, password1);

                if (ldapConnection.Bound)
                {
                    //Required attributes
                    string[] attr = { Title, Company, GivenName, Sn, Department, UserAccountControl, IsAccountLock, WhenCreated, PwdLastSet, LockoutTime, MemberOf };

                    _logger.Information($"User {user} authenticated");

                    string filter = "(sAMAccountName=" + FilterOutDomain(user.UserName) + ")";

                    ILdapSearchResults ldapSearchResult = ldapConnection.Search(baseDistinguishedName,
                             LdapConnection.ScopeSub,
                             filter,
                             attr,
                             false);

                    while (ldapSearchResult.HasMore())
                    {
                        LdapEntry nextEntry = null;
                        try
                        {
                            nextEntry = ldapSearchResult.Next();
                        }
                        catch (LdapException e)
                        {
                            _logger.Error("LDAP exception occurred: " + e.LdapErrorMessage);
                            // Exception is thrown, go for next entry
                            continue;
                        }
                        _logger.Debug($"Distinguished name of entry {nextEntry.Dn}");

                        LdapAttributeSet attributeSet = nextEntry.GetAttributeSet();
                        System.Collections.IEnumerator ienum = attributeSet.GetEnumerator();
                        while (ienum.MoveNext())
                        {
                            LdapAttribute attribute = (LdapAttribute)ienum.Current;
                            string attributeName = attribute.Name;

                            _logger.Debug($"Attribute Name and value are {attribute.Name} and {attribute.StringValue}");

                            switch (attributeName)
                            {
                                case Title:
                                    user.Title = GetTitle(attribute);
                                    break;
                                case Company:
                                    user.Company = GetCompany(attribute);
                                    break;
                                case GivenName:
                                    user.FirstName = GetFirstName(attribute);
                                    break;
                                case Sn:
                                    user.LastName = GetLastName(attribute);
                                    break;
                                case Department:
                                    user.Department = GetDepartment(attribute);
                                    break;
                                case UserAccountControl:
                                    user.AccountDisabled = IsAccountDisabled(attribute);
                                    break;
                                case IsAccountLock:
                                    user.AccountLocked = IsAccountLocked(attribute);
                                    break;
                                case WhenCreated:
                                    user.AccountCreated = GetWhenAccountCreated(attribute);
                                    break;
                                case PwdLastSet:
                                    user.PasswordLastSet = GetPwdLastSet(attribute);
                                    break;
                                case LockoutTime:
                                    user.LockoutTime = GetLockoutTime(attribute);
                                    break;
                                case MemberOf:
                                    user.UserGroups = GetUserGroup(attribute);
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    user.LastLogOn = null;
                }
                else
                {
                    _logger.Information($"User {user} not authenticated");
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Exception occurred: {ex}");
            }

            _logger.Information("Finish ProcessDirectorySearch()");
        }

        #region Private Methods

        internal static string GetTitle(LdapAttribute ldapAttribute)
        {
            string result = string.Empty;
            if (ldapAttribute.Name.Contains(Title, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToString(ldapAttribute.StringValue)!.Trim();
            }
            return result;
        }

        internal static string GetCompany(LdapAttribute attribute)
        {
            string result = string.Empty;
            if (attribute.Name.Contains(Company, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToString(attribute.StringValue)!.Trim();
            }

            return result;
        }

        internal static string GetDepartment(LdapAttribute attribute)
        {
            string result = string.Empty;
            if (attribute.Name.Contains(Department, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToString(attribute.StringValue)!.Trim();
            }

            return result;
        }

        internal static string GetFirstName(LdapAttribute attribute)
        {
            string result = string.Empty;
            if (attribute.Name.Contains(GivenName, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToString(attribute.StringValue)!.Trim();
            }

            return result;
        }

        internal static string GetLastName(LdapAttribute attribute)
        {
            string result = string.Empty;
            if (attribute.Name.Contains(Sn, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToString(attribute.StringValue)!.Trim();
            }

            return result;
        }

        internal static DateTime? GetLockoutTime(LdapAttribute attribute)
        {
            DateTime? result = null;
            if (attribute.Name.Contains(LockoutTime, StringComparison.InvariantCultureIgnoreCase))
            {
                return DateTime.FromFileTime(Convert.ToInt64(attribute.StringValue));
            }

            return result;
        }

        internal static DateTime? GetPwdLastSet(LdapAttribute attribute)
        {
            DateTime? result = null;
            if (attribute.Name.Contains(PwdLastSet, StringComparison.InvariantCultureIgnoreCase))
            {
                return DateTime.FromFileTime(Convert.ToInt64(attribute.StringValue));
            }

            return result;
        }

        internal static List<string> GetUserGroup(LdapAttribute attribute)
        {
            List<string> list = new List<string>();
            int count = attribute.StringValueArray.Count();
            for (int i = 0; i < count; i++)
            {
                string text = (string)attribute.StringValueArray[i];
                int num = text.IndexOf("=", 1);
                int num2 = text.IndexOf(",", 1);
                if (-1 == num)
                {
                    return null;
                }

                string item = text.Substring(num + 1, num2 - num - 1);
                list.Add(item);
            }

            return list;
        }

        internal static DateTime? GetWhenAccountCreated(LdapAttribute attribute)
        {
            DateTime? result = null;
            if (attribute.Name.Contains(WhenCreated, StringComparison.InvariantCultureIgnoreCase))
            {
                CultureInfo provider = CultureInfo.InvariantCulture;
                string format = "yyyyMMddHHmmss.f'Z'";
                result = DateTime.ParseExact(attribute.StringValue, format, provider);
            }

            return result;
        }

        internal static bool IsAccountDisabled(LdapAttribute attribute)
        {
            bool result = false;
            if (attribute.Name.Contains(UserAccountControl, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToBoolean(Convert.ToInt32(attribute.StringValue) & 2);
            }

            return result;
        }

        internal static bool IsAccountLocked(LdapAttribute attribute)
        {
            bool result = false;
            if (attribute.Name.Contains(IsAccountLock, StringComparison.InvariantCultureIgnoreCase))
            {
                result = Convert.ToBoolean(Convert.ToInt32(attribute.StringValue) & 2);
            }

            return result;
        }

        /// <summary>
        /// Filters the out domain.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        private string FilterOutDomain(string userName)
        {
            if (userName.IndexOf(@"\") > 0)
            {
                int startIndex = 0;
                int length = 0;
                startIndex = userName.IndexOf(@"\") + 1;
                length = userName.Length - startIndex;
                return userName.Substring(startIndex, length);
            }
            return userName;
        }

        #endregion                
    }
}
