namespace XmlJsonAdapterApp.Adapter
{
    public class JsonData
    {
        public string text = "";

        public void LoadJson(string text)
        {
            this.text = text;
        }

        public string GetJsonText()
        {
            return text;
        }
    }
}
