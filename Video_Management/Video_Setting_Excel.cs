using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Setting_Excel : Form
    {
        // =====================================================
        // DB 연결 문자열
        // DB.cs 사용 안 함
        // =====================================================
        private string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";


        public Video_Setting_Excel()
        {
            InitializeComponent();


            // 이벤트 중복 방지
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
        private async void Video_Setting_Exel_Load(
            object sender,
            EventArgs e)
        {
            await LoadGenreAsync();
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


                    // DB 비동기 연결
                    await conn.OpenAsync();


                    // SELECT 비동기 실행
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
        // 장르 ComboBox 조회
        // usp_Video_SelectAll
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


                // 기본값
                CB_Genre.Items.Add(
                    "전체"
                );


                foreach (DataRow row
                    in table.Rows)
                {
                    string genre =
                        row["VideoGenre"]
                        .ToString();


                    // 중복 장르 방지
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
        // CSV 비동기 저장
        // =====================================================
        private async Task SaveCSVAsync(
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


            // SaveFileDialog 자체는 비동기 기능 없음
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
                    // 컬럼명 비동기 저장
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


                        await writer.WriteAsync(
                            "\"" +
                            columnName +
                            "\""
                        );


                        if (i <
                            table.Columns.Count - 1)
                        {
                            await writer.WriteAsync(
                                ","
                            );
                        }
                    }


                    await writer.WriteLineAsync();


                    // =========================================
                    // 데이터 비동기 저장
                    // =========================================
                    foreach (DataRow row
                        in table.Rows)
                    {
                        for (int i = 0;
                            i < table.Columns.Count;
                            i++)
                        {
                            string value =
                                "";


                            if (row[i] != DBNull.Value &&
                                row[i] != null)
                            {
                                // 날짜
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


                            // CSV 따옴표 처리
                            value =
                                value.Replace(
                                    "\"",
                                    "\"\""
                                );


                            await writer.WriteAsync(
                                "\"" +
                                value +
                                "\""
                            );


                            if (i <
                                table.Columns.Count - 1)
                            {
                                await writer.WriteAsync(
                                    ","
                                );
                            }
                        }


                        await writer.WriteLineAsync();
                    }


                    // 버퍼 비우기
                    await writer.FlushAsync();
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
        private async void BTN_VideoList_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                BTN_VideoList.Enabled =
                    false;


                string genre =
                    CB_Genre.Text;


                if (string.IsNullOrWhiteSpace(
                    genre))
                {
                    genre =
                        "전체";
                }


                // =============================================
                // 비디오 목록 비동기 조회
                // =============================================
                DataTable table =
                    await GetTableAsync(
                        "usp_Video_SelectByGenre",

                        new SqlParameter(
                            "@Genre",
                            SqlDbType.NVarChar,
                            50)
                        {
                            Value =
                                genre
                        }
                    );


                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "출력할 비디오가 없습니다."
                    );

                    return;
                }


                // =============================================
                // CSV 컬럼명 변경
                // =============================================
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


                // =============================================
                // CSV 비동기 저장
                // =============================================
                await SaveCSVAsync(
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
            finally
            {
                BTN_VideoList.Enabled =
                    true;
            }
        }


        // =====================================================
        // 현재 대여현황 출력
        // usp_Rental_Current
        // =====================================================
        private async void BTN_RentalStatus_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                BTN_RentalStatus.Enabled =
                    false;


                string genre =
                    CB_Genre.Text;


                if (string.IsNullOrWhiteSpace(
                    genre))
                {
                    genre =
                        "전체";
                }


                // =============================================
                // 현재 대여중인 비디오 비동기 조회
                // =============================================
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
                                "전체"
                        }
                    );


                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "현재 대여중인 비디오가 없습니다."
                    );

                    return;
                }


                // =============================================
                // CSV 컬럼명 변경
                // =============================================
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


                // =============================================
                // CSV 비동기 저장
                // =============================================
                await SaveCSVAsync(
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
            finally
            {
                BTN_RentalStatus.Enabled =
                    true;
            }
        }
    }
}