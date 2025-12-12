namespace Server_Chat
{
    partial class fMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlChat = new AntdUI.Panel();
            this.pnlChatInfo = new AntdUI.Panel();
            this.lbTarget = new AntdUI.Label();
            this.txtInput = new AntdUI.Input();
            this.btnSend = new AntdUI.Button();
            this.pnlToolChat = new AntdUI.Panel();
            this.msgList = new AntdUI.Chat.MsgList();
            this.lbPort = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbIP = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.pnlUser = new AntdUI.Panel();
            this.pageHeader1 = new AntdUI.PageHeader();
            this.btnUpload = new AntdUI.Button();
            this.pnlChatInfo.SuspendLayout();
            this.pnlToolChat.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlChat
            // 
            this.pnlChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.pnlChat.Location = new System.Drawing.Point(227, 98);
            this.pnlChat.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlChat.Name = "pnlChat";
            this.pnlChat.Size = new System.Drawing.Size(717, 346);
            this.pnlChat.TabIndex = 9;
            this.pnlChat.Text = "panel2";
            // 
            // pnlChatInfo
            // 
            this.pnlChatInfo.Controls.Add(this.lbTarget);
            this.pnlChatInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChatInfo.Location = new System.Drawing.Point(227, 40);
            this.pnlChatInfo.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlChatInfo.Name = "pnlChatInfo";
            this.pnlChatInfo.Size = new System.Drawing.Size(717, 58);
            this.pnlChatInfo.TabIndex = 8;
            this.pnlChatInfo.Text = "panel2";
            // 
            // lbTarget
            // 
            this.lbTarget.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbTarget.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbTarget.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTarget.IconRatio = 1.5F;
            this.lbTarget.Location = new System.Drawing.Point(0, 0);
            this.lbTarget.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lbTarget.Name = "lbTarget";
            this.lbTarget.Prefix = "User";
            this.lbTarget.PrefixColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(95)))), ((int)(((byte)(167)))));
            this.lbTarget.PrefixSvg = "User";
            this.lbTarget.Size = new System.Drawing.Size(717, 58);
            this.lbTarget.Suffix = "";
            this.lbTarget.SuffixSvg = "";
            this.lbTarget.TabIndex = 0;
            this.lbTarget.Text = "";
            // 
            // txtInput
            // 
            this.txtInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInput.Location = new System.Drawing.Point(0, 0);
            this.txtInput.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtInput.Multiline = true;
            this.txtInput.Name = "txtInput";
            this.txtInput.PlaceholderText = "Nhập tin nhắn";
            this.txtInput.Size = new System.Drawing.Size(625, 51);
            this.txtInput.TabIndex = 6;
            // 
            // btnSend
            // 
            this.btnSend.BackExtend = "";
            this.btnSend.ColorScheme = AntdUI.TAMode.Light;
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSend.IconRatio = 1.5F;
            this.btnSend.IconSvg = "SendOutlined";
            this.btnSend.Location = new System.Drawing.Point(625, 0);
            this.btnSend.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.btnSend.Name = "btnSend";
            this.btnSend.Shape = AntdUI.TShape.Round;
            this.btnSend.Size = new System.Drawing.Size(92, 51);
            this.btnSend.TabIndex = 3;
            this.btnSend.Type = AntdUI.TTypeMini.Primary;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // pnlToolChat
            // 
            this.pnlToolChat.Controls.Add(this.btnUpload);
            this.pnlToolChat.Controls.Add(this.txtInput);
            this.pnlToolChat.Controls.Add(this.btnSend);
            this.pnlToolChat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlToolChat.Enabled = false;
            this.pnlToolChat.Location = new System.Drawing.Point(227, 444);
            this.pnlToolChat.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlToolChat.Name = "pnlToolChat";
            this.pnlToolChat.Size = new System.Drawing.Size(717, 51);
            this.pnlToolChat.TabIndex = 7;
            this.pnlToolChat.Text = "panel2";
            this.pnlToolChat.Visible = false;
            // 
            // msgList
            // 
            this.msgList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.msgList.Location = new System.Drawing.Point(0, 0);
            this.msgList.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.msgList.Name = "msgList";
            this.msgList.Size = new System.Drawing.Size(227, 455);
            this.msgList.TabIndex = 0;
            this.msgList.Text = "msgList1";
            this.msgList.ItemClick += new AntdUI.ItemClickEventHandler(this.msgList_ItemClick);
            // 
            // lbPort
            // 
            this.lbPort.Name = "lbPort";
            this.lbPort.Size = new System.Drawing.Size(13, 17);
            this.lbPort.Text = "0";
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(32, 17);
            this.toolStripStatusLabel4.Text = "Port:";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(19, 17);
            this.toolStripStatusLabel3.Text = "    ";
            // 
            // lbIP
            // 
            this.lbIP.Name = "lbIP";
            this.lbIP.Size = new System.Drawing.Size(52, 17);
            this.lbIP.Text = "127.0.0.1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(20, 17);
            this.toolStripStatusLabel1.Text = "IP:";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.lbIP,
            this.toolStripStatusLabel3,
            this.toolStripStatusLabel4,
            this.lbPort});
            this.statusStrip1.Location = new System.Drawing.Point(0, 433);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(3, 0, 28, 0);
            this.statusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.statusStrip1.Size = new System.Drawing.Size(227, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // pnlUser
            // 
            this.pnlUser.Controls.Add(this.statusStrip1);
            this.pnlUser.Controls.Add(this.msgList);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlUser.Location = new System.Drawing.Point(0, 40);
            this.pnlUser.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(227, 455);
            this.pnlUser.TabIndex = 6;
            this.pnlUser.Text = "panel1";
            // 
            // pageHeader1
            // 
            this.pageHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader1.Location = new System.Drawing.Point(0, 0);
            this.pageHeader1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pageHeader1.Name = "pageHeader1";
            this.pageHeader1.ShowButton = true;
            this.pageHeader1.Size = new System.Drawing.Size(944, 40);
            this.pageHeader1.TabIndex = 5;
            this.pageHeader1.Text = "Chatapp - Rule: Server";
            // 
            // btnUpload
            // 
            this.btnUpload.BackExtend = "";
            this.btnUpload.ColorScheme = AntdUI.TAMode.Light;
            this.btnUpload.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnUpload.IconRatio = 1.5F;
            this.btnUpload.IconSvg = "UploadOutlined";
            this.btnUpload.Location = new System.Drawing.Point(559, 0);
            this.btnUpload.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(66, 51);
            this.btnUpload.TabIndex = 7;
            this.btnUpload.Type = AntdUI.TTypeMini.Primary;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // fMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 495);
            this.Controls.Add(this.pnlChat);
            this.Controls.Add(this.pnlChatInfo);
            this.Controls.Add(this.pnlToolChat);
            this.Controls.Add(this.pnlUser);
            this.Controls.Add(this.pageHeader1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "fMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.fMain_Load);
            this.pnlChatInfo.ResumeLayout(false);
            this.pnlToolChat.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel pnlChat;
        private AntdUI.Panel pnlChatInfo;
        private AntdUI.Label lbTarget;
        private AntdUI.Input txtInput;
        private AntdUI.Button btnSend;
        private AntdUI.Panel pnlToolChat;
        private AntdUI.Chat.MsgList msgList;
        private System.Windows.Forms.ToolStripStatusLabel lbPort;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel lbIP;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private AntdUI.Panel pnlUser;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Button btnUpload;
    }
}

