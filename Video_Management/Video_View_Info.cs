using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_View_Info : Form
    {
        // =====================================================
        // DB 연결 문자열
        // =====================================================
        private string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";


        public Video_View_Info()
        {
            InitializeComponent();


            // 이벤트 중복 방지 후 다시 연결
            this.Load -= Video_View_Load;
            this.Load += Video_View_Load;


            BTN_Search.Click -= BTN_Search_Click;
            BTN_Search.Click += BTN_Search_Click;


            BTN_Exit.Click -= BTN_Exit_Click;
            BTN_Exit.Click += BTN_Exit_Click;
        }


        // =====================================================
        // 폼 로드
        // =====================================================
        private async void Video_View_Load(
            object sender,
            EventArgs e)
        {
            // 장르 / 고객신분 동시에 조회
            Task genreTask =
                LoadGenreAsync();

            Task statusTask =
                LoadCustomerStatusAsync();


            await Task.WhenAll(
                genreTask,
                statusTask
            );


            // 기본 선택
            RB_VideoRank.Checked =
                true;


            // 그리드 설정
            DGV_View.ReadOnly =
                true;

            DGV_View.AllowUserToAddRows =
                false;

            DGV_View.AllowUserToDeleteRows =
                false;


            DGV_View.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;


            DGV_View.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }


        // =====================================================
        // SELECT 공통 비동기 메서드
        // =====================================================
        private async Task<DataTable> GetTableAsync(
            string procedureName,
            params SqlParameter[] parameters)
        {
            DataTable table =
                new DataTable();


            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand(
                        procedureName,
                        conn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;


                    if (parameters != null &&
                        parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(
                            parameters
                        );
                    }


                    // 비동기 DB 연결
                    await conn.OpenAsync();


                    // 비동기 SELECT
                    using (SqlDataReader reader =
                        await cmd.ExecuteReaderAsync())
                    {
                        // =====================================
                        // 컬럼 생성
                        // =====================================
                        for (int i = 0;
                            i < reader.FieldCount;
                            i++)
                        {
                            table.Columns.Add(
                                reader.GetName(i),
                                reader.GetFieldType(i)
                            );
                        }


                        // =====================================
                        // 데이터 비동기 읽기
                        // =====================================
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


                            table.Rows.Add(
                                row
                            );
                        }
                    }
                }
            }


            return table;
        }


        // =====================================================
        // 장르 ComboBox
        // =====================================================
        private async Task LoadGenreAsync()
        {
            try
            {
                DataTable table =
                    await GetTableAsync(
                        "usp_Video_SelectAll"
                    );


                CB_Genre.Items.Clear();


                CB_Genre.Items.Add(
                    "전체"
                );


                foreach (DataRow row
                    in table.Rows)
                {
                    string genre =
                        row["VideoGenre"]
                        .ToString();


                    if (!CB_Genre.Items.Contains(
                        genre))
                    {
                        CB_Genre.Items.Add(
                            genre
                        );
                    }
                }


                if (CB_Genre.Items.Count > 0)
                {
                    CB_Genre.SelectedIndex =
                        0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "장르 조회 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 고객 신분 ComboBox
        // =====================================================
        private async Task LoadCustomerStatusAsync()
        {
            try
            {
                DataTable table =
                    await GetTableAsync(
                        "usp_Customer_SelectAll"
                    );


                CB_CustomerStatus.Items.Clear();


                CB_CustomerStatus.Items.Add(
                    "전체"
                );


                foreach (DataRow row
                    in table.Rows)
                {
                    string status =
                        row["CustomerStatus"]
                        .ToString();


                    if (!CB_CustomerStatus.Items.Contains(
                        status))
                    {
                        CB_CustomerStatus.Items.Add(
                            status
                        );
                    }
                }


                if (CB_CustomerStatus.Items.Count > 0)
                {
                    CB_CustomerStatus.SelectedIndex =
                        0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "고객 신분 조회 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 검색 버튼
        // =====================================================
        private async void BTN_Search_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                BTN_Search.Enabled =
                    false;


                // =============================================
                // 비디오 대여 순위
                // =============================================
                if (RB_VideoRank.Checked)
                {
                    await LoadVideoRankingAsync();
                }


                // =============================================
                // 현재 대여중인 비디오
                // =============================================
                else if (RB_RentingVideo.Checked)
                {
                    await LoadCurrentRentalAsync();
                }


                // =============================================
                // 고객 대여 순위
                // =============================================
                else if (RB_CustomerRank.Checked)
                {
                    await LoadCustomerRankingAsync();
                }


                else
                {
                    MessageBox.Show(
                        "조회 항목을 선택해주세요."
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "조회 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_Search.Enabled =
                    true;
            }
        }


        // =====================================================
        // 비디오 대여 순위
        // usp_Rental_VideoRanking
        // =====================================================
        private async Task LoadVideoRankingAsync()
        {
            string genre =
                CB_Genre.Text;


            if (string.IsNullOrWhiteSpace(
                genre))
            {
                genre =
                    "전체";
            }


            DataTable table =
                await GetTableAsync(
                    "usp_Rental_VideoRanking",

                    new SqlParameter(
                        "@Genre",
                        SqlDbType.NVarChar,
                        50)
                    {
                        Value =
                            genre
                    }
                );


            DGV_View.AutoGenerateColumns =
                true;


            DGV_View.DataSource =
                null;


            DGV_View.DataSource =
                table;
        }


        // =====================================================
        // 현재 대여중인 비디오
        // usp_Rental_Current
        // =====================================================
        private async Task LoadCurrentRentalAsync()
        {
            string genre =
                CB_Genre.Text;


            string customerStatus =
                CB_CustomerStatus.Text;


            if (string.IsNullOrWhiteSpace(
                genre))
            {
                genre =
                    "전체";
            }


            if (string.IsNullOrWhiteSpace(
                customerStatus))
            {
                customerStatus =
                    "전체";
            }


            DataTable table =
                await GetTableAsync(
                    "usp_Rental_Current",

                    new SqlParameter(
                        "@Genre",
                        SqlDbType.NVarChar,
                        50)
                    {
                        Value =
                            genre
                    },

                    new SqlParameter(
                        "@CustomerStatus",
                        SqlDbType.NVarChar,
                        20)
                    {
                        Value =
                            customerStatus
                    }
                );


            DGV_View.AutoGenerateColumns =
                true;


            DGV_View.DataSource =
                null;


            DGV_View.DataSource =
                table;
        }


        // =====================================================
        // 고객 대여 순위
        // usp_Rental_CustomerRanking
        // =====================================================
        private async Task LoadCustomerRankingAsync()
        {
            string customerStatus =
                CB_CustomerStatus.Text;


            if (string.IsNullOrWhiteSpace(
                customerStatus))
            {
                customerStatus =
                    "전체";
            }


            DataTable table =
                await GetTableAsync(
                    "usp_Rental_CustomerRanking",

                    new SqlParameter(
                        "@CustomerStatus",
                        SqlDbType.NVarChar,
                        20)
                    {
                        Value =
                            customerStatus
                    }
                );


            DGV_View.AutoGenerateColumns =
                true;


            DGV_View.DataSource =
                null;


            DGV_View.DataSource =
                table;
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