using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Rental_Setting : Form
    {
        public Video_Rental_Setting()
        {
            InitializeComponent();
        }


        private void Video_Rental_Setting_Load(
            object sender,
            EventArgs e)
        {
            LoadPolicy();
        }


        // =====================================================
        // 정책 불러오기
        // =====================================================
        private void LoadPolicy()
        {
            DataTable table =
                DB.GetTable(
                    "usp_RentalPolicy_SelectAll"
                );


            foreach (DataRow row
                in table.Rows)
            {
                string type =
                    row["PolicyType"]
                    .ToString();


                if (type == "신프로")
                {
                    TXT_NewTransitionDays.Text =
                        row["TransitionDays"]
                        .ToString();

                    TXT_NewRentalDays.Text =
                        row["RentalDays"]
                        .ToString();

                    TXT_NewRentalFee.Text =
                        row["RentalFee"]
                        .ToString();

                    TXT_NewLateFee.Text =
                        row["LateFee"]
                        .ToString();
                }


                else if (type == "구프로")
                {
                    TXT_OldRentalDays.Text =
                        row["RentalDays"]
                        .ToString();

                    TXT_OldRentalFee.Text =
                        row["RentalFee"]
                        .ToString();

                    TXT_OldLateFee.Text =
                        row["LateFee"]
                        .ToString();
                }
            }
        }


        // =====================================================
        // 폼 닫을 때 저장
        // =====================================================
        private void Video_Rental_Setting_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            int transitionDays;
            int newRentalDays;
            decimal newRentalFee;
            decimal newLateFee;

            int oldRentalDays;
            decimal oldRentalFee;
            decimal oldLateFee;


            if (!int.TryParse(
                    TXT_NewTransitionDays.Text,
                    out transitionDays) ||

                !int.TryParse(
                    TXT_NewRentalDays.Text,
                    out newRentalDays) ||

                !decimal.TryParse(
                    TXT_NewRentalFee.Text,
                    out newRentalFee) ||

                !decimal.TryParse(
                    TXT_NewLateFee.Text,
                    out newLateFee) ||

                !int.TryParse(
                    TXT_OldRentalDays.Text,
                    out oldRentalDays) ||

                !decimal.TryParse(
                    TXT_OldRentalFee.Text,
                    out oldRentalFee) ||

                !decimal.TryParse(
                    TXT_OldLateFee.Text,
                    out oldLateFee))
            {
                MessageBox.Show(
                    "숫자를 올바르게 입력해주세요."
                );

                e.Cancel = true;

                return;
            }


            // 신프로
            DB.Execute(
                "usp_RentalPolicy_Update",

                new SqlParameter(
                    "@PolicyType",
                    "신프로"),

                new SqlParameter(
                    "@TransitionDays",
                    transitionDays),

                new SqlParameter(
                    "@RentalDays",
                    newRentalDays),

                new SqlParameter(
                    "@RentalFee",
                    newRentalFee),

                new SqlParameter(
                    "@LateFee",
                    newLateFee)
            );


            // 구프로
            DB.Execute(
                "usp_RentalPolicy_Update",

                new SqlParameter(
                    "@PolicyType",
                    "구프로"),

                new SqlParameter(
                    "@TransitionDays",
                    DBNull.Value),

                new SqlParameter(
                    "@RentalDays",
                    oldRentalDays),

                new SqlParameter(
                    "@RentalFee",
                    oldRentalFee),

                new SqlParameter(
                    "@LateFee",
                    oldLateFee)
            );
        }
    }
}