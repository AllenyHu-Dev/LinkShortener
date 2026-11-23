using short_url_ni_allen_220.Modules;
using System;
using System.Data;
using System.Threading.Tasks;

namespace short_url_ni_allen_220.Functions
{
    public class ShortCodeFunction
    {
        private readonly MdlDBObject2 _mdlDbObject;

        public ShortCodeFunction(MdlDBObject2 mdlDbObject)
        {
            _mdlDbObject = mdlDbObject;
        }
        public async Task<string> CreateShortCode(string original_url)
        {
            // Generate a unique short code based on the original URL
            string short_code = Guid.NewGuid().ToString().Substring(0, 8); // Example: Generate a random 8-character code

            string select_query = $"SELECT * FROM shorturls WHERE ShortCode = '{short_code}'";
            DataTable dt_query;

            try
            {
                DataSet ds_query = _mdlDbObject.GetDataSet(select_query);
                dt_query = ds_query.Tables[0];

            }
            catch
            {
                return "Error : Cannot fetch short code information";
            }

            if (dt_query.Rows.Count > 0)
            {
                // If the generated short code already exists, recursively call the function to generate a new one
                return await CreateShortCode(original_url);
            }

            // Here you would typically save the mapping of original_url to short_code in your database
            return short_code;
        }
    }
}