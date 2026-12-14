namespace XmlJsonAdapterApp.Adapter
{
    public class DataExchange
    {
        public string ReadJson(IJsonSource src)
        {
            return src.GetJson();
        }

        public string ReadXml(IXmlSource src)
        {
            return src.GetXml();
        }
    }
}
