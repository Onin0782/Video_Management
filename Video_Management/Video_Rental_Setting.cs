using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Rental_Setting : Form
    {
        // =====================================================
        // DB 연결
        // =====================================================
        private string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";


        public Video_Rental_Setting()
        {
            InitializeComponent();

            // 이벤트 확실하게 연결
            this.Load -= Video_Rental_Setting_Load;
            this.Load += Video_Rental_Setting_Load;

            BTN_Update.Click -= BTN_Update_Click;
            BTN_Update.Click += BTN_Update_Click;
        }


        // =====================================================
        // 폼 로드
        // =====================================================
        private async void Video_Rental_Setting_Load(
            object sender,
            EventArgs e)
        {
            await LoadPolicyAsync();
        }


        // =====================================================
        // 대여 정책 조회
        // usp_RentalPolicy_SelectAll
        // =====================================================
        private async Task LoadPolicyAsync()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd =
                        new SqlCommand(
                            "usp_RentalPolicy_SelectAll",
                            conn))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;


                        // 비동기 연결
                        await conn.OpenAsync();


                        // 비동기 SELECT
                        using (SqlDataReader reader =
                            await cmd.ExecuteReaderAsync())
                        {
                            bool policyExists =
                                false;


                            while (await reader.ReadAsync())
                            {
                                policyExists = true;


                                string type =
                                    reader["PolicyType"]
                                    .ToString()
                                    .Trim();


                                // =============================
                                // 신프로
                                // =============================
                                if (type == "신프로")
                                {
                                    if (reader["TransitionDays"]
                                        != DBNull.Value)
                                    {
                                        TXT_NewTransitionDays.Text =
                                            reader["TransitionDays"]
                                            .ToString();
                                    }
                                    else
                                    {
                                        TXT_NewTransitionDays.Text =
                                            "";
                                    }


                                    TXT_NewRentalDays.Text =
                                        reader["RentalDays"]
                                        .ToString();


                                    TXT_NewRentalFee.Text =
                                        reader["RentalFee"]
                                        .ToString();


                                    TXT_NewLateFee.Text =
                                        reader["LateFee"]
                                        .ToString();
                                }


                                // =============================
                                // 구프로
                                // =============================
                                else if (type == "구프로")
                                {
                                    TXT_OldRentalDays.Text =
                                        reader["RentalDays"]
                                        .ToString();


                                    TXT_OldRentalFee.Text =
                                        reader["RentalFee"]
                                        .ToString();


                                    TXT_OldLateFee.Text =
                                        reader["LateFee"]
                                        .ToString();
                                }
                            }


                            if (policyExists == false)
                            {
                                MessageBox.Show(
                                    "대여 정책 데이터가 없습니다."
                                );
                            }
                        }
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
        private async void BTN_Update_Click(
            object sender,
            EventArgs e)
        {
            // =============================================
            // 입력값 저장 변수
            // =============================================
            int newTransitionDays;
            int newRentalDays;

            decimal newRentalFee;
            decimal newLateFee;

            int oldRentalDays;

            decimal oldRentalFee;
            decimal oldLateFee;


            // =============================================
            // 신프로 전환기간 검사
            // =============================================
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


            // =============================================
            // 신프로 대여기간 검사
            // =============================================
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


            // =============================================
            // 신프로 대여료 검사
            // =============================================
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


            // =============================================
            // 신프로 연체료 검사
            // =============================================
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


            // =============================================
            // 구프로 대여기간 검사
            // =============================================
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


            // =============================================
            // 구프로 대여료 검사
            // =============================================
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


            // =============================================
            // 구프로 연체료 검사
            // =============================================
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


            // =============================================
            // 음수 방지
            // =============================================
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
                BTN_Update.Enabled =
                    false;


                // =============================================
                // 신프로 수정
                // =============================================
                await UpdatePolicyAsync(
                    "신프로",
                    newTransitionDays,
                    newRentalDays,
                    newRentalFee,
                    newLateFee
                );


                // =============================================
                // 구프로 수정
                // TransitionDays는 NULL
                // =============================================
                await UpdatePolicyAsync(
                    "구프로",
                    null,
                    oldRentalDays,
                    oldRentalFee,
                    oldLateFee
                );


                MessageBox.Show(
                    "대여 정책이 수정되었습니다."
                );


                // 수정 후 다시 비동기로 조회
                await LoadPolicyAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "대여 정책 수정 오류\n\n" +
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
        // 정책 수정 공통 비동기 함수
        // usp_RentalPolicy_Update
        // =====================================================
        private async Task UpdatePolicyAsync(
            string policyType,
            int? transitionDays,
            int rentalDays,
            decimal rentalFee,
            decimal lateFee)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand(
                        "usp_RentalPolicy_Update",
                        conn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;


                    // 정책 구분
                    cmd.Parameters.Add(
                        "@PolicyType",
                        SqlDbType.NVarChar,
                        10
                    ).Value =
                        policyType;


                    // 전환 기간
                    SqlParameter transitionParam =
                        cmd.Parameters.Add(
                            "@TransitionDays",
                            SqlDbType.Int
                        );


                    if (transitionDays.HasValue)
                    {
                        transitionParam.Value =
                            transitionDays.Value;
                    }
                    else
                    {
                        transitionParam.Value =
                            DBNull.Value;
                    }


                    // 대여 기간
                    cmd.Parameters.Add(
                        "@RentalDays",
                        SqlDbType.Int
                    ).Value =
                        rentalDays;


                    // 대여료
                    SqlParameter rentalFeeParam =
                        cmd.Parameters.Add(
                            "@RentalFee",
                            SqlDbType.Decimal
                        );

                    rentalFeeParam.Precision = 10;
                    rentalFeeParam.Scale = 0;

                    rentalFeeParam.Value =
                        rentalFee;


                    // 연체료
                    SqlParameter lateFeeParam =
                        cmd.Parameters.Add(
                            "@LateFee",
                            SqlDbType.Decimal
                        );

                    lateFeeParam.Precision = 10;
                    lateFeeParam.Scale = 0;

                    lateFeeParam.Value =
                        lateFee;


                    // 비동기 DB 연결
                    await conn.OpenAsync();


                    // 비동기 UPDATE
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
    }
}