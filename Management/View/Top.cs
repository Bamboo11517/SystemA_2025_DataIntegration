using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Management
{
    public partial class Top : Form
    {
        public Top()
        {
            InitializeComponent();
        }

        private void Top_Load(object sender, EventArgs e)
        {

        }

        // 売上管理画面への遷移
        private void BtnSalesManagement_Click(object sender, EventArgs e)
        {
            // SalesDataフォームのインスタンスを作成
            SalesData salesForm = new SalesData();

            // 画面を表示（ShowDialogは画面を閉じるまで親画面に戻れません。Show()なら戻れます）
            salesForm.ShowDialog();

            // 使い終わったリソースを解放（ShowDialogの場合に推奨）
            salesForm.Dispose();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void BtnTransmissionReception_Click(object sender, EventArgs e)
        {
            // Transmissionフォームのインスタンスを作成
            Transmission transmissionForm = new Transmission();

            // 画面を表示
            transmissionForm.ShowDialog();

            // リソース解放
            transmissionForm.Dispose();
        }
    }
}