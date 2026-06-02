using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace Lab_25
{
    public partial class Form1 : Form
    {
        OleDbConnection conn;
        OleDbDataAdapter adapter;
        DataTable table = new DataTable();

        string basePath;
        string dbPath;
        string imgFolder;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 📁 Папка проєкту (bin/Debug)
            basePath = Path.Combine(Application.StartupPath, "Data");
            dbPath = Path.Combine(basePath, "Geo.mdb");
            imgFolder = Path.Combine(basePath, "Images");

            Directory.CreateDirectory(basePath);
            Directory.CreateDirectory(imgFolder);

            // 🔥 Якщо БД нема — створюємо
            if (!File.Exists(dbPath))
            {
                CreateDatabase();
            }

            conn = new OleDbConnection(
                "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbPath
            );

            LoadData();
        }

        // 🔥 СТВОРЕННЯ БД
        private void CreateDatabase()
        {
            try
            {
                // Створення .mdb через ADOX
                var catalog = new ADOX.Catalog();
                catalog.Create(
                    "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbPath
                );

                // Підключаємось і створюємо таблицю
                using (OleDbConnection c = new OleDbConnection(
                    "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbPath))
                {
                    c.Open();

                    string sql = @"
                        CREATE TABLE places (
                            id AUTOINCREMENT PRIMARY KEY,
                            name TEXT,
                            continent TEXT,
                            population DOUBLE,
                            img TEXT
                        )";

                    OleDbCommand cmd = new OleDbCommand(sql, c);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка створення БД: " + ex.Message);
            }
        }

        private void LoadData()
        {
            adapter = new OleDbDataAdapter("SELECT * FROM places", conn);
            OleDbCommandBuilder builder = new OleDbCommandBuilder(adapter);

            table.Clear();
            adapter.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void textBoxImg_TextChanged(object sender, EventArgs e)
        {
            try
            {
                pictureBox1.Image = System.Drawing.Image.FromFile(
                    Path.Combine(imgFolder, textBoxImg.Text)
                );
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataRow row = table.NewRow();

            row["name"] = textBoxName.Text;
            row["continent"] = textBoxContinent.Text;
            row["population"] = Convert.ToDouble(textBoxPopulation.Text);
            row["img"] = textBoxImg.Text;

            table.Rows.Add(row);
            adapter.Update(table);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
                adapter.Update(table);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DataView view = new DataView(table);
            view.RowFilter = $"name LIKE '%{textBoxSearch.Text}%'";
            dataGridView1.DataSource = view;
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            DataView view = new DataView(table);
            view.RowFilter = "continent = 'Європа'";
            dataGridView1.DataSource = view;
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            DataView view = new DataView(table);
            view.RowFilter = "population > 1000000";
            dataGridView1.DataSource = view;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            adapter?.Update(table);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.png";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(dlg.FileName);
                string dest = Path.Combine(imgFolder, fileName);

                File.Copy(dlg.FileName, dest, true);
                textBoxImg.Text = fileName;
            }
        }
    }
}