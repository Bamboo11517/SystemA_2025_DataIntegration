using System;
using System.Collections.Generic;
using System.Data.SqlClient; // NuGetで System.Data.SqlClient のインストールが必要
using System.IO;
using System.Text;

namespace Batch.Common
{
    internal class ReceiveStoreMaster
    {
        // 接続文字列（Azureポータルから取得したもの）
        // 実際にはApp.configなどで管理するのが良いですが、課題用ならここに書いてもOKです
        private string connectionString = "Server=tcp:your-server.database.windows.net;Database=your-db;User ID=your-user;Password=your-password;";

        public void ImportMaster()
        {
            // Zenn Chapter 03「店舗端末」で指定されたフォルダパスを確認してください
            string inputFilePath = @"C:\Work\Receive\商品マスタ.bin";

            if (!File.Exists(inputFilePath))
            {
                Console.WriteLine("ファイルが見つかりません: " + inputFilePath);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // データ更新前に既存データを消す（洗い替え）場合
                    // 仕様書に「全件削除してから登録」とあれば TRUNCATE を使います
                    using (var cmdDelete = new SqlCommand("TRUNCATE TABLE M_SHOHIN", conn))
                    {
                        cmdDelete.ExecuteNonQuery();
                    }

                    // ファイル読み込み
                    using (FileStream fs = new FileStream(inputFilePath, FileMode.Open, FileAccess.Read))
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        // ファイルの末尾までループ
                        while (fs.Position < fs.Length)
                        {
                            // --- 【重要】Zenn Chapter 11 (バイナリ仕様) を見てバイト数を調整 ---

                            // 例: 商品コード (Int32 = 4バイト)
                            int shohinCd = br.ReadInt32();

                            // 例: 商品名 (文字列 20バイト) -> Shift-JISなど文字コードに注意
                            byte[] nameBytes = br.ReadBytes(20);
                            // ヌル文字(\0)や空白を削除
                            string shohinNm = Encoding.GetEncoding("Shift_JIS").GetString(nameBytes).TrimEnd('\0').Trim();

                            // 例: 単価 (Int32 = 4バイト)
                            int price = br.ReadInt32();

                            // --- データベースへ登録 ---
                            // Zenn Chapter 12 (DB仕様) のテーブル名・列名に合わせてください
                            string sql = "INSERT INTO M_SHOHIN (SHOHIN_CD, SHOHIN_NM, PRICE) VALUES (@cd, @nm, @pr)";

                            using (var cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@cd", shohinCd);
                                cmd.Parameters.AddWithValue("@nm", shohinNm);
                                cmd.Parameters.AddWithValue("@pr", price);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                Console.WriteLine("商品マスタ取込完了");
            }
            catch (Exception ex)
            {
                Console.WriteLine("エラー発生: " + ex.Message);
                throw; // Program.csでキャッチさせる
            }
        }
    }
}