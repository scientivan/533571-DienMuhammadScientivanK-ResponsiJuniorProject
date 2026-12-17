partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        lblNama = new System.Windows.Forms.Label();
        lblNama.Text = "Developer Name";
        lblNama.Location = new System.Drawing.Point(20, 23);
        lblNama.AutoSize = true;
        tbNama = new System.Windows.Forms.TextBox();
        tbNama.Name = "tbNama";
        tbNama.Location = new System.Drawing.Point(160, 20);
        tbNama.Size = new System.Drawing.Size(260, 27);
        lblProyek = new System.Windows.Forms.Label();
        
        
        lblProyek.Text = "Project";
        lblProyek.Location = new System.Drawing.Point(20, 61);
        lblProyek.AutoSize = true;
        cbProyek = new System.Windows.Forms.ComboBox();
        cbProyek.Name = "cbProyek";
        cbProyek.Location = new System.Drawing.Point(160, 58);
        cbProyek.Size = new System.Drawing.Size(260, 27);
        cbProyek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        lblStatus = new System.Windows.Forms.Label();
        
        lblStatus.Text = "Contract Status";
        lblStatus.Location = new System.Drawing.Point(20, 99);
        lblStatus.AutoSize = true;
        cbStatus = new System.Windows.Forms.ComboBox();
        cbStatus.Name = "cbStatus";
        cbStatus.Location = new System.Drawing.Point(160, 96);
        cbStatus.Size = new System.Drawing.Size(260, 27);
        cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        lblFitur = new System.Windows.Forms.Label();
        
        
        lblFitur.Text = "Completed Feature";
        lblFitur.Location = new System.Drawing.Point(20, 137);
        lblFitur.AutoSize = true;
        tbFitur = new System.Windows.Forms.TextBox();
        tbFitur.Name = "tbFitur";
        tbFitur.Location = new System.Drawing.Point(160, 134);
        tbFitur.Size = new System.Drawing.Size(260, 27);
        lblBug = new System.Windows.Forms.Label();



        lblBug.Text = "Amount of Bug";
        lblBug.Location = new System.Drawing.Point(20, 175);
        lblBug.AutoSize = true;
        tbBug = new System.Windows.Forms.TextBox();
        tbBug.Name = "tbBug";
        tbBug.Location = new System.Drawing.Point(160, 172);
        tbBug.Size = new System.Drawing.Size(260, 27);
        btnInsert = new System.Windows.Forms.Button();
        
        btnInsert.Name = "btnInsert";
        btnInsert.Text = "Insert";
        btnInsert.Location = new System.Drawing.Point(160, 210);
        btnInsert.Size = new System.Drawing.Size(100, 32);
        btnInsert.Click += btnInsert_Click;
        btnUpdate = new System.Windows.Forms.Button();
        
        
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Text = "Update";
        btnUpdate.Location = new System.Drawing.Point(270, 210);
        btnUpdate.Size = new System.Drawing.Size(100, 32);
        btnUpdate.Click += btnUpdate_Click;
        btnDelete = new System.Windows.Forms.Button();
        
        btnDelete.Name = "btnDelete";
        btnDelete.Text = "Delete";
        btnDelete.Location = new System.Drawing.Point(380, 210);
        btnDelete.Size = new System.Drawing.Size(100, 32);
        btnDelete.Click += btnDelete_Click;
        dgvData = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
        dgvData.Name = "dgvData";
        dgvData.Location = new System.Drawing.Point(20, 258);
        dgvData.Size = new System.Drawing.Size(760, 280);
        dgvData.AllowUserToAddRows = false;
        dgvData.ReadOnly = true;
        dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvData.CellClick += dgvData_CellClick;
        ClientSize = new System.Drawing.Size(800, 558);
        Controls.Add(lblNama);
        Controls.Add(tbNama);
        Controls.Add(lblProyek);
        Controls.Add(cbProyek);
        Controls.Add(lblStatus);
        Controls.Add(cbStatus);
        Controls.Add(lblFitur);
        Controls.Add(tbFitur);
        Controls.Add(lblBug);
        Controls.Add(tbBug);
        Controls.Add(btnInsert);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(dgvData);
        Name = "Form1";
        Text = "Performance Tracker for Project's Developer ";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label lblNama;
    private System.Windows.Forms.TextBox tbNama;
    private System.Windows.Forms.Label lblProyek;
    private System.Windows.Forms.ComboBox cbProyek;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cbStatus;
    private System.Windows.Forms.Label lblFitur;
    private System.Windows.Forms.TextBox tbFitur;
    private System.Windows.Forms.Label lblBug;
    private System.Windows.Forms.TextBox tbBug;
    private System.Windows.Forms.Button btnInsert;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.DataGridView dgvData;
}
