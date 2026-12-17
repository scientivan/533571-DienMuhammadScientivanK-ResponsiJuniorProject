using System;
using System.Data;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private readonly Db db = new Db();
    private DataTable dt = new DataTable();
    private int idDipilih = 0;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        try
        {
            cbStatus.Items.AddRange(new object[] { "Full Time", "Freelance" });
            cbProyek.DisplayMember = "_nama_proyek";
            cbProyek.ValueMember = "_id_proyek";
            cbProyek.DataSource = db.Tabel("select * from pr_select()");
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Gagal memuat"); }
    }

    private void LoadData()
    {
        dt = db.Tabel("select * from dev_select()");
        dt.Columns.Add("Skor", typeof(decimal));    
        dt.Columns.Add("Total Gaji", typeof(decimal));
        foreach (DataRow r in dt.Rows)
        {
            Developer d = Developer.Buat((string)r["_status"], (string)r["_nama"],
                                         (int)r["_fitur"], (int)r["_bug"]);
            r["Skor"] = Math.Round(d.HitungSkor(), 2);
            r["Total Gaji"] = d.HitungGaji();
        }
        dgvData.DataSource = dt;
        idDipilih = 0;
        tbNama.Text = tbFitur.Text = tbBug.Text = "";
    }

    private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var r = dgvData.Rows[e.RowIndex];
        idDipilih = (int)r.Cells["_id_dev"].Value;
        tbNama.Text = r.Cells["_nama"].Value.ToString();
        tbFitur.Text = r.Cells["_fitur"].Value.ToString();
        tbBug.Text = r.Cells["_bug"].Value.ToString();
        cbProyek.SelectedValue = r.Cells["_id_proyek"].Value;
        cbStatus.SelectedItem = r.Cells["_status"].Value;
    }

    private void btnInsert_Click(object sender, EventArgs e)
    {
        Simpan(0);
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (idDipilih == 0) { MessageBox.Show("Pilih baris dulu"); return; }
        Simpan(idDipilih);
    }

    private void Simpan(int id)                             // 0 berarti insert
    {
        try
        {
            int idProyek = (int)cbProyek.SelectedValue;
            Developer d = Developer.Buat(cbStatus.Text, tbNama.Text,
                                         int.Parse(tbFitur.Text), int.Parse(tbBug.Text));
            CekBudget(id, idProyek, d.HitungGaji());        // Bagian B
            int hasil = id == 0
                ? db.Jalankan("select dev_insert($1,$2,$3,$4,$5)",
                              idProyek, d.Nama, cbStatus.Text, d.Fitur, d.Bug)
                : db.Jalankan("select dev_update($1,$2,$3,$4,$5,$6)",
                              id, idProyek, d.Nama, cbStatus.Text, d.Fitur, d.Bug);
            MessageBox.Show(hasil == 1 ? "Data tersimpan" : "Data tidak ditemukan");
            LoadData();
        }
        catch (FormatException) { MessageBox.Show("Fitur dan bug harus angka bulat"); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Gagal menyimpan"); }
    }

    private void CekBudget(int id, int idProyek, decimal gajiBaru)
    {
        decimal budget = (decimal)((DataRowView)cbProyek.SelectedItem)["_budget"];
        decimal total = gajiBaru;
        foreach (DataRow r in dt.Rows)
            if ((int)r["_id_proyek"] == idProyek && (int)r["_id_dev"] != id)
                total += (decimal)r["Total Gaji"];          
        if (total > budget)
            throw new InvalidOperationException(
                "Total gaji " + total.ToString("N0") + " melebihi budget " + budget.ToString("N0"));
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (idDipilih == 0) { MessageBox.Show("Pilih baris dulu"); return; }
        if (MessageBox.Show("Hapus " + tbNama.Text + "?", "Konfirmasi",
            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            db.Jalankan("select dev_delete($1)", idDipilih);
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Gagal menghapus"); }
    }
}

