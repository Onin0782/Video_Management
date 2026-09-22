using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Video_Management
{
    public partial class Video_Info : Form
    {
        private string connectionString = @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";
        private void Video_Info_Load(object sender, EventArgs e)
        {
            LoadVideo();
        }
        private void LoadVideo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Video";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        public Video_Info()
        {
            InitializeComponent();
        }

        private void BTN_Add_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
            INSERT INTO Video
            (
                VideoCode,
                VideoTitle,
                VideoGenre,
                MainActor,
                Director,
                Production,
                ReleaseDate
            )
            VALUES
            (
                @VideoCode,
                @VideoTitle,
                @VideoGenre,
                @MainActor,
                @Director,
                @Production,
                @ReleaseDate
            )";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@VideoCode", SqlDbType.VarChar, 20).Value
                    = TXT_VideoCode.Text;

                cmd.Parameters.Add("@VideoTitle", SqlDbType.NVarChar, 100).Value
                    = TXT_VideoTitle.Text;

                cmd.Parameters.Add("@VideoGenre", SqlDbType.NVarChar, 50).Value
                    = TXT_VideoGenre.Text;

                cmd.Parameters.Add("@MainActor", SqlDbType.NVarChar, 100).Value
                    = TXT_MainActor.Text;

                cmd.Parameters.Add("@Director", SqlDbType.NVarChar, 100).Value
                    = TXT_Director.Text;

                cmd.Parameters.Add("@Production", SqlDbType.NVarChar, 100).Value
                    = TXT_Production.Text;

                cmd.Parameters.Add("@ReleaseDate", SqlDbType.Date).Value
                    = TXT_ReleaseDate.Text;

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("비디오가 추가되었습니다.");

            LoadVideo();
        }

        private void BTN_Update_Click(object sender, EventArgs e)
        {
            if (TXT_VideoCode.Text == "")
            {
                MessageBox.Show("수정할 비디오를 선택해주세요.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
            UPDATE Video
            SET
                VideoTitle = @VideoTitle,
                VideoGenre = @VideoGenre,
                MainActor = @MainActor,
                Director = @Director,
                Production = @Production,
                ReleaseDate = @ReleaseDate
            WHERE VideoCode = @VideoCode";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@VideoCode", SqlDbType.VarChar, 20).Value
                    = TXT_VideoCode.Text;

                cmd.Parameters.Add("@VideoTitle", SqlDbType.NVarChar, 100).Value
                    = TXT_VideoTitle.Text;

                cmd.Parameters.Add("@VideoGenre", SqlDbType.NVarChar, 50).Value
                    = TXT_VideoGenre.Text;

                cmd.Parameters.Add("@MainActor", SqlDbType.NVarChar, 100).Value
                    = TXT_MainActor.Text;

                cmd.Parameters.Add("@Director", SqlDbType.NVarChar, 100).Value
                    = TXT_Director.Text;

                cmd.Parameters.Add("@Production", SqlDbType.NVarChar, 100).Value
                    = TXT_Production.Text;

                cmd.Parameters.Add("@ReleaseDate", SqlDbType.Date).Value
                    = DateTime.Parse(TXT_ReleaseDate.Text);

                conn.Open();

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("수정되었습니다.");
                }
            }

            LoadVideo();
        }

        private void BTN_Delete_Click(object sender, EventArgs e)
        {
            if (TXT_VideoCode.Text == "")
            {
                MessageBox.Show("삭제할 비디오를 선택해주세요.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "정말 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"
                DELETE FROM Video
                WHERE VideoCode = @VideoCode";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@VideoCode", SqlDbType.VarChar, 20).Value
                        = TXT_VideoCode.Text;

                    conn.Open();

                    int deleteResult = cmd.ExecuteNonQuery();

                    if (deleteResult > 0)
                    {
                        MessageBox.Show("삭제되었습니다.");
                    }
                    else
                    {
                        MessageBox.Show("삭제할 데이터를 찾지 못했습니다.");
                    }
                }

                LoadVideo();
                ClearInput();
            }
        }

        private void BTN_Cancel_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
        private void ClearInput()
        {
            TXT_VideoCode.Clear();
            TXT_VideoTitle.Clear();
            TXT_VideoGenre.Clear();
            TXT_MainActor.Clear();
            TXT_Director.Clear();
            TXT_Production.Clear();
            TXT_ReleaseDate.Clear();

            TXT_VideoCode.ReadOnly = false;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            TXT_VideoCode.Text = row.Cells[0].Value?.ToString();
            TXT_VideoTitle.Text = row.Cells[1].Value?.ToString();
            TXT_VideoGenre.Text = row.Cells[2].Value?.ToString();
            TXT_MainActor.Text = row.Cells[3].Value?.ToString();
            TXT_Director.Text = row.Cells[4].Value?.ToString();
            TXT_Production.Text = row.Cells[5].Value?.ToString();
            TXT_ReleaseDate.Text = row.Cells[6].Value?.ToString();
        }

        private void BTN_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
