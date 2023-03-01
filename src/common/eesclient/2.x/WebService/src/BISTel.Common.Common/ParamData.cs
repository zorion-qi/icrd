using System.Collections;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace BISTel.Common.Common
{
    public class ParamData
    {
        private Hashtable _hstParam = new Hashtable();

        public byte[] Complete()
        {
            IFormatter formatter = new BinaryFormatter();
            MemoryStream stream = new MemoryStream();
            formatter.Serialize(stream, _hstParam);
            return stream.GetBuffer();
        }

        public Hashtable SetData
        {
            get { return _hstParam; }
            set { _hstParam = value; }
        }

    }
}
