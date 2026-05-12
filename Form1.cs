using System;
using System.Windows.Forms;
using HalconDotNet;
using System.Diagnostics;
namespace Wafer_Visual_Inspection
{
    public partial class Form1 : Form
    {
        // 1. 实例化你 DLL 里的算法类
        // 注意：HDevelopExport 是 Halcon 默认导出的类名，如果你的类名变了，请修改这里
        private HDevelopExport visionApp = new HDevelopExport();

        public Form1()
        {
            InitializeComponent();
        }

        // 当点击“处理模板”按钮时
        private void btnTemplate_Click(object sender, EventArgs e)
        {
            // 1. 准备接收 DLL 送出来的丰盛数据
            HObject ho_Image = null;
            HObject ho_Wafer_bg = null, ho_Good = null, ho_Bad = null;
            HTuple hv_kuan = null, hv_gao = null, hv_data_col_row = null;
            HTuple hv_Width = null, hv_Height = null;

            try
            {
                // 2. 读取测试图
                HOperatorSet.GenEmptyObj(out ho_Image);
                HOperatorSet.ReadImage(out ho_Image, "C:\\Users\\lenovo\\Desktop\\1234.bmp"); // 路径自己核对

                // 3. 一键呼叫你的全新 DLL 接口！拿回底图、好芯片、坏芯片和数据！
                visionApp.RunInspection(ho_Image, out ho_Wafer_bg, out ho_Good, out ho_Bad, out hv_kuan, out hv_gao, out hv_data_col_row);

                // 4. 高级渲染展示
                if (ho_Wafer_bg != null && ho_Wafer_bg.IsInitialized())
                {
                    // 开启防闪烁模式
                    HOperatorSet.SetSystem("flush_graphic", "false");

                    // 自适应窗口大小
                    HOperatorSet.GetImageSize(ho_Wafer_bg, out hv_Width, out hv_Height);
                    hWindowControl.HalconWindow.SetPart(0, 0, hv_Height.I - 1, hv_Width.I - 1);
                    hWindowControl.HalconWindow.ClearWindow();

                    // A. 画出旋转切割后的灰度底图
                    hWindowControl.HalconWindow.DispObj(ho_Wafer_bg);

                    // B. 恢复为实心填充模式，和 Halcon 默认保持一致
                    hWindowControl.HalconWindow.SetDraw("fill");
                    hWindowControl.HalconWindow.SetLineWidth(1);

                    // C. 画好芯片 (半透明发光绿)
                    if (ho_Good != null && ho_Good.IsInitialized())
                    {
                        hWindowControl.HalconWindow.SetColor("#00ff00a0");
                        hWindowControl.HalconWindow.DispObj(ho_Good);
                    }

                    // D. 画坏芯片 (半透明警示红)
                    if (ho_Bad != null && ho_Bad.IsInitialized())
                    {
                        hWindowControl.HalconWindow.SetColor("#ff0000a0");
                        hWindowControl.HalconWindow.DispObj(ho_Bad);
                    }

                    // 全部画完后，一瞬间推送到屏幕上！
                    HOperatorSet.SetSystem("flush_graphic", "true");
                }

                // 弹窗展示算出来的数据
                MessageBox.Show($"检测完成！\n计算芯片宽: {hv_kuan.D}\n计算芯片高: {hv_gao.D}\n已成功分离出好坏芯片并渲染！", "成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("错误：" + ex.Message);
            }
            finally
            {
                // 5. 内存清理好习惯
                if (ho_Image != null) ho_Image.Dispose();
                if (ho_Wafer_bg != null) ho_Wafer_bg.Dispose();
                if (ho_Good != null) ho_Good.Dispose();
                if (ho_Bad != null) ho_Bad.Dispose();
                if (hv_kuan != null) hv_kuan.Dispose();
                if (hv_gao != null) hv_gao.Dispose();
                if (hv_data_col_row != null) hv_data_col_row.Dispose();
                if (hv_Width != null) hv_Width.Dispose();
                if (hv_Height != null) hv_Height.Dispose();
            }
        }

        // 窗体关闭时彻底杀掉残留线程
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Process.GetCurrentProcess().Kill();
        }
    }
}