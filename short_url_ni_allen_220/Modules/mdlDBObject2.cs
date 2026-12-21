using MySql.Data.MySqlClient;
using System;
using System.Data;
using static short_url_ni_allen_220.Modules.mdlVarConst;

namespace short_url_ni_allen_220.Modules
{
    public class MdlDBObject2
    {
        private MySqlConnection myConnection = new MySqlConnection();
        private bool Connect()
        {
            string _connectionstring = connection_string;
            try
            {
                myConnection.ConnectionString = _connectionstring.Trim();
                myConnection.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                switch (ex.Number)
                {
                    case 0:
                        // Console.WriteLine("Cannot connect to server. Contact administrator.");
                        break;
                    case 1045:
                        // Console.WriteLine("Invalid username/password, please try again.");
                        break;
                    default:
                        // Console.WriteLine(ex.Message + "\nContact administrator.");
                        break;
                }
                return false;
            }
        }

        public bool ExecQry(string strQuery)
        {
            MySqlCommand myCommand = new MySqlCommand();
            if (!Connect())
            {
                return false;
            }
            try
            {
                myCommand = new MySqlCommand(strQuery, myConnection);
                myCommand.ExecuteNonQuery();
                return true;
            }
            catch (MySqlException ex)
            {
                // Console.WriteLine(ex.Message + "\nContact administrator.");
                return false;
            }
            finally
            {
                myCommand = null;
                myConnection.Close();
            }
        }

        //public bool Execute(string strQuery)
        //{
        //    MySqlCommand dbconnect = new MySqlCommand();
        //    dbconnect.Connection = myConnection;
        //    try
        //    {
        //        myConnection.Open();
        //        dbconnect.CommandText = strQuery;
        //        dbconnect.CommandType = CommandType.Text;
        //        dbconnect.ExecuteNonQuery();
        //        myConnection.Close();
        //        dbconnect = null;
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        string errmsg = "";
        //        errmsg = ex.Message;
        //        myConnection.Close();
        //        return false;
        //    }
        //}

        public bool Execute(string strQuery)
        {
            if (!Connect())
            {
                return false;
            }

            MySqlCommand dbconnect = new MySqlCommand();
            dbconnect.Connection = myConnection;

            try
            {
                dbconnect.CommandText = strQuery;
                dbconnect.CommandType = CommandType.Text;
                dbconnect.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                string errmsg = ex.Message;
                return false;
            }
            finally
            {
                if (myConnection.State == ConnectionState.Open)
                {
                    myConnection.Close();
                }
                dbconnect = null;
            }
        }

        public MySqlTransaction BeginTransaction()
        {
            if (myConnection.State == ConnectionState.Closed)
            {
                myConnection.Open();
            }

            return myConnection.BeginTransaction();
        }

        public void CommitTransaction(MySqlTransaction transaction)
        {
            if (transaction != null)
            {
                transaction.Commit();
                myConnection.Close();
            }
        }

        public void RollbackTransaction(MySqlTransaction transaction)
        {
            if (transaction != null)
            {
                transaction.Rollback();
                myConnection.Close();
            }
        }

        public bool ExecuteTransaction(string strQuery, MySqlTransaction transaction)
        {
            MySqlCommand dbconnect = new MySqlCommand();
            dbconnect.Connection = myConnection;
            try
            {
                dbconnect.Transaction = transaction;

                dbconnect.CommandText = strQuery;
                dbconnect.CommandType = CommandType.Text;
                dbconnect.ExecuteNonQuery();

                dbconnect.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                dbconnect.Dispose();
                return false;
            }
        }

        public DataSet GetDataSetTransaction(string strQuery, MySqlTransaction transaction)
        {
            try
            {
                MySqlDataAdapter myDataAdapter = new MySqlDataAdapter(strQuery, myConnection);
                DataSet myDataSet = new DataSet();
                myDataAdapter.Fill(myDataSet);
                myDataAdapter.Dispose();
                return myDataSet;
            }
            catch (MySqlException ex)
            {
                return null;
            }
        }

        public DataSet GetDataSet(string strQuery)
        {
            if (!Connect()) return null;
            try
            {
                MySqlDataAdapter myDataAdapter = new MySqlDataAdapter(strQuery, myConnection);
                DataSet myDataSet = new DataSet();
                myDataAdapter.Fill(myDataSet);
                myDataAdapter.Dispose();
                return myDataSet;
            }
            catch (MySqlException ex)
            {
                return null;
            }
            finally
            {
                myConnection.Close();
            }
        }

        public string GetQryRslt(string strQuery, string DfltVal = "", string strFormat = "", int intCharCase = 0, int intType = 0)
        {
            DataSet myDataSet = new DataSet();
            string GetQryRslt = "";
            myDataSet = GetDataSet(strQuery);
            if (myDataSet == null) return GetQryRslt;
            if (myDataSet.Tables[0].Rows.Count == 0) return GetQryRslt;
            GetQryRslt = CnvtNull(myDataSet.Tables[0].Rows[0][0].ToString(), DfltVal, strFormat, intCharCase, intType);
            myDataSet = null;
            return GetQryRslt;
        }

        public string GetSingleRset(string strQuery, string strDelimiter)
        {
            DataSet myDataSet = new DataSet();
            int intCtr;
            string strTemp = "";
            myDataSet = GetDataSet(strQuery);
            if (myDataSet != null)
            {
                if (myDataSet.Tables[0].Rows.Count > 0)
                {
                    if (myDataSet.Tables[0].Columns.Count > 0)
                    {
                        for (intCtr = 0; intCtr < myDataSet.Tables[0].Columns.Count; intCtr++)
                        {
                            strTemp += CnvtNull(myDataSet.Tables[0].Rows[0][intCtr].ToString());
                            strTemp += intCtr < myDataSet.Tables[0].Columns.Count - 1 ? strDelimiter : "";
                        }
                    }
                }
            }
            myDataSet = null;
            return strTemp;
        }

        public string SvrDate(string strFormat = "")
        {
            if (string.IsNullOrWhiteSpace(strFormat)) strFormat = "MM-dd-yyyy";
            return DateTime.Now.ToString(strFormat);
        }

        public string SvrTime(string strFormat = "")
        {
            if (string.IsNullOrWhiteSpace(strFormat)) strFormat = "HH:mm:ss";
            return DateTime.Now.ToString(strFormat);
        }

        public string SvrDTime()
        {
            return SvrDate("yyyy-MM-dd") + ":" + SvrTime("HH:mm:ss");
        }

        private string CnvtNull(string value, string DfltVal = "", string strFormat = "", int intCharCase = 0, int intType = 0)
        {
            // Implement your conversion logic here. Placeholder for the actual implementation.
            return string.IsNullOrEmpty(value) ? DfltVal : value;
        }
    }

}
