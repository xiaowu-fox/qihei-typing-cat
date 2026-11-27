// 黑色打字猫 安装器: 主程序作为嵌入资源; 支持安装(快捷方式/自启)与卸载
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

internal class Setup
{
    private const string AppExeName = "黑色打字猫.exe";
    private const string ResId = "deskcat.exe";
    private const string RunValue = "DeskCat";

    private static string DefaultDir
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "黑色打字猫"); }
    }

    // WScript.Shell 创建快捷方式(动态 COM, 无需额外引用)
    private static void CreateShortcut(string lnkPath, string target, string workDir, string args)
    {
        Type t = Type.GetTypeFromProgID("WScript.Shell");
        object shell = Activator.CreateInstance(t);
        try
        {
            object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
            Type st = sc.GetType();
            st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { target });
            st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { workDir });
            if (!string.IsNullOrEmpty(args))
                st.InvokeMember("Arguments", BindingFlags.SetProperty, null, sc, new object[] { args });
            st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { target + ",0" });
            st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
        }
        finally { Marshal.ReleaseComObject(shell); }
    }

    private static void SetAutoRun(bool on, string exePath)
    {
        using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
        {
            if (key == null) return;
            if (on) key.SetValue(RunValue, "\"" + exePath + "\"");
            else key.DeleteValue(RunValue, false);
        }
    }

    private static void KillApp()
    {
        try
        {
            foreach (var p in Process.GetProcesses())
            {
                try { if (p.MainModule.FileName.EndsWith(AppExeName, StringComparison.OrdinalIgnoreCase)) p.Kill(); }
                catch { }
            }
        }
        catch { }
    }

    private static int Install(string dir, bool desk, bool startMenu, bool autoRun)
    {
        Directory.CreateDirectory(dir);
        string appPath = Path.Combine(dir, AppExeName);
        // 写出内嵌主程序
        using (Stream rs = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResId))
        using (FileStream fs = new FileStream(appPath, FileMode.Create, FileAccess.Write))
        {
            if (rs == null) throw new Exception("内嵌主程序资源缺失");
            rs.CopyTo(fs);
        }
        // 复制自身作为卸载器
        string uninstPath = Path.Combine(dir, "uninst.exe");
        File.Copy(Assembly.GetExecutingAssembly().Location, uninstPath, true);
        // 快捷方式
        if (desk)
            CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "黑色打字猫.lnk"),
                appPath, dir, "");
        if (startMenu)
        {
            string smDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "黑色打字猫");
            Directory.CreateDirectory(smDir);
            CreateShortcut(Path.Combine(smDir, "黑色打字猫.lnk"), appPath, dir, "");
            CreateShortcut(Path.Combine(smDir, "卸载黑色打字猫.lnk"), uninstPath, dir, "/uninstall");
        }
        SetAutoRun(autoRun, appPath);
        return 0;
    }

    private static void Uninstall(string dir)
    {
        KillApp();
        // 删快捷方式与自启
        TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "黑色打字猫.lnk"));
        TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "黑色打字猫"));
        SetAutoRun(false, null);
        // 自身位于安装目录, 用临时批处理延迟清理整个目录并自删
        string bat = Path.Combine(Path.GetTempPath(), "deskcat_uninst.bat");
        File.WriteAllText(bat,
            "@echo off\r\nping 127.0.0.1 -n 3 >nul\r\nrmdir /s /q \"" + dir + "\"\r\n del /q \"" + bat + "\"\r\n",
            System.Text.Encoding.Default);
        Process.Start(new ProcessStartInfo("cmd.exe", "/c \"" + bat + "\"") { CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
    }

    private static void TryDelete(string p)
    {
        try { if (Directory.Exists(p)) Directory.Delete(p, true); else if (File.Exists(p)) File.Delete(p); }
        catch { }
    }

    [STAThread]
    private static void Main(string[] args)
    {
        string dir = DefaultDir;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i].Equals("/uninstall", StringComparison.OrdinalIgnoreCase))
            {
                Uninstall(DefaultDir);
                return;
            }
        }
        Application.EnableVisualStyles();
        var form = new Form
        {
            Text = "黑色打字猫 安装向导",
            Width = 440, Height = 290,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterScreen,
            MaximizeBox = false
        };
        var lblDir = new Label { Text = "安装位置：", Left = 20, Top = 22, Width = 90 };
        var txtDir = new TextBox { Left = 110, Top = 19, Width = 230, Text = dir };
        var btnBrowse = new Button { Left = 348, Top = 17, Width = 65, Text = "浏览…" };
        btnBrowse.Click += delegate
        {
            using (var d = new FolderBrowserDialog { Description = "选择安装位置" })
            {
                if (d.ShowDialog() == DialogResult.OK) txtDir.Text = d.SelectedPath;
            }
        };
        var chkDesk = new CheckBox { Left = 25, Top = 60, Width = 180, Text = "创建桌面快捷方式", Checked = true };
        var chkStart = new CheckBox { Left = 25, Top = 90, Width = 220, Text = "创建开始菜单快捷方式", Checked = true };
        var chkRun = new CheckBox { Left = 25, Top = 120, Width = 220, Text = "开机自动启动", Checked = false };
        var btnInstall = new Button { Left = 60, Top = 175, Width = 110, Text = "立即安装" };
        var btnUninst = new Button { Left = 185, Top = 175, Width = 110, Text = "卸载旧版本" };
        var btnExit = new Button { Left = 310, Top = 175, Width = 90, Text = "退出" };
        btnInstall.Click += delegate
        {
            try
            {
                Install(txtDir.Text.Trim(), chkDesk.Checked, chkStart.Checked, chkRun.Checked);
                if (MessageBox.Show("安装完成！是否立即启动黑色打字猫？", "安装成功",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    Process.Start(Path.Combine(txtDir.Text.Trim(), AppExeName));
                form.Close();
            }
            catch (Exception ex) { MessageBox.Show("安装失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };
        btnUninst.Click += delegate
        {
            if (MessageBox.Show("将卸载已安装的黑色打字猫并删除其快捷方式，确定继续吗？", "确认卸载",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Uninstall(string.IsNullOrEmpty(txtDir.Text) ? DefaultDir : txtDir.Text.Trim());
                MessageBox.Show("卸载已在后台执行，窗口将在几秒后清理完成。", "卸载");
                form.Close();
            }
        };
        btnExit.Click += delegate { form.Close(); };
        foreach (Control c in new Control[] { lblDir, txtDir, btnBrowse, chkDesk, chkStart, chkRun, btnInstall, btnUninst, btnExit })
            form.Controls.Add(c);
        Application.Run(form);
    }
}
