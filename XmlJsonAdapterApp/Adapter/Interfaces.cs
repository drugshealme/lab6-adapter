namespace XmlJsonAdapterApp.Adapter
{
    public interface IJsonSource
    {
        string GetJson();
    }

    public interface IXmlSource
    {
        string GetXml();
    }
}
