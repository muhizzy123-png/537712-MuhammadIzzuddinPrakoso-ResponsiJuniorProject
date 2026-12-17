using System.Data;
using Npgsql;
using WinFormsApp1.Models; 

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        string connStr = "Host=localhost;Port=5432;Username=postgres;Password=;Database=db_junpro";
        int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        DataTable Query(string sql)
        {
            using var conn = new NpgsqlConnection(connStr);
            var dt = new DataTable();
            new NpgsqlDataAdapter(sql, conn).Fill(dt);
            return dt;
        }

        void Execute(string sql, params NpgsqlParameter[] ps)
        {
            using var conn = new NpgsqlConnection(connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddRange(ps);
            cmd.ExecuteNonQuery();
        }

        void LoadProyek()
        {
            try
            {
                cmbProyek.DisplayMember = "Nama_Proyek";
                cmbProyek.ValueMember = "Id_Proyek";
                cmbProyek.DataSource = Query("SELECT id_proyek, nama_proyek, client, budget FROM proyek ORDER BY id_proyek");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading projects: {ex.Message}");
            }
        }

        void LoadData()
        {
            try
            {
                dgv.DataSource = Query(@"SELECT d.id_dev, d.nama_dev, p.nama_proyek, d.status_kontrak::text AS status_kontrak, d.fitur_selesai, d.jumlah_bug, d.id_proyek FROM developer d JOIN proyek p on d.id_proyek = p.id_proyek ORDER BY d.id_dev");
                dgv.Columns["id_proyek"].Visible = false;
                dgv.Columns["nama_dev"].HeaderText = "Nama Developer";
                dgv.Columns["nama_proyek"].HeaderText = "Nama Proyek";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        Developer BacaForm()
        {
            if (!int.TryParse(txtBug.Text, out int bug)) throw new ArgumentException("Jumlah Bug harus berupa angka.");
            if (!int.TryParse(txtFitur.Text, out int fitur)) throw new ArgumentException("Jumlah Fitur harus berupa angka.");

            Developer dev = cmbStatus.Text == "Freelance" ? new Freelance() : new Developer();
            dev.Nama = txtNama.Text;
            dev.Id_Proyek = cmbProyek.SelectedValue is int id ? id : 0;
            dev.Status = cmbStatus.Text;
            dev.Fitur = fitur;
            dev.Bug = bug;
            dev.Gaji();
            dev.HitungSkor();
            return dev;
        }

        NpgsqlParameter[] param(Developer d)
        {
            return new NpgsqlParameter[]
            {
                new NpgsqlParameter("id_dev", d.Id),
                new NpgsqlParameter("nama_dev", d.Nama),
                new NpgsqlParameter("id_proyek", d.Id_Proyek),
                new NpgsqlParameter("status_kontrak", d.Status),
                new NpgsqlParameter("fitur_selesai", d.Fitur),
                new NpgsqlParameter("jumlah_bug", d.Bug),
                new NpgsqlParameter("gaji", d.Gaji()),
                new NpgsqlParameter("skor", d.HitungSkor())
            };

        }

        void ClearForm()
        {
            txtNama.Clear();
            cmbProyek.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            txtFitur.Clear();
            txtBug.Clear();
            selectedId = -1;
        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id_dev"].Value);
            txtNama.Text = dgv.Rows[e.RowIndex].Cells["nama_dev"].Value.ToString();
            cmbProyek.SelectedValue = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id_proyek"].Value);
            cmbStatus.Text = dgv.Rows[e.RowIndex].Cells["status_kontrak"].Value.ToString();
            txtFitur.Text = dgv.Rows[e.RowIndex].Cells["fitur_selesai"].Value.ToString();
            txtBug.Text = dgv.Rows[e.RowIndex].Cells["jumlah_bug"].Value.ToString();
            decimal gaji = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["gaji"].Value);
            decimal skor = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["skor"].Value);
        }

        private void btnInsert_Click_1(object sender, EventArgs e)
        {
            try
            {
                Developer dev = BacaForm();
                Execute("INSERT INTO developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug) VALUES (@nama_dev, @id_proyek, @status_kontrak, @fitur_selesai, @jumlah_bug)", param(dev));
                LoadData();
                MessageBox.Show("Data berhasil ditambahkan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting data: {ex.Message}");
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (selectedId == -1) throw new InvalidOperationException("Pilih data yang akan diupdate.");
                Developer dev = BacaForm();
                dev.Id = selectedId;
                Execute("UPDATE developer SET nama_dev=@nama_dev, id_proyek=@id_proyek, status_kontrak=@status_kontrak, fitur_selesai=@fitur_selesai, jumlah_bug=@jumlah_bug WHERE id_dev=@id_dev", param(dev));
                LoadData();
                MessageBox.Show("Data berhasil diupdate.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating data: {ex.Message}");
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadProyek();
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) throw new InvalidOperationException("Pilih data yang akan dihapus.");
            if (MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            try
            {
                Execute("DELETE FROM developer WHERE id_dev=@id_dev", new NpgsqlParameter("id_dev", selectedId));
                LoadData();
                MessageBox.Show("Data berhasil dihapus.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting data: {ex.Message}");
            }
        }
    }
}
