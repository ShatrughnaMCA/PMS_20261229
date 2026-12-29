using System.Collections.Generic;
using System.Data;

namespace NST.Noida.ERP.PMS.Common.Caching
{
    public class OrdinalCache
    {
        private Dictionary<string, int> ordinalDictionary = new Dictionary<string, int>();

        public int Get(string colName, IDataReader reader)
        {
            if (ordinalDictionary.ContainsKey(colName))
            {
                return ordinalDictionary[colName];
            }
            var nOrdinal = reader.GetOrdinal(colName);
            ordinalDictionary[colName] = nOrdinal;
            return nOrdinal;
        }
    }
}