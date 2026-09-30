using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Info : Form
    {
        // =====================================================
        // DB 연결 문자열
        // DB.cs 사용 안 함
        // =====================================================
        private string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";


        public Video_Info()
        {
            InitializeComponent();
        }


        // =====================================================
        // 폼 로드
        // =====================================================
        private async void Video_Info_Load(
            object sender,
            EventArgs e)
        {
            await LoadVideoAsync();
        }


        // =====================================================
        // 비디오 전체 조회
        // usp_Video_SelectAll
        // =====================================================
        private async Task LoadVideoAsync()
        {
            try
            {
                DataTable table =
                    new DataTable();


                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(
                            "usp_Video_SelectAll",
                            conn))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;


                        // 비동기 DB 연결
                        await conn.OpenAsync();


                        // 비동기 SELECT
                        using (SqlDataReader reader =
                            await cmd.ExecuteReaderAsync())
                        {
                            // =================================
                            // DataTable 컬럼 생성
                            // =================================
                            for (int i = 0;
                                i < reader.FieldCount;
                                i++)
                            {
                                table.Columns.Add(
                                    reader.GetName(i),
                                    reader.GetFieldType(i)
                                );
                            }


                            // =================================
                            // 데이터를 비동기로 한 행씩 읽음
                            // =================================
                            while (await reader.ReadAsync())
                            {
                                DataRow row =
                                    table.NewRow();


                                for (int i = 0;
                                    i < reader.FieldCount;
                                    i++)
                                {
                                    if (reader.IsDBNull(i))
                                    {
                                        row[i] =
                                            DBNull.Value;
                                    }
                                    else
                                    {
                                        row[i] =
                                            reader.GetValue(i);
                                    }
                                }


                                table.Rows.Add(row);
                            }
                        }
                    }
                }


                dataGridView1.AutoGenerateColumns =
                    false;


                dataGridView1.DataSource =
                    table;


                lb_Videocount.Text =
                    table.Rows.Count + "개";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 조회 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 입력 초기화
        // =====================================================
        private void ClearInput()
        {
            TXT_VideoCode.Clear();
            TXT_VideoTitle.Clear();
            TXT_VideoGenre.Clear();
            TXT_MainActor.Clear();
            TXT_Director.Clear();
            TXT_Production.Clear();
            TXT_ReleaseDate.Clear();


            TXT_VideoCode.ReadOnly =
                false;
        }


        // =====================================================
        // DataGridView 클릭
        // =====================================================
        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }


            DataGridViewRow row =
                dataGridView1.Rows[e.RowIndex];


            TXT_VideoCode.Text =
                row.Cells["VideoCode"]
                .Value?.ToString() ?? "";


            TXT_VideoTitle.Text =
                row.Cells["VideoTitle"]
                .Value?.ToString() ?? "";


            TXT_VideoGenre.Text =
                row.Cells["VideoGenre"]
                .Value?.ToString() ?? "";


            TXT_MainActor.Text =
                row.Cells["VideoActor"]
                .Value?.ToString() ?? "";


            TXT_Director.Text =
                row.Cells["VideoSupervision"]
                .Value?.ToString() ?? "";


            TXT_Production.Text =
                row.Cells["VideoDistributor"]
                .Value?.ToString() ?? "";


            object releaseValue =
                row.Cells["VideoRelease"]
                .Value;


            if (releaseValue != null &&
                releaseValue != DBNull.Value)
            {
                DateTime releaseDate =
                    Convert.ToDateTime(
                        releaseValue
                    );


                TXT_ReleaseDate.Text =
                    releaseDate.ToString(
                        "yyyy-MM-dd"
                    );
            }
            else
            {
                TXT_ReleaseDate.Clear();
            }


            // PK는 수정 못하게
            TXT_VideoCode.ReadOnly =
                true;
        }


        // =====================================================
        // 비디오 추가
        // usp_Video_Insert
        // =====================================================
        private async void BTN_Add_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_VideoCode.Text.Trim() == "" ||
                TXT_VideoTitle.Text.Trim() == "" ||
                TXT_VideoGenre.Text.Trim() == "" ||
                TXT_MainActor.Text.Trim() == "" ||
                TXT_Director.Text.Trim() == "" ||
                TXT_Production.Text.Trim() == "" ||
                TXT_ReleaseDate.Text.Trim() == "")
            {
                MessageBox.Show(
                    "모든 항목을 입력해주세요."
                );

                return;
            }


            DateTime releaseDate;


            if (!DateTime.TryParse(
                TXT_ReleaseDate.Text.Trim(),
                out releaseDate))
            {
                MessageBox.Show(
                    "출시일을 올바르게 입력해주세요.\n" +
                    "예: 2026-09-30"
                );

                return;
            }


            try
            {
                BTN_Add.Enabled =
                    false;


                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(
                            "usp_Video_Insert",
                            conn))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;


                        cmd.Parameters.Add(
                            "@VideoCode",
                            SqlDbType.VarChar,
                            20
                        ).Value =
                            TXT_VideoCode.Text.Trim();


                        cmd.Parameters.Add(
                            "@VideoTitle",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_VideoTitle.Text.Trim();


                        cmd.Parameters.Add(
                            "@VideoGenre",
                            SqlDbType.NVarChar,
                            50
                        ).Value =
                            TXT_VideoGenre.Text.Trim();


                        cmd.Parameters.Add(
                            "@MainActor",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_MainActor.Text.Trim();


                        cmd.Parameters.Add(
                            "@Director",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_Director.Text.Trim();


                        cmd.Parameters.Add(
                            "@Production",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_Production.Text.Trim();


                        cmd.Parameters.Add(
                            "@ReleaseDate",
                            SqlDbType.Date
                        ).Value =
                            releaseDate.Date;


                        // 비동기 연결
                        await conn.OpenAsync();


                        // 비동기 INSERT
                        await cmd.ExecuteNonQueryAsync();
                    }
                }


                MessageBox.Show(
                    "비디오가 추가되었습니다."
                );


                // 목록도 비동기로 다시 조회
                await LoadVideoAsync();


                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 추가 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_Add.Enabled =
                    true;
            }
        }


        // =====================================================
        // 비디오 수정
        // usp_Video_Update
        // =====================================================
        private async void BTN_Update_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_VideoCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "수정할 비디오를 선택해주세요."
                );

                return;
            }


            if (TXT_VideoTitle.Text.Trim() == "" ||
                TXT_VideoGenre.Text.Trim() == "" ||
                TXT_MainActor.Text.Trim() == "" ||
                TXT_Director.Text.Trim() == "" ||
                TXT_Production.Text.Trim() == "" ||
                TXT_ReleaseDate.Text.Trim() == "")
            {
                MessageBox.Show(
                    "모든 항목을 입력해주세요."
                );

                return;
            }


            DateTime releaseDate;


            if (!DateTime.TryParse(
                TXT_ReleaseDate.Text.Trim(),
                out releaseDate))
            {
                MessageBox.Show(
                    "출시일을 올바르게 입력해주세요."
                );

                return;
            }


            try
            {
                BTN_Update.Enabled =
                    false;


                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(
                            "usp_Video_Update",
                            conn))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;


                        cmd.Parameters.Add(
                            "@VideoCode",
                            SqlDbType.VarChar,
                            20
                        ).Value =
                            TXT_VideoCode.Text.Trim();


                        cmd.Parameters.Add(
                            "@VideoTitle",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_VideoTitle.Text.Trim();


                        cmd.Parameters.Add(
                            "@VideoGenre",
                            SqlDbType.NVarChar,
                            50
                        ).Value =
                            TXT_VideoGenre.Text.Trim();


                        cmd.Parameters.Add(
                            "@MainActor",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_MainActor.Text.Trim();


                        cmd.Parameters.Add(
                            "@Director",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_Director.Text.Trim();


                        cmd.Parameters.Add(
                            "@Production",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            TXT_Production.Text.Trim();


                        cmd.Parameters.Add(
                            "@ReleaseDate",
                            SqlDbType.Date
                        ).Value =
                            releaseDate.Date;


                        await conn.OpenAsync();


                        // 비동기 UPDATE
                        await cmd.ExecuteNonQueryAsync();
                    }
                }


                MessageBox.Show(
                    "비디오 정보가 수정되었습니다."
                );


                await LoadVideoAsync();


                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 수정 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_Update.Enabled =
                    true;
            }
        }


        // =====================================================
        // 비디오 삭제
        // usp_Video_Delete
        // =====================================================
        private async void BTN_Delete_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_VideoCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "삭제할 비디오를 선택해주세요."
                );

                return;
            }


            DialogResult result =
                MessageBox.Show(
                    "정말 삭제하시겠습니까?",
                    "삭제 확인",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                BTN_Delete.Enabled =
                    false;


                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(
                            "usp_Video_Delete",
                            conn))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;


                        cmd.Parameters.Add(
                            "@VideoCode",
                            SqlDbType.VarChar,
                            20
                        ).Value =
                            TXT_VideoCode.Text.Trim();


                        // 비동기 연결
                        await conn.OpenAsync();


                        // 비동기 DELETE
                        await cmd.ExecuteNonQueryAsync();
                    }
                }


                MessageBox.Show(
                    "비디오가 삭제되었습니다."
                );


                await LoadVideoAsync();


                ClearInput();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "비디오 삭제 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_Delete.Enabled =
                    true;
            }
        }


        // =====================================================
        // 취소
        // =====================================================
        private void BTN_Cancel_Click(
            object sender,
            EventArgs e)
        {
            ClearInput();
        }


        // =====================================================
        // 나가기
        // =====================================================
        private void BTN_Exit_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}