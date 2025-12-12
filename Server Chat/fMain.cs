using AntdUI;
using AntdUI.Chat;
using Newtonsoft.Json;
using Server_Chat.Properties;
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

namespace Server_Chat
{
    public partial class fMain : AntdUI.Window
    {
        public fMain()
        {
            InitializeComponent();
        }
        Server sockets;
        User target, myInfo;
        Dictionary<User, ChatList> userChatList = new Dictionary<User, ChatList>();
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
                sockets.SendMessage(target.Id, rawMsgSend);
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
        private async void fMain_Load(object sender, EventArgs e)
        {
            myInfo = new User
            {
                Id = "admin",
                Name = "Server"
            };
            await Task.Delay(500);
            fGetPortOpen f = new fGetPortOpen();
            f.ShowDialog(this);
            sockets = new Server();
            lbIP.Text = f.ip;
            lbPort.Text = f.port.ToString();
            sockets.Start(f.port);
            sockets.MessageReceived += OnMessageReceived;
            sockets.StatusChanged += OnStatusReceived;
            sockets.PeerChanged += OnPeerReceived;
        }
        private void OnStatusReceived(string msg)
        {
            AntdUI.Message.info(this, msg, Font);
        }
        private void OnPeerReceived(string type, string id)
        {
            if (type == "add")
            {
                ChatMessage msgObj = new ChatMessage
                {
                    Type = "info",
                    From = myInfo,
                    To = new User { Id = id },
                    Message = "",
                };
                string rawMsgSend = JsonConvert.SerializeObject(msgObj, Formatting.None);
                sockets.SendMessage(id, rawMsgSend);
            }
            else if (type == "delete")
            {
                User userDelete = null;
                foreach (var item in userChatList)
                {
                    if (item.Key.Id == id)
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
                foreach (User u in userChatList.Keys)
                {
                    ChatMessage msgObj = new ChatMessage
                    {
                        Type = "delete",
                        From = myInfo,
                        To = u,
                        Message = userDelete.Id
                    };
                    string rawMsgSend = JsonConvert.SerializeObject(msgObj, Formatting.None);
                    sockets.SendMessage(u.Id, rawMsgSend);
                }
            }
        }
        private void OnMessageReceived(string id, string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnMessageReceived(id, msg)));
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
                    if (obj.To.Id != myInfo.Id)
                    {
                        User to = obj.To;
                        foreach(User user in userChatList.Keys)
                        {
                            if(user.Id== to.Id)
                            {
                                ChatMessage forwardMsgObj = new ChatMessage
                                {
                                    Type = "chat",
                                    From = obj.From,
                                    To = to,
                                    Message = obj.Message,
                                    Note = ""
                                };
                                string rawMsgSend = JsonConvert.SerializeObject(forwardMsgObj, Formatting.None);
                                sockets.SendMessage(user.Id, rawMsgSend);
                                return;
                            }
                        }
                        return;
                    }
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
                    foreach(User user in userChatList.Keys)
                    {
                        if(user.Id == from.Id)
                        {
                            foreach (User user1 in userChatList.Keys)
                            {
                                if (user1.Id == from.Id)
                                    continue;
                                ChatMessage msgObj = new ChatMessage
                                {
                                    Type = "info",
                                    From = user1,
                                    To = from,
                                    Message = "",
                                };
                                string rawMsgSend = JsonConvert.SerializeObject(msgObj, Formatting.None);
                                sockets.SendMessage(from.Id, rawMsgSend);
                            }
                            continue;
                        }
                        else
                        {
                            ChatMessage msgObj = new ChatMessage
                            {
                                Type = "info",
                                From = from,
                                To = user,
                                Message = "",
                            };
                            string rawMsgSend = JsonConvert.SerializeObject(msgObj, Formatting.None);
                            sockets.SendMessage(user.Id, rawMsgSend);
                        }
                    }
                }
                else if (obj.Type == "file")
                {
                    if (obj.To.Id == "admin")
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
                    else
                    {
                        string toId = obj.To.Id;
                        sockets.SendMessage(toId, msg);
                    }
                }

            }
            catch (Exception ex)
            {
                AntdUI.Message.info(this, $"[Error] {ex.Message}", Font);
            }
        }
        private void NotifyMessage(string from, string message)
        {
            AntdUI.Notification.info(this, $"Bạn có tin nhắn từ: {from}", message, TAlignFrom.BR, Font);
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
                sockets.SendMessage(target.Id, raw);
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
        private bool ContainUser(User user)
        {
            foreach (var item in userChatList)
            {
                if (item.Key.Id == user.Id)
                    return true;
            }
            return false;
        }
    }
}
