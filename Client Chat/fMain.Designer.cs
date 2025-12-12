namespace Client_Chat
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
            this.lbTarget = new AntdUI.Label();
            this.txtInput = new AntdUI.Input();
            this.btnUpload = new AntdUI.Button();
            this.btnSend = new AntdUI.Button();
            this.pnlToolChat = new AntdUI.Panel();
            this.msgList = new AntdUI.Chat.MsgList();
            this.pnlChatInfo = new AntdUI.Panel();
            this.pnlUser = new AntdUI.Panel();
            this.pageHeader1 = new AntdUI.PageHeader();
            this.panel1 = new AntdUI.Panel();
            this.pnlChat = new AntdUI.Panel();
            this.pnlToolChat.SuspendLayout();
            this.pnlChatInfo.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbTarget
            // 
            this.lbTarget.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbTarget.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbTarget.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTarget.IconRatio = 1.5F;
            this.lbTarget.Location = new System.Drawing.Point(0, 0);
            this.lbTarget.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lbTarget.Name = "lbTarget";
            this.lbTarget.Prefix = "User";
            this.lbTarget.PrefixColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(95)))), ((int)(((byte)(167)))));
            this.lbTarget.PrefixSvg = "User";
            this.lbTarget.Size = new System.Drawing.Size(717, 64);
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
            this.txtInput.Size = new System.Drawing.Size(559, 51);
            this.txtInput.TabIndex = 6;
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
            this.btnUpload.TabIndex = 4;
            this.btnUpload.Type = AntdUI.TTypeMini.Primary;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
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
            this.pnlToolChat.Controls.Add(this.txtInput);
            this.pnlToolChat.Controls.Add(this.btnUpload);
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
            this.msgList.Size = new System.Drawing.Size(227, 452);
            this.msgList.TabIndex = 0;
            this.msgList.Text = "msgList1";
            this.msgList.ItemClick += new AntdUI.ItemClickEventHandler(this.msgList_ItemClick);
            // 
            // pnlChatInfo
            // 
            this.pnlChatInfo.Controls.Add(this.lbTarget);
            this.pnlChatInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChatInfo.Location = new System.Drawing.Point(227, 43);
            this.pnlChatInfo.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlChatInfo.Name = "pnlChatInfo";
            this.pnlChatInfo.Size = new System.Drawing.Size(717, 70);
            this.pnlChatInfo.TabIndex = 8;
            this.pnlChatInfo.Text = "panel2";
            // 
            // pnlUser
            // 
            this.pnlUser.Controls.Add(this.msgList);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlUser.Location = new System.Drawing.Point(0, 43);
            this.pnlUser.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(227, 452);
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
            this.pageHeader1.Size = new System.Drawing.Size(944, 43);
            this.pageHeader1.TabIndex = 5;
            this.pageHeader1.Text = "Chat app - Rule: Client";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pnlChat);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(227, 113);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(717, 331);
            this.panel1.TabIndex = 11;
            this.panel1.Text = "panel1";
            // 
            // pnlChat
            // 
            this.pnlChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlChat.Location = new System.Drawing.Point(0, 0);
            this.pnlChat.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.pnlChat.Name = "pnlChat";
            this.pnlChat.Size = new System.Drawing.Size(717, 331);
            this.pnlChat.TabIndex = 11;
            this.pnlChat.Text = "panel2";
            // 
            // fMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 495);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlToolChat);
            this.Controls.Add(this.pnlChatInfo);
            this.Controls.Add(this.pnlUser);
            this.Controls.Add(this.pageHeader1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "fMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.fMain_Load);
            this.pnlToolChat.ResumeLayout(false);
            this.pnlChatInfo.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lbTarget;
        private AntdUI.Input txtInput;
        private AntdUI.Button btnUpload;
        private AntdUI.Button btnSend;
        private AntdUI.Panel pnlToolChat;
        private AntdUI.Chat.MsgList msgList;
        private AntdUI.Panel pnlChatInfo;
        private AntdUI.Panel pnlUser;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Panel panel1;
        private AntdUI.Panel pnlChat;
    }
}

