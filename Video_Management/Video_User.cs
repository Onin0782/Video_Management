using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_User : Form
    {
        // =====================================================
        // DB 연결 문자열
        // =====================================================
        private string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";


        public Video_User()
        {
            InitializeComponent();
        }


        // =====================================================
        // 폼 로드
        // =====================================================
        private async void Video_User_Load(
            object sender,
            EventArgs e)
        {
            await LoadUserAsync();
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
                        // DataTable 컬럼 생성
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
                        // 데이터 비동기로 읽기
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
        // INSERT / UPDATE / DELETE 공통 비동기 메서드
        // =====================================================
        private async Task<int> ExecuteAsync(
            string procedureName,
            params SqlParameter[] parameters)
        {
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


                    // 비동기 실행
                    return await
                        cmd.ExecuteNonQueryAsync();
                }
            }
        }


        // =====================================================
        // 고객 전체 조회
        // =====================================================
        private async Task LoadUserAsync()
        {
            try
            {
                DataTable table =
                    await GetTableAsync(
                        "usp_Customer_SelectAll"
                    );


                DGV_User.AutoGenerateColumns =
                    false;


                if (DGV_User.Columns.Count >= 9)
                {
                    DGV_User.Columns[0]
                        .DataPropertyName =
                        "CustomerCode";


                    DGV_User.Columns[1]
                        .DataPropertyName =
                        "CustomerName";


                    DGV_User.Columns[2]
                        .DataPropertyName =
                        "ResidentNumber";


                    DGV_User.Columns[3]
                        .DataPropertyName =
                        "CustomerStatus";


                    DGV_User.Columns[4]
                        .DataPropertyName =
                        "Gender";


                    DGV_User.Columns[5]
                        .DataPropertyName =
                        "Phone";


                    DGV_User.Columns[6]
                        .DataPropertyName =
                        "Mobile";


                    DGV_User.Columns[7]
                        .DataPropertyName =
                        "Address";


                    DGV_User.Columns[8]
                        .DataPropertyName =
                        "PostalCode";
                }


                DGV_User.DataSource =
                    table;


                lb_Usercount.Text =
                    table.Rows.Count +
                    "개";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "고객 조회 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 입력 초기화
        // =====================================================
        private void ClearInput()
        {
            TXT_CustomerCode.Clear();
            TXT_CustomerName.Clear();
            TXT_ResidentNumber.Clear();
            TXT_Gender.Clear();
            TXT_CustomerStatus.Clear();
            TXT_homePhone.Clear();
            TXT_Mobile.Clear();
            TXT_Address.Clear();
            TXT_PostalCode.Clear();


            TXT_CustomerCode.ReadOnly =
                false;
        }


        // =====================================================
        // 고객 선택
        // =====================================================
        private void DGV_User_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }


            DataRowView view =
                DGV_User.Rows[e.RowIndex]
                .DataBoundItem
                as DataRowView;


            if (view == null)
            {
                return;
            }


            DataRow row =
                view.Row;


            TXT_CustomerCode.Text =
                row["CustomerCode"]
                .ToString();


            TXT_CustomerName.Text =
                row["CustomerName"]
                .ToString();


            TXT_ResidentNumber.Text =
                row["ResidentNumber"]
                .ToString();


            TXT_CustomerStatus.Text =
                row["CustomerStatus"]
                .ToString();


            TXT_Gender.Text =
                row["Gender"]
                .ToString();


            TXT_homePhone.Text =
                row["Phone"]
                .ToString();


            TXT_Mobile.Text =
                row["Mobile"]
                .ToString();


            TXT_Address.Text =
                row["Address"]
                .ToString();


            TXT_PostalCode.Text =
                row["PostalCode"]
                .ToString();


            // PK 수정 방지
            TXT_CustomerCode.ReadOnly =
                true;
        }


        // =====================================================
        // 고객 추가
        // usp_Customer_Insert
        // =====================================================
        private async void BTN_Add_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_CustomerCode.Text.Trim() == "" ||
                TXT_CustomerName.Text.Trim() == "" ||
                TXT_ResidentNumber.Text.Trim() == "" ||
                TXT_CustomerStatus.Text.Trim() == "" ||
                TXT_Gender.Text.Trim() == "" ||
                TXT_homePhone.Text.Trim() == "" ||
                TXT_Address.Text.Trim() == "" ||
                TXT_PostalCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "필수 항목을 모두 입력해주세요."
                );

                return;
            }


            try
            {
                BTN_Add.Enabled =
                    false;


                await ExecuteAsync(
                    "usp_Customer_Insert",

                    new SqlParameter(
                        "@CustomerCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_CustomerCode.Text.Trim()
                    },

                    new SqlParameter(
                        "@CustomerName",
                        SqlDbType.NVarChar,
                        50)
                    {
                        Value =
                            TXT_CustomerName.Text.Trim()
                    },

                    new SqlParameter(
                        "@ResidentNumber",
                        SqlDbType.VarChar,
                        14)
                    {
                        Value =
                            TXT_ResidentNumber.Text.Trim()
                    },

                    new SqlParameter(
                        "@Address",
                        SqlDbType.NVarChar,
                        200)
                    {
                        Value =
                            TXT_Address.Text.Trim()
                    },

                    new SqlParameter(
                        "@Gender",
                        SqlDbType.NVarChar,
                        10)
                    {
                        Value =
                            TXT_Gender.Text.Trim()
                    },

                    new SqlParameter(
                        "@PostalCode",
                        SqlDbType.VarChar,
                        10)
                    {
                        Value =
                            TXT_PostalCode.Text.Trim()
                    },

                    new SqlParameter(
                        "@Phone",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_homePhone.Text.Trim()
                    },

                    new SqlParameter(
                        "@Mobile",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            string.IsNullOrWhiteSpace(
                                TXT_Mobile.Text)
                            ? (object)DBNull.Value
                            : TXT_Mobile.Text.Trim()
                    },

                    new SqlParameter(
                        "@CustomerStatus",
                        SqlDbType.NVarChar,
                        20)
                    {
                        Value =
                            TXT_CustomerStatus.Text.Trim()
                    }
                );


                MessageBox.Show(
                    "고객이 추가되었습니다."
                );


                await LoadUserAsync();


                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "고객 추가 오류\n\n" +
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
        // 고객 수정
        // usp_Customer_Update
        // =====================================================
        private async void BTN_Save_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_CustomerCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "수정할 고객을 선택해주세요."
                );

                return;
            }


            if (TXT_CustomerName.Text.Trim() == "" ||
                TXT_ResidentNumber.Text.Trim() == "" ||
                TXT_CustomerStatus.Text.Trim() == "" ||
                TXT_Gender.Text.Trim() == "" ||
                TXT_homePhone.Text.Trim() == "" ||
                TXT_Address.Text.Trim() == "" ||
                TXT_PostalCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "필수 항목을 모두 입력해주세요."
                );

                return;
            }


            try
            {
                BTN_Save.Enabled =
                    false;


                await ExecuteAsync(
                    "usp_Customer_Update",

                    new SqlParameter(
                        "@CustomerCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_CustomerCode.Text.Trim()
                    },

                    new SqlParameter(
                        "@CustomerName",
                        SqlDbType.NVarChar,
                        50)
                    {
                        Value =
                            TXT_CustomerName.Text.Trim()
                    },

                    new SqlParameter(
                        "@ResidentNumber",
                        SqlDbType.VarChar,
                        14)
                    {
                        Value =
                            TXT_ResidentNumber.Text.Trim()
                    },

                    new SqlParameter(
                        "@Address",
                        SqlDbType.NVarChar,
                        200)
                    {
                        Value =
                            TXT_Address.Text.Trim()
                    },

                    new SqlParameter(
                        "@Gender",
                        SqlDbType.NVarChar,
                        10)
                    {
                        Value =
                            TXT_Gender.Text.Trim()
                    },

                    new SqlParameter(
                        "@PostalCode",
                        SqlDbType.VarChar,
                        10)
                    {
                        Value =
                            TXT_PostalCode.Text.Trim()
                    },

                    new SqlParameter(
                        "@Phone",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_homePhone.Text.Trim()
                    },

                    new SqlParameter(
                        "@Mobile",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            string.IsNullOrWhiteSpace(
                                TXT_Mobile.Text)
                            ? (object)DBNull.Value
                            : TXT_Mobile.Text.Trim()
                    },

                    new SqlParameter(
                        "@CustomerStatus",
                        SqlDbType.NVarChar,
                        20)
                    {
                        Value =
                            TXT_CustomerStatus.Text.Trim()
                    }
                );


                MessageBox.Show(
                    "고객 정보가 수정되었습니다."
                );


                await LoadUserAsync();


                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "고객 수정 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_Save.Enabled =
                    true;
            }
        }


        // =====================================================
        // 고객 삭제
        // usp_Customer_Delete
        // =====================================================
        private async void BTN_Delete_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_CustomerCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "삭제할 고객을 선택해주세요."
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


                await ExecuteAsync(
                    "usp_Customer_Delete",

                    new SqlParameter(
                        "@CustomerCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            TXT_CustomerCode.Text.Trim()
                    }
                );


                MessageBox.Show(
                    "고객이 삭제되었습니다."
                );


                await LoadUserAsync();


                ClearInput();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "고객 삭제 오류\n\n" +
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
        // 종료
        // =====================================================
        private void BTN_Exit_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}