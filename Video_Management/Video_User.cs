using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_User : Form
    {
        public Video_User()
        {
            InitializeComponent();
        }


        private void Video_User_Load(
            object sender,
            EventArgs e)
        {
            LoadUser();
        }


        // =====================================================
        // 고객 전체 조회
        // =====================================================
        private void LoadUser()
        {
            DataTable table =
                DB.GetTable(
                    "usp_Customer_SelectAll"
                );


            DGV_User.AutoGenerateColumns = false;

            if (DGV_User.Columns.Count >= 9)
            {
                DGV_User.Columns[0].DataPropertyName =
                    "CustomerCode";

                DGV_User.Columns[1].DataPropertyName =
                    "CustomerName";

                DGV_User.Columns[2].DataPropertyName =
                    "ResidentNumber";

                DGV_User.Columns[3].DataPropertyName =
                    "CustomerStatus";

                DGV_User.Columns[4].DataPropertyName =
                    "Gender";

                DGV_User.Columns[5].DataPropertyName =
                    "Phone";

                DGV_User.Columns[6].DataPropertyName =
                    "Mobile";

                DGV_User.Columns[7].DataPropertyName =
                    "Address";

                DGV_User.Columns[8].DataPropertyName =
                    "PostalCode";
            }


            DGV_User.DataSource = table;

            lb_Usercount.Text =
                table.Rows.Count + "개";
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

            TXT_CustomerCode.ReadOnly = false;
        }


        // =====================================================
        // 고객 선택
        // =====================================================
        private void DGV_User_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;


            DataRowView view =
                DGV_User.Rows[e.RowIndex]
                .DataBoundItem as DataRowView;


            if (view == null)
                return;


            DataRow row = view.Row;


            TXT_CustomerCode.Text =
                row["CustomerCode"].ToString();

            TXT_CustomerName.Text =
                row["CustomerName"].ToString();

            TXT_ResidentNumber.Text =
                row["ResidentNumber"].ToString();

            TXT_CustomerStatus.Text =
                row["CustomerStatus"].ToString();

            TXT_Gender.Text =
                row["Gender"].ToString();

            TXT_homePhone.Text =
                row["Phone"].ToString();

            TXT_Mobile.Text =
                row["Mobile"].ToString();

            TXT_Address.Text =
                row["Address"].ToString();

            TXT_PostalCode.Text =
                row["PostalCode"].ToString();


            TXT_CustomerCode.ReadOnly = true;
        }


        // =====================================================
        // 고객 추가
        // =====================================================
        private void BTN_Add_Click(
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


            DB.Execute(
                "usp_Customer_Insert",

                new SqlParameter(
                    "@CustomerCode",
                    TXT_CustomerCode.Text.Trim()),

                new SqlParameter(
                    "@CustomerName",
                    TXT_CustomerName.Text.Trim()),

                new SqlParameter(
                    "@ResidentNumber",
                    TXT_ResidentNumber.Text.Trim()),

                new SqlParameter(
                    "@Address",
                    TXT_Address.Text.Trim()),

                new SqlParameter(
                    "@Gender",
                    TXT_Gender.Text.Trim()),

                new SqlParameter(
                    "@PostalCode",
                    TXT_PostalCode.Text.Trim()),

                new SqlParameter(
                    "@Phone",
                    TXT_homePhone.Text.Trim()),

                new SqlParameter(
                    "@Mobile",
                    string.IsNullOrWhiteSpace(
                        TXT_Mobile.Text)
                        ? (object)DBNull.Value
                        : TXT_Mobile.Text.Trim()),

                new SqlParameter(
                    "@CustomerStatus",
                    TXT_CustomerStatus.Text.Trim())
            );


            MessageBox.Show(
                "고객이 추가되었습니다."
            );

            LoadUser();
            ClearInput();
        }


        // =====================================================
        // 고객 수정
        // =====================================================
        private void BTN_Save_Click(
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


            DB.Execute(
                "usp_Customer_Update",

                new SqlParameter(
                    "@CustomerCode",
                    TXT_CustomerCode.Text.Trim()),

                new SqlParameter(
                    "@CustomerName",
                    TXT_CustomerName.Text.Trim()),

                new SqlParameter(
                    "@ResidentNumber",
                    TXT_ResidentNumber.Text.Trim()),

                new SqlParameter(
                    "@Address",
                    TXT_Address.Text.Trim()),

                new SqlParameter(
                    "@Gender",
                    TXT_Gender.Text.Trim()),

                new SqlParameter(
                    "@PostalCode",
                    TXT_PostalCode.Text.Trim()),

                new SqlParameter(
                    "@Phone",
                    TXT_homePhone.Text.Trim()),

                new SqlParameter(
                    "@Mobile",
                    string.IsNullOrWhiteSpace(
                        TXT_Mobile.Text)
                        ? (object)DBNull.Value
                        : TXT_Mobile.Text.Trim()),

                new SqlParameter(
                    "@CustomerStatus",
                    TXT_CustomerStatus.Text.Trim())
            );


            MessageBox.Show(
                "고객 정보가 수정되었습니다."
            );

            LoadUser();
            ClearInput();
        }


        // =====================================================
        // 고객 삭제
        // =====================================================
        private void BTN_Delete_Click(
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
                return;


            DB.Execute(
                "usp_Customer_Delete",

                new SqlParameter(
                    "@CustomerCode",
                    TXT_CustomerCode.Text.Trim())
            );


            MessageBox.Show(
                "고객이 삭제되었습니다."
            );

            LoadUser();
            ClearInput();
        }


        private void BTN_Cancel_Click(
            object sender,
            EventArgs e)
        {
            ClearInput();
        }


        private void BTN_Exit_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}