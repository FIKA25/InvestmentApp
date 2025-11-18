using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrentValue
{
    public enum TransType
    {
        Buy = 1, Sell = -1
    }

    public class TransTypeClass
    {
        public TransType parseType(string input)
        {
            var trcType = (TransType)Enum.Parse(typeof(TransType), input);
            return trcType;
        }
    }


}
