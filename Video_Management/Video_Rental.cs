using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Rental : Form
    {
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
        // 고객 검색
        // =====================================================
        private void BTN_UserSelect_Click(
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


            DataTable table =
                DB.GetTable(
                    "usp_Customer_Search",

                    new SqlParameter(
                        "@CustomerName",
                        TXT_SearchName.Text.Trim()),

                    new SqlParameter(
                        "@CustomerCode",
                        TXT_SearchCode.Text.Trim()),

                    new SqlParameter(
                        "@Phone",
                        TXT_SearchPhone.Text.Trim()),

                    new SqlParameter(
                        "@Mobile",
                        TXT_SearchMobile.Text.Trim())
                );


            if (table.Rows.Count == 0)
            {
                MessageBox.Show(
                    "해당 고객을 찾을 수 없습니다."
                );

                return;
            }


            if (table.Rows.Count == 1)
            {
                SelectCustomer(
                    table.Rows[0]["CustomerCode"]
                    .ToString()
                );

                return;
            }


            // 동명이인
            dataGridView1.AutoGenerateColumns = false;

            if (dataGridView1.Columns.Count >= 2)
            {
                dataGridView1.Columns[0]
                    .DataPropertyName =
                    "CustomerCode";

                dataGridView1.Columns[1]
                    .DataPropertyName =
                    "CustomerName";
            }

            dataGridView1.DataSource = table;

            tabControl1.SelectedIndex = 1;
        }


        // =====================================================
        // 동명이인 고객 선택
        // =====================================================
        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            DataRowView view =
                dataGridView1
                .Rows[e.RowIndex]
                .DataBoundItem as DataRowView;


            if (view == null)
                return;


            string customerCode =
                view.Row["CustomerCode"]
                .ToString();


            SelectCustomer(customerCode);

            tabControl1.SelectedIndex = 0;
        }


        // =====================================================
        // 고객 선택
        // =====================================================
        private void SelectCustomer(
            string customerCode)
        {
            DataTable table =
                DB.GetTable(
                    "usp_Customer_SelectByCode",

                    new SqlParameter(
                        "@CustomerCode",
                        customerCode)
                );


            if (table.Rows.Count == 0)
                return;


            DataRow row =
                table.Rows[0];


            selectedCustomerCode =
                row["CustomerCode"].ToString();


            TXT_InfoCode.Text =
                row["CustomerCode"].ToString();

            TXT_InfoName.Text =
                row["CustomerName"].ToString();

            TXT_InfoResident.Text =
                row["ResidentNumber"].ToString();

            TXT_InfoAddress.Text =
                row["Address"].ToString();

            TXT_InfoPostal.Text =
                row["PostalCode"].ToString();

            TXT_InfoPhone.Text =
                row["Phone"].ToString();

            TXT_InfoMobile.Text =
                row["Mobile"].ToString();

            TXT_InfoStatus.Text =
                row["CustomerStatus"].ToString();


            LoadRentalHistory(customerCode);
            LoadRentalSummary(customerCode);
        }


        // =====================================================
        // 대여 목록
        // =====================================================
        private void LoadRentalHistory(
            string customerCode)
        {
            DataTable table =
                DB.GetTable(
                    "usp_Rental_SelectByCustomer",

                    new SqlParameter(
                        "@CustomerCode",
                        customerCode)
                );


            dataGridView2.AutoGenerateColumns = true;
            dataGridView2.DataSource = table;
        }


        // =====================================================
        // 총 대여료 / 총 연체료
        // =====================================================
        private void LoadRentalSummary(
            string customerCode)
        {
            DataTable table =
                DB.GetTable(
                    "usp_Rental_GetCustomerSummary",

                    new SqlParameter(
                        "@CustomerCode",
                        customerCode)
                );


            if (table.Rows.Count == 0)
                return;


            decimal totalRentalFee =
                Convert.ToDecimal(
                    table.Rows[0]["TotalRentalFee"]
                );


            decimal totalLateFee =
                Convert.ToDecimal(
                    table.Rows[0]["TotalLateFee"]
                );


            LB_TotalRentalFee.Text =
                totalRentalFee.ToString("N0")
                + "원";


            LB_TotalLateFee.Text =
                totalLateFee.ToString("N0")
                + "원";
        }


        // =====================================================
        // 대여 목록 클릭
        // =====================================================
        private void dataGridView2_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            DataRowView view =
                dataGridView2.Rows[e.RowIndex]
                .DataBoundItem as DataRowView;


            if (view == null)
                return;


            DataRow row = view.Row;


            decimal rentalFee =
                Convert.ToDecimal(
                    row["RentalFee"]
                );


            DateTime dueDate =
                Convert.ToDateTime(
                    row["DueDate"]
                );


            LB_RentalFee.Text =
                rentalFee.ToString("N0")
                + "원";


            LB_DueDate.Text =
                dueDate.ToString(
                    "yyyy-MM-dd"
                );
        }


        // =====================================================
        // 비디오 대여
        // =====================================================
        private void BTN_Add_Click(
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


            string videoCode =
                TXT_VideoCode.Text.Trim();


            // -----------------------------------------------
            // 비디오 찾기
            // 현재 SQL 파일에 SelectByCode가 없으므로
            // SelectAll 결과에서 찾음
            // -----------------------------------------------
            DataTable videoTable =
                DB.GetTable(
                    "usp_Video_SelectAll"
                );


            DataRow videoRow = null;


            foreach (DataRow row
                in videoTable.Rows)
            {
                if (row["VideoCode"]
                    .ToString() == videoCode)
                {
                    videoRow = row;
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
                videoRow["VideoTitle"].ToString();


            DateTime releaseDate =
                Convert.ToDateTime(
                    videoRow["ReleaseDate"]
                );


            // -----------------------------------------------
            // 현재 대여중인지 확인
            // -----------------------------------------------
            object rentalCountResult =
                DB.Scalar(
                    "usp_Rental_CheckCurrent",

                    new SqlParameter(
                        "@VideoCode",
                        videoCode)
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


            // -----------------------------------------------
            // 신프로 정책 조회
            // -----------------------------------------------
            DataTable newPolicy =
                DB.GetTable(
                    "usp_RentalPolicy_SelectByType",

                    new SqlParameter(
                        "@PolicyType",
                        "신프로")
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
                 releaseDate.Date).Days;


            string policyType;


            if (passedDays <= transitionDays)
                policyType = "신프로";
            else
                policyType = "구프로";


            // -----------------------------------------------
            // 적용 정책 조회
            // -----------------------------------------------
            DataTable policy =
                DB.GetTable(
                    "usp_RentalPolicy_SelectByType",

                    new SqlParameter(
                        "@PolicyType",
                        policyType)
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
                policy.Rows[0]["PolicyCode"]
                .ToString();


            int rentalDays =
                Convert.ToInt32(
                    policy.Rows[0]["RentalDays"]
                );


            decimal rentalFee =
                Convert.ToDecimal(
                    policy.Rows[0]["RentalFee"]
                );


            DateTime rentalDate =
                DateTime.Today;


            DateTime dueDate =
                rentalDate.AddDays(
                    rentalDays
                );


            // -----------------------------------------------
            // 대여 INSERT
            // -----------------------------------------------
            DB.Execute(
                "usp_Rental_Insert",

                new SqlParameter(
                    "@VideoCode",
                    videoCode),

                new SqlParameter(
                    "@PolicyCode",
                    policyCode),

                new SqlParameter(
                    "@CustomerCode",
                    selectedCustomerCode),

                new SqlParameter(
                    "@RentalDate",
                    rentalDate),

                new SqlParameter(
                    "@DueDate",
                    dueDate)
            );


            LB_RentalFee.Text =
                rentalFee.ToString("N0")
                + "원";


            LB_DueDate.Text =
                dueDate.ToString(
                    "yyyy-MM-dd"
                );


            MessageBox.Show(
                "대여가 등록되었습니다.\n" +
                "구분 : " + policyType +
                "\n대여료 : " +
                rentalFee.ToString("N0") +
                "원\n반납예정일 : " +
                dueDate.ToString("yyyy-MM-dd")
            );


            LoadRentalHistory(
                selectedCustomerCode
            );


            LoadRentalSummary(
                selectedCustomerCode
            );
        }


        // =====================================================
        // 반납
        // =====================================================
        private void BTN_Recall_Click(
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
                dataGridView2.CurrentRow
                .DataBoundItem as DataRowView;


            if (view == null)
                return;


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


            int lateDays = 0;


            if (returnDate > dueDate)
            {
                lateDays =
                    (returnDate - dueDate)
                    .Days;
            }


            decimal totalLateFee =
                lateDays * lateFee;


            DB.Execute(
                "usp_Rental_Return",

                new SqlParameter(
                    "@RentalCode",
                    rentalCode),

                new SqlParameter(
                    "@ReturnDate",
                    returnDate)
            );


            MessageBox.Show(
                "반납되었습니다.\n" +
                "연체일수 : " +
                lateDays +
                "일\n연체료 : " +
                totalLateFee.ToString("N0")
                + "원"
            );


            LoadRentalHistory(
                selectedCustomerCode
            );


            LoadRentalSummary(
                selectedCustomerCode
            );
        }
    }
}