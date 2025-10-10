// Basit bir Windows Forms örneği.
// Açık ve eğitim amaçlıdır: sadece form penceresi odaklandığında çalışır.

using System;
using System.IO;
using System.Windows.Forms;

namespace KeyCaptureDemo
{
    public class MainForm : Form
    {
        private TextBox logBox;
        private Button saveButton;

        public MainForm()
        {
            Text = "Güvenli Tuş Kaydedici Demo (Sadece bu pencere)";
            Width = 600;
            Height = 400;

            logBox = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Top,
                Height = 300,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };

            saveButton = new Button
            {
                Text = "Kaydı Dosyaya Kaydet (izinli)",
                Dock = DockStyle.Bottom,
                Height = 40
            };
            saveButton.Click += SaveButton_Click;

            Controls.Add(logBox);
            Controls.Add(saveButton);

            // Form üzerinde tuşlar basıldığında tetiklenir (formun odakta olması gerekir).
            this.KeyPreview = true; // Formun KeyDown olayını alabilmesi için
            this.KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Basitçe tuş bilgisini gösteriyoruz. (Karmaşık gizli veri kaydı yok)
            string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Key: {e.KeyCode}";
            logBox.AppendText(entry + Environment.NewLine);
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Kullanıcının izni olduğu varsayılarak dosyaya kaydetme (örn. masaüstü)
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string path = Path.Combine(desktop, "keycapture_demo_log.txt");

            File.WriteAllText(path, logBox.Text);
            MessageBox.Show($"Kayıt {path} dosyasına kaydedildi.", "Kaydetme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}
