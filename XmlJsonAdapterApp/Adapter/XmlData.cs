namespace XmlJsonAdapterApp.Adapter
{
    public class XmlData
    {
        public string text = "";

        public void LoadXml(string text)
        {
            this.text = text;
        }

        public string GetXmlText()
        {
            return text;
        }
    }
}
