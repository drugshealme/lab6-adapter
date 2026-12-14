using XmlJsonAdapterApp.Adapter;

namespace XmlJsonAdapterApp
{
    public class MainForm : Form
    {
        TextBox txtXml = new TextBox();
        TextBox txtJson = new TextBox();
        Button btnToJson = new Button();
        Button btnToXml = new Button();
        Button btnExample = new Button();
        Button btnClear = new Button();
        Button btnOpenXml = new Button();
        Button btnSaveXml = new Button();
        Button btnOpenJson = new Button();
        Button btnSaveJson = new Button();
        Label lblStatus = new Label();

        DataExchange exchange = new DataExchange();

        public MainForm()
        {
            Text = "Адаптер XML <-> JSON";
            ClientSize = new Size(1000, 600);
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;

            AddLabel("XML", 20, 15);
            SetupTextBox(txtXml, 20, 40);
            SetupButton(btnOpenXml, "Відкрити XML...", 20, 510, 195);
            SetupButton(btnSaveXml, "Зберегти XML...", 225, 510, 195);
            btnOpenXml.Click += (s, e) => OpenFile(txtXml, "XML файли|*.xml|Усі файли|*.*");
            btnSaveXml.Click += (s, e) => SaveFile(txtXml, "XML файли|*.xml", "data.xml");

            SetupButton(btnToJson, "XML  →  JSON", 440, 180, 120);
            SetupButton(btnToXml, "XML  ←  JSON", 440, 230, 120);
            SetupButton(btnExample, "Приклад", 440, 310, 120);
            SetupButton(btnClear, "Очистити", 440, 355, 120);
            btnToJson.Click += BtnToJson_Click;
            btnToXml.Click += BtnToXml_Click;
            btnExample.Click += BtnExample_Click;
            btnClear.Click += (s, e) => { txtXml.Clear(); txtJson.Clear(); lblStatus.Text = ""; };

            AddLabel("JSON", 580, 15);
            SetupTextBox(txtJson, 580, 40);
            SetupButton(btnOpenJson, "Відкрити JSON...", 580, 510, 195);
            SetupButton(btnSaveJson, "Зберегти JSON...", 785, 510, 195);
            btnOpenJson.Click += (s, e) => OpenFile(txtJson, "JSON файли|*.json|Усі файли|*.*");
            btnSaveJson.Click += (s, e) => SaveFile(txtJson, "JSON файли|*.json", "data.json");

            lblStatus.SetBounds(20, 560, 960, 30);
            Controls.Add(lblStatus);

            BtnExample_Click(null, null);
        }

        void AddLabel(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            l.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Controls.Add(l);
        }

        void SetupTextBox(TextBox t, int x, int y)
        {
            t.SetBounds(x, y, 400, 460);
            t.Multiline = true;
            t.ScrollBars = ScrollBars.Both;
            t.WordWrap = false;
            t.Font = new Font("Consolas", 10);
            Controls.Add(t);
        }

        void SetupButton(Button b, string text, int x, int y, int w)
        {
            b.Text = text;
            b.SetBounds(x, y, w, 36);
            Controls.Add(b);
        }

        void BtnToJson_Click(object sender, EventArgs e)
        {
            try
            {
                XmlData xml = new XmlData();
                xml.LoadXml(txtXml.Text);

                IJsonSource source = new XmlToJsonAdapter(xml);
                txtJson.Text = exchange.ReadJson(source);

                lblStatus.Text = "Готово: XmlData → XmlToJsonAdapter → IJsonSource.GetJson()";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка в XML: " + ex.Message);
            }
        }

        void BtnToXml_Click(object sender, EventArgs e)
        {
            try
            {
                JsonData json = new JsonData();
                json.LoadJson(txtJson.Text);

                IXmlSource source = new JsonToXmlAdapter(json);
                txtXml.Text = exchange.ReadXml(source);

                lblStatus.Text = "Готово: JsonData → JsonToXmlAdapter → IXmlSource.GetXml()";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка в JSON: " + ex.Message);
            }
        }

        void BtnExample_Click(object sender, EventArgs e)
        {
            txtXml.Text =
                "<group name=\"ПЗ-21\">" + Environment.NewLine +
                "  <student>" + Environment.NewLine +
                "    <name>Матвій</name>" + Environment.NewLine +
                "    <age>19</age>" + Environment.NewLine +
                "  </student>" + Environment.NewLine +
                "  <student>" + Environment.NewLine +
                "    <name>Олена</name>" + Environment.NewLine +
                "    <age>18</age>" + Environment.NewLine +
                "  </student>" + Environment.NewLine +
                "</group>";
            txtJson.Clear();
            lblStatus.Text = "Натисніть «XML → JSON», потім можна змінити JSON і натиснути «XML ← JSON».";
        }

        void OpenFile(TextBox target, string filter)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = filter;
            if (dlg.ShowDialog() == DialogResult.OK)
                target.Text = File.ReadAllText(dlg.FileName);
        }

        void SaveFile(TextBox source, string filter, string defaultName)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = filter;
            dlg.FileName = defaultName;
            if (dlg.ShowDialog() == DialogResult.OK)
                File.WriteAllText(dlg.FileName, source.Text);
        }
    }
}
