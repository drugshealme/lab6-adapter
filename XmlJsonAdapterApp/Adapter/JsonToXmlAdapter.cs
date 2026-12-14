using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace XmlJsonAdapterApp.Adapter
{
    public class JsonToXmlAdapter : IXmlSource
    {
        private JsonData json;

        public JsonToXmlAdapter(JsonData json)
        {
            this.json = json;
        }

        public string GetXml()
        {
            return Convert(json.GetJsonText());
        }

        private string Convert(string jsonText)
        {
            JsonNode node = JsonNode.Parse(jsonText);
            XElement root;

            JsonObject obj = node as JsonObject;
            if (obj != null && obj.Count == 1 && !(obj.First().Value is JsonArray))
            {
                var first = obj.First();
                root = new XElement(first.Key);
                Fill(root, first.Value);
            }
            else
            {
                root = new XElement("root");
                Fill(root, node);
            }

            return root.ToString();
        }

        private void Fill(XElement element, JsonNode node)
        {
            if (node is JsonObject obj)
            {
                foreach (var pair in obj)
                {
                    if (pair.Key.StartsWith("@"))
                    {
                        element.SetAttributeValue(pair.Key.Substring(1), pair.Value?.ToString());
                    }
                    else if (pair.Key == "#text")
                    {
                        element.Add(new XText(pair.Value?.ToString() ?? ""));
                    }
                    else if (pair.Value is JsonArray arr)
                    {
                        foreach (JsonNode item in arr)
                        {
                            XElement child = new XElement(pair.Key);
                            Fill(child, item);
                            element.Add(child);
                        }
                    }
                    else
                    {
                        XElement child = new XElement(pair.Key);
                        Fill(child, pair.Value);
                        element.Add(child);
                    }
                }
            }
            else if (node is JsonArray array)
            {
                foreach (JsonNode item in array)
                {
                    XElement child = new XElement("item");
                    Fill(child, item);
                    element.Add(child);
                }
            }
            else if (node != null)
            {
                element.Value = node.ToString();
            }
        }
    }
}
