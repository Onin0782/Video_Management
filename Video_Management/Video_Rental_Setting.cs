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

            // Load 이벤트 확실하게 연결
            this.Load -= Video_Rental_Setting_Load;
            this.Load += Video_Rental_Setting_Load;

            // 수정 버튼 이벤트 확실하게 연결
            BTN_Update.Click -= BTN_Update_Click;
            BTN_Update.Click += BTN_Update_Click;
        }


        // =====================================================
        // 폼 로드
        // =====================================================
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
            try
            {
                DataTable table =
                    DB.GetTable(
                        "usp_RentalPolicy_SelectAll"
                    );


                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "대여 정책 데이터가 없습니다."
                    );

                    return;
                }


                foreach (DataRow row in table.Rows)
                {
                    string type =
                        row["PolicyType"]
                        .ToString()
                        .Trim();


                    // =========================================
                    // 신프로
                    // =========================================
                    if (type == "신프로")
                    {
                        if (row["TransitionDays"] != DBNull.Value)
                        {
                            TXT_NewTransitionDays.Text =
                                row["TransitionDays"]
                                .ToString();
                        }
                        else
                        {
                            TXT_NewTransitionDays.Text = "";
                        }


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


                    // =========================================
                    // 구프로
                    // =========================================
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    "대여 정책 불러오기 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 수정 버튼
        // =====================================================
        private void BTN_Update_Click(
            object sender,
            EventArgs e)
        {
            // =========================================
            // 값 선언
            // =========================================
            int newTransitionDays;
            int newRentalDays;

            decimal newRentalFee;
            decimal newLateFee;

            int oldRentalDays;

            decimal oldRentalFee;
            decimal oldLateFee;


            // =========================================
            // 입력값 검사
            // =========================================
            if (!int.TryParse(
                TXT_NewTransitionDays.Text.Trim(),
                out newTransitionDays))
            {
                MessageBox.Show(
                    "신프로 전환기간을 숫자로 입력해주세요."
                );

                TXT_NewTransitionDays.Focus();

                return;
            }


            if (!int.TryParse(
                TXT_NewRentalDays.Text.Trim(),
                out newRentalDays))
            {
                MessageBox.Show(
                    "신프로 대여기간을 숫자로 입력해주세요."
                );

                TXT_NewRentalDays.Focus();

                return;
            }


            if (!decimal.TryParse(
                TXT_NewRentalFee.Text.Trim(),
                out newRentalFee))
            {
                MessageBox.Show(
                    "신프로 대여료를 숫자로 입력해주세요."
                );

                TXT_NewRentalFee.Focus();

                return;
            }


            if (!decimal.TryParse(
                TXT_NewLateFee.Text.Trim(),
                out newLateFee))
            {
                MessageBox.Show(
                    "신프로 연체료를 숫자로 입력해주세요."
                );

                TXT_NewLateFee.Focus();

                return;
            }


            if (!int.TryParse(
                TXT_OldRentalDays.Text.Trim(),
                out oldRentalDays))
            {
                MessageBox.Show(
                    "구프로 대여기간을 숫자로 입력해주세요."
                );

                TXT_OldRentalDays.Focus();

                return;
            }


            if (!decimal.TryParse(
                TXT_OldRentalFee.Text.Trim(),
                out oldRentalFee))
            {
                MessageBox.Show(
                    "구프로 대여료를 숫자로 입력해주세요."
                );

                TXT_OldRentalFee.Focus();

                return;
            }


            if (!decimal.TryParse(
                TXT_OldLateFee.Text.Trim(),
                out oldLateFee))
            {
                MessageBox.Show(
                    "구프로 연체료를 숫자로 입력해주세요."
                );

                TXT_OldLateFee.Focus();

                return;
            }


            // =========================================
            // 음수 방지
            // =========================================
            if (newTransitionDays < 0 ||
                newRentalDays < 0 ||
                newRentalFee < 0 ||
                newLateFee < 0 ||
                oldRentalDays < 0 ||
                oldRentalFee < 0 ||
                oldLateFee < 0)
            {
                MessageBox.Show(
                    "0보다 작은 값은 입력할 수 없습니다."
                );

                return;
            }


            try
            {
                // =====================================
                // 신프로 수정
                // =====================================
                DB.Execute(
                    "usp_RentalPolicy_Update",

                    new SqlParameter(
                        "@PolicyType",
                        SqlDbType.NVarChar,
                        10)
                    {
                        Value = "신프로"
                    },

                    new SqlParameter(
                        "@TransitionDays",
                        SqlDbType.Int)
                    {
                        Value =
                            newTransitionDays
                    },

                    new SqlParameter(
                        "@RentalDays",
                        SqlDbType.Int)
                    {
                        Value =
                            newRentalDays
                    },

                    new SqlParameter(
                        "@RentalFee",
                        SqlDbType.Decimal)
                    {
                        Value =
                            newRentalFee
                    },

                    new SqlParameter(
                        "@LateFee",
                        SqlDbType.Decimal)
                    {
                        Value =
                            newLateFee
                    }
                );


                // =====================================
                // 구프로 수정
                // =====================================
                DB.Execute(
                    "usp_RentalPolicy_Update",

                    new SqlParameter(
                        "@PolicyType",
                        SqlDbType.NVarChar,
                        10)
                    {
                        Value = "구프로"
                    },

                    new SqlParameter(
                        "@TransitionDays",
                        SqlDbType.Int)
                    {
                        Value =
                            DBNull.Value
                    },

                    new SqlParameter(
                        "@RentalDays",
                        SqlDbType.Int)
                    {
                        Value =
                            oldRentalDays
                    },

                    new SqlParameter(
                        "@RentalFee",
                        SqlDbType.Decimal)
                    {
                        Value =
                            oldRentalFee
                    },

                    new SqlParameter(
                        "@LateFee",
                        SqlDbType.Decimal)
                    {
                        Value =
                            oldLateFee
                    }
                );


                MessageBox.Show(
                    "대여 정책이 수정되었습니다."
                );


                // 저장 후 DB값 다시 불러오기
                LoadPolicy();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "대여 정책 수정 오류\n\n" +
                    ex.Message
                );
            }
        }
    }
}