using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Info : Form
    {
        public Video_Info()
        {
            InitializeComponent();
        }


        // =====================================================
        // 폼 로드
        // =====================================================
        private void Video_Info_Load(object sender, EventArgs e)
        {
            LoadVideo();
        }


        // =====================================================
        // 비디오 전체 조회
        // usp_Video_SelectAll
        // =====================================================
        private void LoadVideo()
        {
            try
            {
                DataTable table =
                    DB.GetTable(
                        "usp_Video_SelectAll"
                    );


                dataGridView1.AutoGenerateColumns = false;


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
        // 입력창 초기화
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


            // 다시 비디오 코드 입력 가능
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
                row.Cells["VideoRelease"].Value;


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


            // PK 수정 금지
            TXT_VideoCode.ReadOnly =
                true;
        }


        // =====================================================
        // 비디오 추가
        // usp_Video_Insert
        // =====================================================
        private void BTN_Add_Click(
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
                TXT_ReleaseDate.Text,
                out releaseDate))
            {
                MessageBox.Show(
                    "출시일을 올바르게 입력해주세요.\n" +
                    "예: 2026-09-26"
                );

                return;
            }


            try
            {
                DB.Execute(
                    "usp_Video_Insert",

                    new SqlParameter(
                        "@VideoCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_VideoCode.Text.Trim()
                    },

                    new SqlParameter(
                        "@VideoTitle",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_VideoTitle.Text.Trim()
                    },

                    new SqlParameter(
                        "@VideoGenre",
                        SqlDbType.NVarChar,
                        50)
                    {
                        Value =
                            TXT_VideoGenre.Text.Trim()
                    },

                    new SqlParameter(
                        "@MainActor",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_MainActor.Text.Trim()
                    },

                    new SqlParameter(
                        "@Director",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_Director.Text.Trim()
                    },

                    new SqlParameter(
                        "@Production",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_Production.Text.Trim()
                    },

                    new SqlParameter(
                        "@ReleaseDate",
                        SqlDbType.Date)
                    {
                        Value =
                            releaseDate.Date
                    }
                );


                MessageBox.Show(
                    "비디오가 추가되었습니다."
                );


                LoadVideo();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 추가 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 비디오 수정
        // usp_Video_Update
        //
        // Designer에 BTN_Update_Click으로 연결되어 있음
        // =====================================================
        private void BTN_Update_Click(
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


            DateTime releaseDate;


            if (!DateTime.TryParse(
                TXT_ReleaseDate.Text,
                out releaseDate))
            {
                MessageBox.Show(
                    "출시일을 올바르게 입력해주세요."
                );

                return;
            }


            try
            {
                DB.Execute(
                    "usp_Video_Update",

                    new SqlParameter(
                        "@VideoCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_VideoCode.Text.Trim()
                    },

                    new SqlParameter(
                        "@VideoTitle",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_VideoTitle.Text.Trim()
                    },

                    new SqlParameter(
                        "@VideoGenre",
                        SqlDbType.NVarChar,
                        50)
                    {
                        Value =
                            TXT_VideoGenre.Text.Trim()
                    },

                    new SqlParameter(
                        "@MainActor",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_MainActor.Text.Trim()
                    },

                    new SqlParameter(
                        "@Director",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_Director.Text.Trim()
                    },

                    new SqlParameter(
                        "@Production",
                        SqlDbType.NVarChar,
                        100)
                    {
                        Value =
                            TXT_Production.Text.Trim()
                    },

                    new SqlParameter(
                        "@ReleaseDate",
                        SqlDbType.Date)
                    {
                        Value =
                            releaseDate.Date
                    }
                );


                MessageBox.Show(
                    "비디오 정보가 수정되었습니다."
                );


                LoadVideo();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 수정 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 비디오 삭제
        // usp_Video_Delete
        // =====================================================
        private void BTN_Delete_Click(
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
                DB.Execute(
                    "usp_Video_Delete",

                    new SqlParameter(
                        "@VideoCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_VideoCode.Text.Trim()
                    }
                );


                MessageBox.Show(
                    "비디오가 삭제되었습니다."
                );


                LoadVideo();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 삭제 오류\n\n" +
                    ex.Message
                );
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