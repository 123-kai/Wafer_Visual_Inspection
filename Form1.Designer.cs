namespace Wafer_Visual_Inspection
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.rightAreaLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpCamera = new System.Windows.Forms.GroupBox();
            this.layoutCamera = new System.Windows.Forms.TableLayoutPanel();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnCapture = new System.Windows.Forms.Button();
            this.grpParams = new System.Windows.Forms.GroupBox();
            this.layoutParams = new System.Windows.Forms.TableLayoutPanel();
            this.chkHasFrame = new System.Windows.Forms.CheckBox();
            this.chkPlaceholder1 = new System.Windows.Forms.CheckBox();
            this.chkPlaceholder2 = new System.Windows.Forms.CheckBox();
            this.chkPlaceholder3 = new System.Windows.Forms.CheckBox();
            this.chkPlaceholder4 = new System.Windows.Forms.CheckBox();
            this.chkPlaceholder5 = new System.Windows.Forms.CheckBox();
            this.grpData = new System.Windows.Forms.GroupBox();
            this.layoutData = new System.Windows.Forms.TableLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnTemplate = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnDataPlaceholder = new System.Windows.Forms.Button();
            this.hWindowControl = new HalconDotNet.HWindowControl();
            this.mainLayout.SuspendLayout();
            this.rightAreaLayout.SuspendLayout();
            this.grpCamera.SuspendLayout();
            this.layoutCamera.SuspendLayout();
            this.grpParams.SuspendLayout();
            this.layoutParams.SuspendLayout();
            this.grpData.SuspendLayout();
            this.layoutData.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mainLayout.Controls.Add(this.rightAreaLayout, 1, 0);
            this.mainLayout.Controls.Add(this.hWindowControl, 0, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Margin = new System.Windows.Forms.Padding(1);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(1000, 600);
            this.mainLayout.TabIndex = 0;
            // 
            // rightAreaLayout
            // 
            this.rightAreaLayout.ColumnCount = 1;
            this.rightAreaLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightAreaLayout.Controls.Add(this.grpCamera, 0, 0);
            this.rightAreaLayout.Controls.Add(this.grpParams, 0, 1);
            this.rightAreaLayout.Controls.Add(this.grpData, 0, 2);
            this.rightAreaLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightAreaLayout.Location = new System.Drawing.Point(752, 2);
            this.rightAreaLayout.Margin = new System.Windows.Forms.Padding(2);
            this.rightAreaLayout.Name = "rightAreaLayout";
            this.rightAreaLayout.RowCount = 3;
            this.rightAreaLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.rightAreaLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rightAreaLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rightAreaLayout.Size = new System.Drawing.Size(246, 596);
            this.rightAreaLayout.TabIndex = 1;
            // 
            // grpCamera
            // 
            this.grpCamera.Controls.Add(this.layoutCamera);
            this.grpCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCamera.Location = new System.Drawing.Point(2, 2);
            this.grpCamera.Margin = new System.Windows.Forms.Padding(2);
            this.grpCamera.Name = "grpCamera";
            this.grpCamera.Padding = new System.Windows.Forms.Padding(2);
            this.grpCamera.Size = new System.Drawing.Size(242, 96);
            this.grpCamera.TabIndex = 0;
            this.grpCamera.TabStop = false;
            this.grpCamera.Text = "相机连接";
            // 
            // layoutCamera
            // 
            this.layoutCamera.ColumnCount = 2;
            this.layoutCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutCamera.Controls.Add(this.btnConnect, 0, 0);
            this.layoutCamera.Controls.Add(this.btnCapture, 1, 0);
            this.layoutCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutCamera.Location = new System.Drawing.Point(2, 34);
            this.layoutCamera.Margin = new System.Windows.Forms.Padding(1);
            this.layoutCamera.Name = "layoutCamera";
            this.layoutCamera.RowCount = 1;
            this.layoutCamera.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutCamera.Size = new System.Drawing.Size(238, 60);
            this.layoutCamera.TabIndex = 0;
            // 
            // btnConnect
            // 
            this.btnConnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConnect.Location = new System.Drawing.Point(2, 2);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(115, 56);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "连接相机";
            this.btnConnect.UseVisualStyleBackColor = true;
            // 
            // btnCapture
            // 
            this.btnCapture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCapture.Location = new System.Drawing.Point(121, 2);
            this.btnCapture.Margin = new System.Windows.Forms.Padding(2);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(115, 56);
            this.btnCapture.TabIndex = 1;
            this.btnCapture.Text = "采集图像";
            this.btnCapture.UseVisualStyleBackColor = true;
            // 
            // grpParams
            // 
            this.grpParams.Controls.Add(this.layoutParams);
            this.grpParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpParams.Location = new System.Drawing.Point(2, 102);
            this.grpParams.Margin = new System.Windows.Forms.Padding(2);
            this.grpParams.Name = "grpParams";
            this.grpParams.Padding = new System.Windows.Forms.Padding(2);
            this.grpParams.Size = new System.Drawing.Size(242, 244);
            this.grpParams.TabIndex = 1;
            this.grpParams.TabStop = false;
            this.grpParams.Text = "参数设置";
            // 
            // layoutParams
            // 
            this.layoutParams.ColumnCount = 2;
            this.layoutParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutParams.Controls.Add(this.chkHasFrame, 0, 0);
            this.layoutParams.Controls.Add(this.chkPlaceholder1, 1, 0);
            this.layoutParams.Controls.Add(this.chkPlaceholder2, 0, 1);
            this.layoutParams.Controls.Add(this.chkPlaceholder3, 1, 1);
            this.layoutParams.Controls.Add(this.chkPlaceholder4, 0, 2);
            this.layoutParams.Controls.Add(this.chkPlaceholder5, 1, 2);
            this.layoutParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutParams.Location = new System.Drawing.Point(2, 34);
            this.layoutParams.Margin = new System.Windows.Forms.Padding(1);
            this.layoutParams.Name = "layoutParams";
            this.layoutParams.RowCount = 3;
            this.layoutParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.layoutParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.layoutParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.layoutParams.Size = new System.Drawing.Size(238, 208);
            this.layoutParams.TabIndex = 0;
            // 
            // chkHasFrame
            // 
            this.chkHasFrame.AutoSize = true;
            this.chkHasFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkHasFrame.Location = new System.Drawing.Point(10, 2);
            this.chkHasFrame.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chkHasFrame.Name = "chkHasFrame";
            this.chkHasFrame.Size = new System.Drawing.Size(107, 65);
            this.chkHasFrame.TabIndex = 0;
            this.chkHasFrame.Text = "有边框";
            this.chkHasFrame.UseVisualStyleBackColor = true;
            // 
            // chkPlaceholder1
            // 
            this.chkPlaceholder1.AutoSize = true;
            this.chkPlaceholder1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPlaceholder1.Location = new System.Drawing.Point(129, 2);
            this.chkPlaceholder1.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chkPlaceholder1.Name = "chkPlaceholder1";
            this.chkPlaceholder1.Size = new System.Drawing.Size(107, 65);
            this.chkPlaceholder1.TabIndex = 1;
            this.chkPlaceholder1.Text = "预留位1";
            this.chkPlaceholder1.UseVisualStyleBackColor = true;
            // 
            // chkPlaceholder2
            // 
            this.chkPlaceholder2.AutoSize = true;
            this.chkPlaceholder2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPlaceholder2.Location = new System.Drawing.Point(10, 71);
            this.chkPlaceholder2.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chkPlaceholder2.Name = "chkPlaceholder2";
            this.chkPlaceholder2.Size = new System.Drawing.Size(107, 65);
            this.chkPlaceholder2.TabIndex = 2;
            this.chkPlaceholder2.Text = "预留位2";
            this.chkPlaceholder2.UseVisualStyleBackColor = true;
            // 
            // chkPlaceholder3
            // 
            this.chkPlaceholder3.AutoSize = true;
            this.chkPlaceholder3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPlaceholder3.Location = new System.Drawing.Point(129, 71);
            this.chkPlaceholder3.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chkPlaceholder3.Name = "chkPlaceholder3";
            this.chkPlaceholder3.Size = new System.Drawing.Size(107, 65);
            this.chkPlaceholder3.TabIndex = 3;
            this.chkPlaceholder3.Text = "预留位3";
            this.chkPlaceholder3.UseVisualStyleBackColor = true;
            // 
            // chkPlaceholder4
            // 
            this.chkPlaceholder4.AutoSize = true;
            this.chkPlaceholder4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPlaceholder4.Location = new System.Drawing.Point(10, 140);
            this.chkPlaceholder4.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chkPlaceholder4.Name = "chkPlaceholder4";
            this.chkPlaceholder4.Size = new System.Drawing.Size(107, 66);
            this.chkPlaceholder4.TabIndex = 4;
            this.chkPlaceholder4.Text = "预留位4";
            this.chkPlaceholder4.UseVisualStyleBackColor = true;
            // 
            // chkPlaceholder5
            // 
            this.chkPlaceholder5.AutoSize = true;
            this.chkPlaceholder5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPlaceholder5.Location = new System.Drawing.Point(129, 140);
            this.chkPlaceholder5.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.chkPlaceholder5.Name = "chkPlaceholder5";
            this.chkPlaceholder5.Size = new System.Drawing.Size(107, 66);
            this.chkPlaceholder5.TabIndex = 5;
            this.chkPlaceholder5.Text = "预留位5";
            this.chkPlaceholder5.UseVisualStyleBackColor = true;
            // 
            // grpData
            // 
            this.grpData.Controls.Add(this.layoutData);
            this.grpData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpData.Location = new System.Drawing.Point(2, 350);
            this.grpData.Margin = new System.Windows.Forms.Padding(2);
            this.grpData.Name = "grpData";
            this.grpData.Padding = new System.Windows.Forms.Padding(2);
            this.grpData.Size = new System.Drawing.Size(242, 244);
            this.grpData.TabIndex = 2;
            this.grpData.TabStop = false;
            this.grpData.Text = "数据导出";
            // 
            // layoutData
            // 
            this.layoutData.ColumnCount = 2;
            this.layoutData.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutData.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutData.Controls.Add(this.btnSave, 0, 0);
            this.layoutData.Controls.Add(this.btnTemplate, 1, 0);
            this.layoutData.Controls.Add(this.btnExport, 0, 1);
            this.layoutData.Controls.Add(this.btnDataPlaceholder, 1, 1);
            this.layoutData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutData.Location = new System.Drawing.Point(2, 34);
            this.layoutData.Margin = new System.Windows.Forms.Padding(1);
            this.layoutData.Name = "layoutData";
            this.layoutData.RowCount = 2;
            this.layoutData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutData.Size = new System.Drawing.Size(238, 208);
            this.layoutData.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Location = new System.Drawing.Point(2, 2);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(115, 100);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "保存图像";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnTemplate
            // 
            this.btnTemplate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTemplate.Location = new System.Drawing.Point(121, 2);
            this.btnTemplate.Margin = new System.Windows.Forms.Padding(2);
            this.btnTemplate.Name = "btnTemplate";
            this.btnTemplate.Size = new System.Drawing.Size(115, 100);
            this.btnTemplate.TabIndex = 1;
            this.btnTemplate.Text = "处理模板";
            this.btnTemplate.UseVisualStyleBackColor = true;
            this.btnTemplate.Click += new System.EventHandler(this.btnTemplate_Click);
            // 
            // btnExport
            // 
            this.btnExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExport.Location = new System.Drawing.Point(2, 106);
            this.btnExport.Margin = new System.Windows.Forms.Padding(2);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(115, 100);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "导出坐标";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // btnDataPlaceholder
            // 
            this.btnDataPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDataPlaceholder.Location = new System.Drawing.Point(121, 106);
            this.btnDataPlaceholder.Margin = new System.Windows.Forms.Padding(2);
            this.btnDataPlaceholder.Name = "btnDataPlaceholder";
            this.btnDataPlaceholder.Size = new System.Drawing.Size(115, 100);
            this.btnDataPlaceholder.TabIndex = 3;
            this.btnDataPlaceholder.Text = "预留按键";
            this.btnDataPlaceholder.UseVisualStyleBackColor = true;
            // 
            // hWindowControl
            // 
            this.hWindowControl.BackColor = System.Drawing.Color.Black;
            this.hWindowControl.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindowControl.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl.Location = new System.Drawing.Point(3, 3);
            this.hWindowControl.Name = "hWindowControl";
            this.hWindowControl.Size = new System.Drawing.Size(744, 594);
            this.hWindowControl.TabIndex = 2;
            this.hWindowControl.WindowSize = new System.Drawing.Size(744, 594);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "Form1";
            this.Text = "晶圆视觉检测系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.mainLayout.ResumeLayout(false);
            this.rightAreaLayout.ResumeLayout(false);
            this.grpCamera.ResumeLayout(false);
            this.layoutCamera.ResumeLayout(false);
            this.grpParams.ResumeLayout(false);
            this.layoutParams.ResumeLayout(false);
            this.layoutParams.PerformLayout();
            this.grpData.ResumeLayout(false);
            this.layoutData.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.TableLayoutPanel rightAreaLayout;
        private System.Windows.Forms.GroupBox grpCamera;
        private System.Windows.Forms.TableLayoutPanel layoutCamera;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.GroupBox grpParams;
        private System.Windows.Forms.TableLayoutPanel layoutParams;
        private System.Windows.Forms.CheckBox chkHasFrame;
        private System.Windows.Forms.CheckBox chkPlaceholder1;
        private System.Windows.Forms.CheckBox chkPlaceholder2;
        private System.Windows.Forms.CheckBox chkPlaceholder3;
        private System.Windows.Forms.CheckBox chkPlaceholder4;
        private System.Windows.Forms.CheckBox chkPlaceholder5;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.TableLayoutPanel layoutData;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnTemplate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnDataPlaceholder;
        private HalconDotNet.HWindowControl hWindowControl;
    }
}