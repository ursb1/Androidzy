using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Androidzy
{
    sealed class EnvironmentDialog : Form
    {
        readonly List<AndroidEnvironment> environments = EnvironmentStore.Load();
        readonly ComboBox list = new ComboBox();
        readonly string original = EnvironmentStore.SelectedId;
        public bool Changed { get; private set; }

        EnvironmentDialog()
        {
            Text = "Android environments"; FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent; MinimizeBox = MaximizeBox = false;
            ClientSize = new Size(390, 150); Font = new Font("Segoe UI", 9F);
            list.DropDownStyle = ComboBoxStyle.DropDownList; list.SetBounds(12, 14, 366, 26);
            RefreshList(original);
            Button add = ButtonFor("New", 12, 58), rename = ButtonFor("Rename", 102, 58), remove = ButtonFor("Remove", 192, 58);
            Button apply = ButtonFor("Use selected", 282, 58); apply.Width = 96;
            add.Click += delegate { string n = Ask("New environment name", ""); if (Valid(n)) { AndroidEnvironment e = new AndroidEnvironment { Id = EnvironmentStore.NewId(), Name = n.Trim() }; environments.Add(e); RefreshList(e.Id); } };
            rename.Click += delegate { AndroidEnvironment e = Current(); if (e == null || e.IsDefault) return; string n = Ask("Rename environment", e.Name); if (Valid(n)) { e.Name = n.Trim(); RefreshList(e.Id); } };
            remove.Click += delegate { AndroidEnvironment e = Current(); if (e == null || e.IsDefault) return; environments.Remove(e); RefreshList("default"); };
            apply.Click += delegate
            {
                AndroidEnvironment e = Current(); if (e == null) return;
                EnvironmentStore.Save(environments, e.Id); Changed = e.Id != original; DialogResult = DialogResult.OK; Close();
            };
            Controls.AddRange(new Control[] { list, add, rename, remove, apply });
        }

        public static bool Show(IWin32Window owner)
        {
            using (EnvironmentDialog f = new EnvironmentDialog()) return f.ShowDialog(owner) == DialogResult.OK && f.Changed;
        }
        void RefreshList(string selected)
        {
            list.Items.Clear(); foreach (AndroidEnvironment e in environments) list.Items.Add(e);
            list.DisplayMember = "Name"; int i = environments.FindIndex(e => e.Id == selected); list.SelectedIndex = i < 0 ? 0 : i;
        }
        AndroidEnvironment Current() { return list.SelectedItem as AndroidEnvironment; }
        static Button ButtonFor(string text, int x, int y) { Button b = new Button(); b.Text = text; b.SetBounds(x, y, 84, 30); return b; }
        string Ask(string title, string value)
        {
            using (Form f = new Form())
            {
                f.Text = title; f.FormBorderStyle = FormBorderStyle.FixedDialog; f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(320, 92); f.MinimizeBox = f.MaximizeBox = false; f.Font = Font;
                TextBox t = new TextBox(); t.Text = value; t.SetBounds(10, 10, 300, 24);
                Button ok = new Button(); ok.Text = "OK"; ok.DialogResult = DialogResult.OK; ok.SetBounds(150, 48, 75, 28);
                Button cancel = new Button(); cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel; cancel.SetBounds(235, 48, 75, 28);
                f.Controls.AddRange(new Control[] { t, ok, cancel }); f.AcceptButton = ok; f.CancelButton = cancel;
                return f.ShowDialog(this) == DialogResult.OK ? t.Text : null;
            }
        }
        static bool Valid(string s) { return !string.IsNullOrWhiteSpace(s) && !s.Contains("|") && !s.Contains("\r") && !s.Contains("\n"); }
    }
}
