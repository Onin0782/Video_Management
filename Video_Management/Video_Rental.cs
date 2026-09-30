using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Rental : Form
    {
        private string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";

        private string selectedCustomerCode = "";


        public Video_Rental()
        {
            InitializeComponent();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;

            LB_RentalFee.Text = "0원";
            LB_TotalRentalFee.Text = "0원";
            LB_TotalLateFee.Text = "0원";
            LB_DueDate.Text = "-";
        }


        // =====================================================
        // SELECT용 공통 비동기 메서드
        // DB.cs 대신 이 폼 안에서 직접 사용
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


                    // 비동기 SELECT 실행
                    using (SqlDataReader reader =
                        await cmd.ExecuteReaderAsync())
                    {
                        // 컬럼 생성
                        for (int i = 0;
                            i < reader.FieldCount;
                            i++)
                        {
                            table.Columns.Add(
                                reader.GetName(i),
                                reader.GetFieldType(i)
                            );
                        }


                        // 행 비동기 읽기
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


            return table;
        }


        // =====================================================
        // INSERT / UPDATE / DELETE 공통 비동기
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


                    await conn.OpenAsync();


                    return await
                        cmd.ExecuteNonQueryAsync();
                }
            }
        }


        // =====================================================
        // COUNT 같은 단일 값 반환용
        // =====================================================
        private async Task<object> ExecuteScalarAsync(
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


                    await conn.OpenAsync();


                    return await
                        cmd.ExecuteScalarAsync();
                }
            }
        }


        // =====================================================
        // 고객 검색
        // usp_Customer_Search
        // =====================================================
        private async void BTN_UserSelect_Click(
            object sender,
            EventArgs e)
        {
            if (TXT_SearchName.Text.Trim() == "" &&
                TXT_SearchCode.Text.Trim() == "" &&
                TXT_SearchPhone.Text.Trim() == "" &&
                TXT_SearchMobile.Text.Trim() == "")
            {
                MessageBox.Show(
                    "고객 정보를 하나 이상 입력해주세요."
                );

                return;
            }


            try
            {
                BTN_UserSelect.Enabled =
                    false;


                DataTable table =
                    await GetTableAsync(
                        "usp_Customer_Search",

                        new SqlParameter(
                            "@CustomerName",
                            SqlDbType.NVarChar,
                            50)
                        {
                            Value =
                                TXT_SearchName.Text.Trim()
                        },

                        new SqlParameter(
                            "@CustomerCode",
                            SqlDbType.VarChar,
                            20)
                        {
                            Value =
                                TXT_SearchCode.Text.Trim()
                        },

                        new SqlParameter(
                            "@Phone",
                            SqlDbType.VarChar,
                            20)
                        {
                            Value =
                                TXT_SearchPhone.Text.Trim()
                        },

                        new SqlParameter(
                            "@Mobile",
                            SqlDbType.VarChar,
                            20)
                        {
                            Value =
                                TXT_SearchMobile.Text.Trim()
                        }
                    );


                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "해당 고객을 찾을 수 없습니다."
                    );

                    return;
                }


                // 검색결과 1명
                if (table.Rows.Count == 1)
                {
                    await SelectCustomerAsync(
                        table.Rows[0]
                        ["CustomerCode"]
                        .ToString()
                    );

                    return;
                }


                // 동명이인
                dataGridView1.AutoGenerateColumns =
                    false;


                if (dataGridView1.Columns.Count >= 2)
                {
                    dataGridView1.Columns[0]
                        .DataPropertyName =
                        "CustomerCode";

                    dataGridView1.Columns[1]
                        .DataPropertyName =
                        "CustomerName";
                }


                dataGridView1.DataSource =
                    table;


                tabControl1.SelectedIndex =
                    1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "고객 검색 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_UserSelect.Enabled =
                    true;
            }
        }


        // =====================================================
        // 동명이인 고객 선택
        // =====================================================
        private async void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }


            DataRowView view =
                dataGridView1
                .Rows[e.RowIndex]
                .DataBoundItem
                as DataRowView;


            if (view == null)
            {
                return;
            }


            string customerCode =
                view.Row["CustomerCode"]
                .ToString();


            await SelectCustomerAsync(
                customerCode
            );


            tabControl1.SelectedIndex =
                0;
        }


        // =====================================================
        // 고객 상세 조회
        // usp_Customer_SelectByCode
        // =====================================================
        private async Task SelectCustomerAsync(
            string customerCode)
        {
            try
            {
                DataTable table =
                    await GetTableAsync(
                        "usp_Customer_SelectByCode",

                        new SqlParameter(
                            "@CustomerCode",
                            SqlDbType.VarChar,
                            20)
                        {
                            Value =
                                customerCode
                        }
                    );


                if (table.Rows.Count == 0)
                {
                    return;
                }


                DataRow row =
                    table.Rows[0];


                selectedCustomerCode =
                    row["CustomerCode"]
                    .ToString();


                TXT_InfoCode.Text =
                    row["CustomerCode"]
                    .ToString();

                TXT_InfoName.Text =
                    row["CustomerName"]
                    .ToString();

                TXT_InfoResident.Text =
                    row["ResidentNumber"]
                    .ToString();

                TXT_InfoAddress.Text =
                    row["Address"]
                    .ToString();

                TXT_InfoPostal.Text =
                    row["PostalCode"]
                    .ToString();

                TXT_InfoPhone.Text =
                    row["Phone"]
                    .ToString();

                TXT_InfoMobile.Text =
                    row["Mobile"]
                    .ToString();

                TXT_InfoStatus.Text =
                    row["CustomerStatus"]
                    .ToString();


                // 대여 목록과 합계 비동기 실행
                Task historyTask =
                    LoadRentalHistoryAsync(
                        customerCode
                    );

                Task summaryTask =
                    LoadRentalSummaryAsync(
                        customerCode
                    );


                await Task.WhenAll(
                    historyTask,
                    summaryTask
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "고객 정보 조회 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 고객 대여 목록
        // usp_Rental_SelectByCustomer
        // =====================================================
        private async Task LoadRentalHistoryAsync(
            string customerCode)
        {
            DataTable table =
                await GetTableAsync(
                    "usp_Rental_SelectByCustomer",

                    new SqlParameter(
                        "@CustomerCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            customerCode
                    }
                );


            dataGridView2.AutoGenerateColumns =
                true;


            dataGridView2.DataSource =
                table;
        }


        // =====================================================
        // 총 대여료 / 총 연체료
        // usp_Rental_GetCustomerSummary
        // =====================================================
        private async Task LoadRentalSummaryAsync(
            string customerCode)
        {
            DataTable table =
                await GetTableAsync(
                    "usp_Rental_GetCustomerSummary",

                    new SqlParameter(
                        "@CustomerCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            customerCode
                    }
                );


            if (table.Rows.Count == 0)
            {
                return;
            }


            decimal totalRentalFee =
                Convert.ToDecimal(
                    table.Rows[0]
                    ["TotalRentalFee"]
                );


            decimal totalLateFee =
                Convert.ToDecimal(
                    table.Rows[0]
                    ["TotalLateFee"]
                );


            LB_TotalRentalFee.Text =
                totalRentalFee
                .ToString("N0")
                + "원";


            LB_TotalLateFee.Text =
                totalLateFee
                .ToString("N0")
                + "원";
        }


        // =====================================================
        // 대여 목록 클릭
        // DB 작업 없음
        // =====================================================
        private void dataGridView2_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }


            DataRowView view =
                dataGridView2
                .Rows[e.RowIndex]
                .DataBoundItem
                as DataRowView;


            if (view == null)
            {
                return;
            }


            DataRow row =
                view.Row;


            decimal rentalFee =
                Convert.ToDecimal(
                    row["RentalFee"]
                );


            DateTime dueDate =
                Convert.ToDateTime(
                    row["DueDate"]
                );


            LB_RentalFee.Text =
                rentalFee
                .ToString("N0")
                + "원";


            LB_DueDate.Text =
                dueDate.ToString(
                    "yyyy-MM-dd"
                );
        }


        // =====================================================
        // 비디오 대여
        // =====================================================
        private async void BTN_Add_Click(
            object sender,
            EventArgs e)
        {
            if (selectedCustomerCode == "")
            {
                MessageBox.Show(
                    "먼저 고객을 선택해주세요."
                );

                return;
            }


            if (TXT_VideoCode.Text.Trim() == "")
            {
                MessageBox.Show(
                    "비디오 코드를 입력해주세요."
                );

                return;
            }


            try
            {
                BTN_Add.Enabled =
                    false;


                string videoCode =
                    TXT_VideoCode.Text.Trim();


                // =============================================
                // 비디오 전체 조회
                // =============================================
                DataTable videoTable =
                    await GetTableAsync(
                        "usp_Video_SelectAll"
                    );


                DataRow videoRow =
                    null;


                foreach (DataRow row
                    in videoTable.Rows)
                {
                    if (row["VideoCode"]
                        .ToString() ==
                        videoCode)
                    {
                        videoRow =
                            row;

                        break;
                    }
                }


                if (videoRow == null)
                {
                    MessageBox.Show(
                        "존재하지 않는 비디오 코드입니다."
                    );

                    return;
                }


                TXT_VideoTitle.Text =
                    videoRow["VideoTitle"]
                    .ToString();


                DateTime releaseDate =
                    Convert.ToDateTime(
                        videoRow["ReleaseDate"]
                    );


                // =============================================
                // 현재 대여중 여부
                // usp_Rental_CheckCurrent
                // =============================================
                object rentalCountResult =
                    await ExecuteScalarAsync(
                        "usp_Rental_CheckCurrent",

                        new SqlParameter(
                            "@VideoCode",
                            SqlDbType.VarChar,
                            20)
                        {
                            Value =
                                videoCode
                        }
                    );


                int rentalCount =
                    Convert.ToInt32(
                        rentalCountResult
                    );


                if (rentalCount > 0)
                {
                    MessageBox.Show(
                        "현재 대여중인 비디오입니다."
                    );

                    return;
                }


                // =============================================
                // 신프로 정책 조회
                // =============================================
                DataTable newPolicy =
                    await GetTableAsync(
                        "usp_RentalPolicy_SelectByType",

                        new SqlParameter(
                            "@PolicyType",
                            SqlDbType.NVarChar,
                            10)
                        {
                            Value =
                                "신프로"
                        }
                    );


                if (newPolicy.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "신프로 정책이 없습니다."
                    );

                    return;
                }


                int transitionDays =
                    Convert.ToInt32(
                        newPolicy.Rows[0]
                        ["TransitionDays"]
                    );


                int passedDays =
                    (DateTime.Today -
                     releaseDate.Date)
                    .Days;


                string policyType;


                if (passedDays <= transitionDays)
                {
                    policyType =
                        "신프로";
                }
                else
                {
                    policyType =
                        "구프로";
                }


                // =============================================
                // 적용 정책 조회
                // =============================================
                DataTable policy =
                    await GetTableAsync(
                        "usp_RentalPolicy_SelectByType",

                        new SqlParameter(
                            "@PolicyType",
                            SqlDbType.NVarChar,
                            10)
                        {
                            Value =
                                policyType
                        }
                    );


                if (policy.Rows.Count == 0)
                {
                    MessageBox.Show(
                        policyType +
                        " 정책이 없습니다."
                    );

                    return;
                }


                string policyCode =
                    policy.Rows[0]
                    ["PolicyCode"]
                    .ToString();


                int rentalDays =
                    Convert.ToInt32(
                        policy.Rows[0]
                        ["RentalDays"]
                    );


                decimal rentalFee =
                    Convert.ToDecimal(
                        policy.Rows[0]
                        ["RentalFee"]
                    );


                DateTime rentalDate =
                    DateTime.Today;


                DateTime dueDate =
                    rentalDate.AddDays(
                        rentalDays
                    );


                // =============================================
                // 대여 등록
                // usp_Rental_Insert
                // =============================================
                await ExecuteAsync(
                    "usp_Rental_Insert",

                    new SqlParameter(
                        "@VideoCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            videoCode
                    },

                    new SqlParameter(
                        "@PolicyCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            policyCode
                    },

                    new SqlParameter(
                        "@CustomerCode",
                        SqlDbType.VarChar,
                        20)
                    {
                        Value =
                            selectedCustomerCode
                    },

                    new SqlParameter(
                        "@RentalDate",
                        SqlDbType.Date)
                    {
                        Value =
                            rentalDate
                    },

                    new SqlParameter(
                        "@DueDate",
                        SqlDbType.Date)
                    {
                        Value =
                            dueDate
                    }
                );


                LB_RentalFee.Text =
                    rentalFee
                    .ToString("N0")
                    + "원";


                LB_DueDate.Text =
                    dueDate.ToString(
                        "yyyy-MM-dd"
                    );


                MessageBox.Show(
                    "대여가 등록되었습니다.\n" +
                    "구분 : " +
                    policyType +
                    "\n대여료 : " +
                    rentalFee.ToString("N0") +
                    "원\n반납예정일 : " +
                    dueDate.ToString(
                        "yyyy-MM-dd"
                    )
                );


                // 목록 / 합계 동시에 비동기 갱신
                Task historyTask =
                    LoadRentalHistoryAsync(
                        selectedCustomerCode
                    );


                Task summaryTask =
                    LoadRentalSummaryAsync(
                        selectedCustomerCode
                    );


                await Task.WhenAll(
                    historyTask,
                    summaryTask
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "대여 처리 오류\n\n" +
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
        // 반납
        // usp_Rental_Return
        // =====================================================
        private async void BTN_Recall_Click(
            object sender,
            EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show(
                    "반납할 대여내역을 선택해주세요."
                );

                return;
            }


            DataRowView view =
                dataGridView2
                .CurrentRow
                .DataBoundItem
                as DataRowView;


            if (view == null)
            {
                return;
            }


            DataRow row =
                view.Row;


            int rentalCode =
                Convert.ToInt32(
                    row["RentalCode"]
                );


            if (row["ReturnDate"] !=
                DBNull.Value)
            {
                MessageBox.Show(
                    "이미 반납된 비디오입니다."
                );

                return;
            }


            DateTime dueDate =
                Convert.ToDateTime(
                    row["DueDate"]
                );


            decimal lateFee =
                Convert.ToDecimal(
                    row["LateFee"]
                );


            DateTime returnDate =
                DateTime.Today;


            int lateDays =
                0;


            if (returnDate > dueDate)
            {
                lateDays =
                    (returnDate -
                     dueDate)
                    .Days;
            }


            decimal totalLateFee =
                lateDays *
                lateFee;


            try
            {
                BTN_Recall.Enabled =
                    false;


                // =============================================
                // 반납 UPDATE
                // =============================================
                await ExecuteAsync(
                    "usp_Rental_Return",

                    new SqlParameter(
                        "@RentalCode",
                        SqlDbType.Int)
                    {
                        Value =
                            rentalCode
                    },

                    new SqlParameter(
                        "@ReturnDate",
                        SqlDbType.Date)
                    {
                        Value =
                            returnDate
                    }
                );


                MessageBox.Show(
                    "반납되었습니다.\n" +
                    "연체일수 : " +
                    lateDays +
                    "일\n연체료 : " +
                    totalLateFee
                    .ToString("N0") +
                    "원"
                );


                // 다시 비동기로 조회
                Task historyTask =
                    LoadRentalHistoryAsync(
                        selectedCustomerCode
                    );


                Task summaryTask =
                    LoadRentalSummaryAsync(
                        selectedCustomerCode
                    );


                await Task.WhenAll(
                    historyTask,
                    summaryTask
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "반납 처리 오류\n\n" +
                    ex.Message
                );
            }
            finally
            {
                BTN_Recall.Enabled =
                    true;
            }
        }
    }
}