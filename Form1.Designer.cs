namespace 欧姆龙温控表通讯程序
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnContinnueRead = new Sunny.UI.UIButton();
            this.label1 = new Sunny.UI.UILabel();
            this.txtReceive = new Sunny.UI.UITextBox();
            this.SuspendLayout();
            // 
            // btnContinnueRead
            // 
            this.btnContinnueRead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnContinnueRead.Font = new System.Drawing.Font("宋体", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnContinnueRead.Location = new System.Drawing.Point(21, 125);
            this.btnContinnueRead.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnContinnueRead.Name = "btnContinnueRead";
            this.btnContinnueRead.Size = new System.Drawing.Size(256, 85);
            this.btnContinnueRead.TabIndex = 0;
            this.btnContinnueRead.Text = "连续读取温度值";
            this.btnContinnueRead.TipsFont = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnContinnueRead.Click += new System.EventHandler(this.btnContinnueRead_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.label1.Location = new System.Drawing.Point(609, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "status:";
            // 
            // txtReceive
            // 
            this.txtReceive.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReceive.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtReceive.Location = new System.Drawing.Point(284, 125);
            this.txtReceive.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtReceive.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtReceive.Name = "txtReceive";
            this.txtReceive.Padding = new System.Windows.Forms.Padding(5);
            this.txtReceive.ShowText = false;
            this.txtReceive.Size = new System.Drawing.Size(425, 85);
            this.txtReceive.TabIndex = 2;
            this.txtReceive.Text = "uiTextBox1";
            this.txtReceive.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtReceive.Watermark = "";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtReceive);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnContinnueRead);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ZoomScaleRect = new System.Drawing.Rectangle(30, 30, 800, 450);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIButton btnContinnueRead;
        private Sunny.UI.UILabel label1;
        private Sunny.UI.UITextBox txtReceive;
    }
}

