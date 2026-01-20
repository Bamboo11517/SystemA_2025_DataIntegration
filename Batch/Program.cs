using Batch.Common; // 名前空間の利用宣言が必要

internal class Program
{
    private static void Main(string[] args)
    {
        // 引数が足りない場合のガード
        if (args.Length < 3)
        {
            return;
        }

        string category = args[0];  // 処理区分 ("1":送信, "2":受信)
        string start = args[1];     // 開始日 (例: "20250101")
        string end = args[2];       // 終了日 (例: "20250131")

        try
        {
            // 店舗売上データ送信 (DB -> ファイル)
            if (category == "1")
            {
                SendSalesData sender = new SendSalesData();
                sender.ExportSales(start, end);
            }
            // 商品マスタ受信 (ファイル -> DB)
            else if (category == "2")
            {
                // 日付引数は受信では使わないかもしれませんが、仕様次第で無視してOK
                ReceiveStoreMaster receiver = new ReceiveStoreMaster();
                receiver.ImportMaster();
            }

            // 正常終了
            Environment.Exit(0);
        }
        catch
        {
            // エラー終了
            Environment.Exit(1);
        }
    }
}