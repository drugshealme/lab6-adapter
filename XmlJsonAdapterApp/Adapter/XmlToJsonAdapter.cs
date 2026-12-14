using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace XmlJsonAdapterApp.Adapter
{
    public class XmlToJsonAdapter : IJsonSource
    {
        private XmlData xml;

        public XmlToJsonAdapter(XmlData xml)
        {
            this.xml = xml;
        }

        public string GetJson()
        {
            return Convert(xml.GetXmlText());
        }

        private string Convert(string xmlText)
        {
            XDocument doc = XDocument.Parse(xmlText);

            JsonObject result = new JsonObject();
            result[doc.Root.Name.LocalName] = ElementToJson(doc.Root);

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
            return result.ToJsonString(options);
        }

        private JsonNode ElementToJson(XElement e)
        {
            if (!e.HasElements && !e.HasAttributes)
                return JsonValue.Create(e.Value);

            JsonObject obj = new JsonObject();

            foreach (XAttribute a in e.Attributes())
                obj["@" + a.Name.LocalName] = a.Value;

            foreach (var group in e.Elements().GroupBy(x => x.Name.LocalName))
            {
                if (group.Count() > 1)
                {
                    JsonArray arr = new JsonArray();
                    foreach (XElement child in group)
                        arr.Add(ElementToJson(child));
                    obj[group.Key] = arr;
                }
                else
                {
                    obj[group.Key] = ElementToJson(group.First());
                }
            }

            if (!e.HasElements && e.Value != "")
                obj["#text"] = e.Value;

            return obj;
        }
    }
}
