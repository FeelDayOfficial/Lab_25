namespace Lab_25
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxContinent;
        private System.Windows.Forms.TextBox textBoxPopulation;
        private System.Windows.Forms.TextBox textBoxImg;
        private System.Windows.Forms.TextBox textBoxSearch;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReport1;
        private System.Windows.Forms.Button btnReport2;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxContinent = new System.Windows.Forms.TextBox();
            this.textBoxPopulation = new System.Windows.Forms.TextBox();
            this.textBoxImg = new System.Windows.Forms.TextBox();
            this.textBoxSearch = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReport1 = new System.Windows.Forms.Button();
            this.btnReport2 = new System.Windows.Forms.Button();

            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();

            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();

            // Labels
            label1.Text = "Назва";
            label1.Location = new System.Drawing.Point(20, 20);

            label2.Text = "Континент";
            label2.Location = new System.Drawing.Point(20, 60);

            label3.Text = "Населення";
            label3.Location = new System.Drawing.Point(20, 100);

            // TextBoxes
            textBoxName.Location = new System.Drawing.Point(120, 20);
            textBoxContinent.Location = new System.Drawing.Point(120, 60);
            textBoxPopulation.Location = new System.Drawing.Point(120, 100);

            textBoxImg.Visible = false;
            textBoxImg.TextChanged += textBoxImg_TextChanged;

            textBoxSearch.Location = new System.Drawing.Point(120, 140);

            // Buttons
            btnAdd.Text = "Додати";
            btnAdd.Location = new System.Drawing.Point(20, 170);
            btnAdd.Click += btnAdd_Click;

            btnDelete.Text = "Видалити";
            btnDelete.Location = new System.Drawing.Point(120, 170);
            btnDelete.Click += btnDelete_Click;

            btnSearch.Text = "Пошук";
            btnSearch.Location = new System.Drawing.Point(230, 140);
            btnSearch.Click += btnSearch_Click;

            btnReport1.Text = "Європа";
            btnReport1.Location = new System.Drawing.Point(20, 210);
            btnReport1.Click += btnReport1_Click;

            btnReport2.Text = "> 1 млн";
            btnReport2.Location = new System.Drawing.Point(120, 210);
            btnReport2.Click += btnReport2_Click;

            // PictureBox
            pictureBox1.Location = new System.Drawing.Point(350, 20);
            pictureBox1.Size = new System.Drawing.Size(150, 120);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pictureBox1.Click += pictureBox1_Click;

            // DataGrid
            dataGridView1.Location = new System.Drawing.Point(20, 250);
            dataGridView1.Size = new System.Drawing.Size(480, 200);
            dataGridView1.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Form
            this.ClientSize = new System.Drawing.Size(550, 480);
            this.Text = "Географічні об'єкти";

            this.Controls.Add(label1);
            this.Controls.Add(label2);
            this.Controls.Add(label3);

            this.Controls.Add(textBoxName);
            this.Controls.Add(textBoxContinent);
            this.Controls.Add(textBoxPopulation);
            this.Controls.Add(textBoxImg);
            this.Controls.Add(textBoxSearch);

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnReport1);
            this.Controls.Add(btnReport2);

            this.Controls.Add(pictureBox1);
            this.Controls.Add(dataGridView1);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
        }
    }
}