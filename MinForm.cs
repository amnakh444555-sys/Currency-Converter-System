using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Web.Script.Serialization;
namespace CurrencyConverter
{
    public partial class MinForm : Form
    {
        private Dictionary<string, decimal> exchangeRates =
    new Dictionary<string, decimal>()
{
    {"USD", 1m},
    {"ILS", 3.2839m},
    {"JOD", 0.709m},
    {"EGP", 47.50m},
    {"SAR", 3.75m},
    {"AED", 3.6725m},
    {"KWD", 0.307m},
    {"QAR", 3.64m},
    {"BHD", 0.376m},
    {"OMR", 0.385m},
    {"TRY", 42.50m}
};
        private SortedList<DateTime, Dictionary<string, decimal>> ratesArchive =
    new SortedList<DateTime, Dictionary<string, decimal>>();
        public MinForm()
        {
            InitializeComponent();
            LoadSavedRates();
            pnlConverter.Visible = false;
            pnlRates.Visible = false;
            pnlFavorites.Visible = false;
            pnlHistor.Visible = false;

            lblTitle.Visible = true;
            lblWelcome.Visible = true;
        }


        private void LoadSavedRates()

        {
            string saveFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "CurrencyConverter",
                "Rates");

            if (!Directory.Exists(saveFolder))
                return;

            string[] files = Directory.GetFiles(saveFolder, "*.json");

            ratesArchive.Clear();

            foreach (string file in files)
            {
                try
                {
                    ReadRatesJson(file);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "تعذر تحميل الملف: " +
                        Path.GetFileName(file) +
                        "\n" + ex.Message);
                }
            }

            if (ratesArchive.Count == 0)
                return;

            DateTime latestDate =
                ratesArchive.Keys[ratesArchive.Count - 1];

            exchangeRates = new Dictionary<string, decimal>(
                ratesArchive[latestDate]);

            cmbHistoryCurrency.Items.Clear();

            foreach (string currency in exchangeRates.Keys)
            {
                if (currency != "USD")
                    cmbHistoryCurrency.Items.Add(currency);
            }

            dgvRates.Rows.Clear();

            foreach (KeyValuePair<string, decimal> item in exchangeRates)
            {
                dgvRates.Rows.Add(
                    item.Key,
                    item.Key,
                    item.Value.ToString("0.0000"));
            }

            lblRatesDate.Text =
                "تاريخ الأسعار: " + latestDate.ToString("dd-MM-yyyy");

