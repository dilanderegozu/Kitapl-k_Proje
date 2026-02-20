using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
namespace Kitaplık_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        OleDbConnection bgl = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\MSI\\Desktop\\Kitaplık.accdb");

        void listele()
        {
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("Select * From Kitaplar", bgl);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            listele();
        }

        string durum = "";
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
             
                if (bgl.State == ConnectionState.Open)
                    bgl.Close();

                bgl.Open();
                OleDbCommand komut1 = new OleDbCommand(
                    "INSERT INTO Kitaplar (KitapAd, Yazar, Tur, Sayfa, Durum) VALUES (@p1,@p2,@p3,@p4,@p5)", bgl);

                komut1.Parameters.AddWithValue("@p1", txtAd.Text);
                komut1.Parameters.AddWithValue("@p2", txtYazar.Text);
                komut1.Parameters.AddWithValue("@p3", cmbTur.Text);
                komut1.Parameters.AddWithValue("@p4", (txtSayfa.Text));
                komut1.Parameters.AddWithValue("@p5", durum);

                komut1.ExecuteNonQuery();
                bgl.Close();

                MessageBox.Show("Kitap Kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtYazar.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            cmbTur.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtSayfa.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            if (dataGridView1.Rows[secilen].Cells[5].Value.ToString() == "True")
            {
                radioButton1.Checked = true;
            }else
            {
                radioButton1.Checked = false;
            }
          
        }

        private void btnSil_Click(object sender, EventArgs e)
        {


            if (bgl.State == ConnectionState.Open)
                bgl.Close(); 
            bgl.Open();
            OleDbCommand komut = new OleDbCommand("Delete from Kitaplar where KitapId =@p1",bgl);
            komut.Parameters.AddWithValue("@p1", txtId.Text);
            komut.ExecuteNonQuery();
            bgl.Close();
            MessageBox.Show("Kitap Silindi");
            listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
           try
            {
                if (bgl.State == ConnectionState.Open)
                    bgl.Close();
                bgl.Open();
                OleDbCommand komut = new OleDbCommand("update Kitaplar set Kitapad=@p1,Yazar=@p2,Tur=@p3,Sayfa=@p4,Durum=@p5 where KitapId=@p6",bgl);
                komut.Parameters.AddWithValue("@p1", txtAd.Text);
                komut.Parameters.AddWithValue("@p2", txtYazar.Text);
                komut.Parameters.AddWithValue("@p3", cmbTur.Text);
                komut.Parameters.AddWithValue("@p4", txtSayfa.Text);
                if(radioButton1.Checked == true)
                {
                    komut.Parameters.AddWithValue("@p5", durum);
                } 
                if(radioButton2.Checked == true)
                {
                    komut.Parameters.AddWithValue("@p5", durum);
                }
                komut.Parameters.AddWithValue("@p6", txtId.Text);
                komut.ExecuteNonQuery();
                bgl.Close();
                MessageBox.Show("Kayıt güncellendi");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            durum = "0";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            durum = "1";
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
           
            OleDbCommand komut = new OleDbCommand("Select * From Kitaplar where KitapAd=@p1", bgl);
            komut.Parameters.AddWithValue("@p1", txtKitapBul.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnAra_Click(object sender, EventArgs e)
        {

            OleDbCommand komut = new OleDbCommand("Select * From Kitaplar where KitapAd like '%"+ txtKitapBul.Text+"%' ", bgl);
            komut.Parameters.AddWithValue("@p1", txtKitapBul.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
//Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MSI\Desktop\Kitaplık.accdb