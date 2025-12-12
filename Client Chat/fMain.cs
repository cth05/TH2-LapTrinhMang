using AntdUI;
using AntdUI.Chat;
using Chatapp_P2P;
using Client_Chat.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client_Chat
{
    public partial class fMain : AntdUI.Window
    {
        public fMain()
        {
            InitializeComponent();
        }
        Client client;
        User target, myInfo;
        Dictionary<User, ChatList> userChatList;
        private void fMain_Load(object sender, EventArgs e)
        {
            InitClient();
        }
        private void InitClient()
        {
            if (InvokeRequired)
            {
                InitClient();
                return;
            }
            fConnect f = new fConnect();
            f.ShowDialog(this);
            client = new Client();
            client.Connect(f.ip, f.port, f.name);
            client.MessageReceived += OnMessageReceived;
            client.StatusChanged += OnStatusReceived;
            myInfo = new User { Name = f.name };
            userChatList = new Dictionary<User, ChatList>();
            this.Text = $"Client Chat - {f.name}";
        }
        private void OnMessageReceived(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnMessageReceived(msg)));
                return;
            }
            try
            {
                var obj = JsonConvert.DeserializeObject<ChatMessage>(msg);
                if (obj == null)
                {
                    return;
                }
                if (obj.Type == "chat")
                {
                    User from = obj.From;
                    var existingUser = userChatList.Keys.FirstOrDefault(u => u.Id == obj.From.Id);
                    ChatList chatlist = userChatList[existingUser];
                    chatlist.AddToBottom(new TextChatItem(obj.Message, Resources._464760996_1254146839119862_3605321457742435801_n, from.Name));
                    NotifyMessage(from.Name, $"{from.Name}: {obj.Message}");
                    var item = msgList.Items.FirstOrDefault(i => i.ID == from.Id);
                    if (item != null)
                    {
                        item.Text = obj.Message;
                        item.Time = DateTime.Now.ToString("HH:mm");
                        if (target == null || target.Id != from.Id)
                            item.Count += 1;
                    }
                }
                else if (obj.Type == "file")
                {
                    string fileName = obj.Note;
                    User from = obj.From;
                    var existingUser = userChatList.Keys.FirstOrDefault(u => u.Id == obj.From.Id);
                    ChatList chatlist = userChatList[existingUser];
                    var item = msgList.Items.FirstOrDefault(i => i.ID == from.Id);
                    if (item != null)
                    {
                        item.Text = obj.Note;
                        item.Time = DateTime.Now.ToString("HH:mm");
                        if (target == null || target.Id != from.Id)
                            item.Count += 1;
                    }
                    chatlist.AddToBottom(new TextChatItem($"📎 {Path.GetFileName(fileName)} (đã gửi)", null, myInfo.Name) { Me = false });
                    NotifyMessage(from.Name, $"Đã gửi tệp tin: {obj.Note}");
                    AntdUI.Modal.open(new Modal.Config(this, "Xác nhận", $"{from.Name} muốn gửi cho bạn tệp tin: {obj.Note}", AntdUI.TType.Info)
                    {
                        CancelText = "No",
                        OkText = "Yes",
                        OnOk = config =>
                        {
                            string saveDir = Path.Combine(System.Windows.Forms.Application.StartupPath, "Downloads");
                            Directory.CreateDirectory(saveDir);
                            byte[] bytes = Convert.FromBase64String(obj.Message);
                            string savePath = Path.Combine(saveDir, fileName);
                            File.WriteAllBytes(savePath, bytes);
                            AntdUI.Message.info(this, $"Đã lưu: {savePath}", Font);
                            return true;
                        },
                    });
                }
                else if (obj.Type == "info")
                {
                    User from = obj.From;
                    if (ContainUser(from))
                        return;
                    ChatList chatlist = new ChatList();
                    chatlist.Dock = DockStyle.Fill;
                    chatlist.Enabled = false;
                    chatlist.Visible = false;
                    userChatList.Add(from, chatlist);
                    pnlChat.Controls.Add(chatlist);
                    this.msgList.Items.Add(new MsgItem { ID = from.Id, Name = from.Name, Text = "Connected", Tag = from.Id, Count = 0, Icon = Resources._464760996_1254146839119862_3605321457742435801_n });
                    myInfo.Id = obj.To.Id;
                    ChatMessage msgObj = new ChatMessage
                    {
                        Type = "info",
                        From = myInfo,
                        To = from,
                        Message = "",
                    };
                    string rawMsgSend = JsonConvert.SerializeObject(msgObj, Formatting.None);
                    client.SendMessage(rawMsgSend);
                }
                else if (obj.Type == "delete")
                {
                    string idDelete = obj.Message;
                    User userDelete = null;
                    foreach (var item in userChatList)
                    {
                        if (item.Key.Id == idDelete)
                        {
                            userDelete = item.Key;
                            var chatlist = userChatList[item.Key];
                            chatlist.Visible = false;
                            userChatList.Remove(item.Key);
                            break;
                        }
                    }
                    foreach (var item in msgList.Items)
                    {
                        if (item.ID == userDelete.Id)
                        {
                            item.Text = "offline";
                            item.Visible = false;
                            msgList.Items.Remove(item);
                        }
                    }
                    if (userDelete == target)
                    {
                        lbTarget.Text = "";
                        pnlChatInfo.Visible = false;
                        pnlToolChat.Visible = false;
                        pnlToolChat.Enabled = false;
                    }
                }
                else if (obj.Type == "file")
                {
                    string fileName = obj.Note;
                    User from = obj.From;
                    var existingUser = userChatList.Keys.FirstOrDefault(u => u.Id == obj.From.Id);
                    ChatList chatlist = userChatList[existingUser];
                    var item = msgList.Items.FirstOrDefault(i => i.ID == from.Id);
                    if (item != null)
                    {
                        item.Text = obj.Note;
                        item.Time = DateTime.Now.ToString("HH:mm");
                        if (target == null || target.Id != from.Id)
                            item.Count += 1;
                    }
                    chatlist.AddToBottom(new TextChatItem($"📎 {Path.GetFileName(fileName)} (đã gửi)", null, myInfo.Name) { Me = false });
                    NotifyMessage(from.Name, $"Đã gửi tệp tin: {obj.Note}");
                    AntdUI.Modal.open(new Modal.Config(this, "Xác nhận", $"{from.Name} muốn gửi cho bạn tệp tin: {obj.Note}", AntdUI.TType.Info)
                    {
                        CancelText = "No",
                        OkText = "Yes",
                        OnOk = config =>
                        {
                            string saveDir = Path.Combine(System.Windows.Forms.Application.StartupPath, "Downloads");
                            Directory.CreateDirectory(saveDir);
                            byte[] bytes = Convert.FromBase64String(obj.Message);
                            string savePath = Path.Combine(saveDir, fileName);
                            File.WriteAllBytes(savePath, bytes);
                            AntdUI.Message.info(this, $"Đã lưu: {savePath}", Font);
                            return true;
                        },
                    });
                }
            }
            catch (Exception ex)
            {
                AntdUI.Message.info(this, $"[Error] {ex.Message}", Font);
            }
        }
        private bool ContainUser(User user)
        {
            foreach (var item in userChatList)
            {
                if (item.Key.Id == user.Id)
                    return true;
            }
            return false;
        }

        private void OnStatusReceived(string msg)
        {
            AntdUI.Message.info(this, msg, Font);
            if (msg == "Server Disconnected")
            {
                AntdUI.Modal.open(new Modal.Config(this, "Server Disconnected", "", AntdUI.TType.Info)
                {
                    OkText = "Exit",
                    CancelText="Close",
                    OnOk = config =>
                    {
                        Environment.Exit(0);
                        return true;
                    },
                });
                InitClient();
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string text = txtInput.Text;
            if (string.IsNullOrEmpty(text))
                return;
            ChatMessage msgObj = new ChatMessage
            {
                Type = "chat",
                From = myInfo,
                To = target,
                Message = text,
                Note = ""
            };
            string rawMsgSend = JsonConvert.SerializeObject(msgObj, Formatting.None);
            try
            {
                client.SendMessage(rawMsgSend);
                ChatList chatlist;
                if (userChatList.TryGetValue(target, out chatlist) && target != null)
                {
                    chatlist.AddToBottom(new TextChatItem(text, Resources._464760996_1254146839119862_3605321457742435801_n, myInfo.Name) { Me = true });
                }
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, $"❌ Không gửi được tin nhắn! Lỗi: {ex.Message}", Font);
            }
            finally
            {
                txtInput.Clear();
            }
        }

        private void msgList_ItemClick(object sender, MsgItemClickEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                e.Item.Select = true;
                target = FindUserFromID(e.Item.ID);
                lbTarget.Text = $"Tên:{target.Name}-ID:{target.Id}";
                ChatList chatlist;
                if (!userChatList.TryGetValue(target, out chatlist))
                {
                    AntdUI.Message.error(this, $"Không tìm thấy user {e.Item.ID}", Font);
                }
                foreach (var item in userChatList)
                {
                    if (item.Key.Id != target.Id)
                    {
                        item.Value.Visible = false;
                        item.Value.Enabled = false;
                        continue;
                    }
                    item.Value.Visible = item.Value.Enabled = true;
                }
                e.Item.Count = 0;
                pnlToolChat.Enabled = pnlToolChat.Visible = true;
            }
        }
        private User FindUserFromID(string id)
        {
            foreach (var item in userChatList)
            {
                if (item.Key.Id == id)
                    return item.Key;
            }
            return null;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    AntdUI.Modal.open(new Modal.Config(this, $"Xác nhận gửi tệp tin [{ofd.FileName}]", "", AntdUI.TType.Info)
                    {
                        CancelText = "No",
                        OkText = "Yes",
                        OnOk = config =>
                        {
                            SendFile(target, ofd.FileName);
                            return true;
                        },
                    });
                }
            }
        }
        private void SendFile(User target, string filePath)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(filePath);
                string base64 = Convert.ToBase64String(bytes);

                ChatMessage msgObj = new ChatMessage
                {
                    Type = "file",
                    From = myInfo,
                    To = target,
                    Note = Path.GetFileName(filePath),
                    Message = base64
                };

                string raw = JsonConvert.SerializeObject(msgObj, Formatting.None);
                client.SendMessage(raw);
                if (userChatList.TryGetValue(target, out ChatList chatlist))
                {
                    chatlist.AddToBottom(new TextChatItem($"📎 {Path.GetFileName(filePath)} (đã gửi)", null, myInfo.Name) { Me = true });
                    AntdUI.Message.error(this, $"Gửi tệp tin thành công", Font);
                }
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, $"Không gửi được file: {ex.Message}", Font);
            }
        }

        private void NotifyMessage(string from, string message)
        {
            AntdUI.Notification.info(this, $"Bạn có tin nhắn từ: {from}", message, TAlignFrom.BR, Font);
        }
    }
}
