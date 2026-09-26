using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Setting_Excel : Form
    {
        public Video_Setting_Excel()
        {
            InitializeComponent();


            // 이벤트 중복 방지 후 다시 연결
            this.Load -= Video_Setting_Exel_Load;
            this.Load += Video_Setting_Exel_Load;

            BTN_VideoList.Click -= BTN_VideoList_Click;
            BTN_VideoList.Click += BTN_VideoList_Click;

            BTN_RentalStatus.Click -= BTN_RentalStatus_Click;
            BTN_RentalStatus.Click += BTN_RentalStatus_Click;
        }


        // =====================================================
        // 폼 로드
        // =====================================================
        private void Video_Setting_Exel_Load(
            object sender,
            EventArgs e)
        {
            LoadGenre();
        }


        // =====================================================
        // 장르 ComboBox 불러오기
        // =====================================================
        private void LoadGenre()
        {
            try
            {
                DataTable table =
                    DB.GetTable(
                        "usp_Video_SelectAll"
                    );


                CB_Genre.Items.Clear();

                CB_Genre.Items.Add("전체");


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
                    CB_Genre.SelectedIndex = 0;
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
        // CSV 저장 공통 함수
        // =====================================================
        private void SaveCSV(
            DataTable table,
            string fileName)
        {
            SaveFileDialog saveFile =
                new SaveFileDialog();


            saveFile.Title =
                "파일 저장";


            saveFile.Filter =
                "CSV 파일 (*.csv)|*.csv";


            saveFile.FileName =
                fileName;


            if (saveFile.ShowDialog()
                != DialogResult.OK)
            {
                return;
            }


            try
            {
                using (StreamWriter writer =
                    new StreamWriter(
                        saveFile.FileName,
                        false,
                        new UTF8Encoding(true)))
                {
                    // =========================================
                    // 첫 번째 줄 : 컬럼명
                    // =========================================
                    for (int i = 0;
                        i < table.Columns.Count;
                        i++)
                    {
                        string columnName =
                            table.Columns[i]
                            .ColumnName;


                        columnName =
                            columnName.Replace(
                                "\"",
                                "\"\""
                            );


                        writer.Write(
                            "\"" +
                            columnName +
                            "\""
                        );


                        if (i <
                            table.Columns.Count - 1)
                        {
                            writer.Write(",");
                        }
                    }


                    writer.WriteLine();


                    // =========================================
                    // 데이터
                    // =========================================
                    foreach (DataRow row
                        in table.Rows)
                    {
                        for (int i = 0;
                            i < table.Columns.Count;
                            i++)
                        {
                            string value = "";


                            if (row[i] != DBNull.Value &&
                                row[i] != null)
                            {
                                // 날짜 형식
                                if (row[i] is DateTime)
                                {
                                    value =
                                        Convert.ToDateTime(
                                            row[i]
                                        ).ToString(
                                            "yyyy-MM-dd"
                                        );
                                }
                                else
                                {
                                    value =
                                        row[i]
                                        .ToString();
                                }
                            }


                            value =
                                value.Replace(
                                    "\"",
                                    "\"\""
                                );


                            writer.Write(
                                "\"" +
                                value +
                                "\""
                            );


                            if (i <
                                table.Columns.Count - 1)
                            {
                                writer.Write(",");
                            }
                        }


                        writer.WriteLine();
                    }
                }


                MessageBox.Show(
                    "파일이 저장되었습니다."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "파일 저장 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 비디오 목록 출력
        // usp_Video_SelectByGenre
        // =====================================================
        private void BTN_VideoList_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string genre =
                    CB_Genre.Text;


                if (string.IsNullOrWhiteSpace(
                    genre))
                {
                    genre = "전체";
                }


                DataTable table =
                    DB.GetTable(
                        "usp_Video_SelectByGenre",

                        new SqlParameter(
                            "@Genre",
                            SqlDbType.NVarChar,
                            50)
                        {
                            Value = genre
                        }
                    );


                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "출력할 비디오가 없습니다."
                    );

                    return;
                }


                // 컬럼명을 한글로 변경
                table.Columns["VideoCode"]
                    .ColumnName =
                    "비디오코드";

                table.Columns["VideoTitle"]
                    .ColumnName =
                    "비디오제목";

                table.Columns["VideoGenre"]
                    .ColumnName =
                    "장르";

                table.Columns["MainActor"]
                    .ColumnName =
                    "주연배우";

                table.Columns["Director"]
                    .ColumnName =
                    "감독";

                table.Columns["Production"]
                    .ColumnName =
                    "제작및배급";

                table.Columns["ReleaseDate"]
                    .ColumnName =
                    "출시일";


                SaveCSV(
                    table,
                    "비디오목록_" +
                    genre +
                    ".csv"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "비디오 목록 출력 오류\n\n" +
                    ex.Message
                );
            }
        }


        // =====================================================
        // 현재 대여 현황 출력
        // usp_Rental_Current
        // =====================================================
        private void BTN_RentalStatus_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string genre =
                    CB_Genre.Text;


                if (string.IsNullOrWhiteSpace(
                    genre))
                {
                    genre = "전체";
                }


                DataTable table =
                    DB.GetTable(
                        "usp_Rental_Current",

                        new SqlParameter(
                            "@Genre",
                            SqlDbType.NVarChar,
                            50)
                        {
                            Value = genre
                        },

                        new SqlParameter(
                            "@CustomerStatus",
                            SqlDbType.NVarChar,
                            20)
                        {
                            Value = "전체"
                        }
                    );


                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "현재 대여중인 비디오가 없습니다."
                    );

                    return;
                }


                // 컬럼명 한글 변경
                table.Columns["RentalCode"]
                    .ColumnName =
                    "대여코드";

                table.Columns["VideoCode"]
                    .ColumnName =
                    "비디오코드";

                table.Columns["VideoTitle"]
                    .ColumnName =
                    "비디오제목";

                table.Columns["VideoGenre"]
                    .ColumnName =
                    "장르";

                table.Columns["CustomerCode"]
                    .ColumnName =
                    "고객코드";

                table.Columns["CustomerName"]
                    .ColumnName =
                    "고객명";

                table.Columns["CustomerStatus"]
                    .ColumnName =
                    "고객신분";

                table.Columns["RentalDate"]
                    .ColumnName =
                    "대여일";

                table.Columns["DueDate"]
                    .ColumnName =
                    "반납예정일";


                SaveCSV(
                    table,
                    "대여현황_" +
                    genre +
                    ".csv"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "대여 현황 출력 오류\n\n" +
                    ex.Message
                );
            }
        }
    }
}