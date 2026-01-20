using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;

namespace Batch.Common
{
    internal class SendSalesData
    {
        private string connectionString = "Server=tcp:your-server.database.windows.net;Database=your-db;User ID=your-user;Password=your-password;";

        public void ExportSales(string startData, string endDate)
        {
            // 出力先パス（仕様書に合わせて修正）
            string outputFilePath = @"C:\Work\Send\店舗売上データ.bin";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 対象期間の売上データを取得
                    // Zenn Chapter 12 を見てテーブル名(T_URIAGEなど)と列名を修正
                    string sql = @"
                        SELECT 
                            URIAGE_DATE, 
                            SHOHIN_CD, 
                            AMOUNT, 
                            HANBAI_NUM 
                        FROM T_URIAGE 
                        WHERE URIAGE_DATE >= @start AND URIAGE_DATE <= @end
                        ORDER BY URIAGE_DATE, SHOHIN_CD";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@start", startData);
                        cmd.Parameters.AddWithValue("@end", endDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        using (FileStream fs = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
                        using (BinaryWriter bw = new BinaryWriter(fs))
                        {
                            while (reader.Read())
                            {
                                // --- 【重要】Zenn Chapter 11 (バイナリ仕様) に合わせて書き込み順序と型を調整 ---

                                // 例: 売上日 (文字列8桁 -> 8バイト)
                                string uDate = reader["URIAGE_DATE"].ToString(); // "20250101"
                                byte[] dateBytes = Encoding.GetEncoding("Shift_JIS").GetBytes(uDate.PadRight(8));
                                bw.Write(dateBytes); // サイズ固定書き込みが必要な場合があるため注意

                                // 例: 商品コード (Int32)
                                int sCode = Convert.ToInt32(reader["SHOHIN_CD"]);
                                bw.Write(sCode);

                                // 例: 販売数量
                                int num = Convert.ToInt32(reader["HANBAI_NUM"]);
                                bw.Write(num);

                                // 例: 金額
                                int amount = Convert.ToInt32(reader["AMOUNT"]);
                                bw.Write(amount);
                            }
                        }
                    }
                }
                Console.WriteLine("売上データ出力完了");
            }
            catch (Exception ex)
            {
                Console.WriteLine("エラー発生: " + ex.Message);
                throw;
            }
        }
    }
}