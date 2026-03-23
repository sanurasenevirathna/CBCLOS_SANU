using System.Data.Common;
using System.Data;
using System.DirectoryServices;
using System.Globalization;
using System.Web;
using System.Data.Odbc;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Authentication.Models;
using CBCFLOS_Backend.Brokers.Loggings;

namespace CBCFLOS_Backend.Services.Foundations.Login
{
    public class LoginValidationService : ILoginValidationService
    {
        private readonly ILoggingBroker _LogginBroker;
        private readonly IConfiguration _configuration;
        public LoginValidationService(ILoggingBroker loggingBroker, IConfiguration configuration)
        {
            _LogginBroker = loggingBroker;
            _configuration = configuration;
        }
        public async Task<bool> AuthenticateUserAD(string username, string password)
        {
            try
            {
                DirectoryEntry de = new DirectoryEntry(_configuration["ADPath"], username, password, AuthenticationTypes.Secure);
                DirectorySearcher ds = new DirectorySearcher(de);
                ds.FindOne();

                return true;
            }
            catch (Exception ex)
            {
                return false;

                throw;
            }
        }


        public async Task<UserDetailsModal> GetUserDetails(string username)
        {
            UserDetailsModal userDetailsModal = new UserDetailsModal();
            try
            {
                string strCode = string.Empty;

                strCode = GetUserCode(username);

                using (OdbcConnection connection = new OdbcConnection(_configuration.GetConnectionString("AS400Connection")))
                {
                    await connection.OpenAsync();
                    string strHRDB = _configuration["HRDB"];


                    string query = " SELECT A.SD01NIN, B.SD02BRN, C.SA04BLN, B.SD02DSG, B.SD02SLG, A.SD01ECD, D.SA02DLN " +
                                   " FROM " + strHRDB + ".SDP001 A, " +
                                   "" + strHRDB + ".SDP002 B, " +
                                   "" + strHRDB + ".SAP004 C, " +
                                   "" + strHRDB + ".SAP002 D " +
                                   " WHERE A.SD01ECD = '" + strCode + "' " +
                                   " AND B.SD02CCD = 'SFL' " +
                                   " AND B.SD02ECD = A.SD01ECD " +
                                   " AND B.SD02BRN = C.SA04BCD " +
                                   " AND C.SA04CCD = 'SFL' " +
                                   " AND C.SA04ACT IN ('A', 'N') " +
                                   " AND D.SA02CCD = 'CB'" +
                                   " AND D.SA02CTP = 'DSGC'" +
                                   " AND D.SA02SCD = B.SD02DSG";


                    using (OdbcCommand command = new OdbcCommand(query, connection))
                    {
                        using (OdbcDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                userDetailsModal.UserName = username;
                                userDetailsModal.BranchCode = reader.GetString(1).Trim();
                                userDetailsModal.Branch = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(2).Trim().ToLower()));
                                userDetailsModal.SalaryGrade = reader.GetString(4).Trim();
                                userDetailsModal.DesigCode = reader.GetString(3).Trim();
                                userDetailsModal.UserCode = strCode;
                                userDetailsModal.ShortName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(0).Trim().ToLower()));
                                userDetailsModal.Designation = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(6).Trim().ToLower()));
                                //userDetailsModal.DepatmentCode = reader.GetString(1).Trim();
                                //userDetailsModal.DepatmentName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(11).Trim().ToLower()));
                                //userDetailsModal.IsDepartmentUser = reader.GetString(4).Trim() == "N" ? true : false;
                                //userDetailsModal.DepartmentesigCode = reader.GetString(11).Trim();
                                //userDetailsModal.BranchOrDpt = reader.GetString(4).Trim();
                                //userDetailsModal.ShortName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(0).Trim().ToLower()));
                                //userDetailsModal.SalaryGradeName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(12).Trim().ToLower()));
                                //userDetailsModal.UserCode = strCode;
                                //userDetailsModal.ProfileImg = strProfileImg + strCode + ".jpg";
                                //userDetailsModal.Gender = reader.GetString(16).Trim() == "M" ? true : false;
                                //userDetailsModal.RegionCode = reader.GetString(17).Trim();
                                //userDetailsModal.ReportingOffCode = reader.GetString(20).Trim();
                                //userDetailsModal.ReportingOffName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(HttpUtility.HtmlDecode(reader.GetString(21).Trim().ToLower()));
                                //userDetailsModal.SalaryGradeDes = reader.GetString(14).Trim();
                                //userDetailsModal.EmpType = reader.GetString(3).Trim();
                                //userDetailsModal.EmpAccountNo = reader.GetString(24).Trim();

                                //object BrnCostCentervalue = reader.GetValue(22);
                                //if (BrnCostCentervalue != DBNull.Value)
                                //{
                                //    userDetailsModal.BrnCostCenter = BrnCostCentervalue.ToString().Trim();
                                //}
                                //else
                                //{
                                //    userDetailsModal.BrnCostCenter = "";
                                //}
                                //object DepCostCentervalue = reader.GetValue(23);
                                //if (DepCostCentervalue != DBNull.Value)
                                //{
                                //    userDetailsModal.DepCostCenter = DepCostCentervalue.ToString().Trim();
                                //}
                                //else
                                //{
                                //    userDetailsModal.DepCostCenter = "";
                                //}

                            }

                            return userDetailsModal;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GetUserCode(string sUserNameT)
        {
            // string strcode=String.Empty;

            string strCode = sUserNameT;  // <<Loging User ID>>
            if (sUserNameT.Substring(0, 2).ToUpper() == "SF" || sUserNameT.Substring(0, 2).ToUpper() == "CF")
            {
                strCode = sUserNameT.Substring(2);
            }
            else
            {
                strCode = sUserNameT.Trim();
            }

            //if (sUserNameT.Substring(0, 3).ToUpper() == "LK0")
            //{
            //    strCode = sUserNameT.Substring(2);
            //}
            //else if (sUserNameT.Substring(0, 4).ToUpper() == "LKI0")
            //{
            //    strCode = "IN" + sUserNameT.Trim().Substring(4, 4);
            //}
            //else if (sUserNameT.Trim().Substring(0, 3).ToUpper() == "LKI")
            //{
            //    strCode = "IN" + sUserNameT.Trim().Substring(3, 4);
            //}
            ////Start - Add BT Login Ad on 09/02/2023 Waruni
            //else if (sUserNameT.Substring(0, 3).ToUpper() == "LK1")
            //{
            //    strCode = "BT" + sUserNameT.Substring(2);
            //}
            ////End - Add BT Login Ad on 09/02/2023 Waruni
            //else if (sUserNameT.Substring(0, 2).ToUpper() == "LK")
            //{
            //    strCode = sUserNameT.Substring(2);
            //}
            //else if (sUserNameT.Substring(0, 2).ToUpper() == "OS")
            //{
            //    strCode = "0" + sUserNameT.Substring(3);
            //}
            //else
            //{
            //    strCode = sUserNameT.Trim();
            //}


            return strCode;
        }
    }
}