            lblCurrencyCount.Text =
                "عدد العملات: " + exchangeRates.Count;
        }
        private void pnlsidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            pnlConverter.Visible = false;
            pnlRates.Visible = false;
            pnlFavorites.Visible = false;
            pnlHistor.Visible = false;

            lblTitle.Visible = true;
            lblWelcome.Visible = true;
        }

        private void MinForm_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbToCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount) || amount < 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح");
                return;
            }

            if (cmbFromCurrency.SelectedItem == null ||
                cmbToCurrency.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملتين");
                return;
            }

            string fromCurrency = cmbFromCurrency.Text;
            string toCurrency = cmbToCurrency.Text;

            if (fromCurrency == toCurrency)
            {
                txtResult.Text = amount.ToString("0.0000");
                return;
            }

            if (!exchangeRates.ContainsKey(fromCurrency) ||
    !exchangeRates.ContainsKey(toCurrency))
            {
                MessageBox.Show("سعر العملة غير متوفر");
                return;
            }

            decimal fromRate = exchangeRates[fromCurrency];
            decimal toRate = exchangeRates[toCurrency];

            decimal result = amount * (toRate / fromRate);

            txtResult.Text = result.ToString("0.0000");
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            string fromCurrency = cmbFromCurrency.Text;
            string toCurrency = cmbToCurrency.Text;

            cmbFromCurrency.Text = toCurrency;
            cmbToCurrency.Text = fromCurrency;
        }

        private void lblRatesDate_Click(object sender, EventArgs e)
        {

        }

        private void btnImportRates_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Title = "اختاري ملفات أسعار العملات";
            ofd.Filter = "JSON Files (.json)|.json";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                int imported = 0;

                foreach (string file in ofd.FileNames)
                {
                    try
                    
                        
                        {
                            ReadRatesJson(file);

                            string saveFolder = Path.Combine(
                                Environment.GetFolderPath(
                                    Environment.SpecialFolder.LocalApplicationData),
                                "CurrencyConverter",
                                "Rates");

                            Directory.CreateDirectory(saveFolder);

                            string savePath = Path.Combine(
                                saveFolder,
                                Path.GetFileName(file));

                            File.Copy(file, savePath, true);

                            imported++;



                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "تعذر استيراد الملف: " +
                                Path.GetFileName(file) +
                                "\n" + ex.Message);
                        }
                    }

                if (ratesArchive.Count == 0)
                {
                    MessageBox.Show("لم يتم استيراد أي أسعار صحيحة");
                    return;
                }

                DateTime latestDate =
                    ratesArchive.Keys[ratesArchive.Count - 1];

                exchangeRates = new Dictionary<string, decimal>(
                    ratesArchive[latestDate]);

                cmbHistoryCurrency.Items.Clear();

                foreach (string currency in exchangeRates.Keys)
                {
                    if (currency != "USD")
                    {
                        cmbHistoryCurrency.Items.Add(currency);
                    }
                }

                dgvRates.Rows.Clear();

                foreach (KeyValuePair<string, decimal> item in exchangeRates)
                {
                    dgvRates.Rows.Add(
                        item.Key,
                        item.Key,
                        item.Value.ToString("0.0000"));
                }

                lblRatesDate.Text =
                    "تاريخ الأسعار: " + latestDate.ToString("dd-MM-yyyy");

                lblCurrencyCount.Text =
                    "عدد العملات: " + exchangeRates.Count;

                MessageBox.Show(
                    "تم استيراد " + imported + " ملف بنجاح");
            }
        }
        private void ReadRatesJson(string filePath)
        {
            string json = File.ReadAllText(filePath);

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            Dictionary<string, object> data =
                serializer.Deserialize<Dictionary<string, object>>(json);

            DateTime date;

            if (!DateTime.TryParseExact(
                Convert.ToString(data["date"]),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out date))
            {
                throw new Exception("تاريخ الملف غير صحيح");
            }

            if (Convert.ToString(data["base"]) != "USD")
            {
                throw new Exception("العملة الأساسية يجب أن تكون USD");
            }

            Dictionary<string, object> ratesData =
                data["rates"] as Dictionary<string, object>;

            if (ratesData == null || !ratesData.ContainsKey("USD"))
            {
                throw new Exception("بيانات أسعار العملات غير صحيحة");
            }

            Dictionary<string, decimal> rates =
                new Dictionary<string, decimal>();

            foreach (KeyValuePair<string, object> item in ratesData)
            {
                decimal rate;

                if (!decimal.TryParse(
                    Convert.ToString(item.Value),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out rate) || rate <= 0)
                {
                    throw new Exception("يوجد سعر عملة غير صحيح");
                }

                rates[item.Key] = rate;
            }

            if (rates["USD"] != 1m)
            {
                throw new Exception("سعر الدولار يجب أن يساوي 1");
            }

            ratesArchive[date] = rates;
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            pnlConverter.Visible = true;
            pnlConverter.BringToFront();

            pnlRates.Visible = false;
            pnlFavorites.Visible = false;
            pnlHistor.Visible = false;
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string fromCurrency = cmbFromCurrency.Text;
            string toCurrency = cmbToCurrency.Text;

            if (string.IsNullOrEmpty(fromCurrency) ||
                string.IsNullOrEmpty(toCurrency))
            {
                MessageBox.Show("يرجى اختيار العملتين أولاً");
                return;
            }

            if (fromCurrency == toCurrency)
            {
                MessageBox.Show("اختاري عملتين مختلفتين");
                return;
            }

            dgvFavorites.Rows.Add(fromCurrency, toCurrency);

            MessageBox.Show("تمت إضافة زوج العملات إلى المفضلة");
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            pnlFavorites.Visible = true;
            pnlFavorites.BringToFront();
            pnlConverter.Visible = false;
            pnlRates.Visible = false;
        }

        private void btnRemoveFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري زوج العملات المراد حذفه");
                return;
            }

            dgvFavorites.Rows.RemoveAt(
                dgvFavorites.SelectedRows[0].Index);

            MessageBox.Show("تم حذف زوج العملات من المفضلة");
        }

        private void chartHistor_Click(object sender, EventArgs e)
        {

        }

        private void lblAvailableDays_Click(object sender, EventArgs e)
        {

        }

        private void lblMaxRate_Click(object sender, EventArgs e)
        {

        }

        private void lblMinRate_Click(object sender, EventArgs e)
        {

        }


        private void btnHistory_Click(object sender, EventArgs e)
        {
            pnlHistor.Visible = true;
            pnlHistor.BringToFront();
            pnlConverter.Visible = false;
            pnlRates.Visible = false;
            pnlFavorites.Visible = false;
        }





        private void pnlHistor_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            pnlRates.Visible = true;
            pnlRates.BringToFront();

            pnlConverter.Visible = false;
            pnlFavorites.Visible = false;
            pnlHistor.Visible = false;
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            string currency = cmbHistoryCurrency.Text;

            if (string.IsNullOrEmpty(currency))
            {
                MessageBox.Show("يرجى اختيار العملة");
                return;
            }

            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            chartHistor.Series.Clear();
            chartHistor.ChartAreas.Clear();

            chartHistor.ChartAreas.Add(
                new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea"));

            System.Windows.Forms.DataVisualization.Charting.Series series =
                new System.Windows.Forms.DataVisualization.Charting.Series("سعر العملة");

            series.ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            series.ChartArea = "MainArea";
            series.BorderWidth = 3;
            series.MarkerStyle =
                System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;

            decimal minRate = decimal.MaxValue;
            decimal maxRate = decimal.MinValue;
            decimal total = 0;
            int count = 0;

            foreach (KeyValuePair<DateTime, Dictionary<string, decimal>> item in ratesArchive)
            {
                if (item.Key >= startDate && item.Key <= endDate &&
                    item.Value.ContainsKey(currency))
                {
                    decimal rate = item.Value[currency];

                    series.Points.AddXY(
                        item.Key.ToString("dd-MM-yyyy"),
                        rate);

                    if (rate < minRate)
                        minRate = rate;

                    if (rate > maxRate)
                        maxRate = rate;

                    total += rate;
                    count++;
                }
            }

            if (count == 0)
            {
                MessageBox.Show("لا توجد أسعار لهذه العملة في الفترة المحددة");
                lblAvailableDays.Text = "عدد الأيام: 0";
                lblMinRate.Text = "أقل سعر: 0.0000";
                lblMaxRate.Text = "أعلى سعر: 0.0000";
                lblAveragRate.Text = "متوسط السعر: 0.0000";
                return;
            }

            chartHistor.Series.Add(series);

            lblAvailableDays.Text = "عدد الأيام: " + count;
            lblMinRate.Text = "أقل سعر: " + minRate.ToString("0.0000");
            lblMaxRate.Text = "أعلى سعر: " + maxRate.ToString("0.0000");
            lblAveragRate.Text = "متوسط السعر: " +
                (total / count).ToString("0.0000");
        }
    }
    }










