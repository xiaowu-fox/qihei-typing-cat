// v1.0.0 更新: 检查更新改为 GitHub Releases 自动检测, 弹窗展示更新日志, 支持一键下载并自动替换重启
// 黑色打字猫 DeskCat v10.0 - 透明置顶桌宠
// v10.0 新增: 全屏(游戏/视频)时不再整只消失——自动滑到最近的屏幕边缘, 只露出一个猫头;
//              点一下猫头带弹性动画滑回原位露出全身; 再点猫头 / 点屏幕别处 / 15 秒无人理会自动缩回探头.
//              修复: 点击猫自己导致前台切换时, 不再被误判成"退出全屏"
// v8.9 修复: 调色板改为正常激活、直接可点击(原 NOACTIVATE+鼠标钩子 PostMessage 转发
//              在 WPF 菜单鼠标捕获下会被抑制, 导致点不动看似卡住), 并定位到子菜单外侧不重叠
// v8.8 优化: 菜单打开定位与动效——主菜单在模型上方缩放浮入(底部锚点),
//              二级菜单贴主菜单左侧滑入、不遮挡主菜单, 三级及更深层级逐级向左展开,
//              各级菜单打开均带淡入+位移+缩放缓动动画, 靠近屏幕左边缘时自动翻转不溢出
// v8.0 新增: 菜单整合(新设「设置」菜单, 取消调试/开发者菜单, 右上角按钮一键切换菜单黑白主题)
//              菜单顶部问答对话框(问电脑知识/天气/电脑状态/心情, 气泡回答, 本地规则零依赖)
//              瞳孔随用户操作变圆变细, 情绪变化同步触发瞳孔
//              碎碎念气泡美化(不遮挡猫模型, 弹性入场+呼吸浮动+小尾巴)
//              键盘皮肤(经典白/暗夜黑/RGB幻彩/青柠, RGB 灯效实时流动)
//              听歌时猫耳内侧 RGB 闪动(两款皮肤同步)
//              情绪模块(愉悦/愤怒/悲伤/恐惧/惊讶/平静随机轮动, 只保留动作眼神不触发碎碎念), 取消偷吃小鱼干事件
// 黑色打字猫 DeskCat v7.11 - 透明置顶桌宠
// v7.11 新增: 右键菜单顶层改成 3×3 图标卡片九宫格(子菜单仍是深色卡片列表), 更接近 Win11 快捷设置的那种磁贴感(毛色/眼睛/内耳三页签 + 色块 + 色相/饱和/明度滑杆, 实时上身)
//              设置窗口改圆角深色卡片(键鼠大小同款), 右键菜单点选后不再自动收起, 方便连续调
// v7.9: 皮肤仍是两款(柒嘿/呆猫), 修正说明文件与换肤逻辑; 不再提供额外立体皮肤
// v7.8 新增: 键鼠模型无级缩放(滑杆 70%~132% 实时预览, 滚轮微调 1%, 位置与爪子敲键自动跟随)
// v7.7 新增: 视线系统(打字时在 看键盘/看鼠标/乱看 之间随机切换) + 生气怒视/被拎瞪眼/偷吃盯鱼/刚醒迷蒙
// v7.6 新增: 小猫眼神变化(注视飘移 / 听歌陶醉眯眼+眼神跟着音符飘 / 惊吓瞪眼瞳孔缩小 /
//              慢眨眼与连眨两下 / 开心瞳孔变圆), 两款皮肤同步, 右键「交互」可开关
// v7.5 新增: 听歌时尾巴隔几秒开心地摇几下 + 头部不定时轻晃几下(各自独立随机, 带柔和包络)
// v7.4 修复: 音乐检测失效(IAudioSessionControl2 的 IID 写错, 所有会话 QueryInterface 都失败)
//             全屏隐藏改为只针对视频/游戏: 用显示器物理矩形判定真正的全屏(不再被高DPI缩放误判),
//             音乐播放器/办公/聊天/浏览器(可选)全屏都不躲, 播放器出声时照常出现音符+摇头动作
//             密码框检测改为"只看当前焦点控件", 并用 UI Automation 兜底浏览器/自绘密码框
// v7.2 调整: 眼罩加大改为黄色猫爪款并跟随头部运动 / WASAPI 检测真正播放(暂停停止不触发) / 律动多频自然化
// v7.1 调整: 密码保护只戴眼罩不闭眼 / *号仅在密码框输入时出现, 平时正常飘字母 / 靠近判定半径加大
// v7.0 新增: 全屏(游戏/视频)自动隐藏(可开关) / 密码框检测->戴眼罩 / 音乐律动->漂浮音符+自然摇头
//             落地阴影+身体体积渐变(3D感) / 眼睛追鼠标仅在光标靠近时触发, 远离回正 / 修复盯键盘眼珠脱眶
// v4.1 萌化顶格: 圆蛋体态+白肚皮/星星圆眼+粉腮红粉内耳/短胖爪爪(趾bump+粉肉垫)/后脚掌
//             皮肤衣袖同色+袖口/打字抬爪-落爪-回弹弧线+键帽下沉+身体起伏+耳朵抖动
// 你打字它跟着敲(按真实键位敲对应键)、键帽从该键飞出、眨眼甩尾巴、连续打字会烦躁
// v4 新增: 20秒不打字直接裹小被子睡觉(任意打字/摸头/拖动唤醒) / 默认模型坐办公椅+挂工牌
//          6款职业皮肤(默认工牌/上班族/学生/电商客服/医生/程序员) / 碎碎念常驻(哲学+鸡汤+猫生感悟, 不定时触发)
// v4 精简: 取消打盹/喝咖啡 / 取消换毛色 / 取消碎碎念开关/摸摸头菜单/来句碎碎念 / 取消演示功能
// v2 新增: 联网天气预报 / 摸头撸猫 / 手动拖动 / 调试状态栏+托盘
// WPF (.NET Framework 4.8), 单文件 exe, 仅用系统自带组件
// 编译: csc /target:winexe /win32manifest:app.manifest /win32icon:黑色打字猫.ico /r:WPF\PresentationCore.dll /r:WPF\PresentationFramework.dll /r:WPF\WindowsBase.dll /r:System.Xaml.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:Microsoft.VisualBasic.dll Program.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;
using ShapePath = System.Windows.Shapes.Path;
using WF = System.Windows.Forms;
using SD = System.Drawing;
using VB = Microsoft.VisualBasic;

namespace DeskCat
{
    public static class Program
    {
        internal static bool ShotMask, ShotMusic, ShotLuoHuman;
        internal static double ShotHopT = -1; // 离线出图: 强制眼罩/音乐/罗小黑人形态
        internal static bool ShotNoDialog; // 离线验证: 配置窗不真正弹出, 只记录被调用
        [STAThread]
        public static void Main(string[] args)
        {
            bool isShot = false;
            for (int i = 0; i < args.Length; i++) if (args[i] == "--shot") isShot = true;
            bool createdNew = true;
            // --shot 为离线出图调试模式, 不参与单实例互斥, 避免与正在运行的桌宠冲突
            System.Threading.Mutex mutex = null;
            if (!isShot)
            {
                mutex = new System.Threading.Mutex(true, "DeskCat_SingleInstance_2026", out createdNew);
                if (!createdNew)
                {
                    MessageBox.Show("猫咪已经在桌面上啦，右键它可以打开菜单。", "黑色打字猫");
                    return;
                }
            }
            string shotPath = null;
            bool irritShot = false;
            double scaleShot = 0;
            string shotSkin = null, shotState = null;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "--shot") shotPath = args[i + 1];
                if (args[i] == "--scale") double.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out scaleShot);
                if (args[i] == "--skin") shotSkin = args[i + 1];
                if (args[i] == "--state") shotState = args[i + 1];
            }
            for (int i = 0; i < args.Length; i++)
                if (args[i] == "--irrit") irritShot = true;
            // v7.0 离线出图调试: 强制眼罩/音乐状态
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--mask") ShotMask = true;
                if (args[i] == "--music") ShotMusic = true;
                if (args[i] == "--luoform") ShotLuoHuman = i + 1 < args.Length && args[i + 1] == "human";
                if (args[i] == "--nodialog") ShotNoDialog = true;
                if (args[i] == "--hopat" && i + 1 < args.Length) { double hv; if (double.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out hv)) ShotHopT = hv; }
            }
            try
            {
                var app = new Application();
                app.ShutdownMode = ShutdownMode.OnMainWindowClose;
                app.DispatcherUnhandledException += delegate(object s, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs ea)
                {
                    try { WriteCrash("未处理异常: " + ea.Exception); } catch { }
                    ea.Handled = true;
                };
                AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs ea)
                {
                    try { WriteCrash("致命异常: " + ea.ExceptionObject); } catch { }
                };
                var win = new CatWindow(shotPath, irritShot, scaleShot, shotSkin, shotState);
                app.Run(win);
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "deskcat_error.txt"), ex.ToString()); } catch { }
                throw;
            }
            GC.KeepAlive(mutex);
        }

        private static void WriteCrash(string msg)
        {
            string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskCat");
            System.IO.Directory.CreateDirectory(dir);
            System.IO.File.AppendAllText(System.IO.Path.Combine(dir, "log.txt"),
                DateTime.Now.ToString("MM-dd HH:mm:ss") + " " + msg + Environment.NewLine);
        }
    }

    public class CatWindow : Window
    {
        // ---------- Win32 ----------
        private delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X; public int Y; }
        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT { public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT { public POINT pt; public uint mouseData; public uint flags; public uint time; public IntPtr dwExtraInfo; }
        [DllImport("user32.dll")] private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll")] private static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT p);
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] private static extern uint MapVirtualKey(uint uCode, uint uMapType);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        private delegate bool EnumChildProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr hWndParent, EnumChildProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);
        private const int GWL_STYLE = -16;
        private const int ES_PASSWORD = 0x0020;
        // v7.4 全屏/密码判定所需接口
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")] private static extern IntPtr WindowFromPoint(POINT p);
        [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr h, int flags);
        [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] private static extern bool ScreenToClient(IntPtr h, ref POINT p);
        private const int GA_ROOT = 2;
        [DllImport("user32.dll")] private static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO info);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr GetParent(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hWnd, int flags);
        [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO info);
        [StructLayout(LayoutKind.Sequential)]
        private struct GUITHREADINFO
        {
            public int cbSize; public int flags;
            public IntPtr hwndActive, hwndFocus, hwndCapture, hwndMenuOwner, hwndMoveSize, hwndCaret;
            public RECT rcCaret;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize; public RECT rcMonitor; public RECT rcWork; public int dwFlags;
        }
        private const int MONITOR_DEFAULTTONEAREST = 2;

        private IntPtr _kbHook = IntPtr.Zero;
        private LowLevelProc _kbProc;
        private IntPtr _msHook = IntPtr.Zero;
        private LowLevelProc _msProc;

        // ---------- 场景 ----------
        private Canvas _root;
        private Canvas _bubbleLayer;
        private Canvas _heartLayer;
        private Canvas _eyeLCanvas, _eyeRCanvas;
        private Ellipse _pupilL, _pupilR;
        private Ellipse _eyeBallL, _eyeBallR, _hiL1, _hiR1;
        private double _pupilBaseX = 181, _pupilBaseY = 150;   // v7.6 眼睛中心(瞳孔按中心定位)
        private ShapePath _tailShape;
        private ScaleTransform _eyeScaleL, _eyeScaleR;
        // v6.0 捏脸变换(柒嘿)
        private ScaleTransform _headFaceScale, _earScaleL, _earScaleR, _bodyShapeT;
        private RotateTransform _tailRot;
        private ShapePath _earLShape, _earRShape, _earLiShape, _earRiShape;
        private ShapePath _armL, _armR;
        private Canvas _armGroup; private Ellipse _capL, _capR; private ShapePath _seamL, _seamR;
        private double _armVis;
        private ShapePath _clawL, _clawR;
        private ShapePath _fingerL, _fingerR;
        private static readonly Point ShoulderL = new Point(154, 224);
        private static readonly Point ShoulderR = new Point(258, 224);
        private static readonly Point RestArmL = new Point(146, 276);
        private static readonly Point RestArmR = new Point(266, 276);
        private const double CatS = 0.88; // 猫模型整体比例(键盘鼠标不变)
        private Canvas _catGroup;
        private Ellipse _pawL, _pawR;
        private RotateTransform _pawLRot, _pawRRot;
        private ScaleTransform _mousePulse;
        private TranslateTransform _mouseMove;
        private Rectangle _wheel;
        private double _mOffX, _mOffY, _mTargetX, _mTargetY;
        private double _wheelPulse;
        private Border _meow;
        private TextBlock _meowText;
        private StackPanel _outerStack;
        private Grid _outerGrid;
        private ScaleTransform _layoutScale;
        private ShapePath _happyL, _happyR;
        private Ellipse _blushL, _blushR;
        // v4.1 萌化顶格细节: 趾 bump/袖口/肉垫/白嘴套/舌头/身体呼吸起伏/耳朵抖动
        private ShapePath _toesL, _toesR, _cuffL, _cuffR;
        private Rectangle _pupilHiL, _pupilHiR;
        private ShapePath _sleepL, _sleepR;
        private Ellipse _tongue;
        private TranslateTransform _catBob;
        // v5.8 扶鼠标时身体整体侧倾(缩短手臂), 猫组与手臂组共用同一旋转
        private RotateTransform _catLeanRot;
        private double _leanAngle;
        private const double LeanAnchorX = 206, LeanAnchorY = 312;
        private RotateTransform _earTwL, _earTwR;
        private double _bobV, _earTwLV, _earTwRV;
        private readonly SolidColorBrush _sleeveBrush = new SolidColorBrush(Color.FromRgb(24, 24, 26));
        private readonly SolidColorBrush _sleeveEdge = new SolidColorBrush(Color.FromRgb(24, 24, 26));
        private readonly Brush _creamBrush = new SolidColorBrush(Color.FromRgb(247, 242, 234));
        private readonly SolidColorBrush _padBrush = new SolidColorBrush(Color.FromRgb(242, 152, 162));
        private readonly Brush _furGrad = MakeFurGrad();
        private readonly TranslateTransform _solidPar = new TranslateTransform(0, 0);
        private readonly Brush _earPinkGrad = MakeEarPinkGrad();
        private readonly Brush _irisGrad = MakeIrisGrad();

        // ---------- 毛色(固定玄猫黑) ----------
        private SolidColorBrush _furBrush = new SolidColorBrush(Color.FromRgb(24, 24, 26));
        private SolidColorBrush _innerEarBrush = new SolidColorBrush(Color.FromRgb(46, 46, 46));
        private SolidColorBrush _whiskerBrush = new SolidColorBrush(Color.FromRgb(201, 201, 201));
        private SolidColorBrush _mouthBrush = new SolidColorBrush(Color.FromRgb(74, 74, 74));
        private SolidColorBrush _browBrush = new SolidColorBrush(Color.FromRgb(90, 90, 90));

        // ---------- 状态 ----------
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private double _lastT;
        private double _frameDtOverride;
        private readonly Random _rnd = new Random();
        private double _now;
        private Point _pawLPos = new Point(176, 318);
        private Point _pawRPos = new Point(236, 318);
        private bool _typeLeftNext;
        // ---------- v9.0 爪子动画: 敲击状态机(相位曲线) + X 临界弹簧 + 手腕旋转 ----------
        // 相位单向推进、事件可在连续点重触发, 任意连打速度下 Y 都连续; 曲线自带预备/挤压拉伸/回弹
        private class PawPhysics
        {
            public double Px, Py;          // 实际位置(每帧同步到 _pawLPos/_pawRPos)
            public double Vx;              // X 弹簧速度(临界阻尼追键位)
            public double Phase;           // 敲击相位: 0=贴地, >0=敲击中(单向推进到1)
            public double Dur = 0.16;      // 本次敲击时长
            public double LiftH = 12;      // 本次抬爪高度
            public double SqMax = 0.6;     // 本次触底压扁峰值
            public bool Queued;            // 下落/回弹段排队的下一次敲击
            public double Off, Sq, Stretch; // 曲线输出: Y偏移/压扁/空中拉长
            public double Ang, AngV;       // 手腕角度及速度
            public double RestX;           // 休息位 X(角度基准)
            public bool WasMouse;          // 上一帧是否扶鼠标
            public RotateTransform Rot;
            public double OutW = 32, OutH = 30;

            // 键盘敲击: power 控制力度(大键/烦躁更大), 任意相位都可安全重触发
            public void Trigger(double power, Random rnd)
            {
                if (Phase <= 0.01)
                {
                    Phase = 0.001;
                    Dur = 0.14 + rnd.NextDouble() * 0.05;
                    LiftH = (10 + rnd.NextDouble() * 4) * power;
                    SqMax = 0.55 * power;
                }
                else if (Phase < 0.45)
                {
                    // 重触发到抬起段 0.12; 反解 LiftH 使新曲线在该点 Off=当前 Off -> 无跳变
                    const double tp = 0.12;
                    double u = tp / 0.3;
                    double coef = -Math.Sin(u * Math.PI / 2);
                    LiftH = Math.Max(6, -Off / coef);
                    Phase = tp;
                    Dur = 0.14 + rnd.NextDouble() * 0.05;
                    SqMax = 0.55 * power;
                }
                else Queued = true;
            }

            // 鼠标点击: 不抬爪, 直接进入触底压扁回弹段, 表现为"下压点按"
            public void Click(Random rnd)
            {
                Phase = 0.56;
                Dur = 0.12;
                LiftH = 10;
                SqMax = 0.6;
                Queued = false;
            }
        }
        private PawPhysics _pawPhysL, _pawPhysR;
        private TranslateTransform _mouseClickMove;
        private double _mouseClickV;
        private double _burstStart = 0, _lastKeyActivity = 0, _irrit;
        private double _nextGrumbleAt;
        private bool _relieved;
        private bool _irritShot;
        private Line _browL, _browR;
        private ShapePath _mouthSmile, _mouthFrown, _anger, _sweat, _nose;
        private readonly SolidColorBrush _noseBrush = new SolidColorBrush(Color.FromRgb(214, 130, 130));
        private ScaleTransform _angerScale;
        private double _mouseActiveUntil;
        private double _lastMouseMove;
        // 最后一次"用户活动"(键盘或鼠标取较晚者), 仅用于睡眠/空闲判定;
        // 烦躁、打字低头等必须严格区分键盘的逻辑仍直接用 _lastKeyActivity
        private double LastActivity { get { return Math.Max(_lastKeyActivity, _lastMouseMove); } }
        private Point _lastCursor;
        private bool _prevLBtn, _prevRBtn;
        private double _mousePulseV;
        private double _nextBlinkAt = 2.0;
        private double _blinkStart = -10;
        // ---------- v7.6 眼神表情(注视飘移/陶醉眯眼/瞳孔伸缩/惊吓瞪眼/慢眨连眨) ----------
        private bool _eyeExpr = true;                 // 眼神变化总开关
        private readonly List<double> _blinkPulses = new List<double>();   // 眨眼脉冲起始时刻
        private readonly List<double> _blinkDurs = new List<double>();     // 每个脉冲时长
        private double _shockAt = -10, _shockEndAt = -10;                  // 惊吓瞪眼区间
        private double _gazeX, _gazeY;                // 平滑后的注视点偏移
        private double _exprOpen = 1;                 // 睁眼程度(1=正常, <1 眯, >1 瞪)
        private double _pupScale = 1;                 // 瞳孔缩放
        private double _pupRound;                     // 瞳孔圆化 0竖瞳 1圆瞳
        private double _mGlazeStart = -10, _mGlazeEnd = -10, _mGlazeNextAt;  // 听歌陶醉眯眼
        private double _mGlazeEnv;                    // 陶醉眯眼包络(两款皮肤共用)
        private double _nextWanderAt;
        private Vector _wanderTarget;
        private double _tailWag;
        private double _meowUntil = -10;
        private double _lastKeyAt;
        private readonly List<Bubble> _bubbles = new List<Bubble>();
        private double _scale = 1.0;
        private string _shotPath;
        private long _keyCount;
        private double _fps = 60;

        // ---------- 拖动 / 摸头 ----------
        private int _grabMode; // 0无 1按在头上待定 2摸头中 3拖动中
        private double _lastReleaseAt = -1;
        private int _clickStreak;
        private Point _dragOffset;
        private bool _dragged;
        private bool _dragLogged;
        private Point _lastPetPos;
        private double _petHeat;
        private double _lastHeartAt;
        private double _happy;
        private int _petCount;
        private readonly List<Heart> _hearts = new List<Heart>();
        private IntPtr _prevForeground = IntPtr.Zero;

        // ---------- 键位映射 ----------
        private readonly Dictionary<uint, Rect> _keyRects = new Dictionary<uint, Rect>();
        private readonly Dictionary<uint, Rectangle> _keyCaps = new Dictionary<uint, Rectangle>();
        private readonly List<KeyValuePair<Rectangle, double>> _keyFlashes = new List<KeyValuePair<Rectangle, double>>();
        private Point _keyTargetL = new Point(188, 306), _keyTargetR = new Point(252, 306);
        private double _keyTargetLUntil = -10, _keyTargetRUntil = -10;

        // ---------- 手摸头 ----------
        private Canvas _petHand;
        private TranslateTransform _petHandMove;
        private RotateTransform _petHandRot;
        private double _handPetUntil = -10;
        private Point _lastDownPos;

        // ---------- 睡觉(闭眼+Zzz, 无帽无被) ----------
        private int _catState; // 0清醒 1睡觉
        private Canvas _zzzLayer;
        private class Zzz { public TextBlock Node; public double X, Y, Age; }
        private readonly List<Zzz> _zzzs = new List<Zzz>();
        private double _nextZzzAt;
        private Canvas _blanket;          // 旧被子, 保留字段但不再显示
        private TranslateTransform _blanketMove;
        private double _blanketT;         // 睡眠过渡进度 0~1(沿用旧名, 现驱动闭眼)
        private RotateTransform _headNod;
        private Canvas _headGroup;

        // v5.8 偷吃小鱼干彩蛋(空闲随机触发, 独立自包含图层, 两款皮肤共用)
        private int _snackState; // 0无 1进行中
        private bool _snacking; // 偷吃手臂当前可见, 用于隐藏猫原有手臂避免"第三只手"
        private double _snackStart, _snackDur = 3.8;
        private double _nextSnackCheck = 8;
        private Canvas _snackLayer;
        private ShapePath _snackArm, _snackFish;
        private Ellipse _snackPaw, _snackFishEye;
        private double _snackChew;
        // v5.8 打字低头找键盘字母: 头部小幅左右转动 + 低头
        private RotateTransform _huntRot;
        private TranslateTransform _huntMove;
        private double _keyHunt, _huntPhase;
        // v7.7 视线模式: 打字时在「看键盘 / 看鼠标 / 乱看」之间随机切换; 另含怒视/被拎/偷吃/刚醒
        private int _gazePlay;            // 打字时的当前选法 0=看键盘 1=看鼠标 2=乱看
        private double _gazePlayUntil;    // 当前选法到期时间
        private int _gazeMode;            // 当帧最终视线类型
        private double _gazeTX, _gazeTY;   // 当帧视线目标(猫坐标像素, 供呆猫共用)
        private double _wakeGlanceUntil;   // 刚醒来迷蒙瞟的截止时间
        private double _wasSleepT;         // 上一帧睡眠进度(用于检测醒来)
        private int _gazeLog = -1;         // debug 用: 上一次记录的视线类型

        // ---------- 职业皮肤 ----------
        private string _skin = "default";
        private bool _luoHuman;   // 罗小黑双形态：false=猫形态，true=人形态（双击桌宠或右键菜单切换）
        // 罗小黑桌宠化互动动作：挠头/站起来/跳两下/玩毛线球或伸懒腰/打哈欠/探头/扭一扭，整只桌宠参与但不影响打字/握鼠/睡眠
        private string _luoAction = "", _luoLastAction = "";
        private double _luoActionStart, _luoActionDur, _luoNextAction;
        private Image _luoVideoImg;
        private Image _luoVideoPrevImg;
        private double _luoCrossStart = -1, _luoCrossDur = 0.45;
        private bool _luoVideoOn;
        private bool _luoVideoNeedBase;
        private bool _luoIdleLoopOn;
        private double _luoIdleT0;
        private string _luoVideoPrefix = "";
        private int _luoVideoFrame = -1;
        private readonly System.Collections.Generic.Dictionary<string, int> _luoClipCounts = new System.Collections.Generic.Dictionary<string, int>();
        private readonly System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<UIElement, Visibility>> _luoVideoSaved = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<UIElement, Visibility>>();
        private int _luoActionSide = 1;
        private ScaleTransform _luoRigScale;
        private RotateTransform _luoRigRot;
        private TranslateTransform _luoRigMove;
        // 跳跃专用分层：坐垫留在地面，角色单独做蓄力→蹬地→腾空→落地缓冲→回正
        private Image _luoGround;
        private ScaleTransform _luoGroundScale;
        private bool _luoJumpActive, _luoGroundOn;
        private double _luoJumpDx, _luoJumpDy = 0, _luoJumpSx = 1, _luoJumpSy = 1, _luoJumpRot = 0, _luoGroundSy = 1;
        private MenuItem _luoActionMenu, _luoMenuSpecial, _luoMenuYawn, _luoMenuPlay;
        private Canvas _skinBack, _skinBody, _skinHead, _skinProp;
        private Canvas _whiskerLayer;
        private Canvas _maidRig;
        private Canvas _maidV3Rig;
        private Canvas _maidV3Fx;
        private bool _maidV3;
        private bool _v3Qiyu;
        private string _v3QiyuFrameKey = "";
        private RotateTransform _v3QiyuTilt;
        private double _v3QiyuMousePhase, _v3QiyuPrevOffX, _v3QiyuPrevOffY;
        private bool _v3QiyuMouseB;
        private double _v3QiyuNextShy = 7.5, _v3QiyuShyUntil;
        private Image _v3QiyuFade, _v3QiyuBreath, _v3QiyuEyes, _v3QiyuEyesWhite, _v3QiyuHandL, _v3QiyuHandR;
        private Canvas _v3QiyuEyesHost;
        private TranslateTransform _v3QiyuEyesMove;
        // 新祁煜骨骼：待机/打字时拆成稳定身体 + 可连续旋转/平移的头部层（眼、眨眼、开心头层共用同一头部变换）。
        private Image _v3QiyuHead;
        private RotateTransform _v3QiyuHeadRot;
        private TranslateTransform _v3QiyuHeadMove;
        private double _v3QiyuHeadAngle, _v3QiyuHeadX, _v3QiyuHeadY;
        // 初音未来双马尾二级摆动：头发不是硬邦邦跟着头转，而是像钟摆一样滞后、回弹。
        private Image _v3QiyuTailL, _v3QiyuTailR;
        private RotateTransform _v3QiyuTailLRot, _v3QiyuTailRRot;
        private SkewTransform _v3QiyuTailLSkew, _v3QiyuTailRSkew;
        private double _v3QiyuTailLA, _v3QiyuTailLV, _v3QiyuTailRA, _v3QiyuTailRV;
        // 自然方向眼帧补丁：A/B 两层在方向切换时做短交叉淡入，避免贴片滑动和双瞳重影。
        private Image _v3QiyuEyesA, _v3QiyuEyesB;
        private string _v3QiyuEyeFrom = "c", _v3QiyuEyeTo = "c", _v3QiyuEyePose = "c", _v3QiyuEyeShownFrom = "", _v3QiyuEyeShownTo = "";
        private double _v3QiyuEyeBlend = 1.0;
        // 握鼠手局部平滑旋转动画（稳定 mouse 底图 + 局部手部补丁帧）。
        private Image _v3QiyuMouseHand;
        private string _v3QiyuMouseHandKey = "";
        private double _v3QiyuMouseAngle;
        private string _v3QiyuFadeKey = "", _v3QiyuGazeShown = "";
        private string _v3QiyuHandLKey = "", _v3QiyuHandRKey = "";
        private double _v3QiyuHandAlpha, _v3QiyuEyesAlpha;
        private Image _v3QiyuBlink, _v3QiyuHappyHead;
        private double _v3QiyuBlinkAlpha, _v3QiyuHappyAlpha;
        private double _v3QiyuFadeStart = -10, _v3QiyuFadeDur = 0.1, _v3QiyuFadeElapsed, _v3QiyuAnimTime;
        private double _v3QiyuCursorX, _v3QiyuCursorY, _v3QiyuGazeX, _v3QiyuGazeY;
        private TextBlock[] _v3QiyuZzz;
        private Canvas _v3QiyuSleepLayer;
        private Canvas[] _v3QiyuDreamBubbles;
        private double _v3QiyuSleepFxAlpha, _v3QiyuSleepFxTime;
        // 初音未来：听音乐循环动作（耳机灯环/音符特效 + 闭眼开心表情 + 头部轻摆 + 手指点拍）。
        private Image _v3QiyuMusicFx;
        private ImageSource[] _v3MusicFxFrames;
        private double _v3MusicBlend, _v3MusicClock;
        private int _v3MusicFxFrameIndex = -1;
        private const int MikuMusicFxFrameCount = 18;
        private const double MikuMusicLoopSeconds = 1.2;
        private string _v3BuiltSkin = "";
        private Image _v3Body, _v3BodyMouse, _v3BodyIdle, _v3TypeBase, _v3Keyboard, _v3Head, _v3HeadFade, _v3Tail, _v3ArmL, _v3ArmR, _v3TypeArmL, _v3TypeArmR, _v3ArmMouse, _v3ArmStable, _v3DeskMouse;
        private RotateTransform _v3BodyRot, _v3HeadRot, _v3TailRot, _v3ArmLRot, _v3ArmRRot, _v3TypeArmLRot, _v3TypeArmRRot, _v3ArmMouseRot;
        private TranslateTransform _v3BodyMove, _v3HeadMove, _v3ArmLMove, _v3ArmRMove, _v3TypeArmLMove, _v3TypeArmRMove, _v3ArmMouseMove, _v3ArmStableMove, _v3DeskMouseMove;
        private ScaleTransform _v3BodyBreath, _v3TypeBaseBreath;
        private TranslateTransform _v3TypeBaseMove;
        private double _v3PulseL, _v3PulseR, _v3PhaseL, _v3PhaseR, _v3RowL, _v3RowR, _v3MouseReach, _v3WorkBlend;
        private double _v3ClickL, _v3ClickR, _v3WheelEnergy, _v3WheelDir = 1;
        private double _v3MouseFollowX, _v3MouseFollowY;
        // 逐键跟手：目标/当前位移（设计坐标）与保持截止时间，左右手独立。
        private double _v3FollowLX, _v3FollowLY, _v3FollowRX, _v3FollowRY;
        private double _v3FollowTX, _v3FollowTY, _v3FollowTRX, _v3FollowTRY;
        private double _v3FollowHoldL, _v3FollowHoldR;
        private bool _v3ShotFxSeeded;
        private bool _v3HoldL, _v3HoldR;
        private Ellipse _v3PadL, _v3PadR, _v3WheelHint;
        private TranslateTransform _v3WheelMove;
        private double _v3NextBlink = 2.4, _v3BlinkUntil, _v3BlinkRepeatAt;
        private readonly Dictionary<string, BitmapImage> _v3HeadSources = new Dictionary<string, BitmapImage>(StringComparer.OrdinalIgnoreCase);
        private string _v3HeadTargetKey = "maidv3_head.png";
        private double _v3HeadFadeStart, _v3HeadFadeDuration = 0.08;
        private double _v3NextEar = 2.2, _v3EarStart, _v3EarUntil;
        private int _v3EarSide;
        private bool _v3WasHappy, _v3WasMouseActive;
        private double _v3NextIdlePose = 3.5, _v3IdlePoseStart, _v3IdlePoseDuration = 2.4;
        private double _v3IdlePoseTilt, _v3IdlePoseX;
        private int _v3IdlePoseKind;
        private readonly List<KeyValuePair<Rectangle, double>> _v3Glows = new List<KeyValuePair<Rectangle, double>>();
        private readonly List<KeyValuePair<Ellipse, double>> _v3Rings = new List<KeyValuePair<Ellipse, double>>();
        private RotateTransform _maidIdleRot;
        private ScaleTransform _maidBreath;
        private Image _maidArt;
        private Image _maidSleepArt;
        private Image _maidHappyArt;
        // 0=左上手 1=左基准手 2=左下手; 3=右上手 4=右基准手 5=右下手
        private Image[] _maidTypeImgs;
        private readonly double[] _maidTypeUntil = new double[6];
        private readonly double[] _maidTypeOpacity = new double[6];
        private Image _maidCuffL, _maidCuffR;
        private Image _maidHandL, _maidHandR;
        private Image _maidIrisL, _maidIrisR;
        private TranslateTransform _maidHandMoveL, _maidHandMoveR;
        private RotateTransform _maidHandRotL, _maidHandRotR;
        private TranslateTransform _maidEyeMoveL, _maidEyeMoveR;
        private Image _maidForearmL, _maidForearmR;
        private RotateTransform _maidForearmRotL, _maidForearmRotR;
        private ScaleTransform _maidForearmScaleL, _maidForearmScaleR;
        private TranslateTransform _maidForearmMoveL, _maidForearmMoveR;
        private double _maidArmLAngle, _maidArmRAngle;
        private double _maidArmLScale = 1, _maidArmRScale = 1;
        private double _maidArmLX, _maidArmLY, _maidArmRX, _maidArmRY;
        private Point _maidKeyL, _maidKeyR;
        private double _maidKeyLUntil, _maidKeyRUntil;
        private int _maidRowL = 1, _maidRowR = 1;
        private double _maidTypePulseL, _maidTypePulseR;
        private double _maidTypePhaseL, _maidTypePhaseR;
        private Canvas _maidFx;
        private Image _maidDesk;
        private TranslateTransform _maidSlide;
        private readonly List<KeyValuePair<Rectangle, double>> _maidGlows = new List<KeyValuePair<Rectangle, double>>();
        private readonly List<KeyValuePair<Ellipse, double>> _maidRings = new List<KeyValuePair<Ellipse, double>>();
        private Point _maidMousePos = new Point(82, 344);
        private double _maidMouseOffX, _maidMouseOffY;
        private double _maidMouseReach;
        private double _maidMouseGlowLUntil, _maidMouseGlowRUntil;
        private Ellipse _maidMouseGlowL, _maidMouseGlowR;
        private bool _maid;
        // 尾巴是独立切图层；待机时用小角度摆动，避免整张立绘一起晃。
        private Image _maidTail;
        private RotateTransform _maidTailRot;
        private double _maidTailAngle;
        private static readonly SolidColorBrush MaidSkinBrush = new SolidColorBrush(Color.FromRgb(255, 227, 214));
        private static readonly SolidColorBrush MaidSkinEdgeBrush = new SolidColorBrush(Color.FromRgb(232, 185, 168));
        private static readonly SolidColorBrush MaidHairBrush = new SolidColorBrush(Color.FromRgb(20, 20, 25));
        private static readonly SolidColorBrush MaidDressBrush = new SolidColorBrush(Color.FromRgb(24, 24, 30));
        private static readonly SolidColorBrush MaidWhiteBrush = new SolidColorBrush(Color.FromRgb(250, 247, 246));
        private static readonly SolidColorBrush MaidLaceBrush = new SolidColorBrush(Color.FromRgb(222, 216, 219));
        private static readonly SolidColorBrush MaidGoldBrush = new SolidColorBrush(Color.FromRgb(245, 190, 74));
        private static readonly SolidColorBrush MaidMouthBrush = new SolidColorBrush(Color.FromRgb(198, 105, 116));
        private SolidColorBrush _strapBrush;
        private Canvas _chairCanvas, _chairLayer, _badgeCanvas, _kbCanvas;
        // v7.8 键鼠模型无级缩放
        private double _kbScale = 1.0;
        private ScaleTransform _kbScaleT, _mouseScaleT;
        private Window _kbWin; private Slider _kbSlider; private TextBlock _kbPct;
        // v7.10 调色板窗口
        private Window _colorWin;
        private ShapePath _strapPath;
        private Rectangle _strapClip;
        private bool _kuro;
        private Canvas _mainMouse;
        private readonly List<MenuItem> _skinItems = new List<MenuItem>();
        private readonly List<string> _skinVals = new List<string>();
        private MenuItem _luoFormItem;
        private readonly string _shotSkin, _shotState;

        // ---------- 天气 ----------
        private class WeatherData
        {
            public string City = "", NowDesc = "", Source = "";
            public double NowTemp;
            public readonly double[] Min = new double[3];
            public readonly double[] Max = new double[3];
            public readonly string[] Desc = new string[3];
            public DateTime Updated;
        }
        private WeatherData _weather;
        private string _weatherState = "未获取";
        private int _fetching;
        private string _wCity = "苏州";
        private bool _wAuto;
        private double _wLat = double.NaN, _wLon = double.NaN;
        private string _geoKey = "\x01"; // 已解析坐标对应的城市键, 初始为不可能值
        private DispatcherTimer _weatherTimer;
        private DispatcherTimer _retryTimer;
        private Border _chip;
        private TextBlock _chipText;
        private bool _chipShow = true;
        private bool _weatherGreeted;
        private int _quickRetries;

        // ---------- 碎碎念(常驻, 不定时) ----------
        private double _nextMutterAt = 12;
        // v4.2 交互参数可调(右键→柒嘿的交互)
        private int _sleepIdleSec = 20;   // 多少秒不打字裹被睡, 0=不睡
        private int _chatLevel = 1;       // 碎碎念频率 0话痨 1标准 2安静 3极安静
        private int _irritSec = 10;       // 连续打字多少秒开始烦躁, 0=关闭
        private static readonly double[] ChatMin = { 12, 30, 90, 240 };
        private static readonly double[] ChatMax = { 30, 105, 240, 600 };
        private readonly List<MenuItem> _sleepItems = new List<MenuItem>();
        private readonly List<int> _sleepVals = new List<int>();
        private readonly List<MenuItem> _chatItems = new List<MenuItem>();
        private readonly List<MenuItem> _irritItems = new List<MenuItem>();
        private readonly List<int> _irritVals = new List<int>();
        // v4.2 电脑管家
        private Window _mgrWin; private Thread _mgrThread; private volatile bool _mgrRun; private TextBlock _mgrText;
        private double _todayUseSec; private string _todayDate = ""; private double _nextUseSaveAt = 60;
        [DllImport("kernel32.dll")] private static extern ulong GetTickCount64();
        private string _lastMutter = "";

        // ---------- 调试栏 / 托盘 ----------
        private bool _debugOn;
        private Border _debugBar;
        private TextBlock _debugText;
        private double _nextDebugAt;
        private WF.NotifyIcon _tray;
        private WF.ToolStripMenuItem _trayDebugItem;

        // ---------- 菜单 ----------
        private ContextMenu _menu;
        private Rectangle _menuGlassRect;          // v10.7 菜单毛玻璃底图(截图+模糊)
        private ImageBrush _menuGlassBrush;
        private FrameworkElement _menuGlassLayer;  // v10.8 玻璃层容器(模糊底图 + 色调层)
        private readonly List<MenuItem> _sizeItems = new List<MenuItem>();
        private readonly List<double> _sizeVals = new List<double>();
        private MenuItem _debugItem, _chipItem, _autoItem;
        // v5.9 开发者选项: 顶级菜单显示/隐藏
        private readonly List<MenuItem> _topItems = new List<MenuItem>();
        private readonly List<string> _topKeys = new List<string>();
        private readonly HashSet<string> _topHidden = new HashSet<string>();
        private MenuItem _devMenu = null, _devVisibilityMenu;

        // ---------- v7.0 全屏隐藏 / 隐私 / 音乐 / 阴影 ----------
        private bool _autoHideFs = true;      // 全屏(游戏/视频)时自动隐藏
        private bool _privacyProtect = true;  // 密码框保护: 检测到密码框自动戴眼罩, 且该时段飘字*号
        private bool _musicGroove = true;     // 音乐律动开关(仅音乐播放时出现听歌动作)
        private const double NearR = 320;     // 眼睛追鼠标的"靠近"判定半径(root 坐标, 覆盖整个窗口区域)
        private bool _isFullscreen;           // 当前前台窗口是否全屏
        private bool _privacyActive;          // 当前焦点是否在密码框
        private bool _musicActive;            // 当前是否检测到音乐播放器
        private DispatcherTimer _envTimer;    // 环境检测定时器(窗口隐藏后仍运行, 保证能恢复显示)
        private Canvas _maskQihei, _maskKuro; // 黄色猫爪眼罩(置于头部组/kuro场景内, 跟随头部运动)
        private Canvas _noteLayer;            // 音符层
        private Ellipse _groundShadow;        // 落地接触阴影
        private class CNote
        {
            public TextBlock Node; public double X, Y, VY, Age, Life, Phase, Sway;
        }
        private readonly List<CNote> _notes = new List<CNote>();
        private double _nextNoteAt;
        private RotateTransform _musicHeadRot;   // 柒嘿: 音乐时头部自然慢摆
        private TranslateTransform _musicBob;    // 柒嘿: 音乐时轻微上下起伏
        private double _musicHeadV;              // 呆猫: 音乐时头部摆动叠加值
        private RadialGradientBrush _bodyVol, _kBodyVol; // 身体体积渐变(3D)
        // v7.4 音乐播放检测名单(进程名, 小写). 名单外的播放器再按关键词兜底
        private static readonly string[] MusicProcs = {
            "qqmusic", "cloudmusic", "kugou", "kgmusic", "kwmusic", "spotify", "foobar2000",
            "aimp", "musicbee", "dopamine", "itunes", "applemusic", "migumusic", "ximalaya",
            "lx-music-desktop", "yesplaymusic", "baidumusic", "qianqian", "listen1",
            "qishuimusic", "qishui", "melody", "zunemusic", "groove", "sonicstage"
        };
        private static readonly string[] MusicKeys = {
            "cloudmusic", "qqmusic", "kugou", "kuwo", "music", "qishui", "ximalaya", "migumusic", "melody"
        };
        // v7.4 视频类(全屏播放时隐藏; 同时也是"播放中不算听歌"的排除名单)
        private static readonly string[] VideoProcs = {
            "potplayer", "potplayermini64", "potplayermini", "vlc", "mpc-hc64", "mpc-hc",
            "mpc-be64", "mpc-be", "mpv", "kmplayer", "gomplayer", "mediaplayer",
            "microsoft.media.player", "wmplayer", "video.ui", "qqlive", "tencentvideo",
            "qyclient", "iqiyi", "youku", "mgtv", "bilibili", "douyin", "kuaishou",
            "ixigua", "pptv", "5kplayer", "videoplayer", "filmsandtv"
        };
        // v7.4 浏览器(全屏默认不隐藏, 可开关)
        private static readonly string[] BrowserProcs = {
            "chrome", "msedge", "firefox", "brave", "opera", "vivaldi", "arc", "chromium",
            "360se", "360chrome", "360chr", "qqbrowser", "sogouexplorer", "ucbrowser",
            "maxthon", "liebao", "centbrowser", "yandex", "waterfox", "thorium"
        };
        // v7.4 保持显示名单: 办公/聊天/工具等即使全屏也不躲
        private static readonly string[] KeepProcs = {
            "explorer", "winword", "excel", "powerpnt", "wps", "et", "wpp", "acrobat",
            "acrord32", "foxitreader", "foxitpdfreader", "notepad", "notepad++", "notepad3",
            "code", "devenv", "idea64", "pycharm64", "webstorm64", "goland64", "clion64",
            "rider64", "studio64", "sublime_text", "hbuilderx", "windowsterminal", "wt",
            "conhost", "cmd", "powershell", "pwsh", "taskmgr", "regedit", "mmc",
            "systemsettings", "applicationframehost", "textinputhost", "searchapp",
            "startmenuexperiencehost", "shellexperiencehost", "photos", "microsoft.photos",
            "wechat", "weixin", "qq", "tim", "dingtalk", "feishu", "lark", "aliworkbench",
            "doudian", "telegram", "discord", "whatsapp", "slack", "teams", "ms-teams",
            "skype", "zoom", "wework", "doubao", "rainmeter", "photoshop", "illustrator",
            "aftereffects", "acad", "blender", "matlab"
        };
        private enum FsKind { Other, Music, Video, Browser, Game, Keep }
        // ---------- v7.4 环境检测状态 ----------
        private bool _hideInBrowserFs;        // 浏览器全屏也隐藏(默认关)
        private int _bgMissTicks;             // 音乐连续未检测到的次数(去抖)
        private int _pwdMissTicks;            // 密码框连续未检测到的次数(去抖)
        private bool _pwdHold;                // 密码框保持显示眼罩
        private Thread _uiaThread;            // 密码框 UIA 兜底检测线程
        private volatile int _uiaResult, _uiaPid, _uiaStamp, _uiaReqAt, _uiaPidWant;
        private int _uiaReq;                  // 0=空闲 1=待查(只用 Interlocked 读写)
        private IntPtr _selfHwnd;             // 桌宠自己的窗口句柄(全屏判定时排除)
        private bool _musicLogged, _pwdLogged, _hideLogged; // 状态变化日志(便于排查)
        // ---------- v10.0 全屏贴边探头 ----------
        // 全屏(游戏/视频)时不再整只消失: 滑到最近的屏幕边缘, 只露出猫头; 点一下猫头滑回来露全身,
        // 再点猫头 / 点屏幕别处 / 停留 15 秒 自动缩回去. 位移全部走缓动动画.
        private enum PeekPhase { Normal, ToPeek, Peek, ToFull, Full }
        private PeekPhase _peekPhase = PeekPhase.Normal;
        private double _peekT, _peekDur = 0.42;          // 动画进度 0~1 / 时长(秒)
        private double _peekFromL, _peekFromT, _peekToL, _peekToT;  // 本段动画起止位置
        private double _peekBaseL, _peekBaseT;           // 贴边前的位置(点击"露全身"就回到这里)
        private int _peekEdge = 2;                       // 贴哪条边: 0左 1右 2下
        private double _peekFullAt;                      // 露出全身的时刻(用于自动缩回)
        private bool _peekWant;                          // 当前是否应处于贴边状态(全屏自动触发)
        private bool _peekManual;                        // 手动拖到屏幕边缘触发的探头(不受全屏开关影响)
        private Geometry _peekClip;                      // 左右贴边时只留猫头可见, 身体整体裁掉
        private RotateTransform _peekClipRot;            // 侧贴时 clip 跟着脑袋一起转
        private RotateTransform _peekTilt;               // 贴边偷看时轻微歪头
        private RotateTransform _peekSide;               // 贴左右边时整颗脑袋侧过来(±90°)
        private string _fsProc = "";                     // 最近一次非自身的前台进程(点到自己时沿用)
        private IntPtr _fsFg = IntPtr.Zero;              // 最近一次非自身的前台窗口(用来判断全屏程序是否还在)
        // v7.5 听歌小动作: 尾巴随机开心摇几下 / 头部不定时晃几下(带包络, 自然不机械)
        private double _mTailStart = -9, _mTailEnd = -9, _mTailNextAt;
        private double _mShakeStart = -9, _mShakeEnd = -9, _mShakeNextAt;
        private double _mHeadBase;            // 音乐慢摆的平滑基值(晃头叠加在它上面)

        // ================= v8.0 新增字段 =================
        // ---- 情绪模块: 0愉悦 1愤怒 2悲伤 3恐惧 4惊讶 5平静 ----
        private int _emotion = 5;
        private double _emotionStart;
        private double _nextEmotionAt = 12;
        private double _emotionPulse;                 // 情绪切换瞬间的表情强化(0~1 衰减)
        private static readonly string[] EmotionNames = { "愉悦", "愤怒", "悲伤", "恐惧", "惊讶", "平静" };
        // ---- 瞳孔随用户操作 ----
        private double _keyPupilPulse;                // 敲键/点击瞬间的圆瞳脉冲(衰减)
        // ---- 菜单黑白主题 ----
        private bool _menuLight;
        private SolidColorBrush _mmBg, _mmBorder, _mmHover, _mmText, _mmMuted, _mmSep;
        private SolidColorBrush _mmTile, _mmTileBorder, _mmRow, _mmRowBorder, _mmChip;
        // ---- 菜单顶部问答 ----
        private TextBox _askBox;
        private Button _askSend, _themeBtn;
        private Border _askBar;
        private Window _quickWin;
        // ---- 外部大模型 API: 运行时使用; 保存时三项经 DPAPI(当前用户)加密落地, 重启自动恢复 ----
        private string _aiBaseUrl = "";
        private string _aiKey = "";
        private string _aiModel = "";
        private bool _aiBusy;
        private MenuItem _aiConfigItem;   // 设置菜单里的 AI 配置入口(直接可见, 文字随接入状态变化)
        private MenuItem _settingsMenuItem, _skinPackMenuItem;
        private string _seenSkinPackSig = "";
        private bool _skinUpdateDot;
        private volatile bool _skinPackCheckRunning;
        private DateTime _lastSkinPackCheckUtc = DateTime.MinValue;
        // 问答模式: 0 关闭(隐藏问答区) / 1 本地规则(离线) / 2 云端大模型(API Key)
        private int _askMode = 1;
        private bool AiReady { get { return _aiKey.Length > 0 && _aiBaseUrl.Length > 0 && _aiModel.Length > 0; } }
        private readonly List<MenuItem> _kbSkinItems = new List<MenuItem>();
        // ---- 键盘皮肤: 0经典白 1暗夜黑 2RGB幻彩 3青柠 ----
        private int _kbSkin;
        private Rectangle _kbBase1, _kbBase2;
        private double _kbRgbPhase;
        private static readonly string[] KbSkinNames = { "经典白", "暗夜黑", "RGB幻彩", "青柠" };
        // ---- 内耳 RGB(呆猫内耳形状 + 共用相位) ----
        private ShapePath _kEarInnerL, _kEarInnerR;
        private SolidColorBrush _kEarInnerBrush;
        private double _earRgbPhase;
        private bool _earWasRgb;
        // ---- 气泡动画 ----
        private double _meowStart = -10;
        private Grid _meowHost;
        private ScaleTransform _meowScale;
        private TranslateTransform _meowShift;
        private ShapePath _meowTail;

        private class Bubble
        {
            public Canvas Node;
            public double X, Y, VX, VY, Rot, VR, Age;
        }
        private class Heart
        {
            public ShapePath Node;
            public double X, Y, VY, Age, Phase, Sway;
        }

        private static readonly Brush EyeGreen = new SolidColorBrush(Color.FromRgb(165, 225, 43));
        private static readonly Brush KeyOrange = new SolidColorBrush(Color.FromRgb(246, 168, 33));
        private static readonly Brush KuroGreen = new SolidColorBrush(Color.FromRgb(168, 216, 64));

        public CatWindow(string shotPath, bool irritShot, double scaleShot, string shotSkin, string shotState)
        {
            _shotPath = shotPath;
            _irritShot = irritShot;
            _shotSkin = shotSkin;
            _shotState = shotState;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ShowActivated = false; // 启动不抢焦点; 右键菜单时会临时 Activate
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            Title = "黑色打字猫";

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                ServicePointManager.DefaultConnectionLimit = 8;
            }
            catch { }

            LoadSettings();
            if (!IsSkinPackInstalled(_skin)) _skin = "default";
            if (scaleShot > 0) _scale = scaleShot;
            if (shotSkin != null && shotSkin.Length > 0) _skin = shotSkin;
            if (shotPath != null) _luoHuman = Program.ShotLuoHuman;
            BuildScene();
            ApplySkin(_skin, false);
            ApplyKeyboardSkin();
            BuildMenu();
            BuildDebugBar();
            UpdateOverlayLayout();
            SetDebug(_debugOn, false);
            UpdateChip();

            _root.MouseLeftButtonDown += OnRootLeftDown;
            _root.MouseLeftButtonUp += OnRootLeftUp;
            _root.MouseMove += OnRootMouseMove;
            _root.MouseRightButtonUp += OnRootRightUp;
            _root.LostMouseCapture += delegate { /* 状态统一由 FinishGrab 管理, 这里不清零 */ };

            CompositionTarget.Rendering += OnRendering;
            SourceInitialized += OnSourceInit;
            Closed += OnClosed;
            ContentRendered += OnFirstRendered;

            if (_shotPath == null)
            {
                BuildTray();
                StartWeather();
                InitEnvTimer();
                Log("启动 v" + AppVer + "  scale=" + _scale.ToString("0.00", CultureInfo.InvariantCulture) + " skin=" + _skin);
            }
        }

        // ---------- 场景绘制 ----------
        private void BuildScene()
        {
            _root = new Canvas { Width = 420, Height = 400, Background = null };
            _layoutScale = new ScaleTransform(_scale, _scale);
            _root.LayoutTransform = _layoutScale;

            // v7.0 落地接触阴影(最底层, 径向渐变模拟柔边投影, 增强 3D 落地感)
            var shadowGrad = new RadialGradientBrush();
            shadowGrad.GradientStops.Add(new GradientStop(Color.FromArgb(115, 0, 0, 0), 0));
            shadowGrad.GradientStops.Add(new GradientStop(Color.FromArgb(52, 0, 0, 0), 0.62));
            shadowGrad.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1));
            _groundShadow = new Ellipse { Width = 208, Height = 25, Fill = shadowGrad, Margin = new Thickness(102, 333, 0, 0) };
            _root.Children.Add(_groundShadow);

            // v11.0 黑猫女仆高清立绘皮肤(整图包含椅/键鼠, 启用时隐藏旧矢量场景)
            _maidRig = new Canvas { Visibility = Visibility.Collapsed };
            _maidIdleRot = new RotateTransform(0, 230, 302);
            _maidBreath = new ScaleTransform(1, 1, 230, 360);
            _maidSlide = new TranslateTransform();
            _maidRig.RenderTransform = CombineTransform(_maidBreath, _maidIdleRot);
            _root.Children.Add(_maidRig);

            // RigV3：全新分层素材，先完成静态拼接与离线截图，再接关节动画。
            _maidV3Rig = new Canvas { Visibility = Visibility.Collapsed };
            _root.Children.Add(_maidV3Rig);
            BuildMaidV3Scene();

            // 身体/椅子层与固定桌面层分离：鼠标模式只平移人物和前臂，键盘鼠标不跟着整体滑。
            _maidArt = CreateMaidArtLayer("maid_body_slide_v1.png");
            _maidDesk = CreateMaidArtLayer("maid_desk_fixed_v1.png");
            _maidSleepArt = CreateMaidArtLayer("maid_sleep.png");
            _maidHappyArt = CreateMaidArtLayer("maid_happy.png");
            string[] maidTypeFiles =
            {
                "maid_type_lu.png", "maid_type_left.png", "maid_type_ld.png",
                "maid_type_ru.png", "maid_type_right.png", "maid_type_rd.png"
            };
            _maidTypeImgs = new Image[maidTypeFiles.Length];
            for (int mi = 0; mi < maidTypeFiles.Length; mi++)
                _maidTypeImgs[mi] = CreateMaidArtLayer(maidTypeFiles[mi]);
            _maidHandMoveL = new TranslateTransform();
            _maidHandMoveR = new TranslateTransform();
            _maidHandRotL = new RotateTransform();
            _maidHandRotR = new RotateTransform();
            _maidEyeMoveL = new TranslateTransform();
            _maidEyeMoveR = new TranslateTransform();
            _maidCuffL = CreateMaidSourceLayer("maid_cuff_l.png", 326, 598, 138, 86, 0.572, 0.721);
            _maidCuffR = CreateMaidSourceLayer("maid_cuff_r.png", 572, 594, 136, 86, 0.390, 0.709);
            _maidHandL = CreateMaidSourceLayer("maid_hand_l_v2.png", 376, 649, 98, 101, 0.296, 0.109);
            _maidHandR = CreateMaidSourceLayer("maid_hand_r_v2.png", 528, 649, 90, 88, 1.078, 0.068);
            _maidIrisL = CreateMaidSourceLayer("maid_iris_l.png", 387, 281, 73, 70, 0.5, 0.5);
            _maidIrisR = CreateMaidSourceLayer("maid_iris_r.png", 531, 269, 73, 71, 0.5, 0.5);
            _maidFx = new Canvas();
            _maidRig.Children.Add(_maidFx);
            _maidMouseGlowL = CreateMaidMouseGlow(82, 735);
            _maidMouseGlowR = CreateMaidMouseGlow(124, 735);
            _maidForearmRotL = new RotateTransform();
            _maidForearmRotR = new RotateTransform();
            _maidForearmScaleL = new ScaleTransform(1, 1);
            _maidForearmScaleR = new ScaleTransform(1, 1);
            _maidForearmMoveL = new TranslateTransform();
            _maidForearmMoveR = new TranslateTransform();
            _maidForearmL = CreateMaidSourceLayer("maid_forearm_l_cut.png", 300, 570, 190, 195, 0.48421, 0.13333);
            _maidForearmR = CreateMaidSourceLayer("maid_forearm_r_cut.png", 525, 570, 190, 195, 0.59474, 0.13333);
            if (_maidForearmL != null)
                _maidForearmL.RenderTransform = CombineTransform(_maidForearmScaleL, _maidForearmRotL, _maidForearmMoveL);
            if (_maidForearmR != null)
                _maidForearmR.RenderTransform = CombineTransform(_maidForearmScaleR, _maidForearmRotR, _maidForearmMoveR);

            // v7.0 身体体积渐变(基于玄猫黑派生亮/暗部)
            _bodyVol = MakeBodyVol(DefFurHei);
            _kBodyVol = MakeBodyVol(DefFurKuro);

            // 猫模型成组: 整体缩小比例, 锚点在坐垫处(206,312), 键盘鼠标不受影响; v4.1 叠加呼吸/打字起伏
            _catBob = new TranslateTransform(0, 0);
            _catLeanRot = new RotateTransform(0, LeanAnchorX, LeanAnchorY);
            // v5.8 椅子独立层: 只缩放不侧倾, 且在猫组之下(仍在身体后面), 猫倾斜时椅子保持端正
            _chairLayer = new Canvas { RenderTransform = new ScaleTransform(CatS, CatS, 206, 312) };
            _root.Children.Add(_chairLayer);
            _catGroup = new Canvas { RenderTransform = CombineTransform(new ScaleTransform(CatS, CatS, 206, 312), _catLeanRot, _catBob) };
            _root.Children.Add(_catGroup);

            // 尾巴(最底层, 加粗圆润S弯, 绒毛渐变)
            var tail = new ShapePath
            {
                Data = Geometry.Parse("M 280,298 C 318,294 340,268 338,232 C 337,214 324,204 313,210 C 304,216 307,230 309,241 C 313,263 298,282 276,286 Z"),
                Fill = _furGrad
            };
            _tailShape = tail;
            _tailRot = new RotateTransform(0, 282, 296);
            tail.RenderTransform = _tailRot;
            _catGroup.Children.Add(tail);

            // 皮肤背景层(兜帽等, 在身体后面)
            _skinBack = new Canvas();
            _catGroup.Children.Add(_skinBack);

            // 办公椅(默认模型: 靠背+扶手+坐垫, 在身体后面)
            var chair = new Canvas();
            _chairCanvas = chair;
            var chairDark = new SolidColorBrush(Color.FromRgb(56, 62, 78));
            var chairMid = new SolidColorBrush(Color.FromRgb(76, 84, 104));
            var chairSeam = new SolidColorBrush(Color.FromRgb(62, 69, 88));
            chair.Children.Add(new Rectangle { Width = 168, Height = 154, RadiusX = 24, RadiusY = 24, Fill = chairDark, Margin = new Thickness(122, 154, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 148, Height = 134, RadiusX = 18, RadiusY = 18, Fill = chairMid, Margin = new Thickness(132, 164, 0, 0) });
            chair.Children.Add(new ShapePath { Data = Geometry.Parse("M 169,178 L 169,288 M 243,178 L 243,288"), Stroke = chairSeam, StrokeThickness = 2.4, StrokeStartLineCap = PenLineCap.Round });
            chair.Children.Add(new Rectangle { Width = 36, Height = 11, RadiusX = 5.5, RadiusY = 5.5, Fill = chairDark, Margin = new Thickness(106, 256, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 9, Height = 48, RadiusX = 4, RadiusY = 4, Fill = chairDark, Margin = new Thickness(117, 262, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 36, Height = 11, RadiusX = 5.5, RadiusY = 5.5, Fill = chairDark, Margin = new Thickness(270, 256, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 9, Height = 48, RadiusX = 4, RadiusY = 4, Fill = chairDark, Margin = new Thickness(286, 262, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 178, Height = 20, RadiusX = 9, RadiusY = 9, Fill = chairDark, Margin = new Thickness(117, 298, 0, 0) });
            // v4.1 椅子细节: 坐垫面+缝线+靠背高光+扶手垫高光
            chair.Children.Add(new Rectangle { Width = 170, Height = 12, RadiusX = 6, RadiusY = 6, Fill = chairMid, Margin = new Thickness(121, 296, 0, 0) });
            chair.Children.Add(new ShapePath { Data = Geometry.Parse("M 138,170 Q 206,162 274,170"), Stroke = new SolidColorBrush(Color.FromRgb(96, 104, 126)), StrokeThickness = 2, Opacity = 0.7, StrokeStartLineCap = PenLineCap.Round });
            chair.Children.Add(new Rectangle { Width = 30, Height = 5, RadiusX = 2.5, RadiusY = 2.5, Fill = new SolidColorBrush(Color.FromRgb(96, 104, 126)), Opacity = 0.8, Margin = new Thickness(109, 258, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 30, Height = 5, RadiusX = 2.5, RadiusY = 2.5, Fill = new SolidColorBrush(Color.FromRgb(96, 104, 126)), Opacity = 0.8, Margin = new Thickness(273, 258, 0, 0) });
            chair.Children.Add(new Rectangle { Width = 12, Height = 26, Fill = new SolidColorBrush(Color.FromRgb(96, 102, 116)), Margin = new Thickness(200, 316, 0, 0) });
            _chairLayer.Children.Add(chair);

            // 身体(v4.1 圆蛋坐姿: 更宽的圆胯圆底, 绒毛渐变; v6.0 横向缩放=捏脸胖瘦)
            _bodyShapeT = new ScaleTransform(1, 1, 206, 312);
            var body = new ShapePath { Data = Geometry.Parse("M 178,186 C 150,198 128,242 126,284 C 125,308 132,322 144,326 C 170,334 242,334 268,326 C 280,322 287,308 286,284 C 284,242 262,198 234,186 C 218,179 194,179 178,186 Z"), Fill = _bodyVol, RenderTransform = _bodyShapeT };
            _catGroup.Children.Add(body);

            // 皮肤身体层(职业服装, 盖在身体上)
            _skinBody = new Canvas();
            _catGroup.Children.Add(_skinBody);

            // v4.1 后脚掌(圆脚+三趾bump, 坐在身前, 所有皮肤通用)
            _catGroup.Children.Add(new Ellipse { Width = 38, Height = 24, Fill = _furGrad, Margin = new Thickness(148, 312, 0, 0) });
            _catGroup.Children.Add(new Ellipse { Width = 38, Height = 24, Fill = _furGrad, Margin = new Thickness(226, 312, 0, 0) });
            double[] footToes = { 152, 164, 176, 230, 242, 254 };
            foreach (double fx in footToes)
                _catGroup.Children.Add(new Ellipse { Width = 11, Height = 9, Fill = _furGrad, Margin = new Thickness(fx, 309, 0, 0) });

            // 工牌(默认模型: 挂绳+工牌卡, 所有职业通用, 盖在服装上)
            _strapBrush = new SolidColorBrush(Color.FromRgb(206, 64, 64));
            _strapPath = new ShapePath { Data = Geometry.Parse("M 187,204 L 201,236 M 225,204 L 211,236"), Stroke = _strapBrush, StrokeThickness = 3.6, StrokeStartLineCap = PenLineCap.Round };
            _catGroup.Children.Add(_strapPath);
            _strapClip = new Rectangle { Width = 7, Height = 6, RadiusX = 1.5, RadiusY = 1.5, Fill = new SolidColorBrush(Color.FromRgb(150, 156, 166)), Margin = new Thickness(202.5, 232, 0, 0) };
            _catGroup.Children.Add(_strapClip);
            var badge = new Canvas { Margin = new Thickness(191, 237, 0, 0) };
            _badgeCanvas = badge;
            badge.Children.Add(new Rectangle { Width = 30, Height = 37, RadiusX = 3.5, RadiusY = 3.5, Fill = Brushes.White, Stroke = new SolidColorBrush(Color.FromRgb(176, 182, 192)), StrokeThickness = 1.2 });
            badge.Children.Add(new Rectangle { Width = 30, Height = 7, RadiusX = 3.5, RadiusY = 3.5, Fill = new SolidColorBrush(Color.FromRgb(64, 120, 200)) });
            badge.Children.Add(new Rectangle { Width = 14, Height = 13, Fill = new SolidColorBrush(Color.FromRgb(226, 232, 240)), Margin = new Thickness(8, 10, 0, 0) });
            badge.Children.Add(new Ellipse { Width = 8, Height = 7, Fill = new SolidColorBrush(Color.FromRgb(24, 24, 24)), Margin = new Thickness(11, 14, 0, 0) });
            badge.Children.Add(new ShapePath { Data = Geometry.Parse("M 11.5,15 L 12.5,11.5 L 14.5,14 Z M 18.5,15 L 17.5,11.5 L 15.5,14 Z"), Fill = new SolidColorBrush(Color.FromRgb(24, 24, 24)) });
            badge.Children.Add(new TextBlock { Text = "柒嘿", Width = 20, TextAlignment = TextAlignment.Center, FontSize = 6.5, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(90, 100, 114)), FontFamily = new FontFamily("Microsoft YaHei"), Margin = new Thickness(5, 25, 0, 0) });
            badge.Children.Add(new Rectangle { Width = 13, Height = 2.6, RadiusX = 1.3, RadiusY = 1.3, Fill = new SolidColorBrush(Color.FromRgb(176, 182, 192)), Margin = new Thickness(5, 30.5, 0, 0) });
            badge.Children.Add(new ShapePath { Data = Geometry.Parse("M 24,3 L 28,3 L 28,7 Z"), Fill = Brushes.White, Opacity = 0.55 });
            _catGroup.Children.Add(badge);

            // 头部成组: 睡觉时整组轻点头; v6.0 叠加捏脸整体缩放(锚点头部中心)
            _headFaceScale = new ScaleTransform(1, 1, 206, 175);
            _headNod = new RotateTransform(0, 206, 190);
            _huntRot = new RotateTransform(0, 206, 190);
            _musicHeadRot = new RotateTransform(0, 206, 175); // v7.2 音乐自然慢摆
            _musicBob = new TranslateTransform(0, 0);          // v7.2 音乐轻微起伏
            _huntMove = new TranslateTransform(0, 0);
            _peekTilt = new RotateTransform(0, 206, 190);      // v10.2 贴边偷看的小歪头
            _peekSide = new RotateTransform(0, 206, 190);      // v10.3 侧边贴边时整颗头侧躺
            _headGroup = new Canvas { RenderTransform = CombineTransform(_headFaceScale, _headNod, _huntRot, _musicHeadRot, _musicBob, _huntMove, _solidPar, _peekTilt, _peekSide) };
            _catGroup.Children.Add(_headGroup);

            // 耳朵(v5.5 圆头耳: 尖端改圆弧帽、整体略矮, 不再尖刺)
            _earLShape = new ShapePath { Data = Geometry.Parse("M 154,118 C 147,94 150,78 157,68 C 160,63 166,63 169,68 C 180,78 192,88 200,102 C 184,98 166,106 154,118 Z"), Fill = _furGrad };
            _earRShape = new ShapePath { Data = Geometry.Parse("M 258,118 C 265,94 262,78 255,68 C 252,63 246,63 243,68 C 232,78 220,88 212,102 C 228,98 246,106 258,118 Z"), Fill = _furGrad };
            _earLiShape = new ShapePath { Data = Geometry.Parse("M 162,106 C 158,92 160,80 165,73 C 167,70 171,70 173,73 C 180,80 187,89 192,98 C 180,96 170,100 162,106 Z"), Fill = _earPinkGrad };
            _earRiShape = new ShapePath { Data = Geometry.Parse("M 250,106 C 254,92 252,80 247,73 C 245,70 241,70 239,73 C 232,80 225,89 220,98 C 232,96 242,100 250,106 Z"), Fill = _earPinkGrad };
            _earTwL = new RotateTransform(0, 168, 112);
            _earTwR = new RotateTransform(0, 244, 110);
            _earScaleL = new ScaleTransform(1, 1, 168, 112);
            _earScaleR = new ScaleTransform(1, 1, 244, 110);
            _earLShape.RenderTransform = CombineTransform(_earScaleL, _earTwL); _earLiShape.RenderTransform = CombineTransform(_earScaleL, _earTwL);
            _earRShape.RenderTransform = CombineTransform(_earScaleR, _earTwR); _earRiShape.RenderTransform = CombineTransform(_earScaleR, _earTwR);
            _headGroup.Children.Add(_earLShape); _headGroup.Children.Add(_earRShape);
            _headGroup.Children.Add(_earLiShape); _headGroup.Children.Add(_earRiShape);
            // v4.3 宣传图同款颊毛尖(头侧两对刺)
            _headGroup.Children.Add(new ShapePath { Data = Geometry.Parse("M 142,146 L 124,152 L 142,160 Z M 144,166 L 126,176 L 148,184 Z"), Fill = _furGrad });
            _headGroup.Children.Add(new ShapePath { Data = Geometry.Parse("M 270,146 L 288,152 L 270,160 Z M 268,166 L 286,176 L 264,184 Z"), Fill = _furGrad });

            // 头(v4.1 圆蛋脸, 去掉尖颊毛, 更圆润)
            var head = new ShapePath { Data = Geometry.Parse("M 206,88 C 164,88 140,112 138,148 C 137,168 146,186 160,196 C 174,206 190,210 206,210 C 222,210 238,206 252,196 C 266,186 275,168 274,148 C 272,112 248,88 206,88 Z"), Fill = _bodyVol };
            _headGroup.Children.Add(head);

            // 皮肤头饰层(眼镜/帽子/耳麦等, 盖在毛上、眼睛下面)
            _skinHead = new Canvas();
            _headGroup.Children.Add(_skinHead);

            // 眼睛(v4.1 星星圆眼: 渐变虹膜+圆瞳孔+三枚高光, 整组用于眨眼缩放)
            _eyeScaleL = new ScaleTransform(1, 1, 181, 150);
            _eyeScaleR = new ScaleTransform(1, 1, 233, 150);
            _eyeLCanvas = new Canvas { RenderTransform = _eyeScaleL };
            _eyeBallL = new Ellipse { Width = 36, Height = 40, Fill = _irisGrad, Margin = new Thickness(163, 130, 0, 0) };
            _eyeLCanvas.Children.Add(_eyeBallL);
            _pupilL = new Ellipse { Width = 13, Height = 25, Fill = Brushes.Black, Margin = new Thickness(174.5, 137.5, 0, 0) };
            _eyeLCanvas.Children.Add(_pupilL);
            _pupilHiL = new Rectangle { Width = 3.4, Height = 8.5, RadiusX = 1.7, RadiusY = 1.7, Fill = Brushes.White, Opacity = 0.9, Margin = new Thickness(179.4, 140.8, 0, 0) };
            _eyeLCanvas.Children.Add(_pupilHiL);
            _hiL1 = new Ellipse { Width = 10, Height = 10, Fill = Brushes.White, Opacity = 0.95, Margin = new Thickness(167.3, 133.4, 0, 0) };
            _eyeLCanvas.Children.Add(_hiL1);
            // v7.0 瞳孔裁剪: 限制在虹膜椭圆内, 任何偏移都不会"脱眶"
            _eyeLCanvas.Clip = new EllipseGeometry(new Point(181, 150), 18, 20);
            _eyeRCanvas = new Canvas { RenderTransform = _eyeScaleR };
            _eyeBallR = new Ellipse { Width = 36, Height = 40, Fill = _irisGrad, Margin = new Thickness(215, 130, 0, 0) };
            _eyeRCanvas.Children.Add(_eyeBallR);
            _pupilR = new Ellipse { Width = 13, Height = 25, Fill = Brushes.Black, Margin = new Thickness(226.5, 137.5, 0, 0) };
            _eyeRCanvas.Children.Add(_pupilR);
            _pupilHiR = new Rectangle { Width = 3.4, Height = 8.5, RadiusX = 1.7, RadiusY = 1.7, Fill = Brushes.White, Opacity = 0.9, Margin = new Thickness(231.4, 140.8, 0, 0) };
            _eyeRCanvas.Children.Add(_pupilHiR);
            _hiR1 = new Ellipse { Width = 10, Height = 10, Fill = Brushes.White, Opacity = 0.95, Margin = new Thickness(219.3, 133.4, 0, 0) };
            _eyeRCanvas.Children.Add(_hiR1);
            _eyeRCanvas.Clip = new EllipseGeometry(new Point(233, 150), 18, 20);
            _headGroup.Children.Add(_eyeLCanvas);
            _headGroup.Children.Add(_eyeRCanvas);
            // v7.2 黄色猫爪眼罩(在头部组内, 定位两眼之间, 自动跟随头部全部运动)
            _maskQihei = BuildCuteMask(1.0);
            _maskQihei.RenderTransform = new TranslateTransform(207, 152);
            _headGroup.Children.Add(_maskQihei);

            // 摸头时的幸福眯眯眼 ^^
            var happyBrush = new SolidColorBrush(Color.FromRgb(238, 238, 238));
            _happyL = new ShapePath { Data = Geometry.Parse("M 166,154 Q 181,140 196,154"), Stroke = happyBrush, StrokeThickness = 4.2, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _happyR = new ShapePath { Data = Geometry.Parse("M 218,154 Q 233,140 248,154"), Stroke = happyBrush, StrokeThickness = 4.2, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _headGroup.Children.Add(_happyL); _headGroup.Children.Add(_happyR);

            // v4.1 睡觉闭眼睑(∪∪ 弧线, 替代眼球压扁残留的绿线)
            _sleepL = new ShapePath { Data = Geometry.Parse("M 166,150 Q 181,159 196,150"), Stroke = happyBrush, StrokeThickness = 4.2, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _sleepR = new ShapePath { Data = Geometry.Parse("M 218,150 Q 233,159 248,150"), Stroke = happyBrush, StrokeThickness = 4.2, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _headGroup.Children.Add(_sleepL); _headGroup.Children.Add(_sleepR);

            // 腮红(v4.1 常驻淡腮红, 摸头时加深; 圆腮红更萌)
            var blushBrush = new SolidColorBrush(Color.FromRgb(244, 150, 160));
            _blushL = new Ellipse { Width = 18, Height = 13, Fill = blushBrush, Opacity = 0.28, Margin = new Thickness(150, 166, 0, 0) };
            _blushR = new Ellipse { Width = 18, Height = 13, Fill = blushBrush, Opacity = 0.28, Margin = new Thickness(244, 166, 0, 0) };
            _headGroup.Children.Add(_blushL); _headGroup.Children.Add(_blushR);

            // 胡须(v4.3 宣传图同款: 白色长须三对, 伸出脸廓)
            _whiskerLayer = new Canvas();
            _headGroup.Children.Add(_whiskerLayer);
            string[] wl = { "M 150,158 L 108,150", "M 150,168 L 106,168", "M 150,178 L 110,186",
                            "M 262,158 L 304,150", "M 262,168 L 306,168", "M 262,178 L 302,186" };
            for (int i = 0; i < 6; i++)
            {
                var ws = new ShapePath { Data = Geometry.Parse(wl[i]), Stroke = new SolidColorBrush(Color.FromRgb(232, 232, 232)), StrokeThickness = 2.4, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
                _whiskerLayer.Children.Add(ws);
            }

            // v5.5 鼻子/嘴/舌头按用户要求取消显示(对象保留, 不再加入头部组)
            _nose = new ShapePath { Data = Geometry.Parse("M 200,164 L 212,164 L 206,171 Z"), Fill = _noseBrush };
            _mouthSmile = new ShapePath { Data = Geometry.Parse("M 198,176 Q 202,182 206,176 Q 210,182 214,176"), Stroke = new SolidColorBrush(Color.FromRgb(245, 245, 245)), StrokeThickness = 2.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _mouthFrown = new ShapePath { Data = Geometry.Parse("M 198,181 Q 206,175 214,181"), Stroke = new SolidColorBrush(Color.FromRgb(245, 245, 245)), StrokeThickness = 2.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _tongue = new Ellipse { Width = 10, Height = 7, Fill = new SolidColorBrush(Color.FromRgb(240, 120, 130)), Opacity = 0, Margin = new Thickness(201, 179, 0, 0) };

            // 烦躁时的皱眉
            _browL = new Line { X1 = 166, Y1 = 126, X2 = 194, Y2 = 134, Stroke = _browBrush, StrokeThickness = 3.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _browR = new Line { X1 = 248, Y1 = 126, X2 = 220, Y2 = 134, Stroke = _browBrush, StrokeThickness = 3.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _headGroup.Children.Add(_browL);
            _headGroup.Children.Add(_browR);

            // 烦躁标记(红色青筋)和汗滴
            _angerScale = new ScaleTransform(1, 1);
            _anger = new ShapePath
            {
                Data = Geometry.Parse("M 0,-9 C 1,-3 3,-1 9,0 C 3,1 1,3 0,9 C -1,3 -3,1 -9,0 C -3,-1 -1,-3 0,-9 Z"),
                Fill = new SolidColorBrush(Color.FromRgb(229, 57, 53)),
                Opacity = 0,
                RenderTransform = CombineTransform(_angerScale, new TranslateTransform(272, 92))
            };
            _sweat = new ShapePath
            {
                Data = Geometry.Parse("M 0,-8 C 4,-2 6,2 6,5 A 6,6 0 1 1 -6,5 C -6,2 -4,-2 0,-8 Z"),
                Fill = new SolidColorBrush(Color.FromRgb(79, 195, 247)),
                Opacity = 0,
                RenderTransform = new TranslateTransform(146, 118)
            };
            _headGroup.Children.Add(_anger);
            _headGroup.Children.Add(_sweat);
            // v7.3 眼罩提到头部最上层, 保证完整盖住眼睛与闭眼弧线
            _headGroup.Children.Remove(_maskQihei);
            _headGroup.Children.Add(_maskQihei);

            // 键盘(真实键位布局: 打字时猫爪敲对应键位, 键帽从该键飞出)
            var kb = new Canvas { RenderTransform = new RotateTransform(-2, 244, 335) };
            _kbCanvas = kb;
            _kbBase1 = new Rectangle { Width = 252, Height = 62, RadiusX = 8, RadiusY = 8, Fill = new SolidColorBrush(Color.FromRgb(42, 42, 46)), Margin = new Thickness(118, 310, 0, 0) };
            kb.Children.Add(_kbBase1);
            _kbBase2 = new Rectangle { Width = 252, Height = 58, RadiusX = 6, RadiusY = 6, Fill = new SolidColorBrush(Color.FromRgb(250, 250, 250)), Stroke = new SolidColorBrush(Color.FromRgb(224, 224, 224)), Margin = new Thickness(118, 304, 0, 0) };
            kb.Children.Add(_kbBase2);
            double[][] kw = {
                new double[]{1,1,1,1,1,1,1,1,1,1,1,1,1,2},
                new double[]{1.5,1,1,1,1,1,1,1,1,1,1,1,1,1.5},
                new double[]{1.75,1,1,1,1,1,1,1,1,1,1,1,2.25},
                new double[]{2.25,1,1,1,1,1,1,1,1,1,2.75},
                new double[]{1.5,1.25,1.25,7,1.25,1.25,1.5}
            };
            string[][] kl = {
                new string[]{"`","1","2","3","4","5","6","7","8","9","0","-","=","⌫"},
                new string[]{"⇥","Q","W","E","R","T","Y","U","I","O","P","[","]","\\"},
                new string[]{"Caps","A","S","D","F","G","H","J","K","L",";","'","↵"},
                new string[]{"⇧","Z","X","C","V","B","N","M",",",".","/","⇧"},
                new string[]{"Ctrl","⊞","Alt","␣","Alt","⊞","Ctrl"}
            };
            uint[][] kv = {
                new uint[]{0xC0,0x31,0x32,0x33,0x34,0x35,0x36,0x37,0x38,0x39,0x30,0xBD,0xBB,0x08},
                new uint[]{0x09,0x51,0x57,0x45,0x52,0x54,0x59,0x55,0x49,0x4F,0x50,0xDB,0xDD,0xDC},
                new uint[]{0x14,0x41,0x53,0x44,0x46,0x47,0x48,0x4A,0x4B,0x4C,0xBA,0xDE,0x0D},
                new uint[]{0xA0,0x5A,0x58,0x43,0x56,0x42,0x4E,0x4D,0xBC,0xBE,0xBF,0xA1},
                new uint[]{0xA2,0x5B,0xA4,0x20,0xA5,0x5C,0xA3}
            };
            double ku = 236.0 / 15.0;
            var keyInk = new SolidColorBrush(Color.FromRgb(150, 150, 150));
            for (int r = 0; r < 5; r++)
            {
                double kx = 126;
                // 整盘180°面向猫: 行序竖翻 + 每行左右对调 + 字母旋转180°正对猫
                for (int c = kw[r].Length - 1; c >= 0; c--)
                {
                    double w = kw[r][c] * ku - 1.6;
                    bool accent = kl[r][c] == "⌫" || kl[r][c] == "↵" || (r == 4 && c == 3);
                    Brush fill = accent ? KeyOrange : Brushes.White;
                    var cap = new Rectangle
                    {
                        Width = w, Height = 10, RadiusX = 2, RadiusY = 2,
                        Fill = fill, Tag = fill,
                        Stroke = new SolidColorBrush(Color.FromRgb(217, 217, 217)),
                        StrokeThickness = 0.8,
                        Margin = new Thickness(kx, 306 + (4 - r) * 11.5, 0, 0)
                    };
                    kb.Children.Add(cap);
                    if (kl[r][c].Length == 1)
                        kb.Children.Add(new TextBlock
                        {
                            Text = kl[r][c], Width = w, TextAlignment = TextAlignment.Center,
                            FontSize = 6.5, Foreground = keyInk,
                            FontFamily = new FontFamily("Segoe UI"),
                            RenderTransform = new RotateTransform(180, w / 2, 4.5),
                            Margin = new Thickness(kx, 307.2 + (4 - r) * 11.5, 0, 0)
                        });
                    if (!_keyRects.ContainsKey(kv[r][c]))
                    {
                        _keyRects[kv[r][c]] = new Rect(kx, 306 + (4 - r) * 11.5, w, 10);
                        _keyCaps[kv[r][c]] = cap;
                    }
                    kx += kw[r][c] * ku;
                }
            }
            _root.Children.Add(kb);

            // 小鼠标(键盘左侧留间隙, 跟随幅度小, 不会压到键盘)
            var mouse = new Canvas();
            _mainMouse = mouse;
            _mousePulse = new ScaleTransform(1, 1, 67, 337);
            _mouseMove = new TranslateTransform(0, 0);
            _mouseClickMove = new TranslateTransform(0, 0);
            mouse.RenderTransform = CombineTransform(_mousePulse, new RotateTransform(-10, 67, 337), _mouseClickMove, _mouseMove);
            mouse.Children.Add(new Ellipse { Width = 46, Height = 62, Fill = Brushes.White, Stroke = new SolidColorBrush(Color.FromRgb(221, 221, 221)), Margin = new Thickness(44, 306, 0, 0) });
            // 180°面向猫: 按键缝+滚轮在远离猫的一端(下方), 猫爪搭按键区
            mouse.Children.Add(new Rectangle { Width = 1.4, Height = 24, RadiusX = 0.7, RadiusY = 0.7, Fill = new SolidColorBrush(Color.FromRgb(216, 216, 216)), Margin = new Thickness(66.3, 342, 0, 0) });
            _wheel = new Rectangle { Width = 4, Height = 12, RadiusX = 2, RadiusY = 2, Fill = new SolidColorBrush(Color.FromRgb(204, 204, 204)), Margin = new Thickness(65, 352, 0, 0) };
            mouse.Children.Add(_wheel);
            _root.Children.Add(mouse);

            // 手臂+爪子(v4.4: 与猫体同变换组, 袖子从肩缝长出; 肩帽+袖缝线, 无全周描边)
            _armGroup = new Canvas { RenderTransform = CombineTransform(new ScaleTransform(CatS, CatS, 206, 312), _catLeanRot, _catBob) };
            _capL = new Ellipse { Width = 34, Height = 30, Fill = _sleeveBrush, Margin = new Thickness(137, 209, 0, 0) };
            _capR = new Ellipse { Width = 34, Height = 30, Fill = _sleeveBrush, Margin = new Thickness(241, 209, 0, 0) };
            _armL = new ShapePath { Fill = _sleeveBrush };
            _armR = new ShapePath { Fill = _sleeveBrush };
            _seamL = new ShapePath { Data = Geometry.Parse("M 152,209 Q 165,222 158,238"), Stroke = _sleeveEdge, StrokeThickness = 2, Opacity = 0, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _seamR = new ShapePath { Data = Geometry.Parse("M 260,209 Q 247,222 254,238"), Stroke = _sleeveEdge, StrokeThickness = 2, Opacity = 0, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _cuffL = new ShapePath { Fill = _sleeveEdge, Opacity = 0 };
            _cuffR = new ShapePath { Fill = _sleeveEdge, Opacity = 0 };
            _pawL = new Ellipse { Width = 32, Height = 30, Fill = _furGrad, Margin = new Thickness(_pawLPos.X - 16, _pawLPos.Y - 15, 0, 0) };
            _pawR = new Ellipse { Width = 32, Height = 30, Fill = _furGrad, Margin = new Thickness(_pawRPos.X - 16, _pawRPos.Y - 15, 0, 0) };
            // v9.0 手腕旋转 + 物理状态初始化
            _pawLRot = new RotateTransform(0, 16, 15);
            _pawRRot = new RotateTransform(0, 16, 15);
            _pawL.RenderTransform = _pawLRot;
            _pawR.RenderTransform = _pawRRot;
            _pawPhysL = new PawPhysics { Px = 176, Py = 318, RestX = 176, Rot = _pawLRot };
            _pawPhysR = new PawPhysics { Px = 236, Py = 318, RestX = 236, Rot = _pawRRot };
            _toesL = new ShapePath { Fill = _furGrad };
            _toesR = new ShapePath { Fill = _furGrad };
            _armGroup.Children.Add(_capL); _armGroup.Children.Add(_capR);
            _armGroup.Children.Add(_armL); _armGroup.Children.Add(_armR);
            _armGroup.Children.Add(_seamL); _armGroup.Children.Add(_seamR);
            _armGroup.Children.Add(_cuffL); _armGroup.Children.Add(_cuffR);
            _armGroup.Children.Add(_pawL); _armGroup.Children.Add(_pawR);
            _armGroup.Children.Add(_toesL); _armGroup.Children.Add(_toesR);
            // 粉肉垫(掌垫+三趾垫, 抬爪/按压抬起瞬间可见)
            _clawL = new ShapePath { Fill = _padBrush, Opacity = 0 };
            _clawR = new ShapePath { Fill = _padBrush, Opacity = 0 };
            _fingerL = new ShapePath { Stroke = MaidSkinEdgeBrush, StrokeThickness = 1.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _fingerR = new ShapePath { Stroke = MaidSkinEdgeBrush, StrokeThickness = 1.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Opacity = 0 };
            _armGroup.Children.Add(_clawL); _armGroup.Children.Add(_clawR);
            _armGroup.Children.Add(_fingerL); _armGroup.Children.Add(_fingerR);
            _root.Children.Add(_armGroup);
            BuildKuroScene();

            // 皮肤道具层(文件/书本/包裹/药箱/小黄鸭等, 盖在键盘边)
            _skinProp = new Canvas();
            _root.Children.Add(_skinProp);

            // 撸猫的手(额头双击/菜单摸摸头时出现, 在头顶来回抚摩)
            _petHandMove = new TranslateTransform(180, 70);
            _petHandRot = new RotateTransform(0, 27, 27);
            _petHand = new Canvas { Width = 54, Height = 54, Visibility = Visibility.Collapsed, RenderTransform = CombineTransform(_petHandRot, _petHandMove) };
            var handFill = new SolidColorBrush(Color.FromRgb(255, 224, 189));
            _petHand.Children.Add(new ShapePath { Data = Geometry.Parse("M 12,26 L 12,10 A 4,4 0 0 1 20,10 L 20,24 Z"), Fill = handFill });
            _petHand.Children.Add(new ShapePath { Data = Geometry.Parse("M 21,24 L 21,6 A 4,4 0 0 1 29,6 L 29,24 Z"), Fill = handFill });
            _petHand.Children.Add(new ShapePath { Data = Geometry.Parse("M 30,24 L 30,8 A 4,4 0 0 1 38,8 L 38,26 Z"), Fill = handFill });
            _petHand.Children.Add(new ShapePath { Data = Geometry.Parse("M 39,28 L 39,14 A 3.5,3.5 0 0 1 46,14 L 46,30 Z"), Fill = handFill });
            _petHand.Children.Add(new ShapePath { Data = Geometry.Parse("M 10,30 L 4,22 A 3.5,3.5 0 0 1 10,18 L 16,26 Z"), Fill = handFill });
            _petHand.Children.Add(new Ellipse { Width = 36, Height = 30, Fill = handFill, Margin = new Thickness(10, 22, 0, 0) });
            _root.Children.Add(_petHand);

            // 小被子(20秒不打字裹上睡觉, 盖住身体和爪子)
            _blanketMove = new TranslateTransform(0, 74);
            _blanket = new Canvas { Visibility = Visibility.Collapsed, Opacity = 0, RenderTransform = _blanketMove };
            var blanketFill = new SolidColorBrush(Color.FromRgb(244, 197, 122));
            var blanketEdge = new SolidColorBrush(Color.FromRgb(216, 162, 86));
            var blanketPaw = new SolidColorBrush(Color.FromRgb(255, 243, 220));
            // v5.8 柔软被子主体: 上缘自然起伏(非规则鼓包), 两侧圆润包裹, 底部大圆角, 略上提包住更多身体
            _blanket.Children.Add(new ShapePath
            {
                Data = Geometry.Parse("M 120,244 C 124,224 137,214 151,221 C 163,207 179,205 191,215 C 199,209 213,209 221,215 C 233,205 249,207 261,221 C 275,214 287,224 291,244 L 295,297 C 298,320 279,332 255,332 L 157,332 C 133,332 114,320 117,297 Z"),
                Fill = blanketFill,
                Stroke = blanketEdge,
                StrokeThickness = 2
            });
            // v5.8 翻折滚边(被沿领口): 浅色柔软粗弧, 让身体从被沿中间自然露出, 衔接不再生硬
            _blanket.Children.Add(new ShapePath { Data = Geometry.Parse("M 128,240 C 136,228 147,224 157,229 C 170,219 184,218 195,225 C 205,221 217,221 227,225 C 238,218 252,219 263,229 C 273,224 283,228 289,240"), Stroke = blanketPaw, StrokeThickness = 4.2, Opacity = 0.85, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round });
            // v5.8 柔软褶皱: 长短不一的自然弯曲竖弧, 体现布感而非硬壳
            _blanket.Children.Add(new ShapePath { Data = Geometry.Parse("M 156,232 C 150,262 153,294 159,328 M 206,228 C 203,260 208,294 205,328 M 256,232 C 262,262 259,294 253,328"), Stroke = blanketEdge, StrokeThickness = 1.7, Opacity = 0.42, StrokeStartLineCap = PenLineCap.Round });
            // v5.8 顶部受光高光 + 下摆柔和缝线
            _blanket.Children.Add(new ShapePath { Data = Geometry.Parse("M 138,250 C 158,240 180,238 200,242 C 222,238 244,240 264,250"), Stroke = blanketPaw, StrokeThickness = 2, Opacity = 0.45, StrokeStartLineCap = PenLineCap.Round });
            _blanket.Children.Add(new ShapePath { Data = Geometry.Parse("M 130,316 Q 206,325 282,316"), Stroke = blanketEdge, StrokeThickness = 1.4, Opacity = 0.5, StrokeStartLineCap = PenLineCap.Round });
            // v5.8 爪印减为3枚并置于中下部, 避开翻折边, 更自然
            double[][] pawPrints = { new double[] { 160, 272 }, new double[] { 240, 288 }, new double[] { 200, 306 } };
            foreach (var pp in pawPrints)
            {
                _blanket.Children.Add(new Ellipse { Width = 11, Height = 9, Fill = blanketPaw, Opacity = 0.9, Margin = new Thickness(pp[0] - 5.5, pp[1] - 4.5, 0, 0) });
                for (int t = -1; t <= 1; t++)
                    _blanket.Children.Add(new Ellipse { Width = 4.4, Height = 4.4, Fill = blanketPaw, Opacity = 0.9, Margin = new Thickness(pp[0] + t * 5 - 2.2, pp[1] - 9.5, 0, 0) });
            }
            _root.Children.Add(_blanket);
            BuildSnackLayer();

            // Zzz 层
            _zzzLayer = new Canvas();
            _root.Children.Add(_zzzLayer);

            // 键帽气泡层
            _bubbleLayer = new Canvas();
            _root.Children.Add(_bubbleLayer);

            // 爱心层(摸头)
            _heartLayer = new Canvas();
            _root.Children.Add(_heartLayer);

            // v7.2 音符层(漂浮音符, 不参与命中测试)
            _noteLayer = new Canvas { Width = 420, Height = 400, IsHitTestVisible = false };
            _root.Children.Add(_noteLayer);

            // 天气角标(不随猫缩放, 保持可读)
            _chipText = new TextBlock { Text = "天气获取中…", FontSize = 12, Foreground = new SolidColorBrush(Color.FromRgb(51, 51, 51)), FontFamily = new FontFamily("Microsoft YaHei") };
            _chip = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(215, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(208, 208, 208)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(8, 3, 8, 3),
                Child = _chipText,
                ToolTip = "点击查看未来三天预报",
                Cursor = Cursors.Hand,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 6, 8, 0)
            };
            _chip.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
            _chip.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; ShowForecast(); };

            // 喵气泡 v8.0: 渐变圆角+柔和阴影+小尾巴, 水平居中于猫头顶上方, 不遮挡模型且鼠标穿透
            _meowText = new TextBlock { Text = "喵~", FontSize = 13.5, Foreground = new SolidColorBrush(Color.FromRgb(51, 54, 64)), FontFamily = new FontFamily("Microsoft YaHei"), TextWrapping = TextWrapping.Wrap, MaxWidth = 240, TextAlignment = TextAlignment.Center };
            var meowGrad = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(0, 1)
            };
            meowGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0xFF), 0));
            meowGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0xF4, 0xF5, 0xFA), 1));
            _meow = new Border
            {
                Background = meowGrad,
                BorderBrush = new SolidColorBrush(Color.FromRgb(226, 229, 236)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 7, 12, 8),
                Margin = new Thickness(0, 0, 0, 6),
                Visibility = Visibility.Collapsed,
                Child = _meowText,
                HorizontalAlignment = HorizontalAlignment.Center,
                IsHitTestVisible = false
            };
            _meow.Effect = new DropShadowEffect { BlurRadius = 16, ShadowDepth = 3, Opacity = 0.22, Color = Color.FromRgb(0x20, 0x24, 0x30) };
            // 小尾巴: 朝下的对话尖角, 与气泡底边重叠无缝
            _meowTail = new ShapePath
            {
                Data = System.Windows.Media.Geometry.Parse("M 0,0 L 12,0 L 6,7 Z"),
                Fill = new SolidColorBrush(Color.FromRgb(0xF4, 0xF5, 0xFA)),
                Width = 12, Height = 7,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                IsHitTestVisible = false
            };
            _meowHost = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Visibility = Visibility.Collapsed,
                IsHitTestVisible = false,
                RenderTransformOrigin = new Point(0.5, 1)
            };
            _meowScale = new ScaleTransform(1, 1);
            _meowShift = new TranslateTransform(0, 0);
            _meowHost.RenderTransform = new TransformGroup { Children = new TransformCollection { _meowScale, _meowShift } };
            _meowHost.Children.Add(_meow);
            _meowHost.Children.Add(_meowTail);

            // 外层: 猫画布 + 调试栏 竖排; 角标/气泡 悬浮叠加
            _outerStack = new StackPanel();
            _outerStack.Children.Add(_root);
            _outerGrid = new Grid();
            _outerGrid.Children.Add(_outerStack);
            _outerGrid.Children.Add(_chip);
            _outerGrid.Children.Add(_meowHost);
            Content = _outerGrid;
            UpdateOverlayLayout();
        }

        private void UpdateOverlayLayout()
        {
            double w = 420 * _scale;
            if (_debugBar != null) _debugBar.Width = Math.Max(200, w - 16);
            double top = Math.Max(4, 46 * _scale - 30);
            if (_meowHost != null) _meowHost.Margin = new Thickness(0, top, 0, 0);
            if (_meowText != null) _meowText.MaxWidth = Math.Max(120, Math.Min(250, w - 24));
        }

        // v8.0 气泡每帧动画: 弹性入场(底部中心缩放) + 停留呼吸浮动 + 退场淡出
        private void UpdateMeowAnim()
        {
            if (_meowHost == null) return;
            if (_now >= _meowUntil)
            {
                _meowHost.Visibility = Visibility.Collapsed;
                _meow.Visibility = Visibility.Collapsed;
                return;
            }
            _meowHost.Visibility = Visibility.Visible;
            _meow.Visibility = Visibility.Visible;
            double age = _now - _meowStart;
            double remain = _meowUntil - _now;
            double op = 1, sc = 1, dy = 0;
            if (age < 0.32)
            {
                // ease-out-back: 从 0.55 弹性放大, 轻微过冲
                double t = age / 0.32;
                const double c1 = 1.70158, c3 = c1 + 1;
                double e = 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2);
                sc = 0.55 + 0.45 * e;
                op = Math.Min(1, t * 1.6);
            }
            else
            {
                // 停留: 轻微呼吸 + 上下浮动
                sc = 1 + 0.02 * Math.Sin(age * 3.2);
                dy = Math.Sin(age * 2.4) * 1.6;
            }
            if (remain < 0.28)
            {
                double t = remain / 0.28;
                op *= t;
                sc *= 0.85 + 0.15 * t;
            }
            _meowHost.Opacity = op;
            _meowScale.ScaleX = sc;
            _meowScale.ScaleY = sc;
            _meowShift.Y = dy;
        }

        // v6.0 自定义部件颜色(null=该部件用默认色)
        private Color? _cfFur, _cfEye, _cfEar;
        // 各部件默认色
        private static readonly Color DefFurHei = Color.FromRgb(24, 24, 26);
        private static readonly Color DefFurKuro = Color.FromRgb(20, 19, 20);
        private static readonly Color DefEyeHei = Color.FromRgb(198, 217, 78);
        private static readonly Color DefEyeKuro = Color.FromRgb(212, 240, 68);
        private static readonly Color DefEar = Color.FromRgb(168, 92, 104);

        // v6.0 捏脸: 各部位外形缩放(1.0=默认), 两款皮肤共用, 自动持久化
        private double _faceEye = 1.0, _faceEar = 1.0, _faceHead = 1.0, _faceBody = 1.0;
        // 各部件可调范围与档位(倍数)
        private static readonly double[] FaceEyeSteps = { 0.7, 0.85, 1.0, 1.2, 1.4 };
        private static readonly double[] FaceEarSteps = { 0.7, 0.85, 1.0, 1.2, 1.4 };
        private static readonly double[] FaceHeadSteps = { 0.85, 0.92, 1.0, 1.1, 1.2 };
        private static readonly double[] FaceBodySteps = { 0.8, 0.9, 1.0, 1.15, 1.3 };

        // 把当前捏脸外形应用到柒嘿的各变换(启动/换皮肤/捏脸后调用)
        private void ApplyFaceShape()
        {
            if (_headFaceScale != null) _headFaceScale.ScaleX = _headFaceScale.ScaleY = _faceHead;
            if (_earScaleL != null) _earScaleL.ScaleX = _earScaleL.ScaleY = _faceEar;
            if (_earScaleR != null) _earScaleR.ScaleX = _earScaleR.ScaleY = _faceEar;
            if (_bodyShapeT != null) _bodyShapeT.ScaleX = _faceBody;
        }

        // 把当前自定义颜色应用到各画刷(启动/换皮肤/改色后调用)
        private void ApplyCustomColors()
        {
            // 毛色: 自定义两款统一, 否则各用各的默认
            Color fur = _cfFur ?? (_kuro ? DefFurKuro : DefFurHei);
            if (_kuro)
            {
                Kfur.Color = fur;
            }
            else
            {
                _furBrush.Color = fur;
                ((SolidColorBrush)_furGrad).Color = fur;
                _sleeveBrush.Color = _maid ? MaidDressBrush.Color : fur;
                _sleeveEdge.Color = _maid ? MaidWhiteBrush.Color : fur;
            }
            // v7.0 同步刷新身体体积渐变(自定义毛色时保持明暗层次)
            PaintVol(_bodyVol, fur);
            PaintVol(_kBodyVol, fur);
            // 眼睛
            Color eye = _cfEye ?? (_kuro ? DefEyeKuro : DefEyeHei);
            if (_kuro) Keye.Color = eye;
            else ((SolidColorBrush)_irisGrad).Color = eye;
            // 内耳(仅柒嘿有独立内耳色)
            if (!_kuro) ((SolidColorBrush)_earPinkGrad).Color = _cfEar ?? DefEar;
        }

        // 弹出系统取色对话框(用 WinForms ColorDialog), 确认返回 true
        private bool PickColor(Color initial, out Color picked)
        {
            picked = initial;
            try
            {
                using (var dlg = new System.Windows.Forms.ColorDialog())
                {
                    dlg.FullOpen = true;
                    dlg.Color = System.Drawing.Color.FromArgb(initial.R, initial.G, initial.B);
                    if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        picked = Color.FromRgb(dlg.Color.R, dlg.Color.G, dlg.Color.B);
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        private void EditFurColor()
        {
            Color cur = _cfFur ?? (_kuro ? DefFurKuro : DefFurHei);
            Color picked;
            if (PickColor(cur, out picked)) { _cfFur = picked; ApplyCustomColors(); SaveSettings(); ShowBubble("毛色改好啦喵", 1.5); }
        }
        private void EditEyeColor()
        {
            Color cur = _cfEye ?? (_kuro ? DefEyeKuro : DefEyeHei);
            Color picked;
            if (PickColor(cur, out picked)) { _cfEye = picked; ApplyCustomColors(); SaveSettings(); ShowBubble("眼睛颜色改好啦喵", 1.5); }
        }
        private void EditEarColor()
        {
            Color cur = _cfEar ?? DefEar;
            Color picked;
            if (PickColor(cur, out picked)) { _cfEar = picked; ApplyCustomColors(); SaveSettings(); ShowBubble("内耳颜色改好啦喵", 1.5); }
        }
        // 全部颜色恢复默认
        private void ResetAllColors()
        {
            _cfFur = _cfEye = _cfEar = null;
            ApplyCustomColors(); SaveSettings();
            ShowBubble("颜色全部恢复默认啦喵", 1.6);
        }
        // 预设毛色一键应用
        private void SetFurPreset(Color c, string label)
        {
            _cfFur = c; ApplyCustomColors(); SaveSettings();
            ShowBubble("换上" + label + "啦喵", 1.5);
        }

        // v6.0 捏脸: 各部件设置档位(柒嘿立即应用, 呆猫下一帧 KuroRender 自动生效)
        private void SetFaceEye(double v) { _faceEye = v; ApplyFaceShape(); SaveSettings(); ShowBubble("眼睛大小调好啦喵", 1.4); }
        private void SetFaceEar(double v) { _faceEar = v; ApplyFaceShape(); SaveSettings(); ShowBubble("耳朵大小调好啦喵", 1.4); }
        private void SetFaceHead(double v) { _faceHead = v; ApplyFaceShape(); SaveSettings(); ShowBubble("脸型调好啦喵", 1.4); }
        private void SetFaceBody(double v) { _faceBody = v; ApplyFaceShape(); SaveSettings(); ShowBubble("体型胖瘦调好啦喵", 1.4); }
        // 外形全部恢复默认
        private void ResetFaceShape()
        {
            _faceEye = _faceEar = _faceHead = _faceBody = 1.0;
            ApplyFaceShape(); SaveSettings();
            ShowBubble("外形全部恢复默认啦喵", 1.6);
        }

        // v6.0 代码调试: 先警告确认, 再收集系统/程序诊断并弹窗(可复制), 同时写入日志
        private void RunCodeDebug()
        {
            var r = System.Windows.MessageBox.Show(
                "代码调试功能仅供开发者使用，会执行系统诊断并产生详细日志。\n普通用户请勿随意操作，确定继续吗？",
                "代码调试 · 慎重点击",
                MessageBoxButton.OKCancel,
                MessageBoxImage.Warning);
            if (r != MessageBoxResult.OK) return;
            string diag = BuildDiagnostics();
            try { Log("代码诊断报告 >>>"); foreach (var line in diag.Split('\n')) Log(line.TrimEnd('\r')); Log("代码诊断报告 <<<"); } catch { }
            ShowDiagnosticsWindow(diag);
        }

        // 收集诊断文本(只读采集, 不修改任何系统/程序状态)
        private string BuildDiagnostics()
        {
            var sb = new StringBuilder();
            try
            {
                sb.AppendLine("==== 黑色打字猫 代码诊断 ====");
                sb.AppendLine("软件版本: v" + AppVer + "    作者: XIAO-WU");
                int diagSkinIndex = Array.IndexOf(SkinIds, _skin);
                string diagSkinName = diagSkinIndex >= 0 ? SkinNames[diagSkinIndex] : _skin;
                sb.AppendLine("当前皮肤: " + diagSkinName + "(" + _skin + ")    状态: " + (_catState == 1 ? "睡觉" : "清醒"));
                sb.AppendLine("运行时长: " + FmtDur(_now));
                sb.AppendLine();
                sb.AppendLine("---- 运行环境 ----");
                sb.AppendLine("操作系统: " + Environment.OSVersion.ToString());
                sb.AppendLine("CLR 版本: " + Environment.Version.ToString());
                sb.AppendLine("64位系统/进程: " + Environment.Is64BitOperatingSystem + " / " + Environment.Is64BitProcess);
                sb.AppendLine("机器名/用户: " + Environment.MachineName + " / " + Environment.UserName);
                sb.AppendLine("屏幕分辨率: " + SystemParameters.PrimaryScreenWidth + " x " + SystemParameters.PrimaryScreenHeight);
                sb.AppendLine("工作区: " + SystemParameters.WorkArea.ToString());
                sb.AppendLine();
                sb.AppendLine("---- 进程与内存 ----");
                Process p = Process.GetCurrentProcess();
                sb.AppendLine("进程ID: " + p.Id + "    线程数: " + p.Threads.Count + "    句柄数: " + p.HandleCount);
                sb.AppendLine("工作集: " + (p.WorkingSet64 / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB");
                sb.AppendLine("私有内存: " + (p.PrivateMemorySize64 / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB");
                sb.AppendLine("GC 托管内存: " + (GC.GetTotalMemory(false) / 1048576.0).ToString("0.00", CultureInfo.InvariantCulture) + " MB");
                sb.AppendLine();
                sb.AppendLine("---- 钩子与路径 ----");
                sb.AppendLine("键盘钩子: " + (_kbHook != IntPtr.Zero) + "    鼠标钩子: " + (_msHook != IntPtr.Zero));
                sb.AppendLine("配置文件: " + ConfigPath);
                sb.AppendLine("日志文件: " + LogPath);
                sb.AppendLine();
                sb.AppendLine("---- 自定义设置 ----");
                sb.AppendLine("毛色: " + HexColor(_cfFur) + "  眼睛: " + HexColor(_cfEye) + "  内耳: " + HexColor(_cfEar));
                sb.AppendLine("捏脸(眼/耳/脸/身): " + _faceEye.ToString("0.###", CultureInfo.InvariantCulture) + ", " +
                              _faceEar.ToString("0.###", CultureInfo.InvariantCulture) + ", " +
                              _faceHead.ToString("0.###", CultureInfo.InvariantCulture) + ", " +
                              _faceBody.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine("隐藏菜单: " + string.Join(",", _topHidden));
            }
            catch (Exception ex) { sb.AppendLine(); sb.AppendLine("诊断采集异常: " + ex.Message); }
            return sb.ToString();
        }

        // 诊断结果窗口(只读 TextBox, 可全选复制)
        private void ShowDiagnosticsWindow(string diag)
        {
            var box = new TextBox
            {
                Text = diag,
                IsReadOnly = true,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 34)),
                Foreground = new SolidColorBrush(Color.FromRgb(226, 226, 230)),
                BorderThickness = new Thickness(0),
                AcceptsReturn = true,
                TextWrapping = TextWrapping.NoWrap
            };
            var w = new Window
            {
                Title = "代码诊断报告 · XIAO-WU",
                Width = 480,
                Height = 520,
                Content = box,
                Background = new SolidColorBrush(Color.FromRgb(38, 38, 44)),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            try { w.Show(); } catch { }
        }

        // v5.8 偷吃小鱼干彩蛋的独立视觉层(手臂/爪/小鱼干), 与各皮肤自身的爪子系统解耦
        private void BuildSnackLayer()
        {
            _snackLayer = new Canvas { Visibility = Visibility.Collapsed };
            _snackArm = new ShapePath { Stroke = _furBrush, StrokeThickness = 14, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _snackLayer.Children.Add(_snackArm);
            _snackPaw = new Ellipse { Width = 24, Height = 21, Fill = _furBrush };
            _snackLayer.Children.Add(_snackPaw);
            var fishFill = new SolidColorBrush(Color.FromRgb(232, 150, 60));
            _snackFish = new ShapePath { Fill = fishFill, Data = Geometry.Parse("M -11,0 C -11,-7 -4,-9 2,-7 C 8,-9 12,-5 12,0 C 12,5 8,9 2,7 C -4,9 -11,7 -11,0 Z M -11,0 L -17,-6 L -15,0 L -17,6 Z") };
            _snackLayer.Children.Add(_snackFish);
            _snackFishEye = new Ellipse { Width = 3.2, Height = 3.2, Fill = new SolidColorBrush(Color.FromRgb(40, 30, 20)) };
            _snackLayer.Children.Add(_snackFishEye);
            _root.Children.Add(_snackLayer);
        }

        // 偷吃时隐藏猫原有手臂: 柒嘿直接收起 _armGroup; 呆猫手臂用 Opacity, 在 KuroRender 里按 _snacking 清零
        private void SetSnacking(bool active)
        {
            _snacking = active;
            if (!_kuro)
                _armGroup.Visibility = active ? Visibility.Collapsed : Visibility.Visible;
        }

        // v5.8 偷吃小鱼干彩蛋: 空闲随机触发, 独立手臂抓鱼干→递到嘴边→咀嚼缩小→收回
        private void UpdateSnack(double dt)
        {
            bool snackShot = _shotPath != null && _shotState != null && _shotState.StartsWith("snack", StringComparison.Ordinal);
            if (_shotPath != null && !snackShot) { SetSnacking(false); _snackLayer.Visibility = Visibility.Collapsed; return; }
            if (snackShot)
            {
                _snackState = 1;
                double tt = _shotState == "snack1" ? 0.5 : (_shotState == "snack2" ? 2.0 : 3.3);
                _snackStart = _now - tt;
            }
            // 触发判定
            if (_snackState == 0 && _now >= _nextSnackCheck)
            {
                double idle = _now - LastActivity;
                bool can = _catState == 0 && idle > 8 && _now >= _mouseActiveUntil && _grabMode == 0
                           && _now > _handPetUntil && (_sleepIdleSec == 0 || idle < _sleepIdleSec - 1.5);
                if (can && _rnd.NextDouble() < 0.5)
                {
                    _snackState = 1; _snackStart = _now;
                    Log("偷吃小鱼干彩蛋触发");
                }
                _nextSnackCheck = _now + 3.5;
            }
            if (_snackState != 1) return;
            double t = _now - _snackStart;
            // 结束/被打断(入睡/摸头/拖动)
            if (t >= _snackDur || _catState == 1 || _grabMode != 0)
            {
                _snackState = 0; SetSnacking(false); _snackLayer.Visibility = Visibility.Collapsed;
                _nextSnackCheck = _now + 6;
                if (t >= _snackDur) { ShowBubble("咔嚓咔嚓…小鱼干真香喵", 2.2); SpawnHeart(); }
                return;
            }
            SetSnacking(true);
            _snackLayer.Visibility = Visibility.Visible;
            // 两款皮肤使用各自贴合的基准点(呆猫整体偏上偏左)
            Point shoulder, fishRest, mouth;
            if (_kuro) { shoulder = new Point(242, 162); fishRest = new Point(278, 184); mouth = new Point(206, 130); }
            else { shoulder = new Point(252, 214); fishRest = new Point(288, 238); mouth = new Point(216, 188); }
            Point pawPos; double fishScale = 1, fishAlpha = 1, fishRot = 0;
            if (t < 0.7)
            {
                double k = Smooth(t / 0.7);
                pawPos = new Point(Lerp(shoulder.X, fishRest.X, k), Lerp(shoulder.Y, fishRest.Y, k));
                fishAlpha = Clamp01(t / 0.3);
            }
            else if (t < 1.5)
            {
                double k = Smooth((t - 0.7) / 0.8);
                pawPos = new Point(Lerp(fishRest.X, mouth.X, k), Lerp(fishRest.Y, mouth.Y, k));
            }
            else if (t < 2.9)
            {
                double ct = t - 1.5;
                double k = Clamp01(ct / 1.4);
                fishScale = Lerp(1, 0.35, k);
                fishRot = Math.Sin(ct * 18) * 0.4;
                _snackChew = Math.Sin(ct * 22);
                // 咀嚼节奏: 爪子连同鱼干轻微上下点动, "吃"的动作更明显
                pawPos = new Point(mouth.X, mouth.Y + _snackChew * 1.7);
            }
            else
            {
                double k = Smooth((t - 2.9) / 0.9);
                pawPos = new Point(Lerp(mouth.X, shoulder.X, k), Lerp(mouth.Y, shoulder.Y, k));
                fishAlpha = 0;
            }
            _snackPaw.Margin = new Thickness(pawPos.X - 12, pawPos.Y - 10.5, 0, 0);
            _snackArm.Data = Geometry.Parse(string.Format(CultureInfo.InvariantCulture, "M {0:0.#},{1:0.#} L {2:0.#},{3:0.#}", shoulder.X, shoulder.Y, pawPos.X, pawPos.Y));
            // 鱼干跟随爪子(略偏前), 咀嚼时缩放旋转
            var tg = new TransformGroup();
            tg.Children.Add(new ScaleTransform(fishScale, fishScale));
            tg.Children.Add(new RotateTransform(fishRot * 180 / Math.PI));
            tg.Children.Add(new TranslateTransform(pawPos.X - 2, pawPos.Y - 4));
            _snackFish.RenderTransform = tg; _snackFish.Opacity = fishAlpha;
            _snackFishEye.RenderTransform = new TranslateTransform(pawPos.X + 3, pawPos.Y - 7);
            _snackFishEye.Opacity = fishAlpha;
        }

        private static TransformGroup CombineTransform(params Transform[] ts)
        {
            var g = new TransformGroup();
            foreach (var t in ts) g.Children.Add(t);
            return g;
        }

        // 点 p 绕中心 c 旋转 angleDeg 度
        private static Point RotateAbout(Point p, double angleDeg, Point c)
        {
            double r = angleDeg * Math.PI / 180.0;
            double cos = Math.Cos(r), sin = Math.Sin(r);
            double dx = p.X - c.X, dy = p.Y - c.Y;
            return new Point(c.X + dx * cos - dy * sin, c.Y + dx * sin + dy * cos);
        }

        private static double Clamp01(double v) { return Math.Max(0, Math.Min(1, v)); }
        private static double Smooth(double v) { v = Clamp01(v); return v * v * (3 - 2 * v); }
        private static double Lerp(double a, double b, double t) { return a + (b - a) * t; }

        // v4.1 绒毛径向渐变(顶部受光, 边缘收深, 圆润体积感)
        private static Brush MakeFurGrad()
        {
            // v4.3 宣传图画风: 纯平黑绒
            return new SolidColorBrush(Color.FromRgb(24, 24, 26));
        }
        private static Brush MakeEarPinkGrad()
        {
            // v4.3 宣传图同款玫瑰色内耳
            return new SolidColorBrush(Color.FromRgb(168, 92, 104));
        }
        private static Brush MakeIrisGrad()
        {
            // v4.3 宣传图同款黄绿大眼
            return new SolidColorBrush(Color.FromRgb(198, 217, 78));
        }

        // v7.0 颜色按系数缩放(派生体积渐变的亮/暗部)
        private static Color ScaleColor(Color c, double f)
        {
            return Color.FromRgb(
                (byte)Math.Max(0, Math.Min(255, (int)Math.Round(c.R * f))),
                (byte)Math.Max(0, Math.Min(255, (int)Math.Round(c.G * f))),
                (byte)Math.Max(0, Math.Min(255, (int)Math.Round(c.B * f))));
        }
        // v7.0 重绘体积渐变的三个停点(保持画刷引用不变, Fill 自动生效)
        private static void PaintVol(RadialGradientBrush b, Color baseC)
        {
            b.GradientStops[0].Color = ScaleColor(baseC, 1.38);
            b.GradientStops[1].Color = ScaleColor(baseC, 1.06);
            b.GradientStops[2].Color = ScaleColor(baseC, 0.6);
        }
        // v7.9 设置三停点位置(默认全 0 = 平涂色块, 3D 款铺开成连续渐变)
        private static void SetVolOffsets(RadialGradientBrush b, double o0, double o1, double o2)
        {
            b.GradientStops[0].Offset = o0;
            b.GradientStops[1].Offset = o1;
            b.GradientStops[2].Offset = o2;
        }
        // v7.0 身体体积径向渐变(基于基准毛色派生, 模拟球体受光)
        private static RadialGradientBrush MakeBodyVol(Color baseC)
        {
            var b = new RadialGradientBrush();
            b.Center = new Point(0.42, 0.3);
            b.GradientOrigin = new Point(0.42, 0.28);
            b.RadiusX = 0.8; b.RadiusY = 0.74;
            b.GradientStops.Add(new GradientStop());
            b.GradientStops.Add(new GradientStop());
            b.GradientStops.Add(new GradientStop());
            PaintVol(b, baseC);
            return b;
        }

        // ---------- 职业皮肤 ----------
        private static readonly string[] SkinIds = { "default", "kuro", "maidv3", "qiyu", "miku", "luo" };
        private static readonly string[] SkinNames = { "柒嘿", "呆猫", "仆姆", "祁煜", "初音未来", "罗小黑" };

        // 圆框/方框眼镜(上班族/学生/程序员共用)
        private void AddGlasses(Brush frame, bool square)
        {
            if (square)
            {
                _skinHead.Children.Add(new Rectangle { Width = 40, Height = 32, RadiusX = 7, RadiusY = 7, Stroke = frame, StrokeThickness = 2.6, Margin = new Thickness(161, 134, 0, 0) });
                _skinHead.Children.Add(new Rectangle { Width = 40, Height = 32, RadiusX = 7, RadiusY = 7, Stroke = frame, StrokeThickness = 2.6, Margin = new Thickness(213, 134, 0, 0) });
            }
            else
            {
                _skinHead.Children.Add(new Ellipse { Width = 40, Height = 36, Stroke = frame, StrokeThickness = 2.6, Margin = new Thickness(161, 132, 0, 0) });
                _skinHead.Children.Add(new Ellipse { Width = 40, Height = 36, Stroke = frame, StrokeThickness = 2.6, Margin = new Thickness(213, 132, 0, 0) });
            }
            _skinHead.Children.Add(new ShapePath { Data = Geometry.Parse("M 199,148 Q 207,143 215,148 M 163,148 L 150,144 M 251,148 L 264,144"), Stroke = frame, StrokeThickness = 2.4, StrokeStartLineCap = PenLineCap.Round });
        }

        private static BitmapImage LoadBitmapFileCached(string file)
        {
            try
            {
                if (!File.Exists(file)) return null;
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(file, UriKind.Absolute);
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch { return null; }
        }

        private BitmapImage LoadMaidArt(string resourceName)
        {
            try
            {
                // 初音未来复用祁煜那套分层动画骨架，素材文件统一用 miku_ 前缀。
                if ((_skin == "miku" || _skin == "luo") && resourceName.StartsWith("qiyu_", StringComparison.Ordinal))
                {
                    if (_skin == "miku") resourceName = "miku_" + resourceName.Substring(5);
                    else resourceName = (_luoHuman ? "luo_human_" : "luo_cat_") + resourceName.Substring(5);
                }
                var asm = System.Reflection.Assembly.GetExecutingAssembly();
                foreach (string name in asm.GetManifestResourceNames())
                {
                    if (!name.EndsWith(resourceName, StringComparison.OrdinalIgnoreCase)) continue;
                    using (Stream rs = asm.GetManifestResourceStream(name))
                    {
                        if (rs == null) break;
                        var ms = new MemoryStream();
                        rs.CopyTo(ms);
                        ms.Position = 0;
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.StreamSource = ms;
                        bmp.EndInit();
                        bmp.Freeze();
                        return bmp;
                    }
                }
            }
            catch { }

            try
            {
                // 开发目录 / 便携版自带 assets 目录优先生效。
                string file = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", resourceName);
                BitmapImage local = LoadBitmapFileCached(file);
                if (local != null) return local;

                // 皮肤包：优先当前皮肤对应目录，其次在已安装的皮肤包中查找。
                if (!string.IsNullOrEmpty(_skin))
                {
                    BitmapImage cur = LoadBitmapFileCached(System.IO.Path.Combine(SkinPackDir(_skin), resourceName));
                    if (cur != null) return cur;
                }
                if (Directory.Exists(SkinPacksRoot))
                {
                    foreach (string dir in Directory.GetDirectories(SkinPacksRoot))
                    {
                        BitmapImage hit = LoadBitmapFileCached(System.IO.Path.Combine(dir, resourceName));
                        if (hit != null) return hit;
                    }
                }
            }
            catch { }
            return null;
        }

        // ---------- 皮肤包（GitHub 在线安装 / 卸载） ----------
        private const string SkinPackReleaseBase = "https://github.com/xiaowu-fox/qihei-typing-cat/releases/download/skins-v1/";
        private const string SkinManifestUrl = SkinPackReleaseBase + "manifest.json";
        private Window _skinPackWin;

        private class SkinPackEntry
        {
            public string id = "";
            public string name = "";
            public string desc = "";
            public string version = "";
            public string url = "";
            public string preview = "";
            public string sha256 = "";
            public long size;
        }

        private static string SkinPacksRoot
        {
            get { return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskCat", "skins"); }
        }

        private static string SkinPackDir(string id)
        {
            return System.IO.Path.Combine(SkinPacksRoot, id);
        }

        private static bool IsPackSkin(string id)
        {
            return id == "maidv3" || id == "qiyu" || id == "miku" || id == "luo";
        }

        private static bool IsSkinPackInstalled(string id)
        {
            if (!IsPackSkin(id)) return true;
            try
            {
                string marker = id == "qiyu" ? "qiyu_frame_idle.png" : id == "miku" ? "miku_frame_idle.png" : id == "luo" ? "luo_cat_frame_idle.png" : "maidv3_desktop_base_notail.png";
                if (File.Exists(System.IO.Path.Combine(SkinPackDir(id), marker))) return true;
                // 开发目录/便携版 assets 兜底
                return File.Exists(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", marker));
            }
            catch { return false; }
        }

        private static string ReadLocalSkinPackVersion(string id)
        {
            try
            {
                string file = System.IO.Path.Combine(SkinPackDir(id), "pack.json");
                if (!File.Exists(file)) return "";
                string txt = File.ReadAllText(file, Encoding.UTF8);
                var m = Regex.Match(txt, "\"version\"\\s*:\\s*\"([^\"]+)\"");
                return m.Success ? m.Groups[1].Value : "";
            }
            catch { return ""; }
        }

        private static List<SkinPackEntry> BuiltinSkinPackEntries()
        {
            var list = new List<SkinPackEntry>();
            list.Add(new SkinPackEntry
            {
                id = "maidv3", name = "仆姆", version = "1.0.0",
                desc = "黑猫女仆 · 敲键盘 / 鼠标跟随 / 眨眼 / 耳朵轻抖 / 摆尾",
                url = SkinPackReleaseBase + "pumu.zip",
                preview = SkinPackReleaseBase + "pumu_preview.png",
                size = 11634083,
                sha256 = "2fad3ac884b333d6588d7aa115ec4e6e664c3a32879e0e8432b7a4272e7e667d"
            });
            list.Add(new SkinPackEntry
            {
                id = "qiyu", name = "祁煜", version = "1.3.0",
                desc = "Q 版祁煜 · 头身拆分连续歪头/点头与 6 种闲置动作 / 五向自然眼帧眼神 / 握鼠手平滑转动 / 局部键盘手 / 呼吸感与睡姿",
                url = SkinPackReleaseBase + "qiyu.zip",
                preview = SkinPackReleaseBase + "qiyu_preview.png",
                size = 14075231,
                sha256 = "fd70ff540c4567f12ee88a2cc017f5dfb7f3955f18c03749354d911e22eba282"
            });
            list.Add(new SkinPackEntry
            {
                id = "miku", name = "初音未来", version = "1.0.0",
                desc = "Q 版初音未来 · 青绿双马尾与耳机 / 敲键盘逐键跟手 / 握鼠手平滑转动 / 五向眼神追踪 / 歪头、点头、东张西望等 6 种闲置动作 / 呼吸感与打瞌睡 / 听音乐时戴耳机轻摆点拍",
                url = SkinPackReleaseBase + "miku.zip",
                preview = SkinPackReleaseBase + "miku_preview.png",
                size = 21630471,
                sha256 = "03eed557d405775216fca1410ae95f238e9120cfbe4f95b047fb92e8bfc7fe36"
            });
            list.Add(new SkinPackEntry
            {
                id = "luo", name = "罗小黑", version = "1.1.0",
                desc = "罗小黑双形态 · 猫形态/人形态可切换 · 挠头/站起来/跳两下/玩毛线球/伸懒腰/打哈欠/探头/扭一扭等桌宠互动",
                url = SkinPackReleaseBase + "luo.zip",
                preview = SkinPackReleaseBase + "luo_preview.png",
                size = 30251564,
                sha256 = "10d48b3ac04e8744cd6b552bf0c301a875949d0846f9b4a4b91e8173b89b6942"
            });
            return list;
        }

        private static readonly string[] SkinPackMirrorPrefixes = { "https://ghproxy.net/", "https://gh-proxy.com/" };

        private static List<string> SkinPackCandidateUrls(string officialUrl, bool officialFirst)
        {
            var urls = new List<string>();
            if (!officialUrl.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase))
            {
                urls.Add(officialUrl);
                return urls;
            }
            if (officialFirst) urls.Add(officialUrl);
            foreach (string prefix in SkinPackMirrorPrefixes)
            {
                string u = prefix + officialUrl;
                if (!urls.Contains(u)) urls.Add(u);
            }
            if (!officialFirst) urls.Add(officialUrl);
            return urls;
        }

        private static string FetchSkinPackText(string url)
        {
            Exception last = null;
            foreach (string candidate in SkinPackCandidateUrls(url, false))
            {
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(candidate);
                    req.UserAgent = "QiheiTypingCat-SkinPack";
                    req.Timeout = 15000;
                    req.ReadWriteTimeout = 15000;
                    req.AllowAutoRedirect = true;
                    req.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
                    using (var resp = (HttpWebResponse)req.GetResponse())
                    using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                        return sr.ReadToEnd();
                }
                catch (Exception ex) { last = ex; }
            }
            throw (last ?? new Exception("无法连接清单服务器"));
        }

        private static List<SkinPackEntry> FetchSkinPackManifest()
        {
            try
            {
                string json = FetchSkinPackText(SkinManifestUrl);
                var ser = new JavaScriptSerializer();
                ser.MaxJsonLength = int.MaxValue;
                var root = ser.Deserialize<Dictionary<string, object>>(json);
                object arrObj;
                if (root == null || !root.TryGetValue("skins", out arrObj) || arrObj == null || arrObj is string || !(arrObj is System.Collections.IEnumerable)) throw new Exception("manifest 格式不正确");
                var list = new List<SkinPackEntry>();
                foreach (object o in (System.Collections.IEnumerable)arrObj)
                {
                    var d = o as Dictionary<string, object>;
                    if (d == null) continue;
                    SkinPackEntry e = new SkinPackEntry();
                    e.id = DictStr(d, "id");
                    e.name = DictStr(d, "name");
                    e.desc = DictStr(d, "desc");
                    if (e.desc.Length == 0) e.desc = DictStr(d, "description");
                    e.version = DictStr(d, "version");
                    e.url = DictStr(d, "url");
                    e.preview = DictStr(d, "preview");
                    if (e.preview.Length == 0) e.preview = DictStr(d, "preview_url");
                    e.sha256 = DictStr(d, "sha256");
                    long sz;
                    long.TryParse(DictStr(d, "size"), out sz);
                    e.size = sz;
                    if (e.id.Length == 0 || !IsPackSkin(e.id) || e.url.Length == 0) continue;
                    if (e.name.Length == 0) e.name = e.id;
                    if (e.preview.Length == 0)
                    {
                        foreach (SkinPackEntry bi in BuiltinSkinPackEntries())
                            if (bi.id == e.id) { e.preview = bi.preview; break; }
                    }
                    list.Add(e);
                }
                if (list.Count == 0) throw new Exception("清单为空");
                // 远端清单偶尔更新滞后：补上本机已知但清单暂缺的皮肤包，保证新皮肤入口和预览可见。
                foreach (SkinPackEntry bi in BuiltinSkinPackEntries())
                {
                    bool exists = false;
                    foreach (SkinPackEntry x in list) if (x.id == bi.id) { exists = true; break; }
                    if (!exists) list.Add(bi);
                }
                return list;
            }
            catch (Exception ex)
            {
                List<SkinPackEntry> fallback = BuiltinSkinPackEntries();
                try { System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "deskcat_skinmanifest_error.txt"), DateTime.Now + " " + ex + "\n"); } catch { }
                return fallback;
            }
        }

        private static string SkinPackSignature(List<SkinPackEntry> list)
        {
            var parts = new List<string>();
            if (list != null)
            {
                foreach (SkinPackEntry e in list)
                {
                    if (e == null || string.IsNullOrEmpty(e.id)) continue;
                    parts.Add(e.id + "@" + (e.version ?? ""));
                }
            }
            parts.Sort(StringComparer.Ordinal);
            return string.Join(",", parts.ToArray());
        }

        private static bool SkinPackHasNewerVersion(SkinPackEntry entry)
        {
            if (entry == null || !IsSkinPackInstalled(entry.id)) return false;
            string local = ReadLocalSkinPackVersion(entry.id);
            if (string.IsNullOrEmpty(local) || string.IsNullOrEmpty(entry.version)) return false;
            return CompareSemVer(entry.version, local) > 0;
        }

        private static bool SkinPackListHasInstalledUpdate(List<SkinPackEntry> list)
        {
            if (list == null) return false;
            foreach (SkinPackEntry e in list) if (SkinPackHasNewerVersion(e)) return true;
            return false;
        }

        private void RefreshSkinPackDot()
        {
            string tag = _skinUpdateDot ? "dot" : null;
            if (_settingsMenuItem != null)
            {
                _settingsMenuItem.Tag = tag;
                if (_skinUpdateDot)
                {
                    var host = new Grid { Width = 26, Height = 26 };
                    var gear = MakeIcon("gear");
                    gear.HorizontalAlignment = HorizontalAlignment.Center;
                    gear.VerticalAlignment = VerticalAlignment.Center;
                    host.Children.Add(gear);
                    host.Children.Add(new Ellipse
                    {
                        Width = 9, Height = 9,
                        Fill = new SolidColorBrush(Color.FromRgb(255, 77, 79)),
                        Stroke = new SolidColorBrush(Color.FromRgb(20, 22, 28)), StrokeThickness = 1.4,
                        HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
                        Margin = new Thickness(0, -2, -2, 0)
                    });
                    _settingsMenuItem.Icon = host;
                }
                else _settingsMenuItem.Icon = MakeIcon("gear");
            }
            if (_skinPackMenuItem != null)
            {
                _skinPackMenuItem.Tag = tag;
                if (_skinUpdateDot)
                {
                    _skinPackMenuItem.Icon = new Ellipse
                    {
                        Width = 9, Height = 9,
                        Fill = new SolidColorBrush(Color.FromRgb(255, 77, 79)),
                        Stroke = new SolidColorBrush(Color.FromRgb(20, 22, 28)), StrokeThickness = 1.2,
                        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                    };
                }
                else _skinPackMenuItem.Icon = null;
            }
        }

        // 打开皮肤包管理器 / 拉取到最新清单后，记录"已看过"的皮肤包签名并清除新皮肤提示；
        // 已安装但版本落后的皮肤包仍保留红点，直到点「更新」装上为止。
        private void MarkSkinPacksSeen(List<SkinPackEntry> list)
        {
            if (list == null) return;
            string sig = SkinPackSignature(list);
            if (!string.Equals(sig, _seenSkinPackSig, StringComparison.Ordinal))
            {
                _seenSkinPackSig = sig;
                SaveSettings();
            }
            _skinUpdateDot = SkinPackListHasInstalledUpdate(list);
            RefreshSkinPackDot();
        }

        private void CheckSkinPackUpdates()
        {
            if (_shotPath != null) return;
            if (_skinPackCheckRunning) return;
            _skinPackCheckRunning = true;
            _lastSkinPackCheckUtc = DateTime.UtcNow;
            Task.Run(new Func<List<SkinPackEntry>>(FetchSkinPackManifest)).ContinueWith(delegate(Task<List<SkinPackEntry>> t)
            {
                _skinPackCheckRunning = false;
                List<SkinPackEntry> list = (t.IsFaulted || t.Result == null) ? null : t.Result;
                if (list == null) return;
                string sig = SkinPackSignature(list);
                bool hasNewPack = !string.Equals(sig, _seenSkinPackSig, StringComparison.Ordinal);
                bool hasInstalledUpdate = SkinPackListHasInstalledUpdate(list);
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    _skinUpdateDot = hasNewPack || hasInstalledUpdate;
                    RefreshSkinPackDot();
                    Log("皮肤包检查完成: 新皮肤=" + hasNewPack + " 可更新=" + hasInstalledUpdate);
                }));
            });
        }

        private void DownloadSkinPackSingle(string url, string zipPath, Action<long, long> progress)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "QiheiTypingCat-SkinPack";
            req.Timeout = 15000;
            req.ReadWriteTimeout = 25000;
            req.AllowAutoRedirect = true;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var rs = resp.GetResponseStream())
            using (var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                long total = resp.ContentLength;
                long got = 0;
                byte[] buf = new byte[128 * 1024];
                int n;
                while ((n = rs.Read(buf, 0, buf.Length)) > 0)
                {
                    fs.Write(buf, 0, n);
                    got += n;
                    if (progress != null) progress(got, total);
                }
            }
        }

        private static string DictStr(Dictionary<string, object> d, string key)
        {
            object v;
            if (d == null || !d.TryGetValue(key, out v) || v == null) return "";
            return Convert.ToString(v, CultureInfo.InvariantCulture);
        }

        private static string SwitchSafeName(string name)
        {
            foreach (char c in System.IO.Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return name;
        }

        
        private static string Sha256Hex(string file)
        {
            using (var sha = SHA256.Create())
            using (var fs = File.OpenRead(file))
            {
                byte[] hash = sha.ComputeHash(fs);
                var sb = new StringBuilder();
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString();
            }
        }

        private void DownloadAndInstallSkinPack(SkinPackEntry e, Action<long, long> progress, Action<string> stage)
        {
            string work = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "deskcat_skinpack_" + e.id);
            try
            {
                if (Directory.Exists(work)) Directory.Delete(work, true);
                Directory.CreateDirectory(work);
                string zip = System.IO.Path.Combine(work, e.id + ".zip");
                bool downloaded = false;
                string lastErr = "";
                foreach (string candidate in SkinPackCandidateUrls(e.url, false))
                {
                    bool isOfficial = candidate == e.url;
                    if (stage != null) stage(isOfficial ? "正在连接 GitHub 官方线路…" : "正在连接加速线路…");
                    try
                    {
                        if (File.Exists(zip)) File.Delete(zip);
                        int conns = 0;
                        try
                        {
                            conns = DownloadUpdateParallel(candidate, zip, e.size, progress, delegate(int c)
                            {
                                if (stage != null) stage("正在加速下载（" + c + " 线程）… 0%");
                            });
                        }
                        catch { conns = 0; }
                        if (conns <= 1)
                        {
                            if (stage != null) stage("正在下载… 0%");
                            DownloadSkinPackSingle(candidate, zip, progress);
                        }
                        if (File.Exists(zip) && new FileInfo(zip).Length > 0) { downloaded = true; break; }
                    }
                    catch (Exception ex)
                    {
                        lastErr = ex.Message;
                        try { if (File.Exists(zip)) File.Delete(zip); } catch { }
                    }
                }
                if (!downloaded) throw new Exception("皮肤包下载失败，请检查网络后重试" + (lastErr.Length > 0 ? "（" + lastErr + "）" : ""));
                if (!File.Exists(zip) || new FileInfo(zip).Length <= 0) throw new Exception("皮肤包下载失败");
                if (!string.IsNullOrEmpty(e.sha256))
                {
                    string actual = Sha256Hex(zip);
                    if (!actual.Equals(e.sha256, StringComparison.OrdinalIgnoreCase)) throw new Exception("皮肤包校验失败（文件可能损坏）");
                }
                if (stage != null) stage("正在解压并安装…");
                string extract = System.IO.Path.Combine(work, "extract");
                Directory.CreateDirectory(extract);
                int pngCount = 0;
                using (var za = ZipFile.OpenRead(zip))
                {
                    foreach (var entry in za.Entries)
                    {
                        if (string.IsNullOrEmpty(entry.Name)) continue;
                        string name = System.IO.Path.GetFileName(entry.Name);
                        if (name.Length == 0) continue;
                        bool allowed = name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "pack.json", StringComparison.OrdinalIgnoreCase);
                        if (!allowed) continue;
                        string dest = System.IO.Path.Combine(extract, name);
                        entry.ExtractToFile(dest, true);
                        if (name.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) pngCount++;
                    }
                }
                if (pngCount == 0) throw new Exception("皮肤包内容不完整");
                if (!File.Exists(System.IO.Path.Combine(extract, "pack.json")))
                {
                    string meta = "{\"id\":\"" + e.id + "\",\"name\":\"" + JsonEscape(e.name) + "\",\"version\":\"" + JsonEscape(e.version) + "\"}";
                    File.WriteAllText(System.IO.Path.Combine(extract, "pack.json"), meta, new UTF8Encoding(false));
                }
                string target = SkinPackDir(e.id);
                Directory.CreateDirectory(SkinPacksRoot);
                if (Directory.Exists(target)) Directory.Delete(target, true);
                try { Directory.Move(extract, target); }
                catch
                {
                    Directory.CreateDirectory(target);
                    foreach (string f in Directory.GetFiles(extract)) File.Copy(f, System.IO.Path.Combine(target, System.IO.Path.GetFileName(f)), true);
                }
                _v3HeadSources.Clear();
                if (_v3BuiltSkin == e.id) _v3BuiltSkin = "";
                Log("皮肤包安装完成: " + e.id + " (" + pngCount + " 张素材)");
            }
            finally
            {
                try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch { }
            }
        }

        private void StyleSkinMenuItem(MenuItem item, string skinId, string baseName)
        {
            if (item == null) return;
            bool available = !IsPackSkin(skinId) || IsSkinPackInstalled(skinId);
            item.Header = baseName;
            item.IsChecked = skinId == _skin;
            // 未安装的皮肤包不在「皮肤」菜单里占位，安装完成后自动出现。
            item.Visibility = available ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RefreshSkinMenuStates()
        {
            for (int i = 0; i < _skinItems.Count && i < _skinVals.Count; i++)
            {
                string id = _skinVals[i];
                string header = i < SkinNames.Length ? SkinNames[i] : id;
                StyleSkinMenuItem(_skinItems[i], id, header);
            }
        }

        private void ShowSkinPackWindow()
        {
            if (_skinPackWin != null)
            {
                try { if (!_skinPackWin.IsVisible) _skinPackWin.Show(); _skinPackWin.Activate(); } catch { }
                return;
            }
            var win = new Window
            {
                Title = "皮肤包管理",
                Width = 620,
                Height = 540,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Color.FromRgb(22, 24, 30)),
                Topmost = true,
                ShowInTaskbar = false
            };
            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
            var root = new StackPanel { Margin = new Thickness(20, 18, 20, 16) };
            root.Children.Add(new TextBlock { Text = "皮肤包", Foreground = Brushes.White, FontSize = 19, FontWeight = FontWeights.Bold });
            root.Children.Add(new TextBlock
            {
                Text = "扩展皮肤按需下载安装，卸载后会删除本地素材。安装完成后可在「皮肤」菜单切换。",
                Foreground = new SolidColorBrush(Color.FromRgb(166, 172, 186)), FontSize = 12,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 10)
            });
            var topStatus = new TextBlock
            {
                Text = "正在获取在线皮肤包列表…",
                Foreground = new SolidColorBrush(Color.FromRgb(140, 190, 255)), FontSize = 12,
                Margin = new Thickness(0, 0, 0, 10)
            };
            root.Children.Add(topStatus);
            var listPanel = new StackPanel();
            root.Children.Add(listPanel);
            var closeBtn = new Button
            {
                Content = "关闭", Width = 82, Height = 30, HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 12, 0, 0), Background = new SolidColorBrush(Color.FromRgb(50, 55, 68)),
                Foreground = Brushes.White, BorderThickness = new Thickness(0), Cursor = Cursors.Hand
            };
            closeBtn.Click += delegate { win.Close(); };
            root.Children.Add(closeBtn);
            scroll.Content = root;
            win.Content = scroll;
            win.Closed += delegate { _skinPackWin = null; };
            _skinPackWin = win;
            win.Show();
            BuildSkinPackRows(listPanel, topStatus, win, BuiltinSkinPackEntries());

            Task.Run(new Func<List<SkinPackEntry>>(FetchSkinPackManifest)).ContinueWith(delegate(Task<List<SkinPackEntry>> t)
            {
                List<SkinPackEntry> list = (t.IsFaulted || t.Result == null || t.Result.Count == 0) ? BuiltinSkinPackEntries() : t.Result;
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (!win.IsVisible) return;
                    topStatus.Text = "皮肤包列表已就绪 · 共 " + list.Count + " 个，可安装或卸载";
                    MarkSkinPacksSeen(list);
                    BuildSkinPackRows(listPanel, topStatus, win, list);
                }));
            });
        }

        private static string SkinPreviewCacheDir
        {
            get { return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskCat", "preview_cache"); }
        }

        private void LoadSkinPackPreview(SkinPackEntry entry, Image target)
        {
            if (entry == null || target == null) return;
            string cachePath = System.IO.Path.Combine(SkinPreviewCacheDir, entry.id + ".png");
            string[] locals = new string[]
            {
                cachePath,
                System.IO.Path.Combine(SkinPackDir(entry.id), "preview.png"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "preview_" + entry.id + ".png"),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "skins_preview", entry.id + ".png")
            };
            foreach (string f in locals)
            {
                BitmapImage b = LoadBitmapFileCached(f);
                if (b != null) { target.Source = b; break; }
            }
            if (string.IsNullOrEmpty(entry.preview)) return;
            SkinPackEntry ent = entry;
            ThreadPool.QueueUserWorkItem(delegate
            {
                byte[] data = null;
                foreach (string candidate in SkinPackCandidateUrls(ent.preview, false))
                {
                    try
                    {
                        var req = (HttpWebRequest)WebRequest.Create(candidate);
                        req.UserAgent = "QiheiTypingCat-SkinPack";
                        req.Timeout = 8000;
                        req.ReadWriteTimeout = 8000;
                        req.AllowAutoRedirect = true;
                        using (var resp = (HttpWebResponse)req.GetResponse())
                        using (var rs = resp.GetResponseStream())
                        using (var ms = new MemoryStream())
                        {
                            rs.CopyTo(ms);
                            if (ms.Length > 512) { data = ms.ToArray(); break; }
                        }
                    }
                    catch { }
                }
                if (data == null) return;
                byte[] oldCache = null;
                try { if (File.Exists(cachePath)) oldCache = File.ReadAllBytes(cachePath); } catch { }
                bool same = oldCache != null && oldCache.Length == data.Length;
                if (same)
                {
                    for (int i = 0; i < data.Length; i++)
                    {
                        if (oldCache[i] != data[i]) { same = false; break; }
                    }
                }
                if (same) return;
                try
                {
                    Directory.CreateDirectory(SkinPreviewCacheDir);
                    File.WriteAllBytes(cachePath, data);
                }
                catch { }
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    try
                    {
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.StreamSource = new MemoryStream(data);
                        bmp.EndInit();
                        bmp.Freeze();
                        target.Source = bmp;
                    }
                    catch { }
                }));
            });
        }

        private void BuildSkinPackRows(StackPanel panel, TextBlock topStatus, Window win, List<SkinPackEntry> entries)
        {
            panel.Children.Clear();
            foreach (SkinPackEntry e in entries)
            {
                SkinPackEntry entry = e;
                string id = entry.id;
                bool installed = IsSkinPackInstalled(id);
                string localVer = installed ? ReadLocalSkinPackVersion(id) : "";
                bool hasUpdate = installed && !string.IsNullOrEmpty(localVer) && !string.IsNullOrEmpty(entry.version)
                    && CompareSemVer(entry.version, localVer) > 0;
                var card = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(35, 38, 47)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(58, 63, 78)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(14, 12, 14, 12),
                    Margin = new Thickness(0, 0, 0, 10)
                };
                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(134) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                // 皮肤包封面预览：已安装/已缓存时秒开，未安装时异步拉取在线预览图。
                var thumbWrap = new Border
                {
                    Width = 134, Height = 98,
                    CornerRadius = new CornerRadius(7),
                    Background = new LinearGradientBrush(Color.FromRgb(44, 74, 88), Color.FromRgb(42, 46, 70), 135),
                    ClipToBounds = true,
                    VerticalAlignment = VerticalAlignment.Center
                };
                var thumbHost = new Grid();
                thumbHost.Children.Add(new TextBlock
                {
                    Text = entry.name.Length > 0 ? entry.name.Substring(0, 1) : "皮",
                    Foreground = new SolidColorBrush(Color.FromArgb(115, 255, 255, 255)),
                    FontSize = 32, FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                });
                var thumbImg = new Image { Width = 134, Height = 98, Stretch = Stretch.UniformToFill, IsHitTestVisible = false };
                thumbHost.Children.Add(thumbImg);
                thumbWrap.Child = thumbHost;
                LoadSkinPackPreview(entry, thumbImg);
                var sp = new StackPanel();
                string verText = hasUpdate
                    ? " v" + localVer + " → v" + entry.version
                    : (installed && localVer.Length > 0 ? " v" + localVer : (entry.version.Length > 0 ? " v" + entry.version : ""));
                sp.Children.Add(new TextBlock { Text = entry.name + verText, Foreground = Brushes.White, FontSize = 15, FontWeight = FontWeights.SemiBold });
                sp.Children.Add(new TextBlock { Text = entry.desc, Foreground = new SolidColorBrush(Color.FromRgb(176, 182, 196)), FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 8, 0) });
                string sizeText = entry.size > 0 ? " · " + (entry.size / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB" : "";
                var st = new TextBlock
                {
                    Text = (hasUpdate ? "发现新版本，可更新" : (installed ? "已安装" : "未安装")) + sizeText,
                    Foreground = new SolidColorBrush(hasUpdate ? Color.FromRgb(255, 190, 96) : (installed ? Color.FromRgb(126, 218, 150) : Color.FromRgb(150, 156, 170))),
                    FontSize = 11.5, Margin = new Thickness(0, 6, 0, 0)
                };
                sp.Children.Add(st);
                var pb = new ProgressBar
                {
                    Height = 5, Minimum = 0, Maximum = 100, Visibility = Visibility.Collapsed,
                    Margin = new Thickness(0, 7, 8, 0), Foreground = new SolidColorBrush(Color.FromRgb(100, 168, 255)),
                    Background = new SolidColorBrush(Color.FromRgb(55, 60, 74)), BorderThickness = new Thickness(0)
                };
                sp.Children.Add(pb);
                var btn = new Button
                {
                    Content = hasUpdate ? "更新" : (installed ? "卸载" : "安装"),
                    Width = 76, Height = 30, VerticalAlignment = VerticalAlignment.Center,
                    Background = new SolidColorBrush((installed && !hasUpdate) ? Color.FromRgb(84, 58, 62) : Color.FromRgb(52, 104, 190)),
                    Foreground = Brushes.White, BorderThickness = new Thickness(0), Cursor = Cursors.Hand
                };
                Grid.SetColumn(thumbWrap, 0);
                Grid.SetColumn(sp, 2);
                Grid.SetColumn(btn, 3);
                grid.Children.Add(thumbWrap);
                grid.Children.Add(sp);
                grid.Children.Add(btn);
                card.Child = grid;
                panel.Children.Add(card);

                btn.Click += async delegate
                {
                    if (IsSkinPackInstalled(id) && !hasUpdate)
                    {
                        if (MessageBox.Show(win, "确定卸载皮肤包「" + entry.name + "」吗？\n卸载会删除本地素材，之后可重新下载。", "卸载皮肤包",
                            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                        try
                        {
                            if (_skin == id) ApplySkin("default", true);
                            string dir = SkinPackDir(id);
                            if (Directory.Exists(dir)) Directory.Delete(dir, true);
                            _v3HeadSources.Clear();
                            if (_v3BuiltSkin == id) _v3BuiltSkin = "";
                            RefreshSkinMenuStates();
                            SyncMenuChecks();
                            ShowBubble("已卸载皮肤包「" + entry.name + "」", 2.2);
                            if (win.IsVisible) { BuildSkinPackRows(panel, topStatus, win, entries); MarkSkinPacksSeen(entries); }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(win, "卸载失败：" + ex.Message, "皮肤包", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        return;
                    }
                    btn.IsEnabled = false;
                    btn.Content = hasUpdate ? "更新中" : "安装中";
                    st.Text = hasUpdate ? "准备下载更新…" : "准备下载…";
                    st.Foreground = new SolidColorBrush(Color.FromRgb(140, 190, 255));
                    pb.Visibility = Visibility.Visible;
                    pb.Value = 0;
                    int lastPct = -1;
                    Action<long, long> report = delegate(long received, long total)
                    {
                        int pct = total > 0 ? (int)(received * 100 / total) : 0;
                        if (pct < 0) pct = 0;
                        if (pct > 100) pct = 100;
                        if (pct == lastPct) return;
                        lastPct = pct;
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (!win.IsVisible) return;
                            pb.Value = pct;
                            st.Text = "正在下载… " + pct + "%";
                        }));
                    };
                    Action<string> stage = delegate(string msg)
                    {
                        Dispatcher.BeginInvoke(new Action(delegate { if (win.IsVisible) st.Text = msg; }));
                    };
                    try
                    {
                        await Task.Run(new Action(delegate { DownloadAndInstallSkinPack(entry, report, stage); }));
                        Log("皮肤包安装完成: " + id + (hasUpdate ? " (更新)" : ""));
                        if (hasUpdate && _skin == id)
                        {
                            try { ApplySkin(id, false); } catch { }
                        }
                        ShowBubble(hasUpdate
                            ? "皮肤包「" + entry.name + "」已更新到 v" + entry.version + " 喵"
                            : "皮肤包「" + entry.name + "」安装完成，可在 皮肤 菜单切换喵", 3);
                        RefreshSkinMenuStates();
                        SyncMenuChecks();
                        if (win.IsVisible) { BuildSkinPackRows(panel, topStatus, win, entries); MarkSkinPacksSeen(entries); }
                    }
                    catch (Exception ex)
                    {
                        Log("皮肤包安装失败: " + id + " " + ex.Message);
                        btn.IsEnabled = true;
                        btn.Content = hasUpdate ? "重试更新" : "重试";
                        pb.Visibility = Visibility.Collapsed;
                        st.Text = (hasUpdate ? "更新失败：" : "安装失败：") + ex.Message;
                        st.Foreground = new SolidColorBrush(Color.FromRgb(255, 138, 138));
                    }
                };
            }
        }

        private Image CreateMaidArtLayer(string resourceName)
        {
            return CreateMaidLayer(resourceName, 48, 82, 330, 300, new Point(0.5, 0.82));
        }

        private Image CreateMaidSourceLayer(string resourceName, double sx, double sy, double sw, double sh, double originX, double originY)
        {
            const double dispW = 330.0;
            const double dispH = 300.0;
            const double srcW = 1000.0;
            const double srcH = 909.0;
            double kx = dispW / srcW;
            double ky = dispH / srcH;
            return CreateMaidLayer(resourceName,
                48 + sx * kx,
                82 + sy * ky,
                sw * kx,
                sh * ky,
                new Point(originX, originY));
        }

        private Image CreateMaidLayer(string resourceName, double x, double y, double w, double h, Point origin)
        {
            var source = LoadMaidArt(resourceName);
            if (source == null) return null;

            var img = new Image
            {
                Width = w,
                Height = h,
                Margin = new Thickness(x, y, 0, 0),
                Source = source,
                Visibility = Visibility.Collapsed,
                RenderTransformOrigin = origin
            };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
            (_maidRig != null ? (Panel)_maidRig : _root).Children.Add(img);
            return img;
        }

        // ---------- RigV3 全新分层场景 ----------
        private const double MaidV3CanvasScale = 0.35;
        private const double MaidV3OffsetY = 4.0;

        private Image AddMaidV3Pivot(string file, double srcW, double srcH,
            double pivotSx, double pivotSy, double pivotCx, double pivotCy,
            double scale, double rotation, bool flipX)
        {
            BitmapImage bmp = LoadMaidArt(file);
            if (bmp == null || _maidV3Rig == null) return null;

            double k = MaidV3CanvasScale;
            double w = srcW * scale * k;
            double h = srcH * scale * k;
            double x = pivotCx * k - pivotSx * scale * k;
            double y = MaidV3OffsetY + pivotCy * k - pivotSy * scale * k;

            var img = new Image
            {
                Width = w,
                Height = h,
                Margin = new Thickness(x, y, 0, 0),
                Source = bmp,
                RenderTransformOrigin = new Point(pivotSx / srcW, pivotSy / srcH)
            };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);

            var group = new TransformGroup();
            if (flipX) group.Children.Add(new ScaleTransform(-1, 1));
            group.Children.Add(new RotateTransform(rotation));
            img.RenderTransform = group;

            _maidV3Rig.Children.Add(img);
            return img;
        }

        private Image AddMaidV3Rect(string file, double x, double y, double w, double h)
        {
            BitmapImage bmp = LoadMaidArt(file);
            if (bmp == null || _maidV3Rig == null) return null;

            double k = MaidV3CanvasScale;
            var img = new Image
            {
                Width = w * k,
                Height = h * k,
                Margin = new Thickness(x * k, MaidV3OffsetY + y * k, 0, 0),
                Source = bmp
            };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
            _maidV3Rig.Children.Add(img);
            return img;
        }

        private Image AddMaidV3Dynamic(string file, double srcW, double srcH,
            double pivotSx, double pivotSy, double pivotCx, double pivotCy,
            double scale, bool flipX,
            out RotateTransform rot, out TranslateTransform move, out ScaleTransform breath)
        {
            rot = new RotateTransform(0);
            move = new TranslateTransform();
            breath = new ScaleTransform(1, 1);
            BitmapImage bmp = LoadMaidArt(file);
            if (bmp == null || _maidV3Rig == null) return null;

            double k = MaidV3CanvasScale;
            var img = new Image
            {
                Width = srcW * scale * k,
                Height = srcH * scale * k,
                Margin = new Thickness(pivotCx * k - pivotSx * scale * k,
                    MaidV3OffsetY + pivotCy * k - pivotSy * scale * k, 0, 0),
                Source = bmp,
                RenderTransformOrigin = new Point(pivotSx / srcW, pivotSy / srcH)
            };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);

            var group = new TransformGroup();
            if (flipX) group.Children.Add(new ScaleTransform(-1, 1));
            group.Children.Add(breath);
            group.Children.Add(rot);
            group.Children.Add(move);
            img.RenderTransform = group;
            _maidV3Rig.Children.Add(img);
            return img;
        }

        private void BuildMaidV3Scene()
        {
            if (_maidV3Rig == null) return;
            _maidV3Rig.Children.Clear();
            _maidV3Rig.RenderTransform = null;
            _luoRigScale = null; _luoRigRot = null; _luoRigMove = null;
            _luoGround = null; _luoGroundScale = null; _luoJumpActive = false; _luoGroundOn = false;
            _luoJumpDx = _luoJumpDy = _luoJumpRot = 0; _luoJumpSx = _luoJumpSy = 1; _luoGroundSy = 1;
            _luoAction = ""; _luoLastAction = "";
            _luoVideoImg = null; _luoVideoPrevImg = null; _luoCrossStart = -1; _luoCrossDur = 0.45; _luoVideoOn = false; _luoVideoNeedBase = false; _luoIdleLoopOn = false; _luoIdleT0 = 0; _luoVideoPrefix = ""; _luoVideoFrame = -1; _luoClipCounts.Clear(); _luoVideoSaved.Clear();
            _luoActionStart = 0; _luoActionDur = 0;
            _luoNextAction = _now + 2.8 + _rnd.NextDouble() * 2.8;
            _v3HeadSources.Clear();
            _v3Glows.Clear();
            _v3Rings.Clear();
            _v3PadL = _v3PadR = _v3WheelHint = null;
            _v3WheelMove = null;
            _v3ClickL = _v3ClickR = _v3WheelEnergy = 0;
            _v3ShotFxSeeded = false;
            bool qiyu = _skin == "qiyu" || _skin == "miku" || _skin == "luo";
            _v3Qiyu = qiyu;
            bool luo = _skin == "luo";
            if (luo && _maidV3Rig != null)
            {
                // 罗小黑整只桌宠的互动动作统一作用在最外层 Rig 上，底图、表情、手层一起动，不会脱节；
                // 原点放在坐垫下沿中间，跳起/扭动时像立在桌面上的小摆件。
                _luoRigScale = new ScaleTransform(1, 1);
                _luoRigRot = new RotateTransform(0);
                _luoRigMove = new TranslateTransform(0, 0);
                _maidV3Rig.RenderTransformOrigin = new Point(0.5, 0.80);
                _maidV3Rig.RenderTransform = new TransformGroup
                {
                    Children = new TransformCollection { _luoRigScale, _luoRigRot, _luoRigMove }
                };
            }
            // 切换 仆姆/祁煜 时重建分层，清空旧引用避免残留上一层素材。
            _v3Tail = _v3Body = _v3BodyMouse = _v3BodyIdle = _v3TypeBase = _v3Keyboard = _v3DeskMouse = null;
            _v3Head = _v3HeadFade = null;
            _v3ArmL = _v3ArmR = _v3ArmMouse = _v3ArmStable = _v3TypeArmL = _v3TypeArmR = null;
            _v3TailRot = _v3BodyRot = _v3HeadRot = _v3ArmLRot = _v3ArmRRot = _v3TypeArmLRot = _v3TypeArmRRot = _v3ArmMouseRot = null;
            _v3BodyMove = _v3HeadMove = _v3ArmLMove = _v3ArmRMove = _v3TypeArmLMove = _v3TypeArmRMove = _v3ArmMouseMove = _v3ArmStableMove = _v3DeskMouseMove = null;
            _v3BodyBreath = _v3TypeBaseBreath = null;
            _v3TypeBaseMove = null;
            _v3QiyuTilt = null;
            _v3QiyuFade = _v3QiyuBreath = _v3QiyuEyes = _v3QiyuEyesWhite = null;
            _v3QiyuEyesHost = null;
            _v3QiyuEyesMove = null;
            _v3QiyuHandL = _v3QiyuHandR = null;
            _v3QiyuBlink = _v3QiyuHappyHead = null;
            _v3QiyuFadeKey = _v3QiyuGazeShown = "";
            _v3QiyuHandLKey = _v3QiyuHandRKey = "";
            _v3QiyuHandAlpha = 0;
            _v3QiyuEyesAlpha = 1;
            _v3QiyuBlinkAlpha = 0;
            _v3QiyuHappyAlpha = 0;
            _v3QiyuAnimTime = 0;
            _v3QiyuFadeElapsed = 0;
            _v3QiyuZzz = null;
            _v3QiyuSleepLayer = null;
            _v3QiyuDreamBubbles = null;
            _v3QiyuSleepFxAlpha = 0;
            _v3QiyuSleepFxTime = 0;
            _v3QiyuMusicFx = null;
            _v3MusicFxFrames = null;
            _v3MusicBlend = 0;
            _v3MusicClock = 0;
            _v3MusicFxFrameIndex = -1;

            ScaleTransform tailScale = null, bodyScale = null, headScale = null, armLScale = null, armRScale = null;
            RotateTransform unusedRot = null;
            TranslateTransform unusedMove = null;
            ScaleTransform unusedScale = null;
            if (!qiyu)
            {
                _v3Tail = AddMaidV3Dynamic("maidv3_tail.png", 1389, 1697, 430, 1390, 815, 835, 0.32, false,
                    out _v3TailRot, out unusedMove, out tailScale);
                _v3TailRot.Angle = 0; // 去尾底层与同源尾巴层在 0 度时即原始构图
                _v3Body = AddMaidV3Dynamic("maidv3_body.png", 1732, 1361, 866, 40, 600, 553, 0.306, false,
                    out _v3BodyRot, out _v3BodyMove, out _v3BodyBreath);
                // 只移动肩以下的握鼠手臂与共享鼠标，正常身体始终留在原处。
                _v3BodyMouse = AddMaidV3Dynamic("maidv3_mouse_arm_cat.png", 2252, 1361, 1386, 40, 600, 553, 0.306, false,
                    out _v3ArmMouseRot, out _v3ArmMouseMove, out unusedScale);
            }
            // 祁煜改为整帧逐帧动画（参考大肥鱼做法）：不再创建身体/手臂分层，避免手臂脱离身体和穿模。
            if (_v3BodyMouse != null)
            {
                // 与打字臂相同的肩点锚定：肩部固定，握鼠手/鼠标跟随位移由沿肩→握点的微伸缩吸收。
                _v3BodyMouse.RenderTransformOrigin = new Point(0, 0);
                _v3BodyMouse.RenderTransform = new MatrixTransform();
                _v3BodyMouse.Opacity = 0;
                _v3BodyMouse.Visibility = Visibility.Collapsed;
            }
            if (!qiyu)
            {
                _v3BodyIdle = AddMaidV3Rect("maidv3_idle_scene.png", 0, 420, 1200, 723);
                if (_v3BodyIdle != null)
                {
                    _v3BodyIdle.Opacity = 0;
                    _v3BodyIdle.Visibility = Visibility.Collapsed;
                }
            }
            _v3TypeBase = qiyu
                ? AddMaidV3Rect("qiyu_frame_idle.png", 0, 0, 1200, 1168)
                : AddMaidV3Rect("maidv3_desktop_base_notail.png", 0, 420, 1200, 723);
            if (_v3TypeBase != null)
            {
                _v3TypeBase.Opacity = 1;
                _v3TypeBase.Visibility = Visibility.Visible;
                _v3TypeBaseMove = new TranslateTransform();
                _v3TypeBaseBreath = new ScaleTransform(1, 1);
                _v3TypeBase.RenderTransformOrigin = qiyu ? new Point(0.50, 0.62) : new Point(0.50, 0.30);
                if (qiyu)
                {
                    _v3QiyuTilt = new RotateTransform(0);
                    _v3TypeBase.RenderTransform = new TransformGroup
                    {
                        Children = new TransformCollection { _v3TypeBaseBreath, _v3QiyuTilt, _v3TypeBaseMove }
                    };
                }
                else
                {
                    _v3TypeBase.RenderTransform = new TransformGroup
                    {
                        Children = new TransformCollection { _v3TypeBaseBreath, _v3TypeBaseMove }
                    };
                }
            }
            if (luo && _v3TypeBase != null)
            {
                // 跳跃时角色与坐垫分离：坐垫层固定在下方，角色底图单独做位移/挤压拉伸
                _v3TypeBase.RenderTransformOrigin = new Point(0.5, 0.93);
                double luoK = MaidV3CanvasScale;
                _luoGround = new Image
                {
                    Width = 1200 * luoK,
                    Height = 1168 * luoK,
                    Margin = new Thickness(0, MaidV3OffsetY, 0, 0),
                    Source = LoadMaidArt(_luoHuman ? "luo_human_ground_hop.png" : "luo_cat_ground_hop.png"),
                    IsHitTestVisible = false,
                    Visibility = Visibility.Collapsed,
                    Opacity = 0
                };
                RenderOptions.SetBitmapScalingMode(_luoGround, BitmapScalingMode.HighQuality);
                _luoGroundScale = new ScaleTransform(1, 1);
                _luoGround.RenderTransformOrigin = new Point(0.5, 0.96);
                _luoGround.RenderTransform = _luoGroundScale;
                int luoGroundIdx = _maidV3Rig.Children.IndexOf(_v3TypeBase);
                if (luoGroundIdx >= 0) _maidV3Rig.Children.Insert(luoGroundIdx, _luoGround);
                else _maidV3Rig.Children.Add(_luoGround);
                // 真动画视频帧层：置于所有图层最上方，逐帧替换，避免整图晃动和拼接感。
                _luoVideoPrevImg = new Image
                {
                    Width = 1200 * luoK,
                    Height = 1168 * luoK,
                    Margin = new Thickness(0, MaidV3OffsetY, 0, 0),
                    Stretch = Stretch.Fill,
                    IsHitTestVisible = false,
                    Visibility = Visibility.Collapsed,
                    Opacity = 0
                };
                RenderOptions.SetBitmapScalingMode(_luoVideoPrevImg, BitmapScalingMode.HighQuality);
                _maidV3Rig.Children.Add(_luoVideoPrevImg);
                _luoVideoImg = new Image
                {
                    Width = 1200 * luoK,
                    Height = 1168 * luoK,
                    Margin = new Thickness(0, MaidV3OffsetY, 0, 0),
                    Stretch = Stretch.Fill,
                    IsHitTestVisible = false,
                    Visibility = Visibility.Collapsed
                };
                RenderOptions.SetBitmapScalingMode(_luoVideoImg, BitmapScalingMode.HighQuality);
                _maidV3Rig.Children.Add(_luoVideoImg);
            }
            if (!qiyu)
            {
                // 所有头部差分帧预解码，切换时不现场读图，避免首帧卡顿和白闪。
                string[] headExpressions = { "", "_blink", "_sleep", "_happy" };
                foreach (string expression in headExpressions)
                {
                    GetMaidV3HeadSource("maidv3_head" + expression + ".png");
                    GetMaidV3HeadSource("maidv3_head" + expression + "_ear_l.png");
                    GetMaidV3HeadSource("maidv3_head" + expression + "_ear_r.png");
                }
                _v3HeadTargetKey = "maidv3_head.png";
                _v3HeadFadeStart = -10;
                _v3Head = AddMaidV3Dynamic("maidv3_head.png", 1575, 1497, 790, 1420, 600, 575, 0.262, false,
                    out _v3HeadRot, out _v3HeadMove, out headScale);
                _v3HeadFade = AddMaidV3Dynamic("maidv3_head.png", 1575, 1497, 790, 1420, 600, 575, 0.262, false,
                    out unusedRot, out unusedMove, out unusedScale);
                if (_v3Head != null)
                {
                    _v3Head.Opacity = 1;
                    _v3Head.Visibility = Visibility.Visible;
                }
                if (_v3HeadFade != null)
                {
                    _v3HeadFade.Opacity = 0;
                    _v3HeadFade.Visibility = Visibility.Visible;
                    if (_v3Head != null) _v3HeadFade.RenderTransform = _v3Head.RenderTransform;
                }
            }

            if (!qiyu)
            {
                // 全新猫向键盘：空格键靠近小猫，只等比缩放，不做旋转、翻转或透视拉伸。
                _v3Keyboard = AddMaidV3Rect("maidv3_keyboard_cat.png", 230, 810, 640, 297.81333333333333);
                // 静置鼠标与握鼠层使用完全相同的基准位置、尺寸和素材。
                _v3DeskMouse = AddMaidV3Rect("maidv3_mouse_cat.png", 185, 768, 88, 88);
                if (_v3DeskMouse != null)
                {
                    _v3DeskMouseMove = new TranslateTransform();
                    _v3DeskMouse.RenderTransform = _v3DeskMouseMove;
                }
            }
            else
            {
                // 祁煜动作素材预解码，按键切换动作帧时不卡顿。
                GetMaidV3HeadSource("qiyu_frame_idle.png");
                GetMaidV3HeadSource("qiyu_body_base.png");
                GetMaidV3HeadSource("qiyu_head_base.png");
                if (_skin == "miku")
                {
                    GetMaidV3HeadSource("qiyu_tail_l.png");
                    GetMaidV3HeadSource("qiyu_tail_r.png");
                }
                GetMaidV3HeadSource("qiyu_frame_mouse.png");
                GetMaidV3HeadSource("qiyu_happy_head.png");
                GetMaidV3HeadSource("qiyu_frame_sleep.png");
                GetMaidV3HeadSource("qiyu_blink_eyes.png");
                GetMaidV3HeadSource("qiyu_hand_l_down.png");
                GetMaidV3HeadSource("qiyu_hand_l_up.png");
                GetMaidV3HeadSource("qiyu_hand_r_down.png");
                GetMaidV3HeadSource("qiyu_hand_r_up.png");
                foreach (string f in new string[] { "idle", "mouse", "sleep" })
                    GetMaidV3HeadSource("qiyu_breath_" + f + ".png");
                if (luo)
                {
                    foreach (string f in (_luoHuman ? new string[] { "scratch", "stand", "yawn" } : new string[] { "scratch", "stand", "toy" }))
                    {
                        GetMaidV3HeadSource("qiyu_frame_" + f + ".png");
                        GetMaidV3HeadSource("qiyu_breath_" + f + ".png");
                    }
                    foreach (string f in new string[] { "hop_stand", "hop_stand2", "hop_crouch", "hop_air" })
                        GetMaidV3HeadSource("qiyu_frame_" + f + ".png");
                    GetMaidV3HeadSource(_luoHuman ? "luo_human_ground_hop.png" : "luo_cat_ground_hop.png");
                }
                foreach (string d in new string[] { "c", "l", "r", "u", "d" })
                    GetMaidV3HeadSource("qiyu_eyes_" + d + ".png");
                for (int mi = 0; mi < 13; mi++)
                {
                    GetMaidV3HeadSource(string.Format("qiyu_mouse_hand_{0:00}_n.png", mi));
                    GetMaidV3HeadSource(string.Format("qiyu_mouse_hand_{0:00}_p.png", mi));
                }
                _v3QiyuFrameKey = "qiyu_frame_idle.png";
                _v3QiyuMousePhase = 0;
                _v3QiyuMouseB = false;
                _v3QiyuMouseAngle = 0;
                _v3QiyuMouseHandKey = "";
                _v3QiyuHeadAngle = _v3QiyuHeadX = _v3QiyuHeadY = 0;
                _v3QiyuTailL = _v3QiyuTailR = null;
                _v3QiyuTailLRot = _v3QiyuTailRRot = null;
                _v3QiyuTailLSkew = _v3QiyuTailRSkew = null;
                _v3QiyuTailLA = _v3QiyuTailLV = _v3QiyuTailRA = _v3QiyuTailRV = 0;
                _v3QiyuEyeFrom = _v3QiyuEyeTo = _v3QiyuEyePose = "c";
                _v3QiyuEyeBlend = 1.0;
                _v3QiyuEyeShownFrom = _v3QiyuEyeShownTo = "";
                _v3QiyuShyUntil = 0;
                _v3QiyuNextShy = _now + 6.5 + _rnd.NextDouble() * 5.0;
                _v3QiyuPrevOffX = _mOffX;
                _v3QiyuPrevOffY = _mOffY;
                _v3QiyuFadeKey = "";
                _v3QiyuGazeShown = "";
                // 祁煜头部连续动画：头部层、眼层、眨眼层、开心头层共用同一组绕颈部枢轴的旋转/平移。
                _v3QiyuHeadRot = new RotateTransform(0);
                _v3QiyuHeadMove = new TranslateTransform(0, 0);
                Point qiyuHeadOrigin = _skin == "miku"
                    ? new Point(590.0 / 1200.0, 490.0 / 1168.0)
                    : new Point(600.0 / 1200.0, 548.0 / 1168.0);
                var qiyuHeadPose = new TransformGroup();
                qiyuHeadPose.Children.Add(_v3QiyuHeadRot);
                qiyuHeadPose.Children.Add(_v3QiyuHeadMove);
                if (_skin == "miku")
                {
                    // 双马尾摆动层放在头部层之前（身体之上、头之下），柔边贴片内是完整马尾，
                    // WPF 只做整体旋转+剪切弯曲，不需要换帧，所以任何缩放下都连续顺滑。
                    _v3QiyuTailL = AddMaidV3Rect("qiyu_tail_l.png", 0, 0, 1200, 1168);
                    if (_v3QiyuTailL != null)
                    {
                        _v3QiyuTailLRot = new RotateTransform(0);
                        _v3QiyuTailLSkew = new SkewTransform(0, 0);
                        var tgL = new TransformGroup();
                        tgL.Children.Add(_v3QiyuTailLRot);
                        tgL.Children.Add(_v3QiyuTailLSkew);
                        _v3QiyuTailL.RenderTransformOrigin = new Point(355.0 / 1200.0, 265.0 / 1168.0);
                        _v3QiyuTailL.RenderTransform = tgL;
                        _v3QiyuTailL.IsHitTestVisible = false;
                        _v3QiyuTailL.Visibility = Visibility.Collapsed;
                    }
                    _v3QiyuTailR = AddMaidV3Rect("qiyu_tail_r.png", 0, 0, 1200, 1168);
                    if (_v3QiyuTailR != null)
                    {
                        _v3QiyuTailRRot = new RotateTransform(0);
                        _v3QiyuTailRSkew = new SkewTransform(0, 0);
                        var tgR = new TransformGroup();
                        tgR.Children.Add(_v3QiyuTailRRot);
                        tgR.Children.Add(_v3QiyuTailRSkew);
                        _v3QiyuTailR.RenderTransformOrigin = new Point(790.0 / 1200.0, 225.0 / 1168.0);
                        _v3QiyuTailR.RenderTransform = tgR;
                        _v3QiyuTailR.IsHitTestVisible = false;
                        _v3QiyuTailR.Visibility = Visibility.Collapsed;
                    }
                }
                _v3QiyuHead = AddMaidV3Rect("qiyu_head_base.png", 0, 0, 1200, 1168);
                if (_v3QiyuHead != null)
                {
                    _v3QiyuHead.RenderTransformOrigin = qiyuHeadOrigin;
                    _v3QiyuHead.RenderTransform = qiyuHeadPose;
                    _v3QiyuHead.IsHitTestVisible = false;
                    _v3QiyuHead.Visibility = Visibility.Visible;
                }
                BitmapImage qiyuBodyBmp = GetMaidV3HeadSource("qiyu_body_base.png");
                if (qiyuBodyBmp != null && _v3TypeBase != null) _v3TypeBase.Source = qiyuBodyBmp;
                // 局部动画叠加层：新动作过渡淡入层、上半身呼吸层、眼神追踪层。
                _v3QiyuFade = AddMaidV3Rect("qiyu_frame_idle.png", 0, 0, 1200, 1168);
                if (_v3QiyuFade != null)
                {
                    _v3QiyuFade.Opacity = 0;
                    _v3QiyuFade.IsHitTestVisible = false;
                    _v3QiyuFade.Visibility = Visibility.Visible;
                }
                _v3QiyuBreath = AddMaidV3Rect("qiyu_breath_idle.png", 0, 0, 1200, 1168);
                if (_v3QiyuBreath != null)
                {
                    _v3QiyuBreath.Opacity = 0;
                    _v3QiyuBreath.IsHitTestVisible = false;
                    _v3QiyuBreath.Visibility = Visibility.Visible;
                }
                // 眼神追踪重做：使用五张自然方向眼帧（中心/左/右/上/下）的眼周羽化补丁，
                // 方向切换时 0.11s 短交叉淡入；保留原画笔触与眼睑形变，不再平移贴片虹膜。
                double exK = MaidV3CanvasScale;
                double ex0, ey0, ew, eh;
                if (luo)
                {
                    if (_luoHuman) { ex0 = 450; ey0 = 450; ew = 280; eh = 130; }
                    else { ex0 = 318; ey0 = 398; ew = 448; eh = 242; }
                }
                else
                {
                    ex0 = (_skin == "miku" ? 430 : 448) * 1.0;
                    ey0 = (_skin == "miku" ? 310 : 384) * 1.0;
                    ew = (_skin == "miku" ? 280 : 344) * 1.0;
                    eh = (_skin == "miku" ? 145 : 128) * 1.0;
                }
                ex0 *= exK; ey0 *= exK; ew *= exK; eh *= exK;
                var eyeHost = new Canvas
                {
                    Width = 1200 * exK,
                    Height = 1168 * exK,
                    Margin = new Thickness(0, MaidV3OffsetY, 0, 0),
                    IsHitTestVisible = false,
                    RenderTransformOrigin = qiyuHeadOrigin,
                    RenderTransform = qiyuHeadPose,
                    Opacity = 1
                };
                BitmapImage eyeCenterBmp = GetMaidV3HeadSource("qiyu_eyes_c.png");
                _v3QiyuEyesA = new Image
                {
                    Width = ew,
                    Height = eh,
                    Margin = new Thickness(ex0, ey0, 0, 0),
                    Source = eyeCenterBmp,
                    Opacity = 0,
                    IsHitTestVisible = false,
                    Visibility = Visibility.Visible
                };
                _v3QiyuEyesB = new Image
                {
                    Width = ew,
                    Height = eh,
                    Margin = new Thickness(ex0, ey0, 0, 0),
                    Source = eyeCenterBmp,
                    Opacity = 1,
                    IsHitTestVisible = false,
                    Visibility = Visibility.Visible
                };
                RenderOptions.SetBitmapScalingMode(_v3QiyuEyesA, BitmapScalingMode.HighQuality);
                RenderOptions.SetBitmapScalingMode(_v3QiyuEyesB, BitmapScalingMode.HighQuality);
                eyeHost.Children.Add(_v3QiyuEyesA);
                eyeHost.Children.Add(_v3QiyuEyesB);
                _maidV3Rig.Children.Add(eyeHost);
                _v3QiyuEyesHost = eyeHost;
                _v3QiyuEyes = _v3QiyuEyesB;
                _v3QiyuGazeShown = "qiyu_eyes_c.png";
                _v3QiyuEyeShownFrom = _v3QiyuEyeShownTo = "c";
                _v3QiyuGazeX = _v3QiyuGazeY = 0;
                _v3QiyuCursorX = _v3QiyuCursorY = 0;
                // 眨眼局部层：只有眼睛区域换成闭眼，底图身体和头部保持像素不变。
                _v3QiyuBlink = AddMaidV3Rect("qiyu_blink_eyes.png", 0, 0, 1200, 1168);
                if (_v3QiyuBlink != null)
                {
                    _v3QiyuBlink.Opacity = 0;
                    _v3QiyuBlink.IsHitTestVisible = false;
                    _v3QiyuBlink.Visibility = Visibility.Collapsed;
                    _v3QiyuBlink.RenderTransformOrigin = qiyuHeadOrigin;
                    _v3QiyuBlink.RenderTransform = qiyuHeadPose;
                }
                _v3QiyuBlinkAlpha = 0;
                // 开心/害羞：仅叠一层头部表情，握鼠/打字/键盘手势由底图保持，动作时手臂不会跳回键盘。
                _v3QiyuHappyHead = AddMaidV3Rect("qiyu_happy_head.png", 0, 0, 1200, 1168);
                if (_v3QiyuHappyHead != null)
                {
                    _v3QiyuHappyHead.Opacity = 0;
                    _v3QiyuHappyHead.IsHitTestVisible = false;
                    _v3QiyuHappyHead.Visibility = Visibility.Collapsed;
                    _v3QiyuHappyHead.RenderTransformOrigin = qiyuHeadOrigin;
                    _v3QiyuHappyHead.RenderTransform = qiyuHeadPose;
                }
                _v3QiyuHappyAlpha = 0;
                // 初音未来：听音乐时叠加耳机声波与漂浮音符（18 帧循环，覆盖头部上半区域）。
                if (_skin == "miku")
                {
                    _v3QiyuMusicFx = AddMaidV3Rect("qiyu_music_fx_00.png", 250, 70, 750, 450);
                    if (_v3QiyuMusicFx != null)
                    {
                        _v3QiyuMusicFx.Opacity = 0;
                        _v3QiyuMusicFx.IsHitTestVisible = false;
                        _v3QiyuMusicFx.Visibility = Visibility.Collapsed;
                        _v3MusicFxFrameIndex = -1;
                    }
                    _v3MusicFxFrames = null;
                    _v3MusicBlend = 0;
                    _v3MusicClock = 0;
                }
                // 握鼠手部平滑动画层：稳定 mouse 整帧之上只覆盖手/鼠标局部，随光标速度平滑绕腕小幅旋转，点击时轻压。
                if (luo)
                    _v3QiyuMouseHand = _luoHuman
                        ? AddMaidV3Rect("qiyu_mouse_hand_06_n.png", 295, 745, 215, 165)
                        : AddMaidV3Rect("qiyu_mouse_hand_06_n.png", 160, 760, 300, 235);
                else
                    _v3QiyuMouseHand = _skin == "miku"
                        ? AddMaidV3Rect("qiyu_mouse_hand_06_n.png", 210, 540, 340, 220)
                        : AddMaidV3Rect("qiyu_mouse_hand_06_n.png", 175, 645, 370, 280);
                if (_v3QiyuMouseHand != null)
                {
                    _v3QiyuMouseHand.IsHitTestVisible = false;
                    _v3QiyuMouseHand.Visibility = Visibility.Collapsed;
                    _v3QiyuMouseHandKey = "";
                }
                // 打字手部局部层：底图始终是待机帧，只有袖口/手掌局部随左右手按键切换，身体和头部完全不换帧。
                _v3QiyuHandL = AddMaidV3Rect("qiyu_hand_l_up.png", 0, 0, 1200, 1168);
                if (_v3QiyuHandL != null)
                {
                    _v3QiyuHandL.Opacity = 0;
                    _v3QiyuHandL.IsHitTestVisible = false;
                    _v3QiyuHandL.Visibility = Visibility.Collapsed;
                    _v3QiyuHandLKey = "qiyu_hand_l_up.png";
                }
                _v3QiyuHandR = AddMaidV3Rect("qiyu_hand_r_up.png", 0, 0, 1200, 1168);
                if (_v3QiyuHandR != null)
                {
                    _v3QiyuHandR.Opacity = 0;
                    _v3QiyuHandR.IsHitTestVisible = false;
                    _v3QiyuHandR.Visibility = Visibility.Collapsed;
                    _v3QiyuHandRKey = "qiyu_hand_r_up.png";
                }
                _v3QiyuHandAlpha = 0;
                _v3QiyuEyesAlpha = 1;
            }

            _maidV3Fx = new Canvas { IsHitTestVisible = false };
            _maidV3Rig.Children.Add(_maidV3Fx);

            // 仅 仆姆 使用此前的备用手臂层；祁煜从完整单肩层取图，不需要这些旧层。
            if (!qiyu)
            {
                _v3ArmL = AddMaidV3Dynamic("maidv3_arm_l.png", 1347, 1750, 480, 330, 500, 632, 0.293, false,
                    out _v3ArmLRot, out _v3ArmLMove, out armLScale);
                _v3ArmR = AddMaidV3Dynamic("maidv3_arm_l.png", 1347, 1750, 480, 330, 700, 632, 0.293, true,
                    out _v3ArmRRot, out _v3ArmRMove, out armRScale);
                if (_v3ArmLRot != null) _v3ArmLRot.Angle = 10.5;
                if (_v3ArmRRot != null) _v3ArmRRot.Angle = -9.5;
                // 隐藏的旧握鼠姿势层使用独立变换，不能覆盖 _v3BodyMouse（握鼠层）的 _v3ArmMouseRot/_v3ArmMouseMove，
                // 否则鼠标跟随只会驱动不可见的层，画面上握鼠手和鼠标纹丝不动。
                RotateTransform mousePoseRot;
                TranslateTransform mousePoseMove;
                ScaleTransform mousePoseScale;
                _v3ArmMouse = AddMaidV3Dynamic("maidv3_mouse_pose.png", 1659, 1422, 1255, 260, 398, 650, 0.20, false,
                    out mousePoseRot, out mousePoseMove, out mousePoseScale);
                if (mousePoseRot != null) mousePoseRot.Angle = -12;
                if (_v3ArmMouse != null)
                {
                    _v3ArmMouse.Opacity = 0;
                    _v3ArmMouse.Visibility = Visibility.Collapsed;
                }
                _v3ArmStable = AddMaidV3Rect("maidv3_mouse_stable_arm.png", 542.0, 554.0, 236.0, 471.0);
                if (_v3ArmStable != null)
                {
                    _v3ArmStable.Opacity = 0;
                    _v3ArmStable.Visibility = Visibility.Collapsed;
                    _v3ArmStableMove = new TranslateTransform();
                    _v3ArmStable.RenderTransform = _v3ArmStableMove;
                }
            }
            if (!qiyu)
            {
                _v3TypeArmL = AddMaidV3Rect("maidv3_type_arm_l.png", 328.0, 570.0, 265.0, 421.0);
                _v3TypeArmR = AddMaidV3Rect("maidv3_type_arm_r.png", 546.0, 558.0, 228.0, 463.0);
            }
            if (_v3TypeArmL != null)
            {
                _v3TypeArmL.Opacity = 0;
                _v3TypeArmL.Visibility = Visibility.Collapsed;
                _v3TypeArmLMove = new TranslateTransform();
                _v3TypeArmLRot = new RotateTransform(0);
                // 肩点锚定矩阵：肩部位置固定，指尖按逐键目标微伸缩，不再整条手臂平移脱离身体。
                _v3TypeArmL.RenderTransformOrigin = new Point(0, 0);
                _v3TypeArmL.RenderTransform = new MatrixTransform();
            }
            if (_v3TypeArmR != null)
            {
                _v3TypeArmR.Opacity = 0;
                _v3TypeArmR.Visibility = Visibility.Collapsed;
                _v3TypeArmRMove = new TranslateTransform();
                _v3TypeArmRRot = new RotateTransform(0);
                _v3TypeArmR.RenderTransformOrigin = new Point(0, 0);
                _v3TypeArmR.RenderTransform = new MatrixTransform();
            }

            _v3PadL = AddMaidV3MouseFxShape(new Point(206.5, 796.4), 4.8, 2.7,
                Color.FromArgb(34, 224, 126, 42), Color.FromArgb(235, 255, 226, 150));
            _v3PadR = AddMaidV3MouseFxShape(new Point(230.5, 787.8), 4.8, 2.7,
                Color.FromArgb(30, 86, 158, 214), Color.FromArgb(235, 214, 239, 255));
            _v3WheelHint = AddMaidV3MouseFxShape(new Point(215, 788.2), 2.1, 4.2,
                Color.FromArgb(42, 75, 220, 230), Color.FromArgb(240, 190, 255, 255));
            if (_v3WheelHint != null)
            {
                _v3WheelMove = new TranslateTransform();
                _v3WheelHint.RenderTransform = new TransformGroup
                {
                    Children = new TransformCollection { new RotateTransform(-15), _v3WheelMove }
                };
            }
            // 新动作层置于旧动作层之上；过渡时旧层保持不透明，新层淡入，避免透明底闪薄。
            if (_v3ArmStable != null)
            {
                _maidV3Rig.Children.Remove(_v3ArmStable);
                _maidV3Rig.Children.Add(_v3ArmStable);
            }
            if (_v3BodyMouse != null)
            {
                _maidV3Rig.Children.Remove(_v3BodyMouse);
                _maidV3Rig.Children.Add(_v3BodyMouse);
            }
            // 光效最后绘制，键帽被手指遮住时仍能看到沿键帽边缘漏出的光。
            _maidV3Rig.Children.Remove(_maidV3Fx);
            _maidV3Rig.Children.Add(_maidV3Fx);
            _maidV3Fx.Visibility = qiyu ? Visibility.Collapsed : Visibility.Visible;
            if (qiyu)
            {
                // 祁煜的睡梦 Zzz / 梦泡单独成层，避免启用仆姆的键帽光效层。
                _v3QiyuSleepLayer = new Canvas { IsHitTestVisible = false };
                _maidV3Rig.Children.Add(_v3QiyuSleepLayer);
                BuildQiyuSleepFx();
            }
            if (_bubbleLayer != null) _bubbleLayer.Visibility = qiyu ? Visibility.Collapsed : Visibility.Visible;
            if (_zzzLayer != null) _zzzLayer.Visibility = qiyu ? Visibility.Collapsed : Visibility.Visible;
            _v3BuiltSkin = qiyu ? _skin : "maidv3";
        }

        private Ellipse AddMaidV3MouseFxShape(Point designCenter, double w, double h, Color fill, Color stroke)
        {
            if (_maidV3Fx == null) return null;
            Point p = MaidV3CanvasToRoot(designCenter);
            var shape = new Ellipse
            {
                Width = w,
                Height = h,
                Fill = new SolidColorBrush(fill),
                Stroke = new SolidColorBrush(stroke),
                StrokeThickness = 0.7,
                Opacity = 0,
                IsHitTestVisible = false,
                Margin = new Thickness(p.X - w / 2.0, p.Y - h / 2.0, 0, 0),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(1, 1),
                Effect = new DropShadowEffect
                {
                    Color = Color.FromArgb(stroke.A, stroke.R, stroke.G, stroke.B),
                    BlurRadius = 2.8,
                    ShadowDepth = 0,
                    Opacity = 0.85
                }
            };
            _maidV3Fx.Children.Add(shape);
            return shape;
        }

        private static Point MaidV3CanvasToRoot(Point p)
        {
            return new Point(p.X * MaidV3CanvasScale, MaidV3OffsetY + p.Y * MaidV3CanvasScale);
        }

        private static Point MaidV3RearDesignPoint(double sourceX, double sourceY)
        {
            // 新猫向键盘只等比缩放；源坐标与光效共用 2250x1047 的裁切画布。
            double designX = 230 + sourceX * (640.0 / 2250.0);
            double designY = 810 + sourceY * (297.81333333333333 / 1047.0);
            return new Point(designX, designY);
        }

        private static Point MaidV3RearKeyPoint(double sourceX, double sourceY)
        {
            return MaidV3CanvasToRoot(MaidV3RearDesignPoint(sourceX, sourceY));
        }

        private static double MaidV3RearKeyWidth(double sourceX, double sourceY, double sourceWidth)
        {
            return sourceWidth * (640.0 / 2250.0) * MaidV3CanvasScale * 0.82;
        }

        // maidv3 键位锚点：按 2250x1047 新键盘实测键帽顶面逐点复核（90_preview/checks/key_anchors.json）。
        // 旧锚点落在键帽前缘/键缝上，已整体重测；修改前先看 checks/anchors_new_source.png。
        private static readonly Dictionary<char, Point> MaidV3Letters = new Dictionary<char, Point>
        {
            { 'Q', new Point(447, 329) }, { 'W', new Point(570, 359) }, { 'E', new Point(704, 371) },
            { 'R', new Point(828, 399) }, { 'T', new Point(963, 410) }, { 'Y', new Point(1083, 454) },
            { 'U', new Point(1210, 485) }, { 'I', new Point(1346, 506) }, { 'O', new Point(1483, 524) },
            { 'P', new Point(1611, 564) }, { 'A', new Point(593, 430) }, { 'S', new Point(715, 464) },
            { 'D', new Point(844, 493) }, { 'F', new Point(978, 513) }, { 'G', new Point(1103, 551) },
            { 'H', new Point(1243, 569) }, { 'J', new Point(1384, 585) }, { 'K', new Point(1513, 632) },
            { 'L', new Point(1659, 654) }, { 'Z', new Point(427, 502) }, { 'X', new Point(546, 533) },
            { 'C', new Point(661, 572) }, { 'V', new Point(793, 598) }, { 'B', new Point(922, 619) },
            { 'N', new Point(1048, 654) }, { 'M', new Point(1183, 681) }
        };

        // 数字/功能/修饰/标点/小键盘：键位 -> 源图坐标与长键宽度。
        private static readonly Dictionary<uint, Point> MaidV3Keys = new Dictionary<uint, Point>
        {
            { 0x31, new Point(500, 235) }, { 0x32, new Point(724, 264) }, { 0x33, new Point(846, 293) },
            { 0x34, new Point(972, 315) }, { 0x35, new Point(1090, 357) }, { 0x36, new Point(1215, 386) },
            { 0x37, new Point(1347, 410) }, { 0x38, new Point(1480, 437) }, { 0x39, new Point(1614, 464) },
            { 0x30, new Point(1748, 490) },
            { 0x09, new Point(320, 301) }, { 0x14, new Point(350, 400) }, { 0xA0, new Point(308, 480) },
            { 0x10, new Point(308, 480) }, { 0xA1, new Point(1739, 764) }, { 0xA2, new Point(766, 116) },
            { 0x11, new Point(766, 116) }, { 0xA3, new Point(1825, 824) }, { 0xA4, new Point(896, 143) },
            { 0x12, new Point(896, 143) }, { 0xA5, new Point(1694, 286) }, { 0x5B, new Point(704, 178) },
            { 0x5C, new Point(1821, 313) }, { 0x5D, new Point(1821, 313) }, { 0x1B, new Point(150, 465) },
            { 0x25, new Point(437, 35) }, { 0x26, new Point(539, 56) }, { 0x27, new Point(643, 78) },
            { 0x28, new Point(494, 128) }, { 0xBD, new Point(1694, 286) }, { 0xBB, new Point(1821, 313) },
            { 0xDB, new Point(1750, 591) }, { 0xDD, new Point(1960, 336) }, { 0xDC, new Point(2020, 361) },
            { 0xBA, new Point(1723, 687) }, { 0xDE, new Point(1805, 696) }, { 0xBC, new Point(1325, 691) },
            { 0xBE, new Point(1453, 731) }, { 0xBF, new Point(1588, 765) }, { 0xC0, new Point(329, 209) },
            { 0x70, new Point(831, 191) }, { 0x71, new Point(954, 214) }, { 0x72, new Point(1078, 240) },
            { 0x73, new Point(1200, 269) }, { 0x74, new Point(1322, 308) }, { 0x75, new Point(1455, 332) },
            { 0x76, new Point(1587, 359) }, { 0x77, new Point(1721, 387) }, { 0x78, new Point(1900, 400) },
            { 0x79, new Point(2078, 455) }, { 0x7A, new Point(1858, 413) }, { 0x7B, new Point(2120, 367) },
            { 0x2D, new Point(1659, 654) }, { 0x2E, new Point(1805, 696) }, { 0x24, new Point(1611, 564) },
            { 0x23, new Point(1750, 591) }, { 0x21, new Point(1936, 531) }, { 0x22, new Point(1962, 726) },
            { 0x2C, new Point(1748, 490) }, { 0x91, new Point(1813, 507) }, { 0x13, new Point(1936, 531) },
            { 0x60, new Point(1739, 764) }, { 0x61, new Point(1748, 490) }, { 0x62, new Point(1813, 507) },
            { 0x63, new Point(1936, 531) }, { 0x64, new Point(1721, 387) }, { 0x65, new Point(1821, 313) },
            { 0x66, new Point(1937, 392) }, { 0x67, new Point(1694, 286) }, { 0x68, new Point(1821, 313) },
            { 0x69, new Point(1960, 336) }, { 0x6E, new Point(1962, 726) }, { 0x6F, new Point(2020, 361) },
            { 0x6A, new Point(2078, 455) }, { 0x6D, new Point(2036, 548) }, { 0x6B, new Point(1936, 531) },
            { 0x90, new Point(1659, 654) }, { 0x0C, new Point(1821, 313) }
        };
        private static readonly Dictionary<uint, int> MaidV3KeyWidths = new Dictionary<uint, int>
        {
            { 0x09, 180 }, { 0x14, 220 }, { 0xA0, 180 }, { 0x10, 180 }, { 0xA1, 200 },
            { 0xA2, 150 }, { 0x11, 150 }, { 0xA3, 220 }, { 0x1B, 140 }, { 0x6B, 250 }
        };

        private static bool TryMaidV3LetterTarget(uint vk, out Point root, out bool leftHand)
        {
            root = new Point();
            leftHand = false;
            if (vk < 0x41 || vk > 0x5A) return false;
            char ch = (char)vk;
            Point p;
            if (!MaidV3Letters.TryGetValue(ch, out p)) return false;
            root = MaidV3RearKeyPoint(p.X, p.Y);
            // 透视对齐后 QWERT/ASDFG/ZXCVB 位于画面左侧，由小猫右手（左侧手臂层）敲击。
            leftHand = "QWERTASDFGZXCVB".IndexOf(ch) >= 0;
            return true;
        }

        private static bool TryMaidV3SpecialTarget(uint vk, out Point root, out double w, out double h)
        {
            double sx, sy, sw;
            if (vk == 0x20) { sx = 1250; sy = 185; sw = 600; }
            else if (vk == 0x0D) { sx = 1962; sy = 726; sw = 200; }
            else if (vk == 0x08) { sx = 1930; sy = 520; sw = 200; }
            else { root = new Point(); w = h = 0; return false; }
            root = MaidV3RearKeyPoint(sx, sy);
            w = MaidV3RearKeyWidth(sx, sy, sw);
            h = 8.2;
            return true;
        }

        private static bool TryMaidV3ExtraTarget(uint vk, out Point root, out double w, out double h)
        {
            Point p;
            if (!MaidV3Keys.TryGetValue(vk, out p)) { root = new Point(); w = h = 0; return false; }
            int sw;
            if (!MaidV3KeyWidths.TryGetValue(vk, out sw)) sw = 120;
            root = MaidV3RearKeyPoint(p.X, p.Y);
            w = MaidV3RearKeyWidth(p.X, p.Y, sw);
            h = 8.2;
            return true;
        }

        // 逐键跟手：指尖静置点来自清理后素材的实测（设计坐标），位移按比例并钳制，
        // 手会朝真实按下的键挪动，同时保留原有按键脉冲；不改变手臂矩形与大小。
        private const double MaidV3RestLX = 390.5, MaidV3RestLY = 945.0;
        private const double MaidV3RestRX = 632.1, MaidV3RestRY = 976.0;
        private const double MaidV3FollowGainX = 0.50, MaidV3FollowGainY = 0.45;
        private const double MaidV3FollowMaxX = 34.0, MaidV3FollowUpY = 26.0, MaidV3FollowDownY = 18.0;

        private void SetMaidV3KeyFollow(bool left, Point rootTarget)
        {
            double designX = rootTarget.X / MaidV3CanvasScale;
            double designY = (rootTarget.Y - MaidV3OffsetY) / MaidV3CanvasScale;
            double rx, ry;
            if (_skin == "miku") { rx = left ? 420.0 : 594.0; ry = left ? 665.0 : 694.0; }
            else if (_v3Qiyu) { rx = left ? 505.0 : 650.0; ry = 915.0; }
            else { rx = left ? MaidV3RestLX : MaidV3RestRX; ry = left ? MaidV3RestLY : MaidV3RestRY; }
            double dx = Math.Max(-MaidV3FollowMaxX, Math.Min(MaidV3FollowMaxX, (designX - rx) * MaidV3FollowGainX));
            double dy = Math.Max(-MaidV3FollowUpY, Math.Min(MaidV3FollowDownY, (designY - ry) * MaidV3FollowGainY));
            if (left)
            {
                _v3FollowTX = dx; _v3FollowTY = dy;
                _v3FollowHoldL = _now + 0.30;
            }
            else
            {
                _v3FollowTRX = dx; _v3FollowTRY = dy;
                _v3FollowHoldR = _now + 0.30;
            }
        }

        // 手臂肩点锚定：MatrixTransform 同时完成绕肩旋转与沿肩→目标点方向的微伸缩，
        // 数学上保证肩部 S 点恒定不动，目标点（指尖或握鼠手）到达 rest + 旋转位移 + 跟手位移，
        // 因此无论打字还是跟随鼠标，都看不到手臂脱离身体。
        private static void ApplyMaidV3AnchoredArm(Image img, double sx, double sy, double fx, double fy,
            double dx, double dy, double angleDeg)
        {
            double vx = fx - sx;
            double vy = fy - sy;
            double c = vx * vx + vy * vy;
            double rad = angleDeg * Math.PI / 180.0;
            double cs = Math.Cos(rad);
            double sn = Math.Sin(rad);
            double m11 = cs + dx * vx / c;
            double m12 = sn + dy * vx / c;
            double m21 = -sn + dx * vy / c;
            double m22 = cs + dy * vy / c;
            double ox = sx - (m11 * sx + m21 * sy);
            double oy = sy - (m12 * sx + m22 * sy);
            MatrixTransform mt = img.RenderTransform as MatrixTransform;
            if (mt == null)
            {
                mt = new MatrixTransform();
                img.RenderTransform = mt;
            }
            mt.Matrix = new Matrix(m11, m12, m21, m22, ox, oy);
        }

        private void ApplyMaidV3TypeArmAnchor(Image img, TranslateTransform moveState, RotateTransform rotState, bool left)
        {
            if (img == null || moveState == null || rotState == null) return;
            double k = MaidV3CanvasScale;
            double sx, sy, fx, fy;
            if (_v3Qiyu)
            {
                // 祁煜：新坐姿源图的手臂自然弯曲，袖口/手作为前层压在键盘上；
                // 锚点放在键盘上缘的袖口处，敲键时手围绕袖口微动，上方手臂仍留在底图中保持连贯。
                sx = (left ? 430.0 : 705.0) * k;
                sy = (left ? 835.0 : 865.0) * k;
                fx = (left ? 505.0 : 650.0) * k;
                fy = 915.0 * k;
            }
            else
            {
                double w = (left ? 265.0 : 228.0) * k;
                double h = (left ? 421.0 : 463.0) * k;
                sx = (left ? 0.69 : 0.74) * w;
                sy = (left ? 0.15 : 0.20) * h;
                fx = (left ? (390.5 - 328.0) : (632.1 - 546.0)) * k;
                fy = (left ? (945.0 - 570.0) : (976.0 - 558.0)) * k;
            }
            ApplyMaidV3AnchoredArm(img, sx, sy, fx, fy, moveState.X, moveState.Y, rotState.Angle);
        }

        // 握鼠层（maidv3_mouse_arm_cat.png）：源图 2252x1361，缩放 0.306，画布比例 0.35。
        // 肩点为原旋转轴 (931,389)；握鼠手/鼠标基准点为共享鼠标矩形中心设计坐标 (229,812)，
        // 这样握鼠手与鼠标、左右键光圈、滚轮提示共享同一跟随位移，同时肩部固定不脱身。
        private void ApplyMaidV3MouseArmAnchor(Image img, TranslateTransform moveState, RotateTransform rotState)
        {
            if (img == null || moveState == null || rotState == null) return;
            double k = MaidV3CanvasScale;
            double sx, sy, fx, fy;
            if (_v3Qiyu)
            {
                // 祁煜握鼠层素材实际 1100x665，按声明画布 2252x1361 等比拉伸显示。
                // 合成时已把鼠标中心对齐到共享鼠标 (229,812)，并按新坐姿重新对齐肩部锚点 (406,214)px。
                double pxToDip = (2252.0 * 0.306 * k) / 1100.0;
                sx = 406.0 * pxToDip;
                sy = 214.0 * pxToDip;
                fx = 85.0 * pxToDip;
                fy = 433.0 * pxToDip;
            }
            else
            {
                double layerScale = 0.306;
                sx = 931.0 * layerScale * k;
                sy = 389.0 * layerScale * k;
                double originDesignX = 600.0 - 1386.0 * layerScale;
                double originDesignY = 553.0 - 40.0 * layerScale;
                fx = (229.0 - originDesignX) * k;
                fy = (812.0 - originDesignY) * k;
            }
            ApplyMaidV3AnchoredArm(img, sx, sy, fx, fy, moveState.X, moveState.Y, rotState.Angle);
        }

        private void TriggerMaidV3Typing(bool left, int row, double power)
        {
            double impulse = Math.Min(1.45, 0.72 + power * 0.42);
            if (left)
            {
                _v3PulseL = Math.Max(_v3PulseL, impulse);
                _v3RowL = row - 1;
                _v3PhaseL += 1.6 + _rnd.NextDouble() * 0.9 + row * 0.25;
            }
            else
            {
                _v3PulseR = Math.Max(_v3PulseR, impulse);
                _v3RowR = row - 1;
                _v3PhaseR += 1.6 + _rnd.NextDouble() * 0.9 + row * 0.25;
            }
        }

        private void AddMaidV3KeyGlow(Point center, double width, double height, bool accent)
        {
            if (_maidV3Fx == null) return;
            width = Math.Max(7, Math.Min(62, width));
            height = Math.Max(5, Math.Min(14, height));
            var press = new TranslateTransform(0, 0.7);
            var settle = new ScaleTransform(0.97, 0.97);
            var rect = new Rectangle
            {
                Width = width,
                Height = height,
                RadiusX = 1.8,
                RadiusY = 1.8,
                Fill = new SolidColorBrush(accent ? Color.FromArgb(30, 255, 196, 74) : Color.FromArgb(24, 255, 226, 132)),
                Stroke = new SolidColorBrush(accent ? Color.FromArgb(245, 255, 211, 105) : Color.FromArgb(238, 255, 244, 190)),
                StrokeThickness = 0.85,
                Margin = new Thickness(center.X - width / 2, center.Y - height / 2, 0, 0),
                IsHitTestVisible = false,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new TransformGroup { Children = new TransformCollection { new RotateTransform(9.5), settle, press } },
                Effect = new DropShadowEffect
                {
                    Color = accent ? Color.FromRgb(255, 183, 55) : Color.FromRgb(255, 232, 150),
                    BlurRadius = 3.0,
                    ShadowDepth = 0,
                    Opacity = 0.85
                }
            };
            _maidV3Fx.Children.Add(rect);
            _v3Glows.Add(new KeyValuePair<Rectangle, double>(rect, _now + (_shotPath == null ? 0.24 : 10.0)));
        }

        private void SpawnMaidV3ClickRing(bool rightButton)
        {
            if (_maidV3Fx == null) return;
            Point p = MaidV3CanvasToRoot(new Point(rightButton ? 230.5 : 206.5, rightButton ? 787.8 : 796.4));
            p.X += _v3MouseFollowX;
            p.Y += _v3MouseFollowY;
            var ring = new Ellipse
            {
                Width = 9,
                Height = 5.5,
                Fill = null,
                Stroke = new SolidColorBrush(rightButton
                    ? Color.FromArgb(235, 126, 190, 255)
                    : Color.FromArgb(235, 255, 214, 92)),
                StrokeThickness = 1.1,
                Margin = new Thickness(p.X - 4.5, p.Y - 2.75, 0, 0),
                IsHitTestVisible = false,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(0.72, 0.72),
                Effect = new DropShadowEffect
                {
                    Color = rightButton ? Color.FromRgb(104, 178, 255) : Color.FromRgb(255, 205, 82),
                    BlurRadius = 2.6,
                    ShadowDepth = 0,
                    Opacity = 0.8
                }
            };
            _maidV3Fx.Children.Add(ring);
            _v3Rings.Add(new KeyValuePair<Ellipse, double>(ring, _now + 0.30));
        }

        private string LuoClipFor(string act)
        {
            if (_skin != "luo" || act.Length == 0) return "";
            if (act == "hop") return "jump";
            if (_luoHuman && act == "stand") return "wave";
            if (_luoHuman && (act == "stretch" || act == "yawn")) return "stretch";
            if (_luoHuman && act == "scratch") return "scratch";
            if (!_luoHuman && act == "stretch") return "stretch";
            if (!_luoHuman && act == "scratch") return "wash";
            return "";
        }

        private string LuoClipPrefix(string act)
        {
            string clip = LuoClipFor(act);
            if (clip.Length == 0) return "";
            return "luo_" + (_luoHuman ? "human" : "cat") + "_anim_" + clip + "_";
        }

        private int LuoClipFrameCount(string act)
        {
            string pre = LuoClipPrefix(act);
            if (pre.Length == 0) return 0;
            int n;
            if (_luoClipCounts.TryGetValue(pre, out n)) return n;
            n = 0;
            try
            {
                string dirA = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");
                string dirB = SkinPackDir(_skin);
                while (n < 600)
                {
                    string fn = pre + n.ToString("000") + ".png";
                    if (!System.IO.File.Exists(System.IO.Path.Combine(dirA, fn)) && !System.IO.File.Exists(System.IO.Path.Combine(dirB, fn))) break;
                    n++;
                }
            }
            catch { n = 0; }
            _luoClipCounts[pre] = n;
            return n;
        }

        private BitmapImage LoadLuoAnimFrame(string fileName)
        {
            try
            {
                string file = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", fileName);
                if (!System.IO.File.Exists(file)) file = System.IO.Path.Combine(SkinPackDir(_skin), fileName);
                if (!System.IO.File.Exists(file)) return null;
                using (var fs = new System.IO.FileStream(file, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                    bmp.StreamSource = fs;
                    bmp.EndInit();
                    bmp.Freeze();
                    return bmp;
                }
            }
            catch { return null; }
        }

        private void StartLuoVideo(string prefix)
        {
            if (!_luoVideoOn && _maidV3Rig != null)
            {
                _luoVideoSaved.Clear();
                foreach (UIElement child in _maidV3Rig.Children)
                {
                    if (ReferenceEquals(child, _luoVideoImg) || ReferenceEquals(child, _luoVideoPrevImg)) continue;
                    var fe = child as FrameworkElement;
                    _luoVideoSaved.Add(new System.Collections.Generic.KeyValuePair<UIElement, Visibility>(child, fe != null ? fe.Visibility : Visibility.Visible));
                    if (fe != null) fe.Visibility = Visibility.Collapsed;
                }
            }
            _luoVideoOn = true;
            // 逐帧视频层自身不参与命中测试（避免挡住旧图层和动画），
            // 但挂上画布后所有旧图层会被隐藏；给根画布透明底以接收鼠标事件，
            // WM_NCHITTEST 再按当前帧像素 alpha 判断是否穿透，保证能点能拖能右键。
            if (_root != null) _root.Background = Brushes.Transparent;
            _luoVideoPrefix = prefix;
            _luoVideoFrame = -1;
            double sc = prefix.IndexOf("_human_anim_", StringComparison.Ordinal) >= 0 ? 1.69 : 1.712;
            double ox = prefix.IndexOf("_human_anim_", StringComparison.Ordinal) >= 0 ? -6.3 : -15.2;
            double oy = prefix.IndexOf("_human_anim_", StringComparison.Ordinal) >= 0 ? -13.1 : -32.3;
            double k = MaidV3CanvasScale;
            // 720 原始视频映射到 1200×1168 画布；磁盘帧为等比缩小版，统一按 720 基准铺放。
            _luoVideoImg.Width = 720.0 * sc * k;
            _luoVideoImg.Height = 720.0 * sc * k;
            _luoVideoImg.Margin = new Thickness(ox * k, MaidV3OffsetY + oy * k, 0, 0);
            _luoVideoImg.Visibility = Visibility.Visible;
            if (_luoVideoPrevImg != null)
            {
                _luoVideoPrevImg.Width = 720.0 * sc * k;
                _luoVideoPrevImg.Height = 720.0 * sc * k;
                _luoVideoPrevImg.Margin = new Thickness(ox * k, MaidV3OffsetY + oy * k, 0, 0);
            }
        }

        private void StopLuoVideo()
        {
            if (_luoVideoImg != null)
            {
                _luoVideoImg.Visibility = Visibility.Collapsed;
                _luoVideoImg.Source = null;
            }
            if (_luoVideoPrevImg != null)
            {
                _luoVideoPrevImg.Visibility = Visibility.Collapsed;
                _luoVideoPrevImg.Source = null;
            }
            _luoCrossStart = -1;
            foreach (var kv in _luoVideoSaved)
            {
                var fe = kv.Key as FrameworkElement;
                if (fe != null) fe.Visibility = kv.Value;
            }
            _luoVideoSaved.Clear();
            _luoVideoOn = false;
            if (_root != null) _root.Background = null;
            _luoVideoNeedBase = false;
            _luoIdleLoopOn = false;
            _luoVideoPrefix = "";
            _luoVideoFrame = -1;
            if (_v3TypeBase != null)
            {
                _v3TypeBase.Visibility = Visibility.Visible;
                BitmapImage idle = GetMaidV3HeadSource("qiyu_frame_idle.png");
                if (idle != null) _v3TypeBase.Source = idle;
            }
            _v3QiyuFrameKey = "qiyu_frame_idle.png";
            if (_v3QiyuFade != null)
            {
                _v3QiyuFade.Visibility = Visibility.Visible;
                _v3QiyuFade.Opacity = 0;
            }
            _v3QiyuFadeKey = "";
            _luoJumpActive = false;
            _luoGroundOn = false;
            if (_luoGround != null) _luoGround.Visibility = Visibility.Collapsed;
        }

        private void BeginLuoCrossFade(double dur)
        {
            if (_luoVideoOn && _luoVideoImg != null && _luoVideoPrevImg != null && _luoVideoImg.Source != null)
            {
                _luoVideoPrevImg.Source = _luoVideoImg.Source;
                _luoVideoPrevImg.Visibility = Visibility.Visible;
                _luoVideoPrevImg.Opacity = 1.0;
                _luoCrossStart = _now;
                _luoCrossDur = dur;
            }
            else
            {
                _luoCrossStart = -1;
                if (_luoVideoPrevImg != null) _luoVideoPrevImg.Visibility = Visibility.Collapsed;
            }
            if (_luoVideoImg != null) _luoVideoImg.Opacity = 1.0;
        }

        private void ApplyLuoCrossFade()
        {
            if (_luoVideoImg == null) return;
            if (_luoCrossStart >= 0)
            {
                double cf = Math.Min(1.0, Math.Max(0.0, (_now - _luoCrossStart) / Math.Max(0.05, _luoCrossDur)));
                double ce = cf * cf * (3.0 - 2.0 * cf);
                _luoVideoImg.Opacity = ce;
                if (_luoVideoPrevImg != null)
                {
                    _luoVideoPrevImg.Opacity = 1.0 - ce;
                    if (cf >= 1.0) { _luoVideoPrevImg.Visibility = Visibility.Collapsed; _luoCrossStart = -1; _luoVideoImg.Opacity = 1.0; }
                }
            }
            else _luoVideoImg.Opacity = 1.0;
        }

        private bool TryUpdateLuoVideoClip()
        {
            if (_skin != "luo" || _luoAction.Length == 0)
            {
                if (_luoVideoOn) StopLuoVideo();
                return false;
            }
            int n = LuoClipFrameCount(_luoAction);
            if (n <= 0 || _luoVideoImg == null)
            {
                if (_luoVideoOn) StopLuoVideo();
                return false;
            }
            string pre = LuoClipPrefix(_luoAction);
            double t = _shotPath != null ? (Program.ShotHopT >= 0 ? Program.ShotHopT : (_luoAction == "stand" ? 1.2 : 1.0)) : (_now - _luoActionStart);
            int fi = (int)(t * 24.0 + 0.0001);
            if (fi < 0) fi = 0;
            if (fi >= n) fi = n - 1;
            bool switched = _luoVideoPrefix != pre;
            if (!_luoVideoOn || switched)
            {
                if (_luoVideoOn && switched && _shotPath == null) BeginLuoCrossFade(0.32);
                else BeginLuoCrossFade(0.0);
                StartLuoVideo(pre);
            }
            if (_luoVideoFrame != fi || _luoVideoImg.Source == null)
            {
                BitmapImage bmp = LoadLuoAnimFrame(pre + fi.ToString("000") + ".png");
                if (bmp == null) { StopLuoVideo(); return false; }
                _luoVideoImg.Source = bmp;
                _luoVideoFrame = fi;
            }
            // 动作↔循环、动作↔动作之间都用上一帧交叉过渡，首尾坐姿对齐，避免硬切。
            if (_shotPath != null) { _luoCrossStart = -1; if (_luoVideoPrevImg != null) _luoVideoPrevImg.Visibility = Visibility.Collapsed; _luoVideoImg.Opacity = 1.0; }
            else ApplyLuoCrossFade();
            _luoVideoNeedBase = false;
            return true;
        }

        private string LuoIdlePrefix()
        {
            return "luo_" + (_luoHuman ? "human" : "cat") + "_anim_idle_";
        }

        private string LuoTypePrefix()
        {
            return "luo_" + (_luoHuman ? "human" : "cat") + "_anim_type_";
        }

        private string LuoMousePrefix()
        {
            return "luo_" + (_luoHuman ? "human" : "cat") + "_anim_mouse_";
        }

        private string LuoSleepPrefix()
        {
            return "luo_" + (_luoHuman ? "human" : "cat") + "_anim_sleep_";
        }

        private int LuoFrameCount(string pre)
        {
            if (_skin != "luo" || pre.Length == 0) return 0;
            int n;
            if (_luoClipCounts.TryGetValue(pre, out n)) return n;
            n = 0;
            try
            {
                string dirA = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets");
                string dirB = SkinPackDir(_skin);
                while (n < 600)
                {
                    string fn = pre + n.ToString("000") + ".png";
                    if (!System.IO.File.Exists(System.IO.Path.Combine(dirA, fn)) && !System.IO.File.Exists(System.IO.Path.Combine(dirB, fn))) break;
                    n++;
                }
            }
            catch { n = 0; }
            _luoClipCounts[pre] = n;
            return n;
        }

        private bool UpdateLuoIdleLoop(bool typing, bool mouseActive, bool happy, bool sleeping, bool calmIdle, bool typePose)
        {
            string pref;
            if (_shotPath != null && _shotState == "type") pref = LuoTypePrefix();
            else if (_shotPath != null && _shotState == "mouse") pref = LuoMousePrefix();
            else if (_shotPath != null && _shotState == "sleep") pref = LuoSleepPrefix();
            else if (sleeping && LuoFrameCount(LuoSleepPrefix()) > 0) pref = LuoSleepPrefix();
            else if (typing || typePose || _v3PulseL > 0.14 || _v3PulseR > 0.14) pref = LuoTypePrefix();
            else if (mouseActive || _v3MouseReach > 0.30) pref = LuoMousePrefix();
            else pref = LuoIdlePrefix();
            int n = LuoFrameCount(pref);
            if (n <= 0 && pref != LuoIdlePrefix() && pref != LuoSleepPrefix())
            {
                pref = LuoIdlePrefix();
                n = LuoFrameCount(pref);
            }
            if (n <= 0 || _luoVideoImg == null)
            {
                if (_luoIdleLoopOn) StopLuoVideo();
                return false;
            }
            bool shotIdle = _shotPath != null && (String.Equals(_shotState, "idle", StringComparison.Ordinal) || _shotState == "type" || _shotState == "mouse" || _shotState == "sleep");
            // 静息/工作/打字/握鼠标/睡觉全部由逐帧循环动画承担，不再回退到静态底图。
            bool want = _luoAction.Length == 0 && !happy && (_shotPath == null || shotIdle);
            if (!want)
            {
                if (_luoIdleLoopOn) StopLuoVideo();
                return false;
            }
            bool switchPref = _luoVideoPrefix != pref;
            if (!_luoIdleLoopOn || switchPref)
            {
                bool hadOn = _luoIdleLoopOn || _luoVideoOn;
                if (hadOn && switchPref && _shotPath == null && _luoVideoImg.Source != null && _luoVideoPrevImg != null)
                {
                    // 用上一帧动画做底做交叉淡入淡出：静息↔工作↔睡觉↔动作切换不闪现、不落回静态图。
                    double cdur = pref == LuoSleepPrefix() ? 0.70 : (_luoVideoPrefix == LuoSleepPrefix() ? 0.55 : 0.30);
                    BeginLuoCrossFade(cdur);
                }
                else
                {
                    BeginLuoCrossFade(0.0);
                }
                _luoIdleLoopOn = true;
                StartLuoVideo(pref);
                _luoIdleT0 = _now;
            }
            double dur = n / 24.0;
            double t = _shotPath != null ? (Program.ShotHopT >= 0 ? Program.ShotHopT : dur * 0.4) : ((_now - _luoIdleT0) % dur);
            int fi = (int)(t * 24.0 + 0.0001);
            fi = ((fi % n) + n) % n;
            if (_luoVideoFrame != fi || _luoVideoImg.Source == null || _luoVideoPrefix != pref)
            {
                BitmapImage bmp = LoadLuoAnimFrame(pref + fi.ToString("000") + ".png");
                if (bmp == null) { StopLuoVideo(); return false; }
                _luoVideoImg.Source = bmp;
                _luoVideoFrame = fi;
            }
            if (_shotPath != null) { _luoCrossStart = -1; if (_luoVideoPrevImg != null) _luoVideoPrevImg.Visibility = Visibility.Collapsed; _luoVideoImg.Opacity = 1.0; }
            else ApplyLuoCrossFade();
            _luoVideoNeedBase = false;
            return true;
        }

        private void UpdateQiyuFrame(bool typing, bool mouseActive, bool happy, bool shy, bool blinking, bool sleeping, bool calmIdle, double poseTilt, double poseX, double poseY, bool idleSmile, double idleLookBiasX, double dt)
        {
            if (_v3TypeBase == null) return;
            _v3QiyuAnimTime += dt;
            _v3QiyuFadeElapsed += dt;
            double ddx = _mOffX - _v3QiyuPrevOffX;
            double ddy = _mOffY - _v3QiyuPrevOffY;
            _v3QiyuPrevOffX = _mOffX;
            _v3QiyuPrevOffY = _mOffY;
            double motion = Math.Abs(ddx) + Math.Abs(ddy);

            bool typePose = typing || _v3PulseL > 0.14 || _v3PulseR > 0.14;
            // 罗小黑桌宠化互动：空闲时随机做挠头/站起来/跳两下/玩毛线球等小动作；
            // 打字、握鼠、睡觉、被摸头时立刻让位，不抢键盘和鼠标的交互。
            if (_skin == "luo")
            {
                string shotAct = _shotPath != null ? _shotState : "";
                bool shotIsLuoAct = shotAct.Length > 0 && IsLuoActionForCurrentForm(shotAct);
                if (shotIsLuoAct)
                {
                    if (!String.Equals(_luoAction, shotAct, StringComparison.Ordinal))
                    {
                        _luoAction = shotAct;
                        _luoActionStart = _now;
                        _luoActionDur = LuoActionDuration(shotAct);
                    }
                }
                else if (_shotPath == null)
                {
                    bool busy = typing || mouseActive || sleeping || _v3MouseReach > 0.30 || happy;
                    if (busy)
                    {
                        _luoAction = "";
                    }
                    else if (_luoAction.Length > 0 && _now - _luoActionStart >= _luoActionDur)
                    {
                        _luoAction = "";
                    }
                    else if (_luoAction.Length == 0 && calmIdle && _now >= _luoNextAction && _v3QiyuFadeKey.Length == 0)
                    {
                        StartRandomLuoAction();
                    }
                }
                else
                {
                    _luoAction = "";
                }
            }
            if (_skin == "luo")
            {
                if (_luoIdleLoopOn && _luoAction.Length > 0)
                {
                    // 保持当前循环画面在屏上，交给动作分支用交叉淡化切入动作首帧。
                    _luoIdleLoopOn = false;
                }
                else if (_luoAction.Length == 0 && UpdateLuoIdleLoop(typing, mouseActive, happy, sleeping, calmIdle, typePose))
                {
                    return;
                }
            }
            if (_skin == "luo" && _luoAction.Length > 0 && LuoClipFrameCount(_luoAction) > 0)
            {
                if (!(_v3MouseReach > 0.30) && !mouseActive && !sleeping && TryUpdateLuoVideoClip()) return;
                StopLuoVideo();
            }
            else if (_luoVideoOn)
            {
                StopLuoVideo();
            }
            string key;
            if (sleeping)
            {
                key = "qiyu_frame_sleep.png";
            }
            else if (_v3MouseReach > 0.30 || mouseActive)
            {
                // 握鼠底图固定使用同一张 mouse 帧，手和鼠标的微动由上方局部手部补丁层完成，不再整帧来回切换。
                key = "qiyu_frame_mouse.png";
            }
            else
            {
                // 打字与待机统一使用同一待机底图：键盘/手/眨眼/歪头全部由局部层完成。
                key = "qiyu_frame_idle.png";
                if (_skin == "luo" && _luoAction.Length > 0)
                {
                    string ak = "";
                    if (_luoAction == "hop" || _luoAction == "stand")
                    {
                        bool isHop = _luoAction == "hop";
                        double ht = _shotPath != null ? (Program.ShotHopT >= 0 ? Program.ShotHopT : (isHop ? 0.65 : 0.95)) : (_now - _luoActionStart);
                        string hp = isHop ? LuoHopPoseKey(ht) : LuoStandPoseKey(ht);
                        if (hp.Length > 0) key = "qiyu_frame_hop_" + hp + ".png";
                    }
                    else
                    {
                        if (_luoAction == "scratch") ak = "scratch";
                        else if (_luoAction == "stretch") ak = "stand";
                        else if (_luoAction == "toy") ak = "toy";
                        else if (_luoAction == "yawn") ak = "yawn";
                        if (ak.Length > 0) key = "qiyu_frame_" + ak + ".png";
                    }
                }
            }

            bool wasSplitIdle = _v3QiyuFrameKey == "qiyu_frame_idle.png" && _v3QiyuFadeKey.Length == 0;
            bool hopEnter = key.StartsWith("qiyu_frame_hop_", StringComparison.Ordinal)
                && !_v3QiyuFrameKey.StartsWith("qiyu_frame_hop_", StringComparison.Ordinal);
            if (!String.Equals(key, _v3QiyuFrameKey, StringComparison.Ordinal))
            {
                BitmapImage bmp = GetMaidV3HeadSource(key);
                if (bmp != null)
                {
                    if (hopEnter && _v3QiyuFade != null) { _v3QiyuFade.Opacity = 0; _v3QiyuFadeKey = ""; }
                    if (wasSplitIdle && !hopEnter)
                    {
                        // 从“身体底图+头部层”的拆分待机态离开前，先把底图补成完整待机帧，避免淡入初期头部缺失。
                        BitmapImage curFull = GetMaidV3HeadSource(_v3QiyuFrameKey);
                        if (curFull != null) _v3TypeBase.Source = curFull;
                    }
                    string suffix = key.StartsWith("qiyu_frame_", StringComparison.Ordinal) ? key.Substring("qiyu_frame_".Length) : key;
                    BitmapImage breathBmp = GetMaidV3HeadSource("qiyu_breath_" + suffix);
                    if (_v3QiyuFade != null && !hopEnter)
                    {
                        // 若上一次淡入尚未结束，先提交当前上层，再从它平滑过渡到新目标。
                        if (_v3QiyuFadeKey.Length > 0 && _v3QiyuFade.Source != null) _v3TypeBase.Source = _v3QiyuFade.Source;
                        _v3QiyuFade.Source = bmp;
                        _v3QiyuFade.Opacity = 0;
                        _v3QiyuFade.Visibility = Visibility.Visible;
                        _v3QiyuFadeKey = key;
                        _v3QiyuFadeStart = _now;
                        _v3QiyuFadeElapsed = 0;
                        // 交叉淡入微调：握鼠/回待机略放慢更柔，睡眠入睡保持慢淡入。
                        _v3QiyuFadeDur = key.Contains("mouse") ? 0.12 : key.Contains("sleep") ? 0.44 : key.Contains("hop_") ? 0.085 : 0.16;
                        if (_v3QiyuBreath != null && breathBmp != null) _v3QiyuBreath.Source = breathBmp;
                    }
                    else
                    {
                        _v3TypeBase.Source = bmp;
                        if (_v3QiyuBreath != null && breathBmp != null) _v3QiyuBreath.Source = breathBmp;
                    }
                    _v3QiyuFrameKey = key;
                }
            }

            // 动作切换：新局部帧在相同的身体像素上短淡入，身体不动，只有手/表情柔和过渡。
            double fadeA = 1.0;
            if (_v3QiyuFade != null && _v3QiyuFadeKey.Length > 0)
            {
                double t = _v3QiyuFadeElapsed / Math.Max(0.02, _v3QiyuFadeDur);
                if (t >= 1.0)
                {
                    if (_v3QiyuFade.Source != null) _v3TypeBase.Source = _v3QiyuFade.Source;
                    _v3QiyuFade.Opacity = 0;
                    _v3QiyuFadeKey = "";
                    fadeA = 1.0;
                }
                else
                {
                    fadeA = MaidV3Smooth(t);
                    _v3QiyuFade.Opacity = fadeA;
                }
            }

            // 待机/打字无整帧过渡时使用稳定身体底图 + 独立头部层，头部可连续歪头/点头/东张西望。
            bool splitIdle = _v3QiyuFrameKey == "qiyu_frame_idle.png" && _v3QiyuFadeKey.Length == 0;
            if (splitIdle)
            {
                BitmapImage bodyBmp = GetMaidV3HeadSource("qiyu_body_base.png");
                if (bodyBmp != null && !ReferenceEquals(_v3TypeBase.Source, bodyBmp)) _v3TypeBase.Source = bodyBmp;
            }
            else if (_v3QiyuFadeKey.Length == 0)
            {
                BitmapImage fullBmp = GetMaidV3HeadSource(_v3QiyuFrameKey);
                if (fullBmp != null && !ReferenceEquals(_v3TypeBase.Source, fullBmp)) _v3TypeBase.Source = fullBmp;
            }
            if (_v3QiyuHead != null) _v3QiyuHead.Visibility = splitIdle ? Visibility.Visible : Visibility.Collapsed;

            // 罗小黑整只桌宠的互动动作变换：底图、表情、手层共用同一个 Rig 变换，不会出现“手和身体分开动”。
            double luoMoveX = 0, luoMoveY = 0, luoRot = 0, luoSx = 1, luoSy = 1, luoLookBias = 0;
            double luoHopT = 0, jumpDx = 0, jumpDy = 0, jumpSx = 1, jumpSy = 1, jumpRot = 0, groundSy = 1;
            bool luoPlayfulFace = false, jumpOn = false, groundOn = false;
            bool luoActionFrame = false;
            if (_skin == "luo" && _luoAction.Length > 0)
            {
                bool shotHold = _shotPath != null && String.Equals(_shotState, _luoAction, StringComparison.Ordinal);
                double pt = shotHold ? (_luoAction == "hop" ? 0.25 : 0.42) : (_now - _luoActionStart) / Math.Max(0.1, _luoActionDur);
                pt = Math.Max(0.0, Math.Min(1.0, pt));
                double env = MaidV3Smooth(Math.Min(1.0, pt / 0.13)) * MaidV3Smooth(Math.Min(1.0, (1.0 - pt) / 0.15));
                luoActionFrame = key != "qiyu_frame_idle.png" && key != "qiyu_frame_mouse.png";
                switch (_luoAction)
                {
                    case "scratch":
                        if (_luoHuman)
                        {
                            // 人形态：一手挠头，身体左右轻摆有点不好意思
                            luoRot = 0;
                            luoMoveY = 0;
                            luoSy = 1.0 + 0.012 * Math.Abs(Math.Sin(pt * Math.PI * 4.0)) * env;
                            luoSx = 1.0 - 0.005 * Math.Abs(Math.Sin(pt * Math.PI * 4.0)) * env;
                        }
                        else
                        {
                            // 猫形态：抬起爪子快速挠耳朵，小脑袋跟着一抖一抖
                            luoRot = 0;
                            luoMoveY = 0;
                            luoSy = 1.0 + 0.015 * Math.Abs(Math.Sin(pt * Math.PI * 4.2)) * env;
                            luoSx = 1.0 - 0.007 * Math.Abs(Math.Sin(pt * Math.PI * 4.2)) * env;
                        }
                        break;
                    case "stand":
                        {
                            double ht = _shotPath != null ? (Program.ShotHopT >= 0 ? Program.ShotHopT : 0.95) : (_now - _luoActionStart);
                            luoHopT = ht;
                            if (_luoHuman)
                            {
                                groundOn = ht < 2.30;
                                if (ht < 0.24)
                                {
                                    double u = Math.Max(0.0, Math.Min(1.0, ht / 0.24));
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true;
                                    jumpSy = 1.0 - 0.08 * e; jumpSx = 1.0 + 0.04 * e; jumpDy = 8.0 * e; groundSy = 1.0 - 0.012 * e;
                                }
                                else if (ht < 0.56)
                                {
                                    double u = (ht - 0.24) / 0.32;
                                    double e = MaidV3Smooth(u);
                                    double ov = Math.Sin(Math.PI * u) * (1.0 - u);
                                    jumpOn = true;
                                    jumpSy = 0.88 + 0.12 * e + 0.065 * ov; jumpSx = 1.04 - 0.04 * e - 0.028 * ov;
                                    jumpDy = 6.0 * (1.0 - e); groundSy = 1.0 - 0.035 * Math.Sin(Math.PI * u);
                                }
                                else if (ht < 1.86)
                                {
                                    double lt = ht - 0.56;
                                    double swayEnv = Math.Min(1.0, lt / 0.22) * Math.Min(1.0, (1.86 - ht) / 0.22);
                                    jumpOn = true;
                                    jumpSy = 1.0 + 0.007 * Math.Sin(lt * 3.2);
                                    jumpRot = 3.0 * Math.Sin(lt * 2.1) * swayEnv;
                                    jumpDx = 2.0 * Math.Sin(lt * 2.1) * swayEnv;
                                }
                                else if (ht < 2.10)
                                {
                                    double u = (ht - 1.86) / 0.24;
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true;
                                    jumpSy = 1.0 - 0.11 * e; jumpSx = 1.0 + 0.055 * e; jumpDy = 9.0 * e; groundSy = 1.0 - 0.015 * e;
                                }
                            }
                            else
                            {
                                groundOn = ht < 2.22;
                                if (ht < 0.28)
                                {
                                    double u = Math.Max(0.0, Math.Min(1.0, ht / 0.28));
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true;
                                    jumpSy = 1.0 - 0.16 * e; jumpSx = 1.0 + 0.09 * e; jumpDy = 11.0 * e;
                                    jumpRot = 1.5 * Math.Sin(ht * 30.0) * e; groundSy = 1.0 - 0.02 * e;
                                }
                                else if (ht < 0.52)
                                {
                                    double u = (ht - 0.28) / 0.24;
                                    double e = MaidV3Smooth(u);
                                    double ov = Math.Sin(Math.PI * u) * (1.0 - u);
                                    jumpOn = true;
                                    jumpSy = 0.84 + 0.16 * e + 0.07 * ov; jumpSx = 1.09 - 0.09 * e - 0.035 * ov;
                                    jumpDy = 10.0 * (1.0 - e) - 5.0 * Math.Sin(Math.PI * u);
                                    groundSy = 1.0 - 0.03 * Math.Sin(Math.PI * u);
                                }
                                else if (ht < 1.80)
                                {
                                    double lt = ht - 0.52;
                                    double swayEnv = Math.Min(1.0, lt / 0.25) * Math.Min(1.0, (1.80 - ht) / 0.25);
                                    jumpOn = true;
                                    jumpSy = 1.0 + 0.008 * Math.Sin(lt * 3.4);
                                    jumpRot = 3.2 * Math.Sin(lt * 2.1) * swayEnv;
                                    jumpDx = 3.0 * Math.Sin(lt * 2.1) * swayEnv;
                                }
                                else if (ht < 2.05)
                                {
                                    double u = (ht - 1.80) / 0.25;
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true;
                                    jumpSy = 1.0 - 0.15 * e; jumpSx = 1.0 + 0.08 * e; jumpDy = 11.0 * e; groundSy = 1.0 - 0.02 * e;
                                }
                            }
                            break;
                        }
                        case "hop":
                        {
                            // 分层真动画：坐垫固定在地面，角色单独蓄力下压→蹬地腾空→抛物线→落地缓冲→回弹站直
                            double ht = _shotPath != null ? (Program.ShotHopT >= 0 ? Program.ShotHopT : 0.62) : (_now - _luoActionStart);
                            luoHopT = ht;
                            if (_luoHuman)
                            {
                                if (ht < 0.20)
                                {
                                    double u = Math.Max(0.0, Math.Min(1.0, ht / 0.20));
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 0.93 + 0.07 * e; jumpSx = 1.02 - 0.02 * e;
                                }
                                else if (ht < 0.44)
                                {
                                    double u = Math.Min(1.0, (ht - 0.20) / 0.18);
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 1.0 - 0.15 * e; jumpSx = 1.0 + 0.075 * e;
                                    jumpDy = 11.0 * e; groundSy = 1.0 - 0.015 * e;
                                }
                                else if (ht < 1.04)
                                {
                                    double u = (ht - 0.44) / 0.60;
                                    double edge = Math.Abs(1.0 - 2.0 * u);
                                    const double H = 150.0;
                                    jumpOn = true; groundOn = true;
                                    jumpDy = -4.0 * H * u * (1.0 - u);
                                    jumpSy = 1.0 + 0.055 * edge; jumpSx = 1.0 - 0.028 * edge;
                                    jumpRot = -2.2 + 4.4 * u;
                                }
                                else if (ht < 1.26)
                                {
                                    double u = (ht - 1.04) / 0.22;
                                    double sq = Math.Sin(Math.PI * u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 1.05 - 0.25 * sq; jumpSx = 1.0 + 0.10 * sq;
                                    groundSy = 1.0 - 0.055 * sq;
                                }
                                else if (ht < 1.64)
                                {
                                    double u = (ht - 1.26) / 0.38;
                                    double e = MaidV3Smooth(u);
                                    double ov = Math.Sin(Math.PI * u) * (1.0 - u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 0.93 + 0.07 * e + 0.032 * ov; jumpSx = 1.0 + 0.028 * ov;
                                    groundSy = 1.0 - 0.02 * Math.Sin(Math.PI * u) * (1.0 - u);
                                }
                                groundOn = ht < 1.84;
                            }
                            else
                            {
                                if (ht < 0.30)
                                {
                                    double u = Math.Max(0.0, Math.Min(1.0, ht / 0.30));
                                    double e = MaidV3Smooth(u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 1.0 - 0.17 * e; jumpSx = 1.0 + 0.095 * e;
                                    jumpDy = 13.0 * e; jumpRot = 1.5 * Math.Sin(ht * 28.0) * e;
                                    groundSy = 1.0 - 0.02 * e;
                                }
                                else if (ht < 0.90)
                                {
                                    double u = (ht - 0.30) / 0.60;
                                    double edge = Math.Abs(1.0 - 2.0 * u);
                                    const double H = 145.0;
                                    jumpOn = true; groundOn = true;
                                    jumpDy = -4.0 * H * u * (1.0 - u);
                                    jumpSy = 1.0 + 0.065 * edge; jumpSx = 1.0 - 0.032 * edge;
                                    jumpRot = -4.0 + 8.0 * u;
                                }
                                else if (ht < 1.18)
                                {
                                    double u = (ht - 0.90) / 0.28;
                                    double sq = Math.Sin(Math.PI * u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 1.03 - 0.27 * sq; jumpSx = 1.0 + 0.11 * sq;
                                    groundSy = 1.0 - 0.06 * sq;
                                }
                                else if (ht < 1.42)
                                {
                                    double u = (ht - 1.18) / 0.24;
                                    double e = MaidV3Smooth(u);
                                    double ov = Math.Sin(Math.PI * u) * (1.0 - u);
                                    jumpOn = true; groundOn = true;
                                    jumpSy = 0.92 + 0.08 * e + 0.03 * ov; jumpSx = 1.0 + 0.03 * ov;
                                    groundSy = 1.0 - 0.02 * Math.Sin(Math.PI * u) * (1.0 - u);
                                }
                                groundOn = ht < 1.48;
                            }
                            break;
                        }
                        case "toy":
                        // 猫形态专属：压低身子左右扑毛线球，尾巴兴奋地晃
                        luoRot = Math.Sin(pt * Math.PI * 4.0) * 0.9 * env;
                        luoMoveX = 0;
                        luoMoveY = 0;
                        luoSy = 1.0 - 0.022 * Math.Abs(Math.Sin(pt * Math.PI * 4.0)) * env;
                        luoSx = 1.0 + 0.012 * Math.Abs(Math.Sin(pt * Math.PI * 4.0)) * env;
                        break;
                    case "stretch":
                        // 人形态专属：站起来慢慢伸个大懒腰，纵向舒展
                        luoSy = 1.0 + 0.032 * env;
                        luoSx = 1.0 - 0.011 * env;
                        luoMoveY = 0;
                        luoRot = 0;
                        break;
                    case "yawn":
                        // 人形态专属：揉眼睛打哈欠，困得慢慢晃
                        luoRot = 0;
                        luoMoveY = 0;
                        luoSy = 1.0 + (0.010 + 0.008 * Math.Sin(pt * Math.PI * 4.0)) * env;
                        break;
                    case "peek":
                        // 探头张望：整只小家伙朝光标方向探出去一点，眼睛也跟过去
                        luoMoveX = _luoActionSide * 4.0 * env;
                        luoRot = _luoActionSide * 1.1 * env;
                        luoMoveY = 0;
                        luoLookBias = _luoActionSide * 0.75 * env;
                        break;
                    case "wiggle":
                        {
                            // 猫形态撒娇：呼噜呼噜左右蹭蹭，小开心表情
                            double ph = pt * Math.PI * 2.0 * 4.0;
                            luoMoveX = 0;
                            luoRot = Math.Sin(ph) * 1.1 * env;
                            luoMoveY = 0;
                            luoSx = 1.0 + 0.014 * Math.Sin(ph) * env;
                            luoSy = 1.0 + 0.010 * Math.Abs(Math.Sin(ph)) * env;
                            luoPlayfulFace = pt > 0.12 && pt < 0.88;
                        }
                        break;
                    case "dance":
                        {
                            // 人形态：开心地左右小碎步扭一扭
                            double ph = pt * Math.PI * 2.0 * 4.0;
                            luoMoveX = 0;
                            luoRot = Math.Sin(ph) * 1.3 * env;
                            luoMoveY = 0;
                            luoSx = 1.0 + 0.016 * Math.Sin(ph) * env;
                            luoSy = 1.0 + 0.012 * Math.Abs(Math.Sin(ph)) * env;
                            luoPlayfulFace = pt > 0.10 && pt < 0.90;
                        }
                        break;
                }
            }
            _luoJumpActive = jumpOn && _skin == "luo";
            _luoGroundOn = groundOn && _skin == "luo";
            _luoJumpDx = jumpDx; _luoJumpDy = jumpDy;
            _luoJumpSx = jumpSx; _luoJumpSy = jumpSy;
            _luoJumpRot = jumpRot; _luoGroundSy = groundSy;
            if (_luoGround != null)
            {
                bool gShow = _luoGroundOn && (_luoAction == "hop" || _luoAction == "stand");
                _luoGround.Visibility = gShow ? Visibility.Visible : Visibility.Collapsed;
                if (gShow)
                {
                    if (_luoGround.Source == null)
                        _luoGround.Source = GetMaidV3HeadSource(_luoHuman ? "luo_human_ground_hop.png" : "luo_cat_ground_hop.png");
                    int gIdx = _maidV3Rig != null ? _maidV3Rig.Children.IndexOf(_v3TypeBase) : -1;
                    if (gIdx >= 0 && _maidV3Rig.Children.IndexOf(_luoGround) > gIdx)
                    {
                        _maidV3Rig.Children.Remove(_luoGround);
                        _maidV3Rig.Children.Insert(gIdx, _luoGround);
                    }
                    _luoGround.Opacity = 1.0;
                    if (_luoGroundScale != null) _luoGroundScale.ScaleY = groundSy;
                }
                else
                {
                    _luoGround.Opacity = 0;
                    if (_luoGroundScale != null) _luoGroundScale.ScaleY = 1;
                }
            }
            if (_luoRigMove != null)
            {
                _luoRigMove.X = luoMoveX;
                _luoRigMove.Y = luoMoveY;
            }
            if (_luoRigRot != null) _luoRigRot.Angle = luoRot;
            if (_luoRigScale != null)
            {
                _luoRigScale.ScaleX = luoSx;
                _luoRigScale.ScaleY = luoSy;
            }

            // 初音未来听音乐：仅在空闲拆分待机时进入（打字/握鼠/睡眠优先），柔和淡入淡出，音乐暂停后平滑回到日常动作。
            bool mikuMusicOn = _skin == "miku" && _musicActive && splitIdle && !typing && !mouseActive && !sleeping;
            double musicTarget = mikuMusicOn ? 1.0 : 0.0;
            _v3MusicBlend += (musicTarget - _v3MusicBlend) * (1.0 - Math.Exp(-dt * (musicTarget > _v3MusicBlend ? 3.4 : 4.4)));
            if (musicTarget <= 0.0 && _v3MusicBlend < 0.012) _v3MusicBlend = 0.0;
            double musicAmt = _skin == "miku" ? _v3MusicBlend : 0.0;
            if (musicAmt <= 0.001) _v3MusicClock = 0; else _v3MusicClock += dt;
            double musicAng = _v3MusicClock * Math.PI * 2.0 / MikuMusicLoopSeconds;
            double musicTilt = musicAmt * (2.15 * Math.Sin(musicAng) + 0.38 * Math.Sin(2.0 * musicAng + 0.55));
            double musicBobY = musicAmt * (0.95 * (0.5 - 0.5 * Math.Cos(2.0 * musicAng)) + 0.28 * Math.Sin(musicAng + 0.9));
            double musicSwayX = musicAmt * 0.55 * Math.Sin(musicAng + 0.35);

            // 头部动作连续平滑：只在拆分待机/打字态应用，整帧切换/睡眠时迅速回正。
            // 罗小黑用整帧底图保证双形态素材完全贴合，不做头部独立旋转（避免叠层错位），只保留呼吸、眨眼、眼神和手势。
            double headTiltTarget = (splitIdle && _skin != "luo") ? poseTilt + musicTilt : 0.0;
            double headXTarget = (splitIdle && _skin != "luo") ? poseX + musicSwayX : 0.0;
            double headYTarget = (splitIdle && _skin != "luo") ? poseY + musicBobY : 0.0;
            double headRate = 1.0 - Math.Exp(-dt * (splitIdle ? (musicAmt > 0.04 ? 13.0 : 7.5) : 16.0));
            _v3QiyuHeadAngle += (headTiltTarget - _v3QiyuHeadAngle) * headRate;
            _v3QiyuHeadX += (headXTarget - _v3QiyuHeadX) * headRate;
            _v3QiyuHeadY += (headYTarget - _v3QiyuHeadY) * headRate;
            if (_v3QiyuHeadRot != null) _v3QiyuHeadRot.Angle = _v3QiyuHeadAngle;
            if (_v3QiyuHeadMove != null)
            {
                _v3QiyuHeadMove.X = _v3QiyuHeadX * MaidV3CanvasScale;
                _v3QiyuHeadMove.Y = _v3QiyuHeadY * MaidV3CanvasScale;
            }

            // 听音乐循环特效：18 帧 @15fps = 1.2 秒整（两拍），首尾按正弦相位闭合，无缝循环不跳帧。
            if (_v3QiyuMusicFx != null)
            {
                if (musicAmt > 0.004)
                {
                    if (_v3MusicFxFrames == null)
                    {
                        var frames = new ImageSource[MikuMusicFxFrameCount];
                        bool allOk = true;
                        for (int i = 0; i < MikuMusicFxFrameCount; i++)
                        {
                            BitmapImage fb = GetMaidV3HeadSource(string.Format("qiyu_music_fx_{0:00}.png", i));
                            if (fb == null) { allOk = false; break; }
                            frames[i] = fb;
                        }
                        _v3MusicFxFrames = allOk ? frames : new ImageSource[0];
                    }
                    if (_v3MusicFxFrames.Length > 0)
                    {
                        int fi = ((int)Math.Floor(_v3MusicClock * 15.0 + 0.0001)) % _v3MusicFxFrames.Length;
                        if (fi < 0) fi = 0;
                        if (fi != _v3MusicFxFrameIndex)
                        {
                            _v3QiyuMusicFx.Source = _v3MusicFxFrames[fi];
                            _v3MusicFxFrameIndex = fi;
                        }
                        _v3QiyuMusicFx.Opacity = Math.Min(1.0, musicAmt * 1.08);
                        _v3QiyuMusicFx.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        _v3QiyuMusicFx.Visibility = Visibility.Collapsed;
                    }
                }
                else
                {
                    _v3QiyuMusicFx.Opacity = 0;
                    _v3QiyuMusicFx.Visibility = Visibility.Collapsed;
                    _v3MusicFxFrameIndex = -1;
                }
            }

            // 初音未来：双马尾二级摆动。弹簧滞后跟随头部角度，歪头/摇头后发尾会慢半拍跟上并轻轻回弹；
            // 静止时叠一层很小幅的呼吸微风摆动，避免长发像贴纸一样完全静止。
            bool tailOn = splitIdle && _skin == "miku";
            if (_v3QiyuTailL != null) _v3QiyuTailL.Visibility = tailOn ? Visibility.Visible : Visibility.Collapsed;
            if (_v3QiyuTailR != null) _v3QiyuTailR.Visibility = tailOn ? Visibility.Visible : Visibility.Collapsed;
            if (tailOn)
            {
                double kTail = 34.0, cTail = 4.0;
                double targetL = _v3QiyuHeadAngle * 0.92;
                double targetR = _v3QiyuHeadAngle * 0.92;
                _v3QiyuTailLV += (kTail * (targetL - _v3QiyuTailLA) - cTail * _v3QiyuTailLV) * dt;
                _v3QiyuTailLA += _v3QiyuTailLV * dt;
                _v3QiyuTailRV += (kTail * (targetR - _v3QiyuTailRA) - cTail * _v3QiyuTailRV) * dt;
                _v3QiyuTailRA += _v3QiyuTailRV * dt;
                double breezeL = Math.Sin(_now * 1.22) * 0.62 + Math.Sin(_now * 2.05 + 0.6) * 0.22;
                double breezeR = Math.Sin(_now * 1.12 + 1.30) * 0.54 + Math.Sin(_now * 1.90 + 2.0) * 0.18;
                double lagL = _v3QiyuTailLA - _v3QiyuHeadAngle;
                double lagR = _v3QiyuTailRA - _v3QiyuHeadAngle;
                if (_v3QiyuTailLRot != null) _v3QiyuTailLRot.Angle = _v3QiyuTailLA * 1.20 + breezeL;
                if (_v3QiyuTailRRot != null) _v3QiyuTailRRot.Angle = _v3QiyuTailRA * 1.16 + breezeR;
                // 剪切让越靠下的发尾滞后越多，形成柔和的 S 形流动而不是整条硬转
                if (_v3QiyuTailLSkew != null) _v3QiyuTailLSkew.AngleX = lagL * 0.80 + breezeL * 0.36;
                if (_v3QiyuTailRSkew != null) _v3QiyuTailRSkew.AngleX = lagR * 0.78 + breezeR * 0.34;
            }
            else
            {
                _v3QiyuTailLA += (0.0 - _v3QiyuTailLA) * (1.0 - Math.Exp(-dt * 12.0));
                _v3QiyuTailRA += (0.0 - _v3QiyuTailRA) * (1.0 - Math.Exp(-dt * 12.0));
                _v3QiyuTailLV = _v3QiyuTailRV = 0;
                if (_v3QiyuTailLRot != null) _v3QiyuTailLRot.Angle = _v3QiyuTailLA;
                if (_v3QiyuTailRRot != null) _v3QiyuTailRRot.Angle = _v3QiyuTailRA;
                if (_v3QiyuTailLSkew != null) _v3QiyuTailLSkew.AngleX = 0;
                if (_v3QiyuTailRSkew != null) _v3QiyuTailRSkew.AngleX = 0;
            }

            // 握鼠手部平滑动画：稳定 mouse 底图之上只覆盖手/鼠标局部补丁，随光标移动速度平滑绕腕轻转，
            // 点击时切换到轻压帧；不再整帧 mouse/mouse2 来回跳动。
            bool mouseBaseOn = _v3QiyuFrameKey == "qiyu_frame_mouse.png" && _v3QiyuFadeKey.Length == 0 && !sleeping;
            if (mouseBaseOn)
            {
                double handTarget;
                if (motion > 0.004) handTarget = Math.Max(-3.0, Math.Min(3.0, -(ddx * 6.2 + ddy * 1.4)));
                else handTarget = Math.Sin(_now * 2.2) * 0.25;
                _v3QiyuMouseAngle += (handTarget - _v3QiyuMouseAngle) * (1.0 - Math.Exp(-dt * 10.0));
            }
            else
            {
                _v3QiyuMouseAngle += (0.0 - _v3QiyuMouseAngle) * (1.0 - Math.Exp(-dt * 16.0));
            }
            if (_v3QiyuMouseHand != null)
            {
                if (mouseBaseOn)
                {
                    double handIdxF = (_v3QiyuMouseAngle + 3.0) / 0.5;
                    int handIdx = (int)Math.Round(handIdxF);
                    if (handIdx < 0) handIdx = 0; else if (handIdx > 12) handIdx = 12;
                    bool mousePress = _v3ClickL > 0.22 || _v3ClickR > 0.22 || _mouseClickV > 0.30 || _v3HoldL || _v3HoldR;
                    string mhKey = string.Format("qiyu_mouse_hand_{0:00}_{1}.png", handIdx, mousePress ? "p" : "n");
                    if (!String.Equals(mhKey, _v3QiyuMouseHandKey, StringComparison.Ordinal))
                    {
                        BitmapImage mhBmp = GetMaidV3HeadSource(mhKey);
                        if (mhBmp != null)
                        {
                            _v3QiyuMouseHand.Source = mhBmp;
                            _v3QiyuMouseHandKey = mhKey;
                        }
                    }
                    _v3QiyuMouseHand.Visibility = Visibility.Visible;
                    _v3QiyuMouseHand.Opacity = 1.0;
                }
                else
                {
                    _v3QiyuMouseHand.Visibility = Visibility.Collapsed;
                }
            }

            // 打字手部局部层：底图保持待机帧不动，只让左右手局部随按键在按下/抬起之间切换。
            // 这样打字时头发、脸、眼睛、衣服、键盘都来自同一张底图，不会出现整帧交替造成的全身抖动。
            if (_v3QiyuHandL != null || _v3QiyuHandR != null)
            {
                double musicLoopPos = (_v3MusicClock / MikuMusicLoopSeconds) % 1.0;
                if (musicLoopPos < 0) musicLoopPos = 0;
                bool musicTapOn = _skin == "miku" && _v3MusicBlend > 0.45 && !typing && !mouseActive;
                bool musicTapL = musicTapOn && musicLoopPos < 0.15;
                bool musicTapR = musicTapOn && musicLoopPos >= 0.5 && musicLoopPos < 0.65;
                bool typeHandsOn = _skin == "miku"
                    ? splitIdle
                    : (typePose && key == "qiyu_frame_idle.png" && _v3QiyuFadeKey.Length == 0);
                double handTarget = typeHandsOn ? 1.0 : 0.0;
                _v3QiyuHandAlpha += (handTarget - _v3QiyuHandAlpha) * (1.0 - Math.Exp(-dt * (typeHandsOn ? 20.0 : 18.0)));
                // 初音的待机底图已经去掉双手，进入拆分待机/打字态时手层必须立即就位，不能淡入时短暂“没手”。
                if (_skin == "miku" && typeHandsOn) _v3QiyuHandAlpha = 1.0;
                if (handTarget <= 0.0 && _v3QiyuHandAlpha < 0.02) _v3QiyuHandAlpha = 0.0;
                bool showHands = _v3QiyuHandAlpha > 0.004;
                if (_v3QiyuHandL != null)
                {
                    if (showHands)
                    {
                        string lk = (_v3PulseL > 0.22 || musicTapL) ? "qiyu_hand_l_down.png" : "qiyu_hand_l_up.png";
                        if (!String.Equals(lk, _v3QiyuHandLKey, StringComparison.Ordinal))
                        {
                            BitmapImage lb = GetMaidV3HeadSource(lk);
                            if (lb != null)
                            {
                                _v3QiyuHandL.Source = lb;
                                _v3QiyuHandLKey = lk;
                            }
                        }
                        _v3QiyuHandL.Opacity = _v3QiyuHandAlpha;
                        _v3QiyuHandL.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        _v3QiyuHandL.Visibility = Visibility.Collapsed;
                    }
                }
                if (_v3QiyuHandR != null)
                {
                    if (showHands)
                    {
                        string rk = (_v3PulseR > 0.22 || musicTapR) ? "qiyu_hand_r_down.png" : "qiyu_hand_r_up.png";
                        if (!String.Equals(rk, _v3QiyuHandRKey, StringComparison.Ordinal))
                        {
                            BitmapImage rb = GetMaidV3HeadSource(rk);
                            if (rb != null)
                            {
                                _v3QiyuHandR.Source = rb;
                                _v3QiyuHandRKey = rk;
                            }
                        }
                        _v3QiyuHandR.Opacity = _v3QiyuHandAlpha;
                        _v3QiyuHandR.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        _v3QiyuHandR.Visibility = Visibility.Collapsed;
                    }
                }
            }

            // 呼吸感：专用上半身层缓慢抬起再落下，腿、手、键盘保持不动，不是整图晃动。
            // 睡眠时呼吸节奏放慢加深，像安稳地睡着。
            bool sleepKey = key.Contains("sleep");
            double breathPeriod = sleepKey ? 5.6 : 4.2;
            double breathAmt = 0.5 - 0.5 * Math.Cos((_v3QiyuAnimTime / breathPeriod) * Math.PI * 2.0);
            if (_v3QiyuBreath != null)
                _v3QiyuBreath.Opacity = (_v3QiyuBreath.Source != null && !_luoGroundOn) ? breathAmt * fadeA : 0;

            UpdateQiyuSleepFx(sleeping, dt);

            // 眨眼改为仅眼睛局部的闭眼层：底图、身体、头发和打字手都不换帧，不再整身闪一下。
            bool musicFaceOn = _skin == "miku" && _v3MusicBlend > 0.28;
            bool happyLike = happy || shy || idleSmile || musicFaceOn || luoPlayfulFace;
            bool blinkShow = blinking && !happyLike && key == "qiyu_frame_idle.png" && _v3QiyuFadeKey.Length == 0;
            if (_v3QiyuBlink != null)
            {
                _v3QiyuBlinkAlpha += ((blinkShow ? 1.0 : 0.0) - _v3QiyuBlinkAlpha) * (1.0 - Math.Exp(-dt * (blinkShow ? 38.0 : 24.0)));
                if (!blinkShow && _v3QiyuBlinkAlpha < 0.01) _v3QiyuBlinkAlpha = 0;
                if (_v3QiyuBlinkAlpha > 0.004)
                {
                    if (_v3QiyuBlink.Source == null)
                    {
                        BitmapImage bb = GetMaidV3HeadSource("qiyu_blink_eyes.png");
                        if (bb != null) _v3QiyuBlink.Source = bb;
                    }
                    _v3QiyuBlink.Opacity = _v3QiyuBlinkAlpha;
                    _v3QiyuBlink.Visibility = Visibility.Visible;
                }
                else
                {
                    _v3QiyuBlink.Visibility = Visibility.Collapsed;
                }
            }

            // 开心/害羞：仅头部表情层淡入淡出，身体保持当前手势（握鼠/键盘/打字手）；闲置“偷偷开心”也复用此层。
            double happyTarget = (happyLike && !sleeping && !sleepKey && !luoActionFrame) ? 1.0 : 0.0;
            if (_skin == "miku" && musicFaceOn && !sleeping && !sleepKey) happyTarget = 1.0;
            _v3QiyuHappyAlpha += (happyTarget - _v3QiyuHappyAlpha) * (1.0 - Math.Exp(-dt * (happyTarget > _v3QiyuHappyAlpha ? 12.0 : 9.0)));
            if (happyTarget <= 0.0 && _v3QiyuHappyAlpha < 0.01) _v3QiyuHappyAlpha = 0.0;
            if (_v3QiyuHappyHead != null)
            {
                if (_v3QiyuHappyAlpha > 0.004)
                {
                    if (_v3QiyuHappyHead.Source == null)
                    {
                        BitmapImage hb = GetMaidV3HeadSource("qiyu_happy_head.png");
                        if (hb != null) _v3QiyuHappyHead.Source = hb;
                    }
                    _v3QiyuHappyHead.Opacity = _v3QiyuHappyAlpha;
                    _v3QiyuHappyHead.Visibility = Visibility.Visible;
                }
                else
                {
                    _v3QiyuHappyHead.Visibility = Visibility.Collapsed;
                }
            }

            // 眼神跟随重做：用五张自然方向眼帧做眼周局部交叉淡入，方向用滞回阈值选择（避免边缘抖动），
            // 不再平移贴片虹膜；眼睛层与头部层共用同一旋转/平移变换，歪头/点头时眼神仍贴合原画。
            bool eyesAllowed = !(blinkShow || happyLike || sleepKey || luoActionFrame) && _v3QiyuFadeKey.Length == 0;
            double gazeTargetX = _v3QiyuCursorX + idleLookBiasX + luoLookBias;
            _v3QiyuGazeX += (gazeTargetX - _v3QiyuGazeX) * (1 - Math.Exp(-dt * 7.2));
            _v3QiyuGazeY += (_v3QiyuCursorY - _v3QiyuGazeY) * (1 - Math.Exp(-dt * 7.2));
            _v3QiyuEyesAlpha += ((eyesAllowed ? 1.0 : 0.0) - _v3QiyuEyesAlpha) * (1.0 - Math.Exp(-dt * (eyesAllowed ? 14.0 : 22.0)));
            bool eyeRigVisible = _v3QiyuEyesAlpha >= 0.002 && eyesAllowed;
            double eyeRigOpacity = eyeRigVisible ? _v3QiyuEyesAlpha * fadeA : 0.0;
            if (_v3QiyuEyesHost != null)
            {
                _v3QiyuEyesHost.Opacity = eyeRigOpacity;
                _v3QiyuEyesHost.Visibility = eyeRigVisible ? Visibility.Visible : Visibility.Collapsed;
            }
            double gazeAbsX = Math.Abs(_v3QiyuGazeX);
            double gazeAbsY = Math.Abs(_v3QiyuGazeY);
            double gazeThresh = _v3QiyuEyePose == "c" ? 0.30 : 0.17;
            string eyePose = "c";
            if (Math.Max(gazeAbsX, gazeAbsY) > gazeThresh)
            {
                if (gazeAbsX >= gazeAbsY * 0.95) eyePose = _v3QiyuGazeX > 0 ? "r" : "l";
                else eyePose = _v3QiyuGazeY > 0 ? "d" : "u";
            }
            _v3QiyuEyePose = eyePose;
            if (!String.Equals(eyePose, _v3QiyuEyeTo, StringComparison.Ordinal))
            {
                _v3QiyuEyeFrom = _v3QiyuEyeTo;
                _v3QiyuEyeTo = eyePose;
                _v3QiyuEyeBlend = 0.0;
            }
            _v3QiyuEyeBlend = Math.Min(1.0, _v3QiyuEyeBlend + dt / 0.11);
            if (_v3QiyuEyeBlend >= 1.0) _v3QiyuEyeFrom = _v3QiyuEyeTo;
            double eyeBlendW = MaidV3Smooth(_v3QiyuEyeBlend);
            if (_v3QiyuEyesA != null && _v3QiyuEyesB != null)
            {
                if (_v3QiyuEyeShownFrom != _v3QiyuEyeFrom)
                {
                    BitmapImage ebf = GetMaidV3HeadSource("qiyu_eyes_" + _v3QiyuEyeFrom + ".png");
                    if (ebf != null) { _v3QiyuEyesA.Source = ebf; _v3QiyuEyeShownFrom = _v3QiyuEyeFrom; }
                }
                if (_v3QiyuEyeShownTo != _v3QiyuEyeTo)
                {
                    BitmapImage ebt = GetMaidV3HeadSource("qiyu_eyes_" + _v3QiyuEyeTo + ".png");
                    if (ebt != null) { _v3QiyuEyesB.Source = ebt; _v3QiyuEyeShownTo = _v3QiyuEyeTo; }
                }
                _v3QiyuEyesA.Opacity = eyeRigOpacity * (1.0 - eyeBlendW);
                _v3QiyuEyesB.Opacity = eyeRigOpacity * eyeBlendW;
            }
        }

        private void BuildQiyuSleepFx()
        {
            if (_v3QiyuSleepLayer == null) return;
            var zzz = new List<TextBlock>();
            string[] chars = { "Z", "z", "z" };
            double[] sizes = { 20.5, 16.0, 12.0 };
            double[] widths = { 38.0, 28.0, 21.0 };
            double[] heights = { 33.0, 25.0, 20.0 };
            bool mikuSkin = _skin == "miku";
            Color[] cols = mikuSkin ? new Color[]
            {
                Color.FromRgb(48, 184, 178),
                Color.FromRgb(255, 128, 164),
                Color.FromRgb(82, 150, 235)
            } : new Color[]
            {
                Color.FromRgb(136, 119, 236),
                Color.FromRgb(82, 160, 240),
                Color.FromRgb(168, 137, 244)
            };
            for (int i = 0; i < chars.Length; i++)
            {
                var tb = new TextBlock
                {
                    Text = chars[i],
                    FontSize = sizes[i],
                    Width = widths[i],
                    Height = heights[i],
                    TextAlignment = TextAlignment.Center,
                    FontFamily = new FontFamily("Comic Sans MS, Segoe UI"),
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(cols[i]),
                    Opacity = 0,
                    IsHitTestVisible = false,
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    Effect = new DropShadowEffect
                    {
                        Color = Colors.White,
                        BlurRadius = 4.5,
                        ShadowDepth = 0,
                        Opacity = 0.95
                    }
                };
                tb.RenderTransform = new TransformGroup
                {
                    Children = new TransformCollection
                    {
                        new RotateTransform(0),
                        new ScaleTransform(1, 1)
                    }
                };
                _v3QiyuSleepLayer.Children.Add(tb);
                zzz.Add(tb);
            }
            _v3QiyuZzz = zzz.ToArray();

            var bubbles = new List<Canvas>();
            for (int i = 0; i < 2; i++)
            {
                var rg = new RadialGradientBrush
                {
                    Center = new Point(0.38, 0.34),
                    GradientOrigin = new Point(0.32, 0.28),
                    RadiusX = 0.64,
                    RadiusY = 0.64
                };
                rg.GradientStops.Add(new GradientStop(Color.FromArgb(150, 255, 255, 255), 0.0));
                if (mikuSkin)
                {
                    rg.GradientStops.Add(new GradientStop(Color.FromArgb(78, 166, 244, 236), 0.55));
                    rg.GradientStops.Add(new GradientStop(Color.FromArgb(122, 255, 154, 190), 1.0));
                }
                else
                {
                    rg.GradientStops.Add(new GradientStop(Color.FromArgb(72, 190, 228, 255), 0.55));
                    rg.GradientStops.Add(new GradientStop(Color.FromArgb(118, 145, 190, 250), 1.0));
                }
                var b = new Canvas
                {
                    Width = 100,
                    Height = 100,
                    Opacity = 0,
                    IsHitTestVisible = false,
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    RenderTransform = new ScaleTransform(0.12, 0.12),
                    Effect = new DropShadowEffect
                    {
                        Color = mikuSkin ? Color.FromRgb(110, 226, 216) : Color.FromRgb(150, 200, 255),
                        BlurRadius = 14,
                        ShadowDepth = 0,
                        Opacity = 0.55
                    }
                };
                b.Children.Add(new Ellipse
                {
                    Width = 96,
                    Height = 96,
                    Margin = new Thickness(2, 2, 0, 0),
                    Fill = rg,
                    Stroke = new SolidColorBrush(Color.FromArgb(225, 255, 255, 255)),
                    StrokeThickness = 3.2
                });
                b.Children.Add(new Ellipse
                {
                    Width = 22,
                    Height = 13,
                    Margin = new Thickness(20, 15, 0, 0),
                    Fill = new SolidColorBrush(Color.FromArgb(175, 255, 255, 255)),
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    RenderTransform = new RotateTransform(-28)
                });
                if (i == 0)
                {
                    if (mikuSkin)
                    {
                        // 初音未来的梦泡里漂着一个小小的音符。
                        b.Children.Add(new TextBlock
                        {
                            Text = "♪",
                            Width = 96,
                            Height = 96,
                            FontSize = 46,
                            TextAlignment = TextAlignment.Center,
                            FontFamily = new FontFamily("Segoe UI Symbol, Arial"),
                            FontWeight = FontWeights.Bold,
                            Foreground = new SolidColorBrush(Color.FromArgb(215, 34, 160, 158)),
                            Margin = new Thickness(0, 20, 0, 0)
                        });
                    }
                    else
                    {
                        // 大鱼海棠/海洋主题：梦里泡着一条小鱼，跟着祁煜一起做甜甜的梦。
                        b.Children.Add(new System.Windows.Shapes.Path
                        {
                            Data = Geometry.Parse("M 26,54 C 34,37 56,36 69,52 C 57,68 35,69 26,54 Z M 69,52 L 88,37 C 84,47 84,57 88,67 Z"),
                            Fill = new SolidColorBrush(Color.FromArgb(195, 126, 112, 232))
                        });
                        b.Children.Add(new Ellipse
                        {
                            Width = 5,
                            Height = 5,
                            Margin = new Thickness(39, 47, 0, 0),
                            Fill = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255))
                        });
                    }
                }
                _v3QiyuSleepLayer.Children.Add(b);
                bubbles.Add(b);
            }
            _v3QiyuDreamBubbles = bubbles.ToArray();
        }

        private void UpdateQiyuSleepFx(bool sleeping, double dt)
        {
            if (_v3QiyuSleepLayer == null) return;
            if (_v3QiyuZzz == null && _v3QiyuDreamBubbles == null) return;
            bool shotSleep = _shotPath != null && sleeping;
            if (shotSleep)
            {
                _v3QiyuSleepFxAlpha = 1.0;
                _v3QiyuSleepFxTime = 2.45;
            }
            else
            {
                double target = sleeping ? 1.0 : 0.0;
                _v3QiyuSleepFxAlpha += (target - _v3QiyuSleepFxAlpha) * (1.0 - Math.Exp(-dt * (sleeping ? 3.0 : 4.8)));
                _v3QiyuSleepFxTime += dt * (sleeping ? 1.0 : 0.45);
            }
            double alpha = _v3QiyuSleepFxAlpha;
            if (alpha < 0.015 && !sleeping)
            {
                if (_v3QiyuZzz != null)
                    for (int i = 0; i < _v3QiyuZzz.Length; i++) _v3QiyuZzz[i].Opacity = 0;
                if (_v3QiyuDreamBubbles != null)
                    for (int i = 0; i < _v3QiyuDreamBubbles.Length; i++) _v3QiyuDreamBubbles[i].Opacity = 0;
                return;
            }

            // 睡梦里的 Zzz：从头顶右侧缓缓飘起，错落淡入淡出。
            double baseX = (_skin == "miku" ? 735.0 : 820.0) * MaidV3CanvasScale;
            double baseY = MaidV3OffsetY + (_skin == "miku" ? 205.0 : 278.0) * MaidV3CanvasScale;
            if (_v3QiyuZzz != null)
            {
                double zPeriod = 4.4, zStagger = 0.55;
                for (int i = 0; i < _v3QiyuZzz.Length; i++)
                {
                    TextBlock tb = _v3QiyuZzz[i];
                    double ph = ((_v3QiyuSleepFxTime - i * zStagger) % zPeriod + zPeriod) % zPeriod / zPeriod;
                    double env = MaidV3Smooth(Math.Min(1.0, ph / 0.16)) * MaidV3Smooth(Math.Min(1.0, (1.0 - ph) / 0.30));
                    double op = env * alpha * 0.96;
                    tb.Opacity = op;
                    if (op <= 0.01) continue;
                    double x = baseX + 8.0 + 56.0 * ph + 5.0 * Math.Sin(ph * Math.PI * 2.4 + i * 1.1);
                    double y = baseY - 6.0 - 54.0 * ph + 3.0 * Math.Sin(ph * Math.PI * 2.0 + i * 1.7);
                    tb.Margin = new Thickness(x, y, 0, 0);
                    double sc = 0.56 + 0.54 * ph;
                    TransformGroup group = tb.RenderTransform as TransformGroup;
                    if (group != null && group.Children.Count == 2)
                    {
                        RotateTransform rot = group.Children[0] as RotateTransform;
                        ScaleTransform st = group.Children[1] as ScaleTransform;
                        if (rot != null) rot.Angle = -9.0 + 14.0 * ph + 3.0 * Math.Sin(ph * Math.PI * 2.0 + i);
                        if (st != null) { st.ScaleX = sc; st.ScaleY = sc; }
                    }
                }
            }

            // 两颗小小的海蓝色梦泡，慢慢上浮，和 Zzz 一起呼吸。
            if (_v3QiyuDreamBubbles != null)
            {
                double bPeriod = 5.4, bStagger = 1.55;
                for (int i = 0; i < _v3QiyuDreamBubbles.Length; i++)
                {
                    Canvas b = _v3QiyuDreamBubbles[i];
                    double ph = ((_v3QiyuSleepFxTime - i * bStagger) % bPeriod + bPeriod) % bPeriod / bPeriod;
                    double env = MaidV3Smooth(Math.Min(1.0, ph / 0.20)) * MaidV3Smooth(Math.Min(1.0, (1.0 - ph) / 0.30));
                    double op = env * alpha * 0.88;
                    b.Opacity = op;
                    if (op <= 0.01) continue;
                    double size = 12.5 + 8.5 * ph + (i == 0 ? 2.5 : 0.0);
                    double x = baseX + 2.0 + i * 18.0 + 20.0 * ph + 4.0 * Math.Sin(ph * Math.PI * 2.0 + i * 1.3);
                    double y = baseY + 18.0 - 48.0 * ph + 3.0 * Math.Sin(ph * Math.PI * 2.0 + i);
                    double sc = size / 100.0;
                    b.Margin = new Thickness(x - 50.0, y - 50.0, 0, 0);
                    ScaleTransform bst = b.RenderTransform as ScaleTransform;
                    if (bst != null) { bst.ScaleX = sc; bst.ScaleY = sc; }
                }
            }
        }

        private BitmapImage GetMaidV3HeadSource(string key)
        {
            BitmapImage bmp;
            if (_v3HeadSources.TryGetValue(key, out bmp)) return bmp;
            bmp = LoadMaidArt(key);
            if (bmp != null) _v3HeadSources[key] = bmp;
            return bmp;
        }

        private static double MaidV3Smooth(double value)
        {
            value = Math.Max(0, Math.Min(1, value));
            return value * value * (3 - 2 * value);
        }

        private void UpdateMaidV3Head(string key, double duration)
        {
            if (_v3Head == null || _v3HeadFade == null) return;
            if (!String.Equals(_v3HeadTargetKey, key, StringComparison.OrdinalIgnoreCase))
            {
                BitmapImage next = GetMaidV3HeadSource(key);
                if (next != null)
                {
                    // 若上一次过渡被打断，先提交当前上层，再从它过渡到新目标。
                    if (_v3HeadFade.Opacity > 0) _v3Head.Source = _v3HeadFade.Source;
                    _v3Head.Opacity = 1;
                    _v3Head.Visibility = Visibility.Visible;
                    _v3HeadFade.Source = next;
                    _v3HeadFade.Opacity = 0;
                    _v3HeadFade.Visibility = Visibility.Visible;
                    _v3HeadTargetKey = key;
                    _v3HeadFadeStart = _now;
                    _v3HeadFadeDuration = Math.Max(0.025, duration);
                }
            }

            double t = (_now - _v3HeadFadeStart) / _v3HeadFadeDuration;
            if (t >= 1)
            {
                if (_v3HeadFade.Opacity > 0)
                {
                    _v3Head.Source = _v3HeadFade.Source;
                    _v3HeadFade.Opacity = 0;
                }
                return;
            }
            // 底层始终保持 1，上层淡入；透明窗口不会在中间帧变成半透明。
            _v3Head.Opacity = 1;
            _v3HeadFade.Opacity = MaidV3Smooth(t);
        }

        private void UpdateMaidV3(double dt)
        {
            if (!_maidV3 || _maidV3Rig == null) return;

            bool sleeping = _catState == 1;
            bool happy = _happy > 0.5;
            bool mouseActive = _now < _mouseActiveUntil && !sleeping;
            bool typing = _now - _lastKeyActivity < 0.75 && !mouseActive && !sleeping;

            _v3PulseL *= Math.Exp(-dt * 10.5);
            _v3PulseR *= Math.Exp(-dt * 10.5);
            _v3ClickL *= Math.Exp(-dt * 11.0);
            _v3ClickR *= Math.Exp(-dt * 11.0);
            _v3WheelEnergy *= Math.Exp(-dt * 4.8);
            _v3MouseReach += ((mouseActive ? 1.0 : 0.0) - _v3MouseReach) * (1 - Math.Exp(-dt * 7.5));
            double workTarget = (typing || mouseActive) ? 1.0 : 0.0;
            _v3WorkBlend += (workTarget - _v3WorkBlend) * (1 - Math.Exp(-dt * 8.0));
            double work = _v3WorkBlend;
            double reachNow = _v3MouseReach;
            double tapClick = Math.Max(0, _mouseClickV);
            bool shotMouseHold = _shotPath != null && _shotState == "mouse";
            if (_shotPath != null && _shotState == "type")
            {
                _v3PulseL = Math.Max(_v3PulseL, 0.95);
                _v3PulseR = Math.Max(_v3PulseR, 0.82);
                if (!_v3ShotFxSeeded)
                {
                    _v3ShotFxSeeded = true;
                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(715, 464), 12.2, 8.4, false); // S
                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(978, 513), 12.2, 8.4, false); // F
                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(1384, 585), 12.2, 8.4, false); // J
                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(1250, 185), 49.0, 8.2, true);  // Space
                }
            }
            double holdL = reachNow * Math.Max(_v3ClickL, ((_v3HoldL || shotMouseHold) ? 0.72 : 0.0));
            double holdR = reachNow * Math.Max(_v3ClickR, ((_v3HoldR || shotMouseHold) ? 0.62 : 0.0));
            double mousePress = reachNow * Math.Max(tapClick, ((_v3HoldL || _v3HoldR || shotMouseHold) ? 0.52 : 0.0));

            // 自然眨眼：随机间隔，约四分之一概率追加一次双眨。
            if (_now > _v3NextBlink && !sleeping && !happy)
            {
                _v3BlinkUntil = _now + 0.115;
                _v3NextBlink = _now + 2.1 + _rnd.NextDouble() * 3.6;
                if (_rnd.NextDouble() < 0.24) _v3BlinkRepeatAt = _v3BlinkUntil + 0.14;
            }
            if (_v3BlinkRepeatAt > 0 && _now >= _v3BlinkRepeatAt && !sleeping && !happy)
            {
                _v3BlinkUntil = _now + 0.105;
                _v3BlinkRepeatAt = 0;
            }
            if (sleeping || happy)
            {
                _v3BlinkUntil = 0;
                _v3BlinkRepeatAt = 0;
            }
            bool blinking = _now < _v3BlinkUntil;

            // 耳朵轻抖：随机发生；摸摸和刚开始移动鼠标时也会回应。
            if (happy && !_v3WasHappy)
            {
                _v3EarStart = _now;
                _v3EarUntil = _now + 0.90;
                _v3EarSide = _rnd.Next(2);
                _v3NextEar = _now + 3.5;
            }
            else if (mouseActive && !_v3WasMouseActive && !sleeping)
            {
                _v3EarStart = _now;
                _v3EarUntil = _now + 0.58;
                _v3EarSide = _rnd.Next(2);
            }
            if (!sleeping && _now >= _v3NextEar)
            {
                _v3EarStart = _now;
                _v3EarUntil = _now + 0.58 + _rnd.NextDouble() * 0.32;
                _v3EarSide = _rnd.Next(2);
                _v3NextEar = _now + 3.8 + _rnd.NextDouble() * 5.2;
            }
            _v3WasHappy = happy;
            _v3WasMouseActive = mouseActive;

            bool earUp = false;
            if (!sleeping && _now >= _v3EarStart && _now < _v3EarUntil)
            {
                double earT = (_now - _v3EarStart) / Math.Max(0.1, _v3EarUntil - _v3EarStart);
                earUp = earT < 0.28 || (earT > 0.46 && earT < 0.68);
            }
            string expression = sleeping ? "_sleep" : happy ? "_happy" : (blinking ? "_blink" : "");
            string earSuffix = earUp ? (_v3EarSide == 0 ? "_ear_l" : "_ear_r") : "";
            if (_shotPath != null)
            {
                // 离线验收锁定指定表情，避免截图期间真实输入改变状态。
                if (_shotState == "sleep") { expression = "_sleep"; earSuffix = ""; }
                else if (_shotState == "pet") { expression = "_happy"; earSuffix = ""; }
                else if (_shotState == "blink") { expression = "_blink"; earSuffix = ""; }
                else if (_shotState == "ear") { expression = ""; earSuffix = "_ear_l"; }
            }
            double headFade = sleeping ? 0.16 : blinking ? 0.06 : earUp ? 0.085 : 0.12;
            UpdateMaidV3Head("maidv3_head" + expression + earSuffix + ".png", headFade);

            double breath = Math.Sin(_now * 1.7) * 0.006;
            if (_v3BodyBreath != null)
            {
                _v3BodyBreath.ScaleX = 1 + breath * 0.45;
                _v3BodyBreath.ScaleY = 1 + breath;
            }
            if (_v3BodyMove != null) _v3BodyMove.Y = Math.Sin(_now * 1.7) * 0.7 + 1.1 * mousePress;
            if (_v3TypeBaseBreath != null)
            {
                _v3TypeBaseBreath.ScaleX = 1 + breath * 0.28;
                _v3TypeBaseBreath.ScaleY = 1 + breath * 0.65;
            }
            if (_v3TypeBaseMove != null) _v3TypeBaseMove.Y = Math.Sin(_now * 1.7) * 0.24;
            if (_v3Qiyu)
            {
                if (_bubbleLayer != null)
                {
                    _bubbleLayer.Visibility = Visibility.Collapsed;
                    if (_bubbleLayer.Children.Count > 0) _bubbleLayer.Children.Clear();
                }
                _bubbles.Clear();
                // 祁煜睡眠使用专属贴图与 _maidV3Fx 里的 Zzz/梦泡，隐藏旧的公版 Zzz 层避免叠字。
                if (_zzzLayer != null)
                {
                    if (_zzzLayer.Children.Count > 0) _zzzLayer.Children.Clear();
                    _zzzLayer.Visibility = Visibility.Collapsed;
                }
                _zzzs.Clear();
            }

            // 与原版柒嘿一致：完整 X/Y 偏移同时驱动握鼠手、共享鼠标、点击光圈和滚轮提示。
            double armFollowX = _mOffX;
            double armFollowY = _mOffY;
            if (shotMouseHold)
            {
                // 离线验证用固定的握鼠偏移，确保手、鼠标和光效的同步关系进入截图。
                armFollowX = 4.2;
                armFollowY = -1.8;
                _v3WheelEnergy = Math.Max(_v3WheelEnergy, 0.65);
                _v3WheelDir = 1;
            }
            double bodyY = _v3BodyMove != null ? _v3BodyMove.Y : 0;
            if (_v3ArmMouseMove != null)
            {
                _v3ArmMouseMove.X += (armFollowX - _v3ArmMouseMove.X) * (1 - Math.Exp(-dt * 18));
                double targetY = armFollowY + bodyY;
                _v3ArmMouseMove.Y += (targetY - _v3ArmMouseMove.Y) * (1 - Math.Exp(-dt * 18));
            }
            if (_v3ArmMouseRot != null)
            {
                double armAngle = armFollowX * 0.18 + armFollowY * 0.08;
                _v3ArmMouseRot.Angle += (armAngle - _v3ArmMouseRot.Angle) * (1 - Math.Exp(-dt * 14));
            }
            _v3MouseFollowX = _v3ArmMouseMove != null ? _v3ArmMouseMove.X : armFollowX;
            _v3MouseFollowY = _v3ArmMouseMove != null ? _v3ArmMouseMove.Y : armFollowY + bodyY;
            ApplyMaidV3MouseArmAnchor(_v3BodyMouse, _v3ArmMouseMove, _v3ArmMouseRot);

            // 闲置生命感：多数时间安静，偶尔做一次小幅头部动作（祁煜 6 种：左歪头/右歪头/轻点头/东张西望/朝光标探头/偷偷开心），
            // 全部由头部局部旋转 + 平移连续完成，不做整体晃动或整帧硬切。
            bool calmIdle = !typing && !mouseActive && !sleeping;
            bool mikuMusicQuiet = _skin == "miku" && (_musicActive || _v3MusicBlend > 0.05);
            if (calmIdle && _now >= _v3NextIdlePose && (!_v3Qiyu || _now >= _v3QiyuShyUntil) && !mikuMusicQuiet)
            {
                _v3IdlePoseStart = _now;
                _v3IdlePoseDuration = 2.2 + _rnd.NextDouble() * 1.2;
                _v3NextIdlePose = _now + _v3IdlePoseDuration + 2.2 + _rnd.NextDouble() * 4.2;
                int kindCount = _v3Qiyu ? 6 : 3;
                int nextKind = _rnd.Next(kindCount);
                if (nextKind == _v3IdlePoseKind && kindCount > 1)
                {
                    int step = 1 + _rnd.Next(kindCount - 1);
                    nextKind = (nextKind + step) % kindCount;
                }
                _v3IdlePoseKind = nextKind;
                double mag = _skin == "miku" ? 2.4 + _rnd.NextDouble() * 0.75 : 3.0 + _rnd.NextDouble() * 1.1;
                if (_v3Qiyu)
                {
                    double side = _v3QiyuCursorX >= 0 ? 1.0 : -1.0;
                    if (_v3IdlePoseKind == 0) { _v3IdlePoseTilt = -mag; _v3IdlePoseX = -0.7; }
                    else if (_v3IdlePoseKind == 1) { _v3IdlePoseTilt = mag; _v3IdlePoseX = 0.7; }
                    else if (_v3IdlePoseKind == 2) { _v3IdlePoseTilt = (_rnd.NextDouble() * 2 - 1) * 0.7; _v3IdlePoseX = 0; }
                    else if (_v3IdlePoseKind == 3) { _v3IdlePoseTilt = 0; _v3IdlePoseX = 0; }
                    else if (_v3IdlePoseKind == 4) { _v3IdlePoseTilt = side * mag * 0.82; _v3IdlePoseX = side; }
                    else { _v3IdlePoseTilt = (_rnd.NextDouble() * 2 - 1) * mag * 0.72; _v3IdlePoseX = (_rnd.NextDouble() * 2 - 1) * 0.5; }
                }
                else
                {
                    _v3IdlePoseTilt = (_rnd.NextDouble() * 2 - 1) * 4.4;
                    _v3IdlePoseX = (_rnd.NextDouble() * 2 - 1) * 1.1;
                }
            }
            double poseTilt = 0, poseX = 0, poseY = 0;
            bool idleSmile = false;
            double idleLookBiasX = 0;
            if (calmIdle && _now >= _v3IdlePoseStart && _now < _v3IdlePoseStart + _v3IdlePoseDuration)
            {
                double pt = (_now - _v3IdlePoseStart) / _v3IdlePoseDuration;
                double soft = Math.Sin(pt * Math.PI);
                double envelope = soft * soft;
                if (_v3Qiyu)
                {
                    if (_v3IdlePoseKind == 0 || _v3IdlePoseKind == 1)
                    {
                        poseTilt = _v3IdlePoseTilt * envelope;
                        poseX = _v3IdlePoseX * envelope;
                    }
                    else if (_v3IdlePoseKind == 2)
                    {
                        // 轻轻点头两下（向下沉两次）
                        double nodW = 0.5 - 0.5 * Math.Cos(pt * Math.PI * 4.0);
                        poseY = 3.2 * nodW * soft;
                        poseTilt = _v3IdlePoseTilt * 0.5 * envelope;
                    }
                    else if (_v3IdlePoseKind == 3)
                    {
                        // 东张西望：头向左右各偏一点，眼睛也跟着同向看
                        double lookW = Math.Sin(pt * Math.PI * 2.0);
                        poseX = 8.0 * lookW * soft;
                        poseTilt = 2.0 * lookW * soft;
                        poseY = -0.8 * Math.Abs(lookW) * soft;
                        idleLookBiasX = 0.85 * lookW * soft;
                    }
                    else if (_v3IdlePoseKind == 4)
                    {
                        // 朝鼠标/光标所在方向好奇地探一点头
                        poseTilt = _v3IdlePoseTilt * envelope;
                        poseX = _v3IdlePoseX * 4.2 * envelope;
                        poseY = -1.4 * envelope;
                        idleLookBiasX = _v3IdlePoseX * 0.32 * envelope;
                    }
                    else
                    {
                        // 偷偷开心一下：小幅歪头 + 短暂露出开心/脸红表情，随后柔和恢复
                        poseTilt = _v3IdlePoseTilt * envelope;
                        poseX = _v3IdlePoseX * envelope;
                        poseY = -0.7 * Math.Sin(pt * Math.PI * 2.0) * soft;
                        idleSmile = pt > 0.22 && pt < 0.78;
                    }
                }
                else if (_v3IdlePoseKind == 0)
                {
                    poseTilt = _v3IdlePoseTilt * envelope;
                    poseX = _v3IdlePoseX * envelope;
                }
                else if (_v3IdlePoseKind == 1)
                {
                    poseTilt = Math.Sin(pt * Math.PI * 4.0) * 3.0 * envelope;
                    poseX = Math.Sin(pt * Math.PI * 4.0) * 0.55 * envelope;
                }
                else
                {
                    poseY = Math.Sin(pt * Math.PI * 4.0) * 0.95 * envelope;
                    poseTilt = _v3IdlePoseTilt * 0.35 * envelope;
                }
            }
            if (_shotPath != null)
            {
                // 离线预览出图：直接摆出对应闲置动作的典型姿态，方便逐帧检查。
                if (_shotState == "tilt") { poseTilt = -3.8; poseX = -0.8; poseY = 0; idleSmile = false; idleLookBiasX = 0; }
                else if (_shotState == "tilt_r") { poseTilt = 3.8; poseX = 0.8; poseY = 0; idleSmile = false; idleLookBiasX = 0; }
                else if (_shotState == "look") { poseTilt = 1.6; poseX = 6.5; poseY = -0.6; idleSmile = false; idleLookBiasX = 0.85; }
                else if (_shotState == "nod") { poseTilt = 0.45; poseX = 0; poseY = 2.4; idleSmile = false; idleLookBiasX = 0; }
                else if (_shotState == "smile") { poseTilt = -2.4; poseX = -0.6; poseY = 0; idleSmile = true; idleLookBiasX = 0; }
                else if (_shotState == "peek") { poseTilt = 2.8; poseX = 4.0; poseY = -1.3; idleSmile = false; idleLookBiasX = 0.35; }
                if (_skin == "miku") { poseTilt *= 0.78; poseX *= 0.78; poseY *= 0.78; idleLookBiasX *= 0.85; }
            }

            double headTilt = Math.Sin(_now * 0.53) * 0.58 + Math.Sin(_now * 1.13 + 1.4) * 0.30 + poseTilt;
            double headY = Math.Sin(_now * 1.7) * 0.48 + poseY;
            double headX = poseX;
            if (happy)
            {
                headTilt += -3.2 + Math.Sin(_now * 5.2) * 0.55;
                headY += Math.Sin(_now * 6.0) * 0.65;
            }
            if (sleeping)
            {
                headTilt = -1.2 + Math.Sin(_now * 0.45) * 0.35;
                headY = 1.2 + Math.Sin(_now * 0.7) * 0.45;
                headX = 0;
            }
            if (typing)
            {
                headTilt += 2.2;
                headY += 0.85 + 0.28 * Math.Min(1.5, _v3PulseL + _v3PulseR);
            }
            if (mouseActive)
            {
                headTilt -= 1.4;
                headX += Math.Max(-1.35, Math.Min(1.35, _mOffX * 0.16));
                headY += Math.Max(-0.55, Math.Min(0.55, _mOffY * 0.075));
            }
            if (_v3HeadRot != null) _v3HeadRot.Angle += (headTilt - _v3HeadRot.Angle) * (1 - Math.Exp(-dt * 5.5));
            if (_v3HeadMove != null)
            {
                _v3HeadMove.X += (headX - _v3HeadMove.X) * (1 - Math.Exp(-dt * 6.5));
                _v3HeadMove.Y += (headY - _v3HeadMove.Y) * (1 - Math.Exp(-dt * 5.5));
            }

            if (_v3Qiyu)
            {
                bool shotBlink = _shotPath != null && _shotState == "blink";
                bool shotHappy = _shotPath != null && _shotState == "pet";
                bool shotTilt = _shotPath != null && _shotState == "tilt";
                if (_v3QiyuNextShy <= 0) _v3QiyuNextShy = _now + 7.0;
                if (calmIdle && !happy && !idleSmile && _now >= _v3QiyuNextShy && !mikuMusicQuiet && (_skin != "luo" || _luoAction.Length == 0))
                {
                    _v3QiyuShyUntil = _now + 1.75;
                    _v3QiyuNextShy = _now + 10.0 + _rnd.NextDouble() * 8.0;
                }
                bool shy = _now < _v3QiyuShyUntil || shotHappy;
                bool shotIdlePose = _shotPath != null && (_shotState == "idle" || _shotState == "tilt" || _shotState == "tilt_r" || _shotState == "look" || _shotState == "nod" || _shotState == "smile" || _shotState == "peek");
                UpdateQiyuFrame(typing && !shotIdlePose, mouseActive, happy || shotHappy, shy, blinking || shotBlink, sleeping, calmIdle || shotIdlePose, poseTilt, poseX, poseY, idleSmile, idleLookBiasX, dt);

                // 祁煜的敲键、握鼠微动、歪头、眨眼、脸红全部由局部差分整帧本身完成；
                // 不再对整个人物做旋转、平移或呼吸缩放，避免任何“整体晃动”。
                if (_v3QiyuTilt != null) _v3QiyuTilt.Angle = _luoJumpActive ? _luoJumpRot : 0;
                if (_v3TypeBaseMove != null)
                {
                    _v3TypeBaseMove.X = _luoJumpActive ? _luoJumpDx * MaidV3CanvasScale : 0;
                    _v3TypeBaseMove.Y = _luoJumpActive ? _luoJumpDy * MaidV3CanvasScale : 0;
                }
                if (_v3TypeBaseBreath != null)
                {
                    _v3TypeBaseBreath.ScaleX = _luoJumpActive ? _luoJumpSx : 1;
                    _v3TypeBaseBreath.ScaleY = _luoJumpActive ? _luoJumpSy : 1;
                }
            }

            if (_v3TailRot != null)
                _v3TailRot.Angle = Math.Sin(_now * 1.55) * (sleeping ? 2.2 : 7.0) + (happy ? 3.0 : 0);
            if (_v3Tail != null)
            {
                // 稳定底层已去除尾巴（maidv3_desktop_base_notail），这里显示同源独立尾巴层，
                // 绕尾根轻摆；底层在后、尾巴在前会被身体遮住尾根，不会出现两条尾巴或破洞。
                _v3Tail.Opacity = 1;
                _v3Tail.Visibility = Visibility.Visible;
            }

            double tapL = _v3PulseL;
            double tapR = _v3PulseR;
            double click = Math.Max(0, _mouseClickV);
            double reach = _v3MouseReach;
            // 身体、键盘和尾巴保持稳定；只有需要交接的手臂/鼠标参与过渡。
            double incomingLayer = MaidV3Smooth(reach / 0.82);
            double outgoingLayer = 1.0 - MaidV3Smooth((reach - 0.58) / 0.42);
            if (_v3BodyIdle != null)
            {
                _v3BodyIdle.Opacity = 0;
                _v3BodyIdle.Visibility = Visibility.Collapsed;
            }
            if (_v3TypeBase != null)
            {
                _v3TypeBase.Opacity = 1;
                _v3TypeBase.Visibility = (_luoVideoOn && !_luoVideoNeedBase) ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_v3Body != null)
            {
                _v3Body.Opacity = 0;
                _v3Body.Visibility = Visibility.Collapsed;
            }
            if (_v3BodyMouse != null)
            {
                _v3BodyMouse.Opacity = incomingLayer;
                _v3BodyMouse.Visibility = Visibility.Visible;
            }
            if (_v3Keyboard != null)
            {
                _v3Keyboard.Opacity = 1;
                _v3Keyboard.Visibility = Visibility.Visible;
            }

            if (_v3ArmLMove != null)
            {
                double tx = 2.2 * tapL;
                double ty = 2.6 * tapL;
                _v3ArmLMove.X += (tx - _v3ArmLMove.X) * (1 - Math.Exp(-dt * 12));
                _v3ArmLMove.Y += (ty - _v3ArmLMove.Y) * (1 - Math.Exp(-dt * 16));
            }
            if (_v3ArmRMove != null)
            {
                double tx = 1.8 * tapR;
                double ty = 2.6 * tapR;
                _v3ArmRMove.X += (tx - _v3ArmRMove.X) * (1 - Math.Exp(-dt * 14));
                _v3ArmRMove.Y += (ty - _v3ArmRMove.Y) * (1 - Math.Exp(-dt * 18));
            }
            if (_v3ArmLRot != null)
            {
                double target = 10.5 - 2.5 * tapL;
                _v3ArmLRot.Angle += (target - _v3ArmLRot.Angle) * (1 - Math.Exp(-dt * 13));
            }
            if (_v3ArmRRot != null)
            {
                double target = -9.5 + 2.2 * tapR;
                _v3ArmRRot.Angle += (target - _v3ArmRRot.Angle) * (1 - Math.Exp(-dt * 13));
            }

            if (_v3ArmL != null)
            {
                _v3ArmL.Opacity = 0;
                _v3ArmL.Visibility = Visibility.Collapsed;
            }
            if (_v3ArmR != null)
            {
                _v3ArmR.Opacity = 0;
                _v3ArmR.Visibility = Visibility.Collapsed;
            }
            // 逐键跟手：攻击快、回位慢，保持期结束后回到静置指尖点。
            if (_now > _v3FollowHoldL) { _v3FollowTX = 0; _v3FollowTY = 0; }
            if (_now > _v3FollowHoldR) { _v3FollowTRX = 0; _v3FollowTRY = 0; }
            double followKL = 1 - Math.Exp(-dt * (_v3FollowHoldL > _now ? 17 : 7));
            double followKR = 1 - Math.Exp(-dt * (_v3FollowHoldR > _now ? 17 : 7));
            _v3FollowLX += (_v3FollowTX - _v3FollowLX) * followKL;
            _v3FollowLY += (_v3FollowTY - _v3FollowLY) * followKL;
            _v3FollowRX += (_v3FollowTRX - _v3FollowRX) * followKR;
            _v3FollowRY += (_v3FollowTRY - _v3FollowRY) * followKR;
            double hitL = Math.Max(0, Math.Min(1.25, tapL));
            double hitR = Math.Max(0, Math.Min(1.25, tapR));
            double typeK = 1 - Math.Exp(-dt * 20);
            if (_v3TypeArmLMove != null)
            {
                // 跟手状态按设计坐标保存，手臂层的平移单位是窗口像素，必须乘画布比例，否则整条手臂会被甩离肩膀。
                double tx = 0.72 * hitL + 0.22 * _v3RowL * hitL + _v3FollowLX * outgoingLayer * MaidV3CanvasScale;
                double ty = 2.05 * hitL + 0.52 * _v3RowL * hitL + _v3FollowLY * outgoingLayer * MaidV3CanvasScale;
                _v3TypeArmLMove.X += (tx - _v3TypeArmLMove.X) * typeK;
                _v3TypeArmLMove.Y += (ty - _v3TypeArmLMove.Y) * typeK;
            }
            if (_v3TypeArmRMove != null)
            {
                double tx = -0.72 * hitR - 0.22 * _v3RowR * hitR + _v3FollowRX * outgoingLayer * MaidV3CanvasScale;
                double ty = 2.05 * hitR + 0.52 * _v3RowR * hitR + _v3FollowRY * outgoingLayer * MaidV3CanvasScale;
                _v3TypeArmRMove.X += (tx - _v3TypeArmRMove.X) * typeK;
                _v3TypeArmRMove.Y += (ty - _v3TypeArmRMove.Y) * typeK;
            }
            if (_v3TypeArmLRot != null)
            {
                double target = -2.15 * hitL - 0.22 * _v3RowL * hitL;
                _v3TypeArmLRot.Angle += (target - _v3TypeArmLRot.Angle) * typeK;
            }
            if (_v3TypeArmRRot != null)
            {
                double target = 2.15 * hitR + 0.22 * _v3RowR * hitR;
                _v3TypeArmRRot.Angle += (target - _v3TypeArmRRot.Angle) * typeK;
            }
            ApplyMaidV3TypeArmAnchor(_v3TypeArmL, _v3TypeArmLMove, _v3TypeArmLRot, true);
            ApplyMaidV3TypeArmAnchor(_v3TypeArmR, _v3TypeArmRMove, _v3TypeArmRRot, false);
            if (_v3TypeArmL != null)
            {
                _v3TypeArmL.Opacity = outgoingLayer;
                _v3TypeArmL.Visibility = Visibility.Visible;
            }
            if (_v3TypeArmR != null)
            {
                _v3TypeArmR.Opacity = outgoingLayer;
                _v3TypeArmR.Visibility = Visibility.Visible;
            }
            if (_v3ArmStableMove != null)
            {
                _v3ArmStableMove.Y = 1.1 * mousePress;
            }
            if (_v3ArmStable != null)
            {
                _v3ArmStable.Opacity = incomingLayer;
                _v3ArmStable.Visibility = Visibility.Visible;
            }
            if (_v3DeskMouse != null)
            {
                _v3DeskMouse.Opacity = outgoingLayer;
                _v3DeskMouse.Visibility = Visibility.Visible;
                if (_v3DeskMouseMove != null)
                {
                    // 静置与握持共用同一份实时位移，交叉淡入时也不会出现双鼠标或跳位。
                    _v3DeskMouseMove.X = _v3MouseFollowX;
                    _v3DeskMouseMove.Y = _v3MouseFollowY;
                }
            }
            if (_v3ArmMouse != null)
            {
                _v3ArmMouse.Opacity = 0;
                _v3ArmMouse.Visibility = Visibility.Collapsed;
            }

            PositionMaidV3MouseFx(_v3PadL, 206.5, 796.4, 4.8, 2.7);
            PositionMaidV3MouseFx(_v3PadR, 230.5, 787.8, 4.8, 2.7);
            PositionMaidV3MouseFx(_v3WheelHint, 215, 788.2, 2.1, 4.2);
            SetMaidV3PressShape(_v3PadL, holdL);
            SetMaidV3PressShape(_v3PadR, holdR);
            if (_v3WheelHint != null)
            {
                double wheelVisible = _v3WheelEnergy * reach;
                if (wheelVisible > 0.02)
                {
                    double e = Math.Min(1.0, _v3WheelEnergy);
                    _v3WheelHint.Visibility = Visibility.Visible;
                    _v3WheelHint.Opacity = 0.92 * Math.Min(1.0, wheelVisible * 1.7);
                    if (_v3WheelMove != null)
                        _v3WheelMove.Y = _v3WheelDir * 1.1 * (1.0 - e);
                }
                else
                {
                    _v3WheelHint.Opacity = 0;
                    _v3WheelHint.Visibility = Visibility.Collapsed;
                }
            }

            UpdateMaidV3Fx();
        }

        private void PositionMaidV3MouseFx(Ellipse shape, double designX, double designY, double w, double h)
        {
            if (shape == null) return;
            Point p = MaidV3CanvasToRoot(new Point(designX, designY));
            p.X += _v3MouseFollowX;
            p.Y += _v3MouseFollowY;
            shape.Margin = new Thickness(p.X - w / 2.0, p.Y - h / 2.0, 0, 0);
        }

        private static void SetMaidV3PressShape(Ellipse shape, double pressure)
        {
            if (shape == null) return;
            pressure = Math.Max(0, Math.Min(1, pressure));
            shape.Opacity = 0.92 * pressure;
            var st = shape.RenderTransform as ScaleTransform;
            if (st != null)
            {
                double s = 1.0 - 0.18 * pressure;
                st.ScaleX = s;
                st.ScaleY = s;
            }
        }

        private void UpdateMaidV3Fx()
        {
            if (_maidV3Fx == null) return;
            for (int i = _v3Glows.Count - 1; i >= 0; i--)
            {
                Rectangle r = _v3Glows[i].Key;
                double remain = _v3Glows[i].Value - _now;
                if (remain <= 0)
                {
                    _maidV3Fx.Children.Remove(r);
                    _v3Glows.RemoveAt(i);
                    continue;
                }
                double t = Math.Max(0, Math.Min(1, remain / 0.24));
                r.Opacity = 0.95 * t;
                TransformGroup group = r.RenderTransform as TransformGroup;
                if (group != null && group.Children.Count == 3)
                {
                    ScaleTransform st = group.Children[1] as ScaleTransform;
                    TranslateTransform press = group.Children[2] as TranslateTransform;
                    if (st != null) { double s = 0.97 + 0.03 * (1 - t); st.ScaleX = s; st.ScaleY = s; }
                    if (press != null) press.Y = 0.7 * t;
                }
            }
            for (int i = _v3Rings.Count - 1; i >= 0; i--)
            {
                Ellipse e = _v3Rings[i].Key;
                double remain = _v3Rings[i].Value - _now;
                if (remain <= 0)
                {
                    _maidV3Fx.Children.Remove(e);
                    _v3Rings.RemoveAt(i);
                    continue;
                }
                double t = Math.Max(0, Math.Min(1, remain / 0.30));
                e.Opacity = 0.95 * t;
                ScaleTransform st = e.RenderTransform as ScaleTransform;
                if (st != null) { double s = 0.72 + 0.38 * (1 - t); st.ScaleX = s; st.ScaleY = s; }
            }
        }

        private static Point MaidSrcToRoot(double sx, double sy)
        {
            return new Point(48 + sx * 0.33, 82 + sy * (300.0 / 909.0));
        }

        private Ellipse CreateMaidMouseGlow(double sx, double sy)
        {
            if (_maidFx == null) return null;
            Point p = MaidSrcToRoot(sx, sy);
            var glow = new Ellipse
            {
                Width = 16,
                Height = 10,
                Fill = new SolidColorBrush(Color.FromArgb(205, 255, 176, 42)),
                Stroke = new SolidColorBrush(Color.FromArgb(245, 255, 244, 190)),
                StrokeThickness = 1.1,
                Margin = new Thickness(p.X - 8, p.Y - 5, 0, 0),
                Visibility = Visibility.Collapsed,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(1, 1)
            };
            glow.Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(255, 176, 48),
                BlurRadius = 8,
                ShadowDepth = 0,
                Opacity = 0.85
            };
            _maidFx.Children.Add(glow);
            return glow;
        }

        private void SpawnMaidClickRing(bool rightButton)
        {
            if (_maidFx == null) return;
            Point p = _maidMouseReach > 0.25
                ? _maidMousePos
                : MaidSrcToRoot(rightButton ? 124 : 82, 735);
            var ring = new Ellipse
            {
                Width = 18,
                Height = 11,
                Fill = null,
                Stroke = new SolidColorBrush(Color.FromArgb(230, 255, 214, 92)),
                StrokeThickness = 2.0,
                Margin = new Thickness(p.X - 9, p.Y - 5.5, 0, 0),
                IsHitTestVisible = false,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(0.55, 0.55)
            };
            ring.Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(255, 170, 32),
                BlurRadius = 10,
                ShadowDepth = 0,
                Opacity = 0.9
            };
            _maidFx.Children.Add(ring);
            _maidRings.Add(new KeyValuePair<Ellipse, double>(ring, _now + 0.42));
        }

        private void AddMaidKeyGlow(Point center, double width, double height, bool accent)
        {
            if (_maidFx == null) return;
            width = Math.Max(7, Math.Min(34, width));
            height = Math.Max(5.5, Math.Min(13, height));
            var rect = new Rectangle
            {
                Width = width,
                Height = height,
                RadiusX = 2.2,
                RadiusY = 2.2,
                Fill = new SolidColorBrush(accent
                    ? Color.FromArgb(175, 255, 196, 74)
                    : Color.FromArgb(145, 255, 226, 132)),
                Stroke = new SolidColorBrush(Color.FromArgb(230, 255, 244, 190)),
                StrokeThickness = 0.9,
                Margin = new Thickness(center.X - width / 2, center.Y - height / 2, 0, 0),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(0.82, 0.82)
            };
            rect.Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(255, 178, 54),
                BlurRadius = 9,
                ShadowDepth = 0,
                Opacity = 0.9
            };
            _maidFx.Children.Add(rect);
            _maidGlows.Add(new KeyValuePair<Rectangle, double>(rect, _now + 0.24));
        }

        private void TriggerMaidTyping(bool left, int row, double power)
        {
            double y = row == 0 ? 328.0 : row == 2 ? 349.0 : 338.0;
            double x;
            if (left)
            {
                x = 169 + _rnd.NextDouble() * 22 - (row == 2 ? 4 : 0);
                _maidRowL = row;
                _maidTypePulseL = Math.Min(1.45, 0.85 + power * 0.45);
                _maidTypePhaseL += 1.7 + _rnd.NextDouble() * 0.8;
                _maidKeyL = new Point(x, y);
                _maidKeyLUntil = _now + 0.20 + Math.Min(0.08, power * 0.03);
            }
            else
            {
                x = 239 + _rnd.NextDouble() * 22 + (row == 2 ? 4 : 0);
                _maidRowR = row;
                _maidTypePulseR = Math.Min(1.45, 0.85 + power * 0.45);
                _maidTypePhaseR += 1.7 + _rnd.NextDouble() * 0.8;
                _maidKeyR = new Point(x, y);
                _maidKeyRUntil = _now + 0.20 + Math.Min(0.08, power * 0.03);
            }
        }

        private bool ApplySkin(string id, bool save)
        {
            if (Array.IndexOf(SkinIds, id) < 0) id = "default";
            if (IsPackSkin(id) && !IsSkinPackInstalled(id))
            {
                ShowBubble("皮肤包「" + SkinNameOf(id) + "」还没有安装，先打开皮肤包管理喵", 2.6);
                Dispatcher.BeginInvoke(new Action(ShowSkinPackWindow));
                return false;
            }
            _skin = id;
            _skinBack.Children.Clear();
            _skinBody.Children.Clear();
            _skinHead.Children.Clear();
            _skinProp.Children.Clear();
            _strapBrush.Color = Color.FromRgb(206, 64, 64);
            // v4.7 手臂与身体完全同色: 默认=毛色, 皮肤=衣身色, 任何状态都无轮廓边界
            _sleeveBrush.Color = Color.FromRgb(24, 24, 26);
            _sleeveEdge.Color = Color.FromRgb(24, 24, 26);
            _cuffL.Opacity = 0; _cuffR.Opacity = 0;
            _maid = false;
            _maidV3 = false;
            if (_maidRig != null) _maidRig.Visibility = Visibility.Collapsed;
            if (_maidV3Rig != null) _maidV3Rig.Visibility = Visibility.Collapsed;
            if (_maidArt != null) _maidArt.Visibility = Visibility.Collapsed;
            if (_maidSleepArt != null) _maidSleepArt.Visibility = Visibility.Collapsed;
            if (_maidHappyArt != null) _maidHappyArt.Visibility = Visibility.Collapsed;
            if (_maidTypeImgs != null)
            {
                foreach (Image ti in _maidTypeImgs)
                {
                    if (ti != null) { ti.Visibility = Visibility.Collapsed; ti.Opacity = 0; }
                }
            }
            Array.Clear(_maidTypeUntil, 0, _maidTypeUntil.Length);
            Array.Clear(_maidTypeOpacity, 0, _maidTypeOpacity.Length);
            if (_maidCuffL != null) _maidCuffL.Visibility = Visibility.Collapsed;
            if (_maidCuffR != null) _maidCuffR.Visibility = Visibility.Collapsed;
            if (_maidHandL != null) _maidHandL.Visibility = Visibility.Collapsed;
            if (_maidHandR != null) _maidHandR.Visibility = Visibility.Collapsed;
            if (_maidIrisL != null) _maidIrisL.Visibility = Visibility.Collapsed;
            if (_maidIrisR != null) _maidIrisR.Visibility = Visibility.Collapsed;
            if (_maidForearmL != null) _maidForearmL.Visibility = Visibility.Collapsed;
            if (_maidForearmR != null) _maidForearmR.Visibility = Visibility.Collapsed;
            if (_groundShadow != null) _groundShadow.Visibility = Visibility.Visible;
            if (_chairLayer != null) _chairLayer.Visibility = Visibility.Visible;
            if (_whiskerLayer != null) _whiskerLayer.Visibility = Visibility.Visible;
            if (_pawL != null)
            {
                _pawL.Fill = _furGrad;
                _pawR.Fill = _furGrad;
                _pawL.Stroke = null;
                _pawR.Stroke = null;
                _toesL.Fill = _furGrad;
                _toesR.Fill = _furGrad;
            }
            // v5.0 皮肤复位: 椅/挂绳/工牌/键盘变换/空格色
            _kuro = false;
            _chairCanvas.Visibility = Visibility.Visible;
            _strapPath.Visibility = Visibility.Visible;
            _strapClip.Visibility = Visibility.Visible;
            _badgeCanvas.Visibility = Visibility.Visible;
            _kbCanvas.RenderTransform = new RotateTransform(-2, 244, 335);
            _mainMouse.RenderTransform = CombineTransform(_mousePulse, new RotateTransform(-10, 67, 337), _mouseClickMove, _mouseMove);
            ApplyDeskTransform(false);
            if (_keyCaps.ContainsKey(0x20)) { _keyCaps[0x20].Fill = KeyOrange; _keyCaps[0x20].Tag = KeyOrange; }
            _earLiShape.Visibility = Visibility.Visible;
            _earRiShape.Visibility = Visibility.Visible;
            _nose.Visibility = Visibility.Visible;
            _mouthSmile.Visibility = Visibility.Visible;
            _mouthFrown.Visibility = Visibility.Visible;
            _catGroup.Visibility = Visibility.Visible;
            _armGroup.Visibility = Visibility.Visible;
            _kbCanvas.Visibility = Visibility.Visible;
            _kuroScene.Visibility = Visibility.Collapsed;
            _mainMouse.Visibility = Visibility.Visible;
            var white = Brushes.White;
            var ink = new SolidColorBrush(Color.FromRgb(38, 40, 46));
            var clothEdge = new SolidColorBrush(Color.FromRgb(206, 212, 222));
            var red = new SolidColorBrush(Color.FromRgb(212, 52, 52));
            switch (id)
            {
                case "maid":
                    // v11.0 高清立绘女仆: 整图包含角色、椅子、键盘和鼠标, 隐藏旧矢量场景
                    _maid = true;
                    if (_maidRig != null) _maidRig.Visibility = Visibility.Visible;
                    _groundShadow.Visibility = Visibility.Collapsed;
                    _chairLayer.Visibility = Visibility.Collapsed;
                    _catGroup.Visibility = Visibility.Collapsed;
                    _armGroup.Visibility = Visibility.Collapsed;
                    _kbCanvas.Visibility = Visibility.Collapsed;
                    _mainMouse.Visibility = Visibility.Collapsed;
                    _maidArt.Visibility = Visibility.Visible;
                    if (_maidDesk != null)
                    {
                        _maidDesk.Visibility = Visibility.Visible;
                        _maidDesk.RenderTransform = CombineTransform(_catBob);
                    }
                    if (_maidSleepArt != null)
                    {
                        _maidSleepArt.Visibility = Visibility.Collapsed;
                        _maidSleepArt.RenderTransform = CombineTransform(_catBob);
                    }
                    if (_maidHappyArt != null)
                    {
                        _maidHappyArt.Visibility = Visibility.Collapsed;
                        _maidHappyArt.RenderTransform = CombineTransform(_catBob);
                    }
                    if (_maidTypeImgs != null)
                    {
                        foreach (Image ti in _maidTypeImgs)
                        {
                            if (ti == null) continue;
                            ti.Visibility = Visibility.Collapsed;
                            ti.Opacity = 0;
                            ti.RenderTransform = CombineTransform(_catBob);
                        }
                    }
                    Array.Clear(_maidTypeUntil, 0, _maidTypeUntil.Length);
                    Array.Clear(_maidTypeOpacity, 0, _maidTypeOpacity.Length);
                    if (_maidCuffL != null)
                        _maidCuffL.Visibility = Visibility.Collapsed;
                    if (_maidCuffR != null)
                        _maidCuffR.Visibility = Visibility.Collapsed;
                    if (_maidHandL != null)
                        _maidHandL.Visibility = Visibility.Collapsed;
                    if (_maidHandR != null)
                        _maidHandR.Visibility = Visibility.Collapsed;
                    if (_maidIrisL != null)
                    {
                        _maidIrisL.Visibility = Visibility.Visible;
                        _maidIrisL.RenderTransform = CombineTransform(_catBob, _maidSlide, _maidEyeMoveL);
                    }
                    if (_maidIrisR != null)
                    {
                        _maidIrisR.Visibility = Visibility.Visible;
                        _maidIrisR.RenderTransform = CombineTransform(_catBob, _maidSlide, _maidEyeMoveR);
                    }
                    if (_maidForearmL != null)
                    {
                        _maidForearmL.Visibility = Visibility.Visible;
                        _maidForearmL.RenderTransform = CombineTransform(_catBob, _maidForearmScaleL, _maidForearmRotL, _maidForearmMoveL, _maidSlide);
                    }
                    if (_maidForearmR != null)
                    {
                        _maidForearmR.Visibility = Visibility.Visible;
                        _maidForearmR.RenderTransform = CombineTransform(_catBob, _maidForearmScaleR, _maidForearmRotR, _maidForearmMoveR, _maidSlide);
                    }
                    _maidArmLAngle = _maidArmRAngle = 0;
                    _maidArmLScale = _maidArmRScale = 1;
                    _maidArmLX = _maidArmLY = _maidArmRX = _maidArmRY = 0;
                    _maidKeyLUntil = _maidKeyRUntil = -10;
                    _maidTypePulseL = _maidTypePulseR = 0;
                    _maidMouseReach = 0;
                    _maidMouseGlowLUntil = _maidMouseGlowRUntil = -10;
                    _mTargetX = _mTargetY = _mOffX = _mOffY = 0;
                    if (_maidSlide != null) { _maidSlide.X = 0; _maidSlide.Y = 0; }
                    if (_maidFx != null)
                    {
                        for (int fi = 0; fi < _maidGlows.Count; fi++)
                            _maidFx.Children.Remove(_maidGlows[fi].Key);
                        _maidGlows.Clear();
                    }
                    if (_maidMouseGlowL != null) _maidMouseGlowL.Visibility = Visibility.Collapsed;
                    if (_maidMouseGlowR != null) _maidMouseGlowR.Visibility = Visibility.Collapsed;
                    for (int ri = 0; ri < _maidRings.Count; ri++)
                        _maidFx.Children.Remove(_maidRings[ri].Key);
                    _maidRings.Clear();
                    _maidArt.RenderTransform = CombineTransform(_catBob, _maidSlide);
                    break;
                case "maidv3":
                case "qiyu":
                case "miku":
                case "luo":
                    if (_v3BuiltSkin != id) BuildMaidV3Scene();
                    _maidV3 = true;
                    if (_maidV3Rig != null) _maidV3Rig.Visibility = Visibility.Visible;
                    if (_maidV3Fx != null)
                    {
                        // 只移除临时动画，保留左右键与滚轮的常驻贴边光节点。
                        for (int gi = 0; gi < _v3Glows.Count; gi++) _maidV3Fx.Children.Remove(_v3Glows[gi].Key);
                        for (int ri = 0; ri < _v3Rings.Count; ri++) _maidV3Fx.Children.Remove(_v3Rings[ri].Key);
                    }
                    _v3Glows.Clear();
                    _v3Rings.Clear();
                    _v3PulseL = _v3PulseR = 0;
                    _v3RowL = _v3RowR = 0;
                    _v3ClickL = _v3ClickR = _v3WheelEnergy = 0;
                    _v3ShotFxSeeded = false;
                    _v3HoldL = _v3HoldR = false;
                    _v3MouseReach = 0;
                    _v3WorkBlend = 0;
                    _v3BlinkUntil = 0;
                    _v3BlinkRepeatAt = 0;
                    _v3HeadTargetKey = "maidv3_head.png";
                    _v3HeadFadeStart = -10;
                    if (_v3Head != null)
                    {
                        BitmapImage normalHead = GetMaidV3HeadSource("maidv3_head.png");
                        if (normalHead != null) _v3Head.Source = normalHead;
                        _v3Head.Opacity = 1;
                        _v3Head.Visibility = Visibility.Visible;
                    }
                    if (_v3HeadFade != null) { _v3HeadFade.Opacity = 0; _v3HeadFade.Visibility = Visibility.Visible; }
                    _v3NextEar = _now + 2.2;
                    _v3EarStart = _v3EarUntil = 0;
                    _v3WasHappy = _v3WasMouseActive = false;
                    _v3NextIdlePose = _now + 3.5;
                    _v3IdlePoseStart = 0;
                    if (_v3BodyIdle != null) { _v3BodyIdle.Opacity = 0; _v3BodyIdle.Visibility = Visibility.Collapsed; }
                    if (_v3TypeBase != null) { _v3TypeBase.Opacity = 1; _v3TypeBase.Visibility = Visibility.Visible; }
                    if (_v3TypeArmL != null) { _v3TypeArmL.Opacity = 1; _v3TypeArmL.Visibility = Visibility.Visible; }
                    if (_v3TypeArmR != null) { _v3TypeArmR.Opacity = 1; _v3TypeArmR.Visibility = Visibility.Visible; }
                    if (_v3Body != null) { _v3Body.Opacity = 0; _v3Body.Visibility = Visibility.Collapsed; }
                    if (_v3BodyMouse != null) { _v3BodyMouse.Opacity = 0; _v3BodyMouse.Visibility = Visibility.Collapsed; }
                    if (_v3Keyboard != null) { _v3Keyboard.Opacity = 1; _v3Keyboard.Visibility = Visibility.Visible; }
                    if (_v3Tail != null) { _v3Tail.Opacity = 0; _v3Tail.Visibility = Visibility.Collapsed; }
                    if (_v3ArmL != null) { _v3ArmL.Opacity = 0; _v3ArmL.Visibility = Visibility.Collapsed; }
                    if (_v3ArmR != null) { _v3ArmR.Opacity = 0; _v3ArmR.Visibility = Visibility.Collapsed; }
                    if (_v3ArmMouse != null) { _v3ArmMouse.Opacity = 0; _v3ArmMouse.Visibility = Visibility.Collapsed; }
                    if (_v3ArmStable != null) { _v3ArmStable.Opacity = 0; _v3ArmStable.Visibility = Visibility.Collapsed; }
                    if (_v3DeskMouse != null) { _v3DeskMouse.Opacity = 1; _v3DeskMouse.Visibility = Visibility.Visible; }
                    if (_v3ArmMouseMove != null) { _v3ArmMouseMove.X = 0; _v3ArmMouseMove.Y = 0; }
                    if (_v3TypeArmLMove != null) { _v3TypeArmLMove.X = 0; _v3TypeArmLMove.Y = 0; }
                    if (_v3TypeArmRMove != null) { _v3TypeArmRMove.X = 0; _v3TypeArmRMove.Y = 0; }
                    if (_v3TypeArmLRot != null) _v3TypeArmLRot.Angle = 0;
                    if (_v3TypeArmRRot != null) _v3TypeArmRRot.Angle = 0;
                    if (_v3ArmStableMove != null) { _v3ArmStableMove.X = 0; _v3ArmStableMove.Y = 0; }
                    if (_v3DeskMouseMove != null) { _v3DeskMouseMove.X = 0; _v3DeskMouseMove.Y = 0; }
                    _v3NextBlink = _now + 1.6;
                    _groundShadow.Visibility = Visibility.Collapsed;
                    _chairLayer.Visibility = Visibility.Collapsed;
                    _catGroup.Visibility = Visibility.Collapsed;
                    _armGroup.Visibility = Visibility.Collapsed;
                    _kbCanvas.Visibility = Visibility.Collapsed;
                    _mainMouse.Visibility = Visibility.Collapsed;
                    break;
                case "kuro":
                    // v5.0 极简 kurocat 风: 无椅无工牌, 肚皮竖线, 3D 透视键盘, 空格绿闪
                    _kuro = true;
                    _chairCanvas.Visibility = Visibility.Collapsed;
                    _strapPath.Visibility = Visibility.Collapsed;
                    _strapClip.Visibility = Visibility.Collapsed;
                    _badgeCanvas.Visibility = Visibility.Collapsed;
                    _earLiShape.Visibility = Visibility.Collapsed;
                    _earRiShape.Visibility = Visibility.Collapsed;
                    _nose.Visibility = Visibility.Collapsed;
                    _mouthSmile.Visibility = Visibility.Collapsed;
                    _mouthFrown.Visibility = Visibility.Collapsed;
                    _catGroup.Visibility = Visibility.Collapsed;
                    _armGroup.Visibility = Visibility.Collapsed;
                    // v5.6 键盘/鼠标与柒嘿共用同一套
                    _kuroScene.Visibility = Visibility.Visible;
                    // v5.7 键鼠前移: 猫坐键盘后而非踩在键盘上(键鼠大小由 ApplyDeskTransform 统一处理)
                    ApplyDeskTransform(false);
                    for (int li = 0; li < 4; li++)
                        _skinBody.Children.Add(new ShapePath { Data = Geometry.Parse(string.Format(CultureInfo.InvariantCulture, "M {0},272 L {0},322", 178 + li * 18)), Stroke = new SolidColorBrush(Color.FromRgb(96, 96, 100)), StrokeThickness = 1.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round });
                    break;
            }
            // 换皮肤会重置部分画刷为默认, 这里重新应用自定义颜色与捏脸外形
            ApplyCustomColors();
            ApplyFaceShape();
            if (save) { SaveSettings(); Log("换职业皮肤 " + id); SyncMenuChecks(); }
            return true;
        }

        private static string SkinNameOf(string id)
        {
            for (int i = 0; i < SkinIds.Length; i++) if (SkinIds[i] == id) return SkinNames[i];
            return id;
        }

        // ---------- v11.0 黑猫女仆皮肤矢量层 ----------
        private static ShapePath MaidPath(Canvas layer, string data, Brush fill, Brush stroke = null, double thickness = 0)
        {
            var p = new ShapePath
            {
                Data = Geometry.Parse(data),
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = thickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round
            };
            layer.Children.Add(p);
            return p;
        }

        private static Ellipse MaidEllipse(Canvas layer, double x, double y, double w, double h, Brush fill, Brush stroke = null, double thickness = 0)
        {
            var e = new Ellipse
            {
                Width = w,
                Height = h,
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = thickness,
                Margin = new Thickness(x, y, 0, 0)
            };
            layer.Children.Add(e);
            return e;
        }

        private static void MaidBow(Canvas layer, double cx, double cy, double scale)
        {
            string left = string.Format(CultureInfo.InvariantCulture,
                "M {0:0.##},{1:0.##} C {2:0.##},{3:0.##} {4:0.##},{5:0.##} {6:0.##},{7:0.##} C {4:0.##},{8:0.##} {2:0.##},{9:0.##} {0:0.##},{1:0.##} Z",
                cx, cy, cx - 7 * scale, cy - 9 * scale, cx - 16 * scale, cy - 10 * scale, cx - 15 * scale, cy,
                cy + 9 * scale, cy + 10 * scale);
            string right = string.Format(CultureInfo.InvariantCulture,
                "M {0:0.##},{1:0.##} C {2:0.##},{3:0.##} {4:0.##},{5:0.##} {6:0.##},{7:0.##} C {4:0.##},{8:0.##} {2:0.##},{9:0.##} {0:0.##},{1:0.##} Z",
                cx, cy, cx + 7 * scale, cy - 9 * scale, cx + 16 * scale, cy - 10 * scale, cx + 15 * scale, cy,
                cy + 9 * scale, cy + 10 * scale);
            MaidPath(layer, left, MaidWhiteBrush, MaidLaceBrush, 1.4);
            MaidPath(layer, right, MaidWhiteBrush, MaidLaceBrush, 1.4);
            MaidEllipse(layer, cx - 3.2 * scale, cy - 3.2 * scale, 6.4 * scale, 6.4 * scale, MaidWhiteBrush, MaidLaceBrush, 1.2);
        }

        private void BuildMaidLayers()
        {
            BuildMaidBody();
            BuildMaidHead();
        }

        private void BuildMaidBody()
        {
            var b = _skinBody;

            // 脖颈与黑色连衣裙主体
            MaidEllipse(b, 190, 181, 32, 25, MaidSkinBrush, MaidSkinEdgeBrush, 1.1);
            MaidPath(b,
                "M 176,190 C 153,202 138,236 133,278 C 130,304 136,321 151,328 " +
                "C 180,338 232,338 261,328 C 276,321 282,304 279,278 " +
                "C 274,236 259,202 236,190 C 222,183 190,183 176,190 Z",
                MaidDressBrush, new SolidColorBrush(Color.FromRgb(15, 15, 20)), 2);

            // 白色荷叶肩领
            MaidPath(b,
                "M 176,190 C 187,202 197,207 206,207 C 202,217 189,222 177,215 " +
                "C 169,210 169,198 176,190 Z",
                MaidWhiteBrush, MaidLaceBrush, 1.5);
            MaidPath(b,
                "M 236,190 C 225,202 215,207 206,207 C 210,217 223,222 235,215 " +
                "C 243,210 243,198 236,190 Z",
                MaidWhiteBrush, MaidLaceBrush, 1.5);

            // 领口蝴蝶结、黑色颈带与铃铛
            MaidPath(b, "M 190,190 Q 206,198 222,190 L 222,198 Q 206,205 190,198 Z", MaidHairBrush);
            MaidBow(b, 206, 201, 0.72);
            MaidEllipse(b, 201.5, 207, 9, 8, MaidGoldBrush, new SolidColorBrush(Color.FromRgb(176, 112, 28)), 1.2);
            MaidPath(b, "M 203,211 L 209,211 M 206,214 L 206,217", null, new SolidColorBrush(Color.FromRgb(126, 78, 22)), 1.4);

            // 围裙肩带
            MaidPath(b, "M 181,199 L 191,202 L 185,253 L 174,250 Z", MaidWhiteBrush, MaidLaceBrush, 1.2);
            MaidPath(b, "M 231,202 L 241,199 L 248,250 L 237,253 Z", MaidWhiteBrush, MaidLaceBrush, 1.2);

            // 围裙主体与腰封
            MaidPath(b,
                "M 174,240 C 189,249 223,249 238,240 L 253,320 " +
                "C 226,331 186,331 159,320 Z",
                MaidWhiteBrush, MaidLaceBrush, 1.6);
            MaidPath(b,
                "M 170,234 Q 206,247 242,234 L 244,248 Q 206,261 168,248 Z",
                MaidWhiteBrush, MaidLaceBrush, 1.5);
            for (int i = 0; i < 9; i++)
            {
                double x = 171 + i * 8.8;
                MaidEllipse(b, x, 244 + Math.Sin(i * 0.8) * 1.2, 8.5, 7, MaidWhiteBrush, MaidLaceBrush, 1);
            }

            // 围裙口袋和裙摆细线
            MaidPath(b,
                "M 190,276 Q 206,282 222,276 L 222,296 Q 206,303 190,296 Z",
                new SolidColorBrush(Color.FromRgb(246, 243, 244)), MaidLaceBrush, 1.3);
            MaidPath(b, "M 171,286 Q 206,297 241,286 M 166,306 Q 206,319 246,306", null, MaidLaceBrush, 1.2);

            // 右侧后腰蝴蝶结
            MaidBow(b, 247, 249, 0.9);
        }

        private void BuildMaidHead()
        {
            var h = _skinHead;

            // 人类少女脸: 只覆盖猫头中下部, 顶部和两侧保留黑猫毛色作为发影
            MaidPath(h,
                "M 206,103 C 172,103 151,125 150,153 C 149,174 158,192 174,201 " +
                "C 188,209 224,209 238,201 C 254,192 263,174 262,153 " +
                "C 261,125 240,103 206,103 Z",
                MaidSkinBrush, MaidSkinEdgeBrush, 1.2);

            // 人类小耳朵(大部分被短发遮住, 只在发侧露出一点)
            MaidEllipse(h, 143, 146, 15, 21, MaidSkinBrush, MaidSkinEdgeBrush, 1.1);
            MaidEllipse(h, 254, 146, 15, 21, MaidSkinBrush, MaidSkinEdgeBrush, 1.1);
            MaidPath(h, "M 150,153 Q 155,158 151,164 M 262,153 Q 257,158 261,164", null, MaidSkinEdgeBrush, 1.3);

            // 黑色短发两侧包脸
            MaidPath(h,
                "M 151,136 C 141,158 143,190 157,208 C 164,217 178,215 180,204 " +
                "C 169,188 167,164 173,141 Z",
                MaidHairBrush);
            MaidPath(h,
                "M 261,136 C 271,158 269,190 255,208 C 248,217 234,215 232,204 " +
                "C 243,188 245,164 239,141 Z",
                MaidHairBrush);

            // 刘海: 圆钝发束, 不遮挡眼睛主体
            MaidPath(h,
                "M 145,140 C 149,106 174,91 206,91 C 238,91 263,106 267,140 " +
                "C 256,128 246,124 235,127 L 225,141 L 212,124 L 199,141 " +
                "L 186,124 L 173,140 C 163,134 154,134 145,140 Z",
                MaidHairBrush);
            MaidPath(h, "M 177,105 C 187,99 198,98 208,100", null, new SolidColorBrush(Color.FromRgb(54, 54, 64)), 2.2);
            MaidPath(h, "M 219,101 C 230,103 239,108 245,116", null, new SolidColorBrush(Color.FromRgb(42, 42, 50)), 1.8);

            // 白色荷叶边女仆发箍
            MaidPath(h,
                "M 158,101 C 158,88 170,81 184,84 C 195,78 217,78 228,84 " +
                "C 242,81 254,88 254,101 L 250,113 C 236,106 223,106 206,108 " +
                "C 189,106 176,106 162,113 Z",
                MaidWhiteBrush, MaidLaceBrush, 1.5);
            for (int i = 0; i < 10; i++)
            {
                double x = 160 + i * 9.2;
                MaidEllipse(h, x, 82 + Math.Sin(i * 0.9) * 1.5, 10.5, 10.5, MaidWhiteBrush, MaidLaceBrush, 1.1);
            }
            MaidBow(h, 160, 108, 0.82);
            MaidBow(h, 252, 108, 0.82);

            // 小巧人脸鼻嘴
            MaidPath(h, "M 203,164 Q 206,167 209,164", null, MaidSkinEdgeBrush, 1.7);
            MaidPath(h, "M 199,177 Q 206,184 213,177", null, MaidMouthBrush, 2.3);
        }

        // v7.8 键鼠模型无级缩放: 键盘以"上沿中点"为基准向下/左右涨缩(不会压到猫的肚子),
        //      鼠标同比例缩放并随放大向左让位, 爪子敲键位置由 KbToRoot 自动跟随
        private void ApplyDeskTransform(bool save)
        {
            double s = Math.Max(0.70, Math.Min(1.32, _kbScale));
            _kbScale = s;
            if (_kbScaleT == null) _kbScaleT = new ScaleTransform(s, s, 244, 304);
            _kbScaleT.ScaleX = s; _kbScaleT.ScaleY = s; _kbScaleT.CenterX = 244; _kbScaleT.CenterY = 304;
            if (_mouseScaleT == null) _mouseScaleT = new ScaleTransform(s, s, 67, 306);
            _mouseScaleT.ScaleX = s; _mouseScaleT.ScaleY = s; _mouseScaleT.CenterX = 67; _mouseScaleT.CenterY = 306;
            var kShift = _kuro ? new TranslateTransform(-29, -12) : new TranslateTransform(0, 0);
            _kbCanvas.RenderTransform = CombineTransform(_kbScaleT, new RotateTransform(-2, 244, 335), kShift);
            var mShift = _kuro ? new TranslateTransform(-29, -12) : new TranslateTransform(0, 0);
            _mouseMove.X = _mOffX - (s - 1) * 55;
            _mainMouse.RenderTransform = CombineTransform(_mouseScaleT, _mousePulse, new RotateTransform(-10, 67, 337), _mouseClickMove, _mouseMove, mShift);
            if (save) SaveSettings();
        }

        // ---------- v7.10 卡片式设置窗口(圆角深色卡片 + 自绘滑杆/圆片标签) ----------
        private static readonly Color CardText = Color.FromRgb(238, 240, 244);
        private static readonly Color CardSub = Color.FromRgb(146, 148, 158);
        private static readonly Color CardAccent = Color.FromRgb(255, 172, 64);
        private static readonly Color CardAccentSoft = Color.FromRgb(255, 200, 128);

        private static readonly string CardStyleXaml = @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
  <Style x:Key=""CardSlider"" TargetType=""Slider"">
    <Setter Property=""Height"" Value=""26""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""Slider"">
          <Grid>
            <Border Height=""8"" CornerRadius=""4"" Background=""{TemplateBinding Background}"" VerticalAlignment=""Center"" Margin=""1,0""/>
            <Track x:Name=""PART_Track"" Orientation=""Horizontal""
                   Maximum=""{TemplateBinding Maximum}"" Minimum=""{TemplateBinding Minimum}"" Value=""{TemplateBinding Value}"">
              <Track.DecreaseRepeatButton>
                <RepeatButton Command=""Slider.DecreaseLarge"" Focusable=""False"">
                  <RepeatButton.Template><ControlTemplate TargetType=""RepeatButton""><Border Background=""Transparent""/></ControlTemplate></RepeatButton.Template>
                </RepeatButton>
              </Track.DecreaseRepeatButton>
              <Track.IncreaseRepeatButton>
                <RepeatButton Command=""Slider.IncreaseLarge"" Focusable=""False"">
                  <RepeatButton.Template><ControlTemplate TargetType=""RepeatButton""><Border Background=""Transparent""/></ControlTemplate></RepeatButton.Template>
                </RepeatButton>
              </Track.IncreaseRepeatButton>
              <Track.Thumb>
                <Thumb Width=""18"" Height=""18"" Focusable=""False"">
                  <Thumb.Template>
                    <ControlTemplate TargetType=""Thumb"">
                      <Grid>
                        <Ellipse Fill=""#FFFFFF"" Opacity=""0.18""/>
                        <Ellipse Margin=""3"" Fill=""#FFAC40""/>
                      </Grid>
                    </ControlTemplate>
                  </Thumb.Template>
                </Thumb>
              </Track.Thumb>
            </Track>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key=""CardBtn"" TargetType=""Button"">
    <Setter Property=""Foreground"" Value=""#ECEEF2""/>
    <Setter Property=""FontSize"" Value=""12.5""/>
    <Setter Property=""Height"" Value=""30""/>
    <Setter Property=""Focusable"" Value=""False""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""Button"">
          <Border x:Name=""B"" CornerRadius=""9"" Background=""#2E3037"" BorderBrush=""#3C3E47"" BorderThickness=""1"" Padding=""12,0"">
            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True""><Setter TargetName=""B"" Property=""Background"" Value=""#3A3C45""/></Trigger>
            <Trigger Property=""IsPressed"" Value=""True""><Setter TargetName=""B"" Property=""Background"" Value=""#23252B""/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key=""CardBtnAccent"" TargetType=""Button"" BasedOn=""{StaticResource CardBtn}"">
    <Setter Property=""Foreground"" Value=""#241A0A""/>
    <Setter Property=""FontWeight"" Value=""SemiBold""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""Button"">
          <Border x:Name=""B"" CornerRadius=""9"" Background=""#FFAC40"" BorderBrush=""#FFC470"" BorderThickness=""1"" Padding=""12,0"">
            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True""><Setter TargetName=""B"" Property=""Background"" Value=""#FFBB63""/></Trigger>
            <Trigger Property=""IsPressed"" Value=""True""><Setter TargetName=""B"" Property=""Background"" Value=""#E99A2E""/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
</ResourceDictionary>";

        private void CardStyles(Window w)
        {
            var rd = (ResourceDictionary)System.Windows.Markup.XamlReader.Parse(CardStyleXaml);
            foreach (object k in rd.Keys) w.Resources[k] = rd[k];
        }

        // 无边框圆角卡片窗口: 可拖动, 右上角关闭, 自动贴着猫弹出
        private Window MakeCardWindow(string title, double wd, double ht)
        {
            var win = new Window
            {
                Title = title,
                Width = wd, Height = ht,
                WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent,
                ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, Topmost = true,
                WindowStartupLocation = WindowStartupLocation.Manual,
                FontFamily = new FontFamily("Microsoft YaHei")
            };
            var card = new Border
            {
                CornerRadius = new CornerRadius(18),
                Background = new SolidColorBrush(Color.FromArgb(248, 28, 29, 34)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(46, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 26, ShadowDepth = 5, Opacity = 0.42, Color = Colors.Black }
            };
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            var head = new Grid { Background = Brushes.Transparent, Margin = new Thickness(20, 15, 14, 2) };
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var titleTb = new TextBlock { Text = title, FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(CardText), VerticalAlignment = VerticalAlignment.Center };
            var closeTb = new TextBlock { Text = "✕", FontSize = 13, Foreground = new SolidColorBrush(CardSub), Cursor = Cursors.Hand, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 2, 0) };
            closeTb.MouseLeftButtonUp += delegate { win.Close(); };
            closeTb.MouseEnter += delegate { closeTb.Foreground = new SolidColorBrush(Color.FromRgb(255, 255, 255)); };
            closeTb.MouseLeave += delegate { closeTb.Foreground = new SolidColorBrush(CardSub); };
            Grid.SetColumn(titleTb, 0); Grid.SetColumn(closeTb, 1);
            head.Children.Add(titleTb); head.Children.Add(closeTb);
            head.MouseLeftButtonDown += delegate { try { win.DragMove(); } catch { } };
            var body = new StackPanel { Margin = new Thickness(20, 6, 20, 16) };
            Grid.SetRow(head, 0); Grid.SetRow(body, 1);
            grid.Children.Add(head); grid.Children.Add(body);
            card.Child = grid;
            win.Content = card;
            var wa = SystemParameters.WorkArea;
            win.Left = Math.Max(wa.Left + 10, Math.Min(Left - wd - 18, wa.Right - wd - 10));
            win.Top = Math.Max(wa.Top + 10, Math.Min(Top - 24, wa.Bottom - ht - 10));
            IntPtr panelHandle = IntPtr.Zero;
            win.SourceInitialized += delegate
            {
                panelHandle = new WindowInteropHelper(win).Handle;
                _panelHandles.Add(panelHandle);
            };
            win.Closed += delegate
            {
                if (panelHandle != IntPtr.Zero) _panelHandles.Remove(panelHandle);
            };
            return win;
        }

        private static StackPanel CardBody(Window w)
        {
            var card = w.Content as Border;
            var grid = card == null ? null : card.Child as Grid;
            return (grid == null || grid.Children.Count < 2) ? null : (StackPanel)grid.Children[1];
        }

        // 小圆片标签(可点): 页签 / 快速档位
        private Border MakeChip(string text, bool active, Action onClick)
        {
            var b = new Border
            {
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(12, 5, 12, 6),
                Margin = new Thickness(0, 0, 6, 0),
                Cursor = Cursors.Hand,
                Background = new SolidColorBrush(active ? Color.FromArgb(48, 255, 172, 64) : Color.FromArgb(255, 45, 46, 53)),
                BorderBrush = new SolidColorBrush(active ? CardAccent : Color.FromRgb(58, 60, 69)),
                BorderThickness = new Thickness(1)
            };
            b.Child = new TextBlock { Text = text, FontSize = 12, Foreground = new SolidColorBrush(active ? CardAccentSoft : Color.FromRgb(212, 214, 222)) };
            b.MouseLeftButtonUp += delegate { if (onClick != null) onClick(); };
            return b;
        }

        // v7.10 键鼠大小: 卡片窗口 + 自绘滑杆 + 快捷档位
        private void ShowDeskSize()
        {
            if (_kbWin != null) { try { _kbWin.Activate(); } catch { } return; }
            var win = MakeCardWindow("键鼠大小 · 无级调节", 336, 356);
            CardStyles(win);
            var body = CardBody(win);

            var bar = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 4, 0, 2) };
            _kbPct = new TextBlock { Text = ((int)Math.Round(_kbScale * 100)) + "%", FontSize = 30, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(CardAccent) };
            bar.Children.Add(_kbPct);
            bar.Children.Add(new TextBlock { Text = "键盘与鼠标大小", FontSize = 10.5, Foreground = new SolidColorBrush(CardSub), VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(8, 0, 0, 7) });
            body.Children.Add(bar);

            var sliderHolder = new Border { CornerRadius = new CornerRadius(11), Background = new SolidColorBrush(Color.FromRgb(40, 41, 48)), Padding = new Thickness(13, 9, 13, 9), Margin = new Thickness(0, 8, 0, 10) };
            _kbSlider = new Slider
            {
                Minimum = 0.70, Maximum = 1.32, Value = _kbScale,
                SmallChange = 0.01, LargeChange = 0.05,
                Background = new SolidColorBrush(Color.FromRgb(60, 62, 72)),
                Style = (Style)win.Resources["CardSlider"]
            };
            _kbSlider.ValueChanged += delegate
            {
                double v = Math.Round(_kbSlider.Value, 3);
                _kbScale = v;
                ApplyDeskTransform(false);
                if (_kbPct != null) _kbPct.Text = ((int)Math.Round(v * 100)) + "%";
            };
            _kbSlider.PreviewMouseWheel += delegate(object ss, MouseWheelEventArgs ee)
            {
                _kbSlider.Value = Math.Max(_kbSlider.Minimum, Math.Min(_kbSlider.Maximum, _kbSlider.Value + (ee.Delta > 0 ? 0.01 : -0.01)));
                ee.Handled = true;
            };
            sliderHolder.Child = _kbSlider;
            body.Children.Add(sliderHolder);

            body.Children.Add(new TextBlock { Text = "快捷档位", FontSize = 10.5, Foreground = new SolidColorBrush(CardSub), Margin = new Thickness(2, 0, 0, 6) });
            var wrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 4) };
            body.Children.Add(wrap);
            int[] presets = new int[] { 80, 90, 100, 110, 120, 132 };
            foreach (int p in presets)
            {
                int pv = p;
                bool on = Math.Abs(_kbScale - pv / 100.0) < 0.004;
                wrap.Children.Add(MakeChip(pv + "%", on, delegate { _kbSlider.Value = pv / 100.0; }));
            }
            body.Children.Add(new TextBlock { Text = "拖滑杆或用滚轮 1% 微调 · 松手即生效并自动记住", FontSize = 10, Foreground = new SolidColorBrush(CardSub), Margin = new Thickness(2, 6, 0, 10) });

            var foot = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var bReset = new Button { Content = "恢复默认 100%", Height = 32, Margin = new Thickness(0, 0, 8, 0), Style = (Style)win.Resources["CardBtn"] };
            bReset.Click += delegate { _kbSlider.Value = 1.0; };
            var bDone = new Button { Content = "完成", Width = 84, Height = 32, Style = (Style)win.Resources["CardBtnAccent"] };
            bDone.Click += delegate { win.Close(); };
            foot.Children.Add(bReset); foot.Children.Add(bDone);
            body.Children.Add(foot);

            win.Closed += delegate { _kbWin = null; _kbSlider = null; _kbPct = null; SaveSettings(); Log("键鼠大小 " + (_kbScale * 100).ToString("0") + "%"); };
            _kbWin = win;
            win.Show();
        }

        // ---------- v7.10 调色板 ----------
        private int _colorTarget;                 // 0 毛色 / 1 眼睛 / 2 内耳
        private WrapPanel _cpWrap;
        private StackPanel _cpTabRow;
        private Ellipse _cpPreview;
        private TextBlock _cpHex, _cpHueN, _cpSatN, _cpValN;
        private Slider _cpHue, _cpSat, _cpVal;
        private readonly List<Border> _cpChips = new List<Border>();
        private readonly List<Color> _cpChipColors = new List<Color>();
        private bool _cpSync;

        private static readonly Color[] FurSwatches = new Color[]
        {
            Color.FromRgb(26, 26, 29), Color.FromRgb(16, 16, 18), Color.FromRgb(52, 54, 60), Color.FromRgb(74, 78, 88),
            Color.FromRgb(96, 120, 150), Color.FromRgb(140, 148, 162), Color.FromRgb(232, 232, 234), Color.FromRgb(226, 216, 198),
            Color.FromRgb(224, 196, 168), Color.FromRgb(226, 140, 62), Color.FromRgb(168, 108, 56), Color.FromRgb(112, 76, 54)
        };
        private static readonly string[] FurSwatchNames = new string[]
        {
            "玄猫黑", "曜石黑", "碳灰", "铁灰", "蓝灰", "雾银", "雪白", "米白", "浅杏", "蜜橘", "焦糖", "栗棕"
        };
        private static readonly Color[] EyeSwatches = new Color[]
        {
            Color.FromRgb(198, 217, 78), Color.FromRgb(240, 230, 72), Color.FromRgb(245, 160, 48), Color.FromRgb(240, 120, 56),
            Color.FromRgb(88, 200, 120), Color.FromRgb(120, 214, 190), Color.FromRgb(70, 170, 226), Color.FromRgb(150, 204, 240),
            Color.FromRgb(168, 120, 226), Color.FromRgb(232, 96, 140), Color.FromRgb(226, 72, 64), Color.FromRgb(178, 182, 190)
        };
        private static readonly string[] EyeSwatchNames = new string[]
        {
            "青柠", "柠檬", "金橘", "橙红", "翡翠", "薄荷", "湖水", "冰蓝", "紫罗兰", "玫红", "朱红", "银灰"
        };
        private static readonly Color[] EarSwatches = new Color[]
        {
            Color.FromRgb(196, 108, 120), Color.FromRgb(206, 128, 138), Color.FromRgb(236, 168, 158), Color.FromRgb(228, 132, 110),
            Color.FromRgb(196, 150, 180), Color.FromRgb(226, 214, 204), Color.FromRgb(224, 196, 168), Color.FromRgb(196, 206, 226)
        };
        private static readonly string[] EarSwatchNames = new string[]
        {
            "玫瑰粉", "莓粉", "蜜桃粉", "珊瑚", "藕荷", "米白", "浅杏", "雾蓝"
        };

        private static Color HsvToRgb(double h, double s, double v)
        {
            h = ((h % 360) + 360) % 360;
            s = Math.Max(0, Math.Min(1, s)); v = Math.Max(0, Math.Min(1, v));
            double c = v * s;
            double x = c * (1 - Math.Abs(((h / 60.0) % 2) - 1));
            double m = v - c;
            double r = 0, g = 0, b = 0;
            if (h < 60) { r = c; g = x; }
            else if (h < 120) { r = x; g = c; }
            else if (h < 180) { g = c; b = x; }
            else if (h < 240) { g = x; b = c; }
            else if (h < 300) { r = x; b = c; }
            else { r = c; b = x; }
            return Color.FromRgb((byte)Math.Round((r + m) * 255), (byte)Math.Round((g + m) * 255), (byte)Math.Round((b + m) * 255));
        }

        private static void RgbToHsv(Color c, out double h, out double s, out double v)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double mx = Math.Max(r, Math.Max(g, b)), mn = Math.Min(r, Math.Min(g, b));
            double d = mx - mn;
            v = mx; s = mx <= 0.0001 ? 0 : d / mx; h = 0;
            if (d > 0.0001)
            {
                if (mx == r) h = 60 * (((g - b) / d) % 6);
                else if (mx == g) h = 60 * (((b - r) / d) + 2);
                else h = 60 * (((r - g) / d) + 4);
            }
            if (h < 0) h += 360;
        }

        private static string HexOf(Color c)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
        }

        private Color ColorOfTarget(int t)
        {
            if (t == 1) return _cfEye ?? (_kuro ? DefEyeKuro : DefEyeHei);
            if (t == 2) return _cfEar ?? DefEar;
            return _cfFur ?? (_kuro ? DefFurKuro : DefFurHei);
        }

        private void ApplyTargetColor(int t, Color c)
        {
            if (t == 1) _cfEye = c;
            else if (t == 2) _cfEar = c;
            else _cfFur = c;
            ApplyCustomColors();
        }

        private void ResetTargetColor(int t)
        {
            if (t == 1) _cfEye = null;
            else if (t == 2) _cfEar = null;
            else _cfFur = null;
            ApplyCustomColors();
        }

        private static Brush HueBar()
        {
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0.5), EndPoint = new Point(1, 0.5) };
            for (int i = 0; i <= 6; i++) g.GradientStops.Add(new GradientStop(HsvToRgb(i * 60, 1, 1), i / 6.0));
            return g;
        }

        private Brush SatBar()
        {
            double h = _cpHue == null ? 0 : _cpHue.Value;
            double v = _cpVal == null ? 1 : Math.Max(0.25, _cpVal.Value / 100.0);
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0.5), EndPoint = new Point(1, 0.5) };
            g.GradientStops.Add(new GradientStop(HsvToRgb(h, 0, v), 0));
            g.GradientStops.Add(new GradientStop(HsvToRgb(h, 1, v), 1));
            return g;
        }

        private Brush ValBar()
        {
            double h = _cpHue == null ? 0 : _cpHue.Value;
            double s = _cpSat == null ? 1 : Math.Max(0.2, _cpSat.Value / 100.0);
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0.5), EndPoint = new Point(1, 0.5) };
            g.GradientStops.Add(new GradientStop(HsvToRgb(h, s, 0.06), 0));
            g.GradientStops.Add(new GradientStop(HsvToRgb(h, s, 1), 1));
            return g;
        }

        private StackPanel SliderRow(Window win, string label, double mn, double mx, Brush bar, out Slider s, out TextBlock num)
        {
            var head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var lb = new TextBlock { Text = label, FontSize = 11, Foreground = new SolidColorBrush(CardSub) };
            num = new TextBlock { Text = "", FontSize = 11, Foreground = new SolidColorBrush(CardSub), HorizontalAlignment = HorizontalAlignment.Right };
            Grid.SetColumn(lb, 0); Grid.SetColumn(num, 1);
            head.Children.Add(lb); head.Children.Add(num);
            s = new Slider { Minimum = mn, Maximum = mx, Background = bar, Style = (Style)win.Resources["CardSlider"], Margin = new Thickness(0, 2, 0, 0) };
            Slider cap = s;
            s.PreviewMouseWheel += delegate(object a, MouseWheelEventArgs e)
            {
                cap.Value = Math.Max(cap.Minimum, Math.Min(cap.Maximum, cap.Value + (e.Delta > 0 ? 1 : -1)));
                e.Handled = true;
            };
            var p = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
            p.Children.Add(head); p.Children.Add(s);
            return p;
        }

        private void UpdateColorPreview(Color c)
        {
            if (_cpPreview != null) _cpPreview.Fill = new SolidColorBrush(c);
            if (_cpHex != null) _cpHex.Text = HexOf(c);
            if (_cpHueN != null && _cpHue != null) _cpHueN.Text = ((int)Math.Round(_cpHue.Value)) + "°";
            if (_cpSatN != null && _cpSat != null) _cpSatN.Text = ((int)Math.Round(_cpSat.Value)) + "%";
            if (_cpValN != null && _cpVal != null) _cpValN.Text = ((int)Math.Round(_cpVal.Value)) + "%";
        }

        private void MarkSelectedSwatch(Color c)
        {
            for (int i = 0; i < _cpChips.Count; i++)
            {
                bool on = _cpChipColors[i] == c;
                _cpChips[i].BorderThickness = new Thickness(on ? 2 : 1);
                _cpChips[i].BorderBrush = new SolidColorBrush(on ? CardAccent : Color.FromArgb(52, 255, 255, 255));
            }
        }

        private void SyncColorSliders()
        {
            if (_cpHue == null) return;
            _cpSync = true;
            Color c = ColorOfTarget(_colorTarget);
            double h, s, v;
            RgbToHsv(c, out h, out s, out v);
            _cpHue.Value = h;
            _cpSat.Value = s * 100;
            _cpVal.Value = v * 100;
            _cpSat.Background = SatBar();
            _cpVal.Background = ValBar();
            UpdateColorPreview(c);
            MarkSelectedSwatch(c);
            _cpSync = false;
        }

        // 拖色相时若当前色太黑太灰, 自动补一点饱和/亮度, 免得"怎么拖都不变色"
        private void OnHueChanged()
        {
            if (_cpSync || _cpHue == null) return;
            if (_cpSat.Value < 35 || _cpVal.Value < 18)
            {
                _cpSync = true;
                if (_cpSat.Value < 35) _cpSat.Value = Math.Max(_cpSat.Value, 45);
                if (_cpVal.Value < 18) _cpVal.Value = 26;
                _cpSync = false;
            }
            OnColorSliderChanged();
        }

        private void OnColorSliderChanged()
        {
            if (_cpSync || _cpHue == null) return;
            Color c = HsvToRgb(_cpHue.Value, _cpSat.Value / 100.0, _cpVal.Value / 100.0);
            ApplyTargetColor(_colorTarget, c);
            _cpSync = true;
            _cpSat.Background = SatBar();
            _cpVal.Background = ValBar();
            UpdateColorPreview(c);
            MarkSelectedSwatch(c);
            _cpSync = false;
        }

        private void RebuildColorTabs()
        {
            if (_cpTabRow == null) return;
            _cpTabRow.Children.Clear();
            string[] names = new string[] { "毛色", "眼睛", "内耳" };
            for (int i = 0; i < 3; i++)
            {
                int t = i;
                _cpTabRow.Children.Add(MakeChip(names[i], t == _colorTarget, delegate
                {
                    if (_colorTarget == t) return;
                    _colorTarget = t;
                    RebuildColorTabs(); RebuildColorSwatches(); SyncColorSliders();
                }));
            }
        }

        private void RebuildColorSwatches()
        {
            if (_cpWrap == null) return;
            _cpWrap.Children.Clear(); _cpChips.Clear(); _cpChipColors.Clear();
            Color[] cols = _colorTarget == 1 ? EyeSwatches : (_colorTarget == 2 ? EarSwatches : FurSwatches);
            string[] names = _colorTarget == 1 ? EyeSwatchNames : (_colorTarget == 2 ? EarSwatchNames : FurSwatchNames);
            for (int i = 0; i < cols.Length; i++)
            {
                Color c = cols[i];
                var b = new Border
                {
                    Width = 30, Height = 30,
                    CornerRadius = new CornerRadius(9),
                    Margin = new Thickness(0, 0, 6, 6),
                    Background = new SolidColorBrush(c),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(52, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Cursor = Cursors.Hand,
                    ToolTip = names[i]
                };
                b.MouseLeftButtonUp += delegate
                {
                    ApplyTargetColor(_colorTarget, c);
                    SyncColorSliders();
                    SaveSettings();
                };
                _cpWrap.Children.Add(b);
                _cpChips.Add(b);
                _cpChipColors.Add(c);
            }
        }

        // 打开调色板; target: 0 毛色 / 1 眼睛 / 2 内耳
        private void ShowColorPanel(int target)
        {
            if (_colorWin != null)
            {
                try { _colorWin.Activate(); } catch { }
                if (target >= 0 && target != _colorTarget)
                {
                    _colorTarget = target;
                    RebuildColorTabs(); RebuildColorSwatches(); SyncColorSliders();
                }
                return;
            }
            _colorTarget = target < 0 ? 0 : target;
            var win = MakeCardWindow("调色板 · 柒嘿", 342, 500);
            CardStyles(win);
            var body = CardBody(win);

            _cpTabRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 14) };
            body.Children.Add(_cpTabRow);

            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
            _cpPreview = new Ellipse { Width = 40, Height = 40 };
            var holder = new Border { CornerRadius = new CornerRadius(13), Background = new SolidColorBrush(Color.FromRgb(44, 45, 52)), Padding = new Thickness(7), Margin = new Thickness(0, 0, 13, 0) };
            holder.Child = _cpPreview;
            row.Children.Add(holder);
            var vc = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            _cpHex = new TextBlock { Text = "#FFFFFF", FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(CardText) };
            vc.Children.Add(_cpHex);
            vc.Children.Add(new TextBlock { Text = "点色块或拖滑杆，猫身上立刻变色", FontSize = 10.5, Foreground = new SolidColorBrush(CardSub), Margin = new Thickness(0, 4, 0, 0) });
            row.Children.Add(vc);
            body.Children.Add(row);

            _cpWrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 2) };
            body.Children.Add(_cpWrap);

            body.Children.Add(new TextBlock { Text = "细调", FontSize = 10.5, Foreground = new SolidColorBrush(CardSub), Margin = new Thickness(2, 6, 0, 4) });
            body.Children.Add(SliderRow(win, "色相", 0, 359, HueBar(), out _cpHue, out _cpHueN));
            body.Children.Add(SliderRow(win, "饱和度", 0, 100, SatBar(), out _cpSat, out _cpSatN));
            body.Children.Add(SliderRow(win, "明度", 0, 100, ValBar(), out _cpVal, out _cpValN));

            RoutedPropertyChangedEventHandler<double> onSlide = delegate(object os, RoutedPropertyChangedEventArgs<double> oe) { OnColorSliderChanged(); };
            _cpHue.ValueChanged += delegate(object os, RoutedPropertyChangedEventArgs<double> oe) { OnHueChanged(); };
            _cpSat.ValueChanged += onSlide;
            _cpVal.ValueChanged += onSlide;

            var foot = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
            var bReset = new Button { Content = "恢复本项默认", Height = 32, Margin = new Thickness(0, 0, 8, 0), Style = (Style)win.Resources["CardBtn"] };
            bReset.Click += delegate { ResetTargetColor(_colorTarget); SyncColorSliders(); SaveSettings(); };
            var bDone = new Button { Content = "完成", Width = 84, Height = 32, Style = (Style)win.Resources["CardBtnAccent"] };
            bDone.Click += delegate { win.Close(); };
            foot.Children.Add(bReset); foot.Children.Add(bDone);
            body.Children.Add(foot);

            win.Closed += delegate
            {
                _colorWin = null; _cpWrap = null; _cpTabRow = null; _cpPreview = null;
                _cpChips.Clear(); _cpChipColors.Clear();
                _cpHue = null; _cpSat = null; _cpVal = null; _cpHueN = null; _cpSatN = null; _cpValN = null;
                _menuKeepAlive = false; _menuKeepItem = null;
                SaveSettings();
                Log("调色 毛色" + HexOf(ColorOfTarget(0)) + " 眼睛" + HexOf(ColorOfTarget(1)) + " 内耳" + HexOf(ColorOfTarget(2)));
            };
            _colorWin = win;
            RebuildColorTabs();
            RebuildColorSwatches();
            SyncColorSliders();
            // 记录当前展开的顶级菜单, 仅用于调色板首次出现的定位
            foreach (object o in _menu.Items)
            {
                var tmi = o as MenuItem;
                if (tmi != null && tmi.IsSubmenuOpen) { _menuKeepItem = tmi; break; }
            }
            // 调色板正常激活、直接接收点击(不再用 NOACTIVATE+鼠标钩子转发,
            // 那套机制在菜单鼠标捕获下会被 WPF 抑制, 导致点不动看似卡住)
            _menuKeepAlive = false;
            PositionPanelBesideMenu(win, 342, 500); // 定位到子菜单外侧, 避免与左侧子菜单重叠
            win.Show();
            try { win.Activate(); } catch { }
            // 调色板已激活, 立即关闭菜单并释放鼠标捕获, 之后点击直接到达调色板, 不再走钩子转发
            // 先清 sticky, 否则 Closed 处理器会把菜单按原位置重新打开
            _menuSticky = false;
            try { _menu.IsOpen = false; } catch { }
            _menuKeepItem = null;
        }

        // v7.10 菜单点选后不收起: 记下点击位置, 菜单被系统关掉时立刻在同一点重新打开
        private bool _menuSticky;
        private Point _menuAnchor;
        // 功能窗口(调色板/管家等)打开期间保持菜单链: 捕获丢失后立即重新捕获并恢复展开
        private bool _menuKeepAlive;
        private MenuItem _menuKeepItem;
        // 句柄分类: 功能窗口(调色板/管家等)与菜单 Popup 窗口
        private HashSet<IntPtr> _panelHandles = new HashSet<IntPtr>();
        private HashSet<IntPtr> _menuPopupHandles = new HashSet<IntPtr>();
        // 转发一次点击到功能窗口: 目标句柄与按键(0=左 1=右)
        private IntPtr _forwardTarget;
        private int _forwardButton;
        private HashSet<MenuItem> _diagSubItems = new HashSet<MenuItem>();

        private MenuItem Stay(MenuItem it, Action act)
        {
            it.StaysOpenOnClick = true;
            DateTime last = DateTime.MinValue;
            // 只挂 Click: WPF 要求鼠标在同一菜单项上按下并松开才触发, 可避免
            // "按下父项展开子菜单、松开瞬间命中刚出现的子项"造成的误触;
            // 不再用 PreviewMouseLeftButtonUp(它不区分按下位置, 极易误触)
            it.Click += delegate
            {
                DateTime now = DateTime.Now;
                if (last != DateTime.MinValue && (now - last).TotalMilliseconds < 160) return;
                last = now;
                try { _menuSticky = true; } catch { }
                try { if (act != null) act(); } catch { }
            };
            return it;
        }

        private Point MenuScreenPoint()
        {
            POINT cp;
            GetCursorPos(out cp);
            return new Point(cp.X, cp.Y);
        }

        // 菜单相对小猫定位(而非鼠标点): 优先出现在猫头顶上方、水平居中,
        // 上方/两侧放不下时自动换位置并做屏幕边界钳制
        private Point ComputeMenuAnchor()
        {
            Point topLeft = PointToScreen(new Point(0, 0));
            double catW = ActualWidth, catH = ActualHeight;
            // 可见菜单约 335x329, 模板右下各有 14px 阴影边距, 再留安全余量, 避免触发 WPF 自动重定位
            const double menuW = 368, menuH = 348;
            Rect wa = SystemParameters.WorkArea;
            double x = topLeft.X + catW / 2.0 - menuW / 2.0;
            double y = topLeft.Y - menuH - 8; // 优先头顶上方
            if (x < wa.Left + 6) x = wa.Left + 6;
            if (x + menuW > wa.Right - 6) x = wa.Right - menuW - 6;
            if (y < wa.Top + 6) y = topLeft.Y + catH + 8; // 上方放不下 -> 猫下方
            if (y + menuH > wa.Bottom - 6) y = wa.Bottom - menuH - 6;
            return new Point(x, y);
        }

        private void ReopenStickyMenu()
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                try { Activate(); } catch { }
                // 等这次弹出被系统彻底收尾后, 再按原位置重开(避免同一个消息循环里开不出来)
                var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(130) };
                t.Tick += delegate
                {
                    t.Stop();
                    try
                    {
                        if (_menu == null) return;
                        _menu.Placement = System.Windows.Controls.Primitives.PlacementMode.AbsolutePoint;
                        _menu.PlacementTarget = _root;
                        _menu.HorizontalOffset = _menuAnchor.X;
                        _menu.VerticalOffset = _menuAnchor.Y;
                        _menu.IsOpen = true;
                    }
                    catch { }
                };
                t.Start();
            }), DispatcherPriority.Background);
        }

        private Point KbToRoot(Point p)
        {
            return _kbCanvas.RenderTransform.Transform(p);
        }

        // 旧矢量键盘按“面向猫”的反向左右布局绘制; 高清女仆键盘是正常观看视角, X 轴需要镜像。
        // 两套键盘的透视/行距也不同, 这里统一映射到女仆盘面。
        private static Point MapMaidDeskPoint(Point p)
        {
            return new Point(237 - (p.X - 244) * 1.02, 338 + (p.Y - 332) * 1.18);
        }

        // 女仆立绘键盘是 AI 绘制的非标准透视盘面。字母键按源图像素逐行标定，
        // 再统一换算到 420×400 的 WPF 根画布；这比复用旧矢量键盘更接近画面。
        private static bool TryMaidLetterTarget(uint vk, out Point root, out bool leftHand)
        {
            root = new Point();
            leftHand = false;
            if (vk < 0x41 || vk > 0x5A) return false;
            char ch = (char)vk;
            string q = "QWERTYUIOP";
            string a = "ASDFGHJKL";
            string z = "ZXCVBNM";
            double sx, sy;
            int index;
            if ((index = q.IndexOf(ch)) >= 0)
            {
                sx = 322 + index * 43.5; sy = 746;
            }
            else if ((index = a.IndexOf(ch)) >= 0)
            {
                sx = 363 + index * 43.5; sy = 778;
            }
            else if ((index = z.IndexOf(ch)) >= 0)
            {
                sx = 326 + index * 43.5; sy = 810;
            }
            else return false;

            leftHand = "QWERTASDFGZXCVB".IndexOf(ch) >= 0;
            root = new Point(48 + sx * 0.33, 82 + sy * (300.0 / 909.0));
            return true;
        }

        // 女仆姿势帧按上排/基准排/下排粗分; 非字母键回到基准排, 空格使用靠前的下排姿势。
        private static int MaidKeyRow(uint vk)
        {
            if (vk == 0x20) return 2;
            if ((vk >= 0x30 && vk <= 0x39) ||
                vk == 'Q' || vk == 'W' || vk == 'E' || vk == 'R' || vk == 'T' ||
                vk == 'Y' || vk == 'U' || vk == 'I' || vk == 'O' || vk == 'P')
                return 0;
            if (vk == 'Z' || vk == 'X' || vk == 'C' || vk == 'V' ||
                vk == 'B' || vk == 'N' || vk == 'M')
                return 2;
            return 1;
        }

        private void TriggerMaidPose(int index, double until)
        {
            if (_maidTypeUntil == null || index < 0 || index >= _maidTypeUntil.Length) return;
            for (int i = 0; i < _maidTypeUntil.Length; i++)
                if (i != index) _maidTypeUntil[i] = 0;
            _maidTypeUntil[index] = until;
        }

        // v5.6 根坐标 -> 呆猫场景局部坐标(_kuroScene = 0.9 缩放 + (21,2) 平移)
        private Point RootToKuro(Point p)
        {
            return new Point((p.X - 21) / 0.9, (p.Y - 2) / 0.9);
        }

        // ---------- v1.0.0 自动更新(GitHub Releases: 自动检测 + 一键更新) ----------
        private const string AppVer = "1.3.17";
        private const string GithubApi = "https://api.github.com/repos/xiaowu-fox/qihei-typing-cat/releases?per_page=30";
        private const string GithubPage = "https://github.com/xiaowu-fox/qihei-typing-cat/releases/latest";
        private string _skipVer = "";
        private UpdateInfo _pendingUpdate;
        private Window _updateWin;

        private class UpdateInfo
        {
            public string Tag;
            public string Title;
            public string Notes;
            public string Published;
            public string ZipUrl;
            public long ZipSize;
        }

        // 语义化版本比较: 去掉前导 v, 按点分段逐段数字比较; a>b 返回 1, 相等 0, a<b -1
        private static int CompareSemVer(string a, string b)
        {
            Func<string, int[]> parse = delegate(string s)
            {
                if (s == null) return new int[0];
                string t = s.Trim();
                if (t.StartsWith("v", StringComparison.OrdinalIgnoreCase)) t = t.Substring(1);
                var parts = new List<int>();
                foreach (string seg in t.Split('.'))
                {
                    int n;
                    int.TryParse(Regex.Match(seg, @"\d+").Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out n);
                    parts.Add(n);
                }
                return parts.ToArray();
            };
            int[] x = parse(a), y = parse(b);
            int len = Math.Max(x.Length, y.Length);
            for (int i = 0; i < len; i++)
            {
                int xv = i < x.Length ? x[i] : 0;
                int yv = i < y.Length ? y[i] : 0;
                if (xv != yv) return xv > yv ? 1 : -1;
            }
            return 0;
        }

        private void CheckUpdate(bool silent)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                UpdateInfo info = null;
                Exception fail = null;
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(GithubApi);
                    req.UserAgent = "QiheiTypingCat-Updater";
                    req.Timeout = 20000;
                    string json;
                    using (var resp = (HttpWebResponse)req.GetResponse())
                    using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                        json = sr.ReadToEnd();
                    var docList = new JavaScriptSerializer().Deserialize<object[]>(json);
                    if (docList == null) throw new Exception("返回内容无法解析");
                    // 只认主程序的语义化版本 Release（如 v1.3.14）；皮肤包 Release（skins-v1 等）不触发主程序更新弹窗。
                    Dictionary<string, object> best = null;
                    foreach (object item in docList)
                    {
                        var d = item as Dictionary<string, object>;
                        if (d == null) continue;
                        bool draft = d.ContainsKey("draft") && d["draft"] is bool && (bool)d["draft"];
                        bool pre = d.ContainsKey("prerelease") && d["prerelease"] is bool && (bool)d["prerelease"];
                        if (draft || pre) continue;
                        string rawTag = (d.ContainsKey("tag_name") && d["tag_name"] != null ? d["tag_name"] : "").ToString().Trim();
                        string norm = rawTag.StartsWith("v", StringComparison.OrdinalIgnoreCase) ? rawTag.Substring(1) : rawTag;
                        if (!Regex.IsMatch(norm, @"^\d+(\.\d+){1,3}$")) continue;
                        if (best == null || CompareSemVer(norm, (best.ContainsKey("tag_name") ? best["tag_name"] : "").ToString()) > 0) best = d;
                    }
                    if (best == null) throw new Exception("未找到程序版本发布");
                    var doc = best;
                    info = new UpdateInfo
                    {
                        Tag = (doc.ContainsKey("tag_name") ? doc["tag_name"] : "").ToString(),
                        Title = doc.ContainsKey("name") && doc["name"] != null ? doc["name"].ToString() : "",
                        Notes = doc.ContainsKey("body") && doc["body"] != null ? doc["body"].ToString() : "",
                        Published = doc.ContainsKey("published_at") && doc["published_at"] != null ? doc["published_at"].ToString() : ""
                    };
                    if (info.Tag.StartsWith("v", StringComparison.OrdinalIgnoreCase)) info.Tag = info.Tag.Substring(1);
                    if (doc.ContainsKey("assets"))
                    {
                        var assets = doc["assets"] as System.Collections.ArrayList;
                        if (assets != null)
                        {
                            Dictionary<string, object> zipHit = null;
                            foreach (Dictionary<string, object> a in assets)
                            {
                                string an = a.ContainsKey("name") ? a["name"].ToString() : "";
                                if (!an.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
                                if (zipHit == null || an.IndexOf("Portable", StringComparison.OrdinalIgnoreCase) >= 0) zipHit = a;
                            }
                            if (zipHit != null)
                            {
                                info.ZipUrl = zipHit.ContainsKey("browser_download_url") ? zipHit["browser_download_url"].ToString() : "";
                                long sz;
                                if (zipHit.ContainsKey("size") && long.TryParse(zipHit["size"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out sz)) info.ZipSize = sz;
                            }
                        }
                    }
                    Log("更新检查完成: 远程 v" + info.Tag + " 本机 v" + AppVer);
                }
                catch (Exception ex) { fail = ex; Log("更新检查失败: " + ex.Message); }

                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (fail != null)
                    {
                        if (!silent)
                        {
                            ShowBubble("检查更新失败，可能是网络问题喵~", 3);
                            if (MessageBox.Show("检查更新失败：" + fail.Message + "\n\n是否打开 GitHub 发布页手动查看？", "检查更新",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            { try { Process.Start(GithubPage); } catch { } }
                        }
                        return;
                    }
                    if (CompareSemVer(info.Tag, AppVer) <= 0)
                    {
                        if (!silent) ShowBubble(_skinUpdateDot ? "主程序已是最新，皮肤包有新内容，去设置里看看喵~" : "已是最新版本 v" + AppVer + " 喵~", 2.5);
                        return;
                    }
                    if (info.Tag == _skipVer)
                    {
                        if (!silent) ShowBubble("该版本已被跳过，有更新版本会再提醒喵~", 2.5);
                        return;
                    }
                    _pendingUpdate = info;
                    if (_updateWin != null) { try { _updateWin.Activate(); } catch { } return; }
                    ShowUpdateWindow();
                }));
            });
        }

        // 更新窗口: 版本信息 + 更新日志 + 下载进度, 一键更新/跳过/稍后
        private void ShowUpdateWindow()
        {
            var info = _pendingUpdate;
            var winBg = new SolidColorBrush(Color.FromRgb(0x20, 0x22, 0x2B));
            var subText = new SolidColorBrush(Color.FromRgb(0x9A, 0xA2, 0xB8));
            var strokeCard = new SolidColorBrush(Color.FromRgb(0x34, 0x38, 0x47));
            var accent = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0), EndPoint = new Point(1, 1)
            };
            accent.GradientStops.Add(new GradientStop(Color.FromRgb(0x6E, 0x8B, 0xFF), 0));
            accent.GradientStops.Add(new GradientStop(Color.FromRgb(0x8E, 0x6B, 0xF0), 1));

            var win = new Window
            {
                Title = "发现新版本",
                Width = 440, SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this, ResizeMode = ResizeMode.NoResize,
                AllowsTransparency = true, WindowStyle = WindowStyle.None, Background = Brushes.Transparent
            };
            _updateWin = win;

            var outer = new Border
            {
                Margin = new Thickness(14), Background = winBg,
                CornerRadius = new CornerRadius(17), BorderBrush = strokeCard, BorderThickness = new Thickness(1),
                Effect = new DropShadowEffect { BlurRadius = 26, ShadowDepth = 0, Opacity = 0.55, Color = Colors.Black }
            };
            var content = new StackPanel { Margin = new Thickness(22, 20, 22, 18) };

            var header = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var icon = new Border
            {
                Width = 38, Height = 38, CornerRadius = new CornerRadius(10), Background = accent,
                Child = new TextBlock
                {
                    Text = "↑", Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = 18,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                }
            };
            var titleSp = new StackPanel { Margin = new Thickness(12, 2, 0, 0) };
            titleSp.Children.Add(new TextBlock { Text = "发现新版本 v" + info.Tag, Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold });
            titleSp.Children.Add(new TextBlock { Text = "当前 v" + AppVer + "  →  最新 v" + info.Tag, Foreground = subText, FontSize = 11.5, Margin = new Thickness(0, 3, 0, 0) });
            var btnClose = new Button
            {
                Content = "✕", Width = 30, Height = 30, Foreground = subText, Background = Brushes.Transparent,
                BorderThickness = new Thickness(0), FontSize = 12, Cursor = Cursors.Hand
            };
            btnClose.Template = RoundedBtnTemplate(false);
            Grid.SetColumn(icon, 0); Grid.SetColumn(titleSp, 1); Grid.SetColumn(btnClose, 2);
            header.Children.Add(icon); header.Children.Add(titleSp); header.Children.Add(btnClose);
            header.MouseLeftButtonDown += delegate { try { win.DragMove(); } catch { } };
            content.Children.Add(header);

            DateTime pub;
            string pubText = DateTime.TryParse(info.Published, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out pub)
                ? pub.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
                : info.Published;
            content.Children.Add(new TextBlock { Text = "发布时间：" + pubText, Foreground = subText, FontSize = 11.5, Margin = new Thickness(1, 0, 0, 10) });

            content.Children.Add(new TextBlock { Text = "更新内容", Foreground = Brushes.White, FontSize = 12.5, Margin = new Thickness(1, 0, 0, 7) });
            var notesBox = new TextBox
            {
                Text = string.IsNullOrWhiteSpace(info.Notes) ? "（作者没有写更新说明）" : info.Notes,
                IsReadOnly = true, FontFamily = new FontFamily("Consolas"), FontSize = 12,
                MaxHeight = 170, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                TextWrapping = TextWrapping.Wrap, AcceptsReturn = true,
                Background = new SolidColorBrush(Color.FromRgb(0x18, 0x1A, 0x21)),
                Foreground = new SolidColorBrush(Color.FromRgb(0xCF, 0xD5, 0xE3)),
                BorderBrush = strokeCard, BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 8, 10, 8)
            };
            content.Children.Add(notesBox);

            var bar = new ProgressBar { Height = 8, Margin = new Thickness(1, 14, 1, 0), Minimum = 0, Maximum = 100, Value = 0, Visibility = Visibility.Collapsed };
            content.Children.Add(bar);
            var status = new TextBlock
            {
                Text = info.ZipSize > 0 ? "安装包大小 " + (info.ZipSize / 1024.0).ToString("0", CultureInfo.InvariantCulture) + " KB" : "",
                Foreground = subText, FontSize = 11, Margin = new Thickness(1, 8, 0, 0), TextWrapping = TextWrapping.Wrap
            };
            content.Children.Add(status);

            var btnRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
            Func<string, bool, Button> makeBtn = delegate(string text, bool primary)
            {
                var b = new Button
                {
                    Content = text, Height = 36, FontSize = 13,
                    Foreground = primary ? Brushes.White : subText,
                    Background = primary ? (Brush)accent : Brushes.Transparent,
                    BorderBrush = primary ? null : strokeCard,
                    BorderThickness = new Thickness(primary ? 0 : 1),
                    Cursor = Cursors.Hand, Margin = new Thickness(8, 0, 0, 0)
                };
                b.Template = RoundedBtnTemplate(primary);
                return b;
            };
            var btnSkip = makeBtn("跳过此版本", false);
            var btnLater = makeBtn("稍后", false);
            var btnGo = makeBtn("立即更新", true);
            btnRow.Children.Add(btnSkip); btnRow.Children.Add(btnLater); btnRow.Children.Add(btnGo);
            content.Children.Add(btnRow);

            outer.Child = content;
            win.Content = outer;

            bool busy = false;
            btnClose.Click += delegate { if (!busy) win.Close(); };
            btnLater.Click += delegate { if (!busy) win.Close(); };
            btnSkip.Click += delegate
            {
                if (busy) return;
                _skipVer = info.Tag;
                SaveSettings();
                ShowBubble("已跳过 v" + info.Tag + "，以后有更新版本会再提醒喵~", 3);
                win.Close();
            };
            btnGo.Click += delegate
            {
                if (busy) return;
                busy = true;
                btnGo.IsEnabled = btnSkip.IsEnabled = btnLater.IsEnabled = btnClose.IsEnabled = false;
                bar.Visibility = Visibility.Visible;
                BeginDownloadAndApply(win, info, bar, status, delegate
                {
                    busy = false;
                    btnGo.IsEnabled = btnSkip.IsEnabled = btnLater.IsEnabled = btnClose.IsEnabled = true;
                });
            };
            win.Closed += delegate { _updateWin = null; };
            win.Show();
        }

        // v1.3.5: 多线程分片下载（GitHub Release 的 Azure 存储支持 Range）。
        // v1.3.12: 先手动跟随重定向拿到最终存储直链（避免 .NET 跨域重定向丢掉 Range 头），
        // 再 8 条独立连接并行拉取同一文件的不同区间，统一写入预分配文件，失败自动回退单线程。
        private static string ResolveDownloadFinalUrl(string url, string userAgent, out long totalSize)
        {
            totalSize = 0;
            Uri cur = new Uri(url);
            for (int hop = 0; hop < 8; hop++)
            {
                var req = (HttpWebRequest)WebRequest.Create(cur);
                req.UserAgent = userAgent;
                req.Method = "GET";
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;
                req.AllowAutoRedirect = false;
                req.AddRange(0, 0);
                using (var resp = (HttpWebResponse)req.GetResponse())
                {
                    int code = (int)resp.StatusCode;
                    if (code == 301 || code == 302 || code == 303 || code == 307 || code == 308)
                    {
                        string loc = resp.Headers["Location"];
                        if (string.IsNullOrEmpty(loc)) throw new IOException("重定向缺少 Location");
                        cur = new Uri(cur, loc);
                        continue;
                    }
                    if (resp.StatusCode != HttpStatusCode.PartialContent && resp.StatusCode != HttpStatusCode.OK)
                        throw new IOException("HTTP " + code);
                    long parsed = 0;
                    string cr = resp.Headers["Content-Range"];
                    if (!string.IsNullOrEmpty(cr))
                    {
                        int slash = cr.LastIndexOf('/');
                        if (slash >= 0) long.TryParse(cr.Substring(slash + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed);
                    }
                    totalSize = parsed > 0 ? parsed : resp.ContentLength;
                    return resp.ResponseUri != null ? resp.ResponseUri.AbsoluteUri : cur.AbsoluteUri;
                }
            }
            throw new IOException("重定向次数过多");
        }

        private static int DownloadUpdateParallel(string url, string zipPath, long expectedSize, Action<long, long> onProgress, Action<int> onConnections)
        {
            string finalUrl = url;
            long total = 0;
            try
            {
                finalUrl = ResolveDownloadFinalUrl(url, "QiheiTypingCat-Updater", out total);
            }
            catch (Exception ex)
            {
                Log("分片探测失败，回退单线程: " + ex.Message);
                return 0;
            }
            if (total <= 0) total = expectedSize;
            if (total <= 0 || total < 2 * 1024 * 1024) return 0;

            int parts = 8;
            long chunk = (total + parts - 1) / parts;
            if (chunk < 512 * 1024) { parts = Math.Max(1, (int)(total / (512 * 1024))); chunk = (total + parts - 1) / parts; }
            if (parts <= 1) return 0;

            try
            {
                try
                {
                    var sp = ServicePointManager.FindServicePoint(new Uri(finalUrl));
                    if (sp.ConnectionLimit < parts + 4) sp.ConnectionLimit = parts + 4;
                }
                catch { }
                if (onConnections != null) onConnections(parts);
                using (var fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite)) fs.SetLength(total);
                long[] downloaded = new long[1];
                int remaining = parts;
                Exception firstErr = null;
                object errLock = new object();
                ManualResetEvent doneEvt = new ManualResetEvent(false);
                var workers = new List<Thread>();
                for (int i = 0; i < parts; i++)
                {
                    int pi = i;
                    var th = new Thread(delegate()
                    {
                        long start = (long)pi * chunk;
                        long end = Math.Min(total - 1, start + chunk - 1);
                        long pos = start;
                        try
                        {
                            for (int attempt = 0; attempt < 4 && pos <= end; attempt++)
                            {
                                try
                                {
                                    var req = (HttpWebRequest)WebRequest.Create(finalUrl);
                                    req.UserAgent = "QiheiTypingCat-Updater";
                                    req.Timeout = 20000;
                                    req.ReadWriteTimeout = 30000;
                                    req.AllowAutoRedirect = true;
                                    req.AddRange(pos, end);
                                    using (var resp = (HttpWebResponse)req.GetResponse())
                                    using (var rs = resp.GetResponseStream())
                                    using (var fs = new FileStream(zipPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                                    {
                                        if (resp.StatusCode != HttpStatusCode.PartialContent) throw new IOException("服务器未返回分片内容");
                                        fs.Seek(pos, SeekOrigin.Begin);
                                        byte[] buf = new byte[128 * 1024];
                                        int want;
                                        while (pos <= end && (want = (int)Math.Min(buf.Length, end - pos + 1)) > 0)
                                        {
                                            int n = rs.Read(buf, 0, want);
                                            if (n <= 0) break;
                                            fs.Write(buf, 0, n);
                                            pos += n;
                                            Interlocked.Add(ref downloaded[0], n);
                                        }
                                        if (pos <= end) throw new IOException("分片连接提前结束");
                                    }
                                }
                                catch
                                {
                                    if (attempt == 3) throw;
                                    Thread.Sleep(350 * (attempt + 1));
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            lock (errLock) { if (firstErr == null) firstErr = ex; }
                        }
                        finally
                        {
                            if (Interlocked.Decrement(ref remaining) == 0) doneEvt.Set();
                        }
                    });
                    th.IsBackground = true;
                    workers.Add(th);
                    th.Start();
                }
                while (true)
                {
                    bool signaled = doneEvt.WaitOne(120);
                    if (onProgress != null) onProgress(Interlocked.Read(ref downloaded[0]), total);
                    if (signaled) break;
                }
                if (firstErr != null) throw new Exception("分片下载失败: " + firstErr.Message, firstErr);
                if (downloaded[0] != total) throw new IOException("下载文件大小不完整");
                try { using (var fs = new FileStream(zipPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite)) fs.Flush(true); } catch { }
                Log("多线程分片下载完成: " + parts + " 线程, " + total + " 字节");
                return parts;
            }
            catch (Exception ex)
            {
                Log("分片下载失败，回退单线程: " + ex.Message);
                try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { }
                return 0;
            }
        }

        // 下载便携版 zip 并启动隐藏 PowerShell 完成替换与重启; 失败回调恢复按钮
        private async void BeginDownloadAndApply(Window win, UpdateInfo info, ProgressBar bar, TextBlock status, Action onFail)
        {
            string workDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "deskcat_update");
            try
            {
                if (Directory.Exists(workDir)) Directory.Delete(workDir, true);
                Directory.CreateDirectory(workDir);
                string zipPath = System.IO.Path.Combine(workDir, "Qihei-Portable-" + info.Tag + ".zip");
                if (string.IsNullOrEmpty(info.ZipUrl)) throw new Exception("没有找到可用的便携版安装包");

                DateTime last = DateTime.Now; long lastBytes = 0; int lastPct = -1; int usedConns = 0;
                Action<long, long> report = delegate(long received, long total)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        double pct = total > 0 ? received * 100.0 / total : 0;
                        bar.Value = Math.Max(0, Math.Min(100, pct));
                        string extra = "";
                        DateTime now = DateTime.Now;
                        double sec = (now - last).TotalSeconds;
                        if (sec >= 0.45)
                        {
                            double speed = (received - lastBytes) / sec / 1024.0;
                            extra = "  " + speed.ToString("0", CultureInfo.InvariantCulture) + " KB/s";
                            last = now; lastBytes = received;
                        }
                        int ip = (int)pct;
                        if (ip != lastPct || extra.Length > 0)
                        {
                            string mode = usedConns > 1 ? "（" + usedConns + " 线程加速）" : "";
                            status.Text = "正在下载… " + ip + "%" + extra + mode;
                            lastPct = ip;
                        }
                    }));
                };
                status.Text = "正在连接更新服务器…";
                if (info.ZipSize > 0 && info.ZipSize < 2 * 1024 * 1024)
                {
                    // 极小的包直接用单线程即可
                }
                else
                {
                    int conns = await Task.Run(new Func<int>(delegate
                    {
                        return DownloadUpdateParallel(info.ZipUrl, zipPath, info.ZipSize, report, delegate(int c)
                        {
                            Dispatcher.BeginInvoke(new Action(delegate { usedConns = c; }));
                        });
                    }));
                    usedConns = conns;
                    if (conns > 1)
                    {
                        bar.Value = 100;
                        status.Text = "下载完成（" + conns + " 线程加速）";
                    }
                }
                if (usedConns <= 1)
                {
                    using (var wc = new WebClient())
                    {
                        wc.Headers.Add("User-Agent", "QiheiTypingCat-Updater");
                        DateTime wLast = DateTime.Now; long wLastBytes = 0;
                        wc.DownloadProgressChanged += delegate(object sender, DownloadProgressChangedEventArgs e)
                        {
                            bar.Value = e.ProgressPercentage;
                            string extra = "";
                            DateTime now = DateTime.Now;
                            double sec = (now - wLast).TotalSeconds;
                            if (sec >= 0.5)
                            {
                                double speed = (e.BytesReceived - wLastBytes) / sec / 1024.0;
                                extra = "  " + speed.ToString("0", CultureInfo.InvariantCulture) + " KB/s";
                                wLast = now; wLastBytes = e.BytesReceived;
                            }
                            status.Text = "正在下载… " + e.ProgressPercentage + "%" + extra;
                        };
                        await wc.DownloadFileTaskAsync(new Uri(info.ZipUrl), zipPath);
                    }
                }
                Log("更新包下载完成: " + zipPath);
                status.Text = "正在准备安装…";
                bar.Value = 100;

                string curExe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string appDir = System.IO.Path.GetDirectoryName(curExe);

                string ps1 = System.IO.Path.Combine(workDir, "apply.ps1");
                var sb = new StringBuilder();
                sb.AppendLine("$ErrorActionPreference = 'Continue'");
                sb.AppendLine("$pidOld = " + Process.GetCurrentProcess().Id);
                sb.AppendLine("$zipPath = '" + zipPath.Replace("'", "''") + "'");
                sb.AppendLine("$appDir = '" + appDir.Replace("'", "''") + "'");
                sb.AppendLine("$exePath = '" + curExe.Replace("'", "''") + "'");
                sb.AppendLine("$work = '" + workDir.Replace("'", "''") + "'");
                sb.AppendLine("while (Get-Process -Id $pidOld -ErrorAction SilentlyContinue) { Start-Sleep -Milliseconds 250 }");
                sb.AppendLine("Start-Sleep -Milliseconds 500");
                sb.AppendLine("$extract = Join-Path $work 'extract'");
                sb.AppendLine("if (Test-Path $extract) { Remove-Item $extract -Recurse -Force }");
                sb.AppendLine("Expand-Archive -LiteralPath $zipPath -DestinationPath $extract -Force");
                sb.AppendLine("$root = $extract");
                sb.AppendLine("while ((Get-ChildItem -LiteralPath $root -Directory).Count -eq 1 -and (Get-ChildItem -LiteralPath $root -File).Count -eq 0) { $root = (Get-ChildItem -LiteralPath $root -Directory)[0].FullName }");
                sb.AppendLine("Get-ChildItem -LiteralPath $root -File | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $appDir $_.Name) -Force }");
                sb.AppendLine("Start-Process -FilePath $exePath");
                sb.AppendLine("Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue");
                sb.AppendLine("Remove-Item -LiteralPath $PSCommandPath -Force -ErrorAction SilentlyContinue");
                File.WriteAllText(ps1, sb.ToString(), new UTF8Encoding(true));

                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + ps1 + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                Process.Start(psi);
                Log("已启动后台更新进程，主程序退出");
                status.Text = "更新已开始，程序将自动重启…";
                await Task.Delay(600);
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                Log("更新失败: " + ex);
                status.Text = "更新失败：" + ex.Message;
                try { Directory.Delete(workDir, true); } catch { }
                onFail();
            }
        }
        private Dictionary<uint, Rect> ActiveKeyRects { get { return _keyRects; } }
        private Dictionary<uint, Rectangle> ActiveKeyCaps { get { return _keyCaps; } }

        private static bool InForehead(Point p)
        {
            return InHead(p) && RootToCat(p).Y <= 142;
        }

        private void SpawnZzz()
        {
            if (_zzzs.Count > 6) { _zzzLayer.Children.Remove(_zzzs[0].Node); _zzzs.RemoveAt(0); }
            var tb = new TextBlock { Text = "Z", FontSize = 14 + _rnd.Next(7), FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(120, 144, 180)), FontFamily = new FontFamily("Segoe UI") };
            var z = new Zzz { Node = tb, X = 272 + _rnd.Next(14), Y = 104, Age = 0 };
            Canvas.SetLeft(tb, z.X); Canvas.SetTop(tb, z.Y);
            _zzzLayer.Children.Add(tb);
            _zzzs.Add(z);
        }

        private void TouchInput()
        {
            if (_catState == 1)
            {
                _catState = 0;
                ShowBubble("喵?! 我没睡…我在检查眼皮内侧喵", 1.8);
                Log("打字唤醒(裹被睡觉中)");
            }
        }

        // v5.8 顶级菜单图标: 统一单色矢量线性图标(16x16), 任何渲染路径都稳定, 风格精致统一
        private static readonly SolidColorBrush IconBrush = new SolidColorBrush(Color.FromRgb(170, 175, 186));
        private static readonly Dictionary<string, string> IconPaths = new Dictionary<string, string>
        {
            // 云+太阳
            { "weather", "M 3.2,11.2 C 2.6,9.2 4,7.6 5.8,7.9 C 6.2,6.2 8.4,5.6 9.9,6.6 C 11,7.3 11.2,8.6 10.9,9.4 C 12.4,9.3 13.4,10.2 13,11.4 C 12.7,12.2 11.6,12.4 10.8,12.2 L 4.6,12.2 C 3.7,12.2 3.1,11.8 3.2,11.2 Z M 11.6,4.6 A 1.7,1.7 0 1,1 11.5,4.6" },
            // 猫脸
            { "skin", "M 3,9 A 5,5 0 1,0 13,9 A 5,5 0 1,0 3,9 M 4.6,5.2 L 3.4,2.4 L 6.4,4 M 11.4,5.2 L 12.6,2.4 L 9.6,4" },
            // 滑块
            { "gear", "M 3,5 H 11 M 3,8 H 13 M 3,11 H 9 M 12.5,5 A 1.4,1.4 0 1,1 12.4,5 M 1.5,8 A 1.4,1.4 0 1,1 1.4,8 M 10.5,11 A 1.4,1.4 0 1,1 10.4,11" },
            // 显示器
            { "monitor", "M 2.5,3 H 13.5 V 10 H 2.5 Z M 6,10 V 13 M 10,10 V 13 M 4,13 H 12" },
            // 放大镜
            { "size", "M 2.5,7 A 4.5,4.5 0 1,0 11.5,7 A 4.5,4.5 0 1,0 2.5,7 M 10.6,10.6 L 13.6,13.6" },
            // 代码括号
            { "debug", "M 6,5 L 3,8 L 6,11 M 10,5 L 13,8 L 10,11 M 9,4 L 7,12" },
            // 文档
            { "log", "M 4,2 H 10 L 13,5 V 14 H 4 Z M 10,2 V 5 H 13 M 6.5,8.5 H 10.5 M 6.5,11 H 9.5" },
            // 向上箭头
            { "auto", "M 8,3 L 11.5,6.5 M 8,3 L 4.5,6.5 M 8,3 V 13" },
            // 定位针
            { "reset", "M 8,3 A 3.4,3.4 0 1,1 7.9,3 M 8,6.4 V 13 M 6,11 H 10" },
            // 循环
            { "update", "M 12.8,8 A 4.8,4.8 0 1,1 11,4.2 M 11,2 V 4.6 H 13.4" },
            // 电源
            { "exit", "M 8,2.5 V 7 M 4.6,4.6 A 5,5 0 1,0 11.4,4.6" },
            // 终端(开发者)
            { "dev", "M 2.5,3 H 13.5 V 13 H 2.5 Z M 5,6 L 8,8 L 5,10 M 9.5,10.5 H 11.5" },
            // 调色盘
            { "color", "M 8,3 A 5,5 0 1,0 13,8 C 13,10 10.5,10 10,8.5 C 9.5,7 7.5,7 8,3 Z M 6,6.4 A 1,1 0 1,1 5.9,6.4 M 9.5,5.6 A 1,1 0 1,1 9.4,5.6" },
            // 捏脸(猫头轮廓+耳朵)
            { "face", "M 5,5 L 4.5,2 L 7.5,4 M 11,5 L 11.5,2 L 8.5,4 M 8,4.5 A 4.5,4.5 0 1,0 8,13.5 A 4.5,4.5 0 1,0 8,4.5 M 6.3,8 A 0.7,0.7 0 1,1 6.2,8 M 9.7,8 A 0.7,0.7 0 1,1 9.6,8" },
            // 代码(尖括号+斜杠)
            { "code", "M 5.5,5 L 2.5,8 L 5.5,11 M 10.5,5 L 13.5,8 L 10.5,11 M 9,3.8 L 7,12.2" }
        };
        private static System.Windows.Shapes.Path MakeIcon(string key)
        {
            string data;
            if (!IconPaths.TryGetValue(key, out data)) data = "M 8,3 A 5,5 0 1,1 7.9,3";
            return new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(data),
                Stroke = IconBrush,
                StrokeThickness = 1.6,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = 16, Height = 16,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }

        // v5.8 现代圆角菜单样式: 圆角阴影白底 + 暖橙 hover + 勾选/箭头/图标, 仅作用于右键菜单
        // v7.10 现代圆角菜单样式: 顶层=图标卡片九宫格, 子菜单=深色卡片列表
        // v10.7 菜单毛玻璃: 抓菜单背后那块屏幕 → 高斯模糊 → 垫在菜单卡片下面, 半透明卡片透出模糊背景
        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        private void RefreshMenuGlass()
        {
            try
            {
                if (_menuGlassRect == null || _menuGlassBrush == null || _menuGlassLayer == null || _menu == null)
                {
                    Log("毛玻璃: 玻璃层缺失 rect=" + (_menuGlassRect == null) + " brush=" + (_menuGlassBrush == null) + " layer=" + (_menuGlassLayer == null));
                    return;
                }
                double dw = _menu.ActualWidth, dh = _menu.ActualHeight;
                if (dw < 30 || dh < 30) { Log("毛玻璃: 菜单尺寸太小 " + dw + "x" + dh); return; }
                double kx = 1, ky = 1;
                PresentationSource src = PresentationSource.FromVisual(_menu);
                if (src != null && src.CompositionTarget != null)
                {
                    Matrix m = src.CompositionTarget.TransformToDevice;
                    kx = m.M11; ky = m.M22;
                }
                Point p = _menu.PointToScreen(new Point(0, 0));
                int iw = (int)Math.Ceiling(dw * kx), ih = (int)Math.Ceiling(dh * ky);
                const int pad = 26;
                int bw = iw + pad * 2, bh = ih + pad * 2;
                int px = (int)Math.Round(p.X) - pad, py = (int)Math.Round(p.Y) - pad;
                // 先把菜单整体透明, 才能抓到它背后的画面
                double oldOp = _menu.Opacity;
                _menu.Opacity = 0;
                _menu.UpdateLayout();
                DispatcherFrame frame = new DispatcherFrame();
                _menu.Dispatcher.BeginInvoke(DispatcherPriority.Background,
                    new Action(delegate { frame.Continue = false; }));
                Dispatcher.PushFrame(frame);
                using (var bmp = new SD.Bitmap(bw, bh))
                {
                    using (var g = SD.Graphics.FromImage(bmp))
                        g.CopyFromScreen(px, py, 0, 0, new SD.Size(bw, bh));
                    IntPtr hb = bmp.GetHbitmap();
                    BitmapSource shot = Imaging.CreateBitmapSourceFromHBitmap(hb, IntPtr.Zero,
                        Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                    DeleteObject(hb);
                    var dv = new DrawingVisual();
                    using (DrawingContext dc = dv.RenderOpen()) dc.DrawImage(shot, new Rect(0, 0, bw, bh));
                    dv.Effect = new BlurEffect { Radius = 24, KernelType = KernelType.Gaussian };
                    var rtb = new RenderTargetBitmap(bw, bh, 96, 96, PixelFormats.Pbgra32);
                    rtb.Render(dv);
                    _menuGlassBrush.ImageSource = new CroppedBitmap(rtb, new Int32Rect(pad, pad, iw, ih));
                    _menuGlassLayer.Visibility = Visibility.Visible;
                }
                _menu.Opacity = oldOp;
            }
            catch (Exception ex) { Log("菜单毛玻璃失败: " + ex.Message); }
        }

        private void ApplyMenuStyles()
        {
            string xaml = @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
  <SolidColorBrush x:Key=""MmBg"" Color=""#4D131419""/>
  <SolidColorBrush x:Key=""MmBorder"" Color=""#33FFFFFF""/>
  <SolidColorBrush x:Key=""MmHover"" Color=""#8C2A2D36""/>
  <SolidColorBrush x:Key=""MmAccent"" Color=""#FFFFAC40""/>
  <SolidColorBrush x:Key=""MmText"" Color=""#FFF4F5F7""/>
  <SolidColorBrush x:Key=""MmMuted"" Color=""#FF9094A0""/>
  <SolidColorBrush x:Key=""MmSep"" Color=""#17FFFFFF""/>
  <SolidColorBrush x:Key=""MmHoverBorder"" Color=""#40FFFFFF""/>
  <SolidColorBrush x:Key=""MmTile"" Color=""#3D262832""/>
  <SolidColorBrush x:Key=""MmTileBorder"" Color=""#26FFFFFF""/>
  <SolidColorBrush x:Key=""MmRow"" Color=""#3D202128""/>
  <SolidColorBrush x:Key=""MmRowBorder"" Color=""#1AFFFFFF""/>
  <SolidColorBrush x:Key=""MmChip"" Color=""#1FFFFFFF""/>
  <SolidColorBrush x:Key=""MmChipHover"" Color=""#33FFFFFF""/>
  <SolidColorBrush x:Key=""MmGlassTint"" Color=""#3D101116""/>

  <Style x:Key=""AskCircle"" TargetType=""Button"">
    <Setter Property=""Width"" Value=""32""/>
    <Setter Property=""Height"" Value=""32""/>
    <Setter Property=""Focusable"" Value=""False""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource MmText}""/>
    <Setter Property=""FontSize"" Value=""13""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""Button"">
          <Border x:Name=""B"" CornerRadius=""9"" Background=""{DynamicResource MmChip}"" Padding=""0"">
            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True""><Setter TargetName=""B"" Property=""Background"" Value=""{DynamicResource MmChipHover}""/></Trigger>
            <Trigger Property=""IsPressed"" Value=""True""><Setter TargetName=""B"" Property=""Background"" Value=""{DynamicResource MmAccent}""/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""ContextMenu"">
    <Setter Property=""OverridesDefaultStyle"" Value=""True""/>
    <Setter Property=""HasDropShadow"" Value=""False""/>
    <Setter Property=""SnapsToDevicePixels"" Value=""True""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""ContextMenu"">
          <Grid x:Name=""GlassRoot"" Margin=""0,0,14,14"">
          <Grid x:Name=""GlassLayer"" Visibility=""Collapsed"">
          <Rectangle x:Name=""GlassRect"" RadiusX=""16"" RadiusY=""16"">
            <Rectangle.Fill>
              <ImageBrush x:Name=""GlassBrush"" Stretch=""Fill""/>
            </Rectangle.Fill>
          </Rectangle>
          <Rectangle RadiusX=""16"" RadiusY=""16"" Fill=""{DynamicResource MmGlassTint}""/>
          </Grid>
          <Border x:Name=""Card"" Background=""{DynamicResource MmBg}"" BorderBrush=""{DynamicResource MmBorder}"" BorderThickness=""1""
                  CornerRadius=""16"" Padding=""5,5,5,4"" RenderTransformOrigin=""0.5,1"">
            <Border.RenderTransform>
              <TransformGroup>
                <ScaleTransform x:Name=""PopScale"" ScaleX=""1"" ScaleY=""1""/>
                <TranslateTransform x:Name=""Shift"" X=""0"" Y=""0""/>
              </TransformGroup>
            </Border.RenderTransform>
            <Border.Effect>
              <DropShadowEffect BlurRadius=""30"" ShadowDepth=""6"" Opacity=""0.30"" Color=""#000000""/>
            </Border.Effect>
            <StackPanel>
              <Border x:Name=""AskBar"" Background=""{DynamicResource MmRow}"" BorderBrush=""{DynamicResource MmRowBorder}"" BorderThickness=""1""
                      CornerRadius=""11"" Margin=""2,1,2,6"" Padding=""9,4"">
                <Grid>
                  <Grid.ColumnDefinitions>
                    <ColumnDefinition Width=""*""/>
                    <ColumnDefinition Width=""Auto""/>
                    <ColumnDefinition Width=""Auto""/>
                  </Grid.ColumnDefinitions>
                  <Grid Grid.Column=""0"">
                    <TextBox x:Name=""AskInput"" Background=""Transparent"" BorderThickness=""0"" BorderBrush=""Transparent""
                             Foreground=""{DynamicResource MmText}"" CaretBrush=""{DynamicResource MmAccent}""
                             FontSize=""12.5"" FontFamily=""Microsoft YaHei"" VerticalAlignment=""Center"" VerticalContentAlignment=""Center""/>
                    <TextBlock x:Name=""AskHint"" Text=""问我问题，或输入「变大一些」快捷设置…"" IsHitTestVisible=""False""
                               Foreground=""{DynamicResource MmMuted}"" FontSize=""12"" FontFamily=""Microsoft YaHei""
                               VerticalAlignment=""Center""/>
                  </Grid>
                  <Button x:Name=""AskSend"" Grid.Column=""1"" Content=""问"" Style=""{StaticResource AskCircle}"" Margin=""6,0,0,0""/>
                  <Button x:Name=""ThemeBtn"" Grid.Column=""2"" Content=""◐"" Style=""{StaticResource AskCircle}"" Margin=""6,0,0,0"" ToolTip=""切换菜单黑白主题""/>
                </Grid>
              </Border>
              <UniformGrid IsItemsHost=""True"" Rows=""2"" Columns=""3"" HorizontalAlignment=""Center""
                          KeyboardNavigation.DirectionalNavigation=""Cycle""/>
            </StackPanel>
          </Border>
          </Grid>
          <ControlTemplate.Triggers>
            <EventTrigger RoutedEvent=""FrameworkElement.Loaded"">
              <BeginStoryboard>
                <Storyboard>
                  <DoubleAnimation Storyboard.TargetName=""Card"" Storyboard.TargetProperty=""Opacity"" From=""0"" To=""1"" Duration=""0:0:0.18""/>
                  <DoubleAnimation Storyboard.TargetName=""Shift"" Storyboard.TargetProperty=""Y"" From=""12"" To=""0"" Duration=""0:0:0.22"">
                    <DoubleAnimation.EasingFunction><CubicEase EasingMode=""EaseOut""/></DoubleAnimation.EasingFunction>
                  </DoubleAnimation>
                  <DoubleAnimation Storyboard.TargetName=""PopScale"" Storyboard.TargetProperty=""ScaleX"" From=""0.88"" To=""1"" Duration=""0:0:0.22"">
                    <DoubleAnimation.EasingFunction><CubicEase EasingMode=""EaseOut""/></DoubleAnimation.EasingFunction>
                  </DoubleAnimation>
                  <DoubleAnimation Storyboard.TargetName=""PopScale"" Storyboard.TargetProperty=""ScaleY"" From=""0.88"" To=""1"" Duration=""0:0:0.22"">
                    <DoubleAnimation.EasingFunction><CubicEase EasingMode=""EaseOut""/></DoubleAnimation.EasingFunction>
                  </DoubleAnimation>
                </Storyboard>
              </BeginStoryboard>
            </EventTrigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""Separator"">
    <Setter Property=""OverridesDefaultStyle"" Value=""True""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""Separator"">
          <Border Height=""1"" Margin=""10,5"" Background=""{DynamicResource MmSep}""/>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""MenuItem"">
    <Setter Property=""OverridesDefaultStyle"" Value=""True""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource MmText}""/>
    <Setter Property=""FontFamily"" Value=""Microsoft YaHei""/>
    <Setter Property=""FontSize"" Value=""12.8""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""MenuItem"">
          <Grid>
            <Border x:Name=""Tile"" Width=""104"" Height=""76"" Margin=""3"" CornerRadius=""12""
                    Background=""{DynamicResource MmTile}"" BorderBrush=""{DynamicResource MmTileBorder}"" BorderThickness=""1"" Visibility=""Collapsed"" HorizontalAlignment=""Center"" VerticalAlignment=""Center"">
              <Grid>
                <StackPanel VerticalAlignment=""Center"" HorizontalAlignment=""Center"">
                  <Grid HorizontalAlignment=""Center"">
                    <Border x:Name=""TileChip"" Width=""28"" Height=""28"" CornerRadius=""9"" Background=""{DynamicResource MmChip}"">
                      <ContentPresenter ContentSource=""Icon"" VerticalAlignment=""Center"" HorizontalAlignment=""Center""/>
                    </Border>
                    <Ellipse x:Name=""TileDot"" Width=""9"" Height=""9"" Fill=""#FFFF4D4F"" Stroke=""#FF14161C"" StrokeThickness=""1.4""
                             HorizontalAlignment=""Right"" VerticalAlignment=""Top"" Margin=""0,-3,-3,0"" Visibility=""Collapsed""/>
                  </Grid>
                  <TextBlock Text=""{TemplateBinding Header}"" FontSize=""11.2"" HorizontalAlignment=""Center"" Margin=""0,7,0,0"" TextAlignment=""Center""/>
                </StackPanel>
                <Path x:Name=""TileCheck"" Data=""M 0,4 L 3.6,7.6 L 9,0"" Stroke=""{DynamicResource MmAccent}"" StrokeThickness=""2""
                      StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round"" Visibility=""Collapsed""
                      HorizontalAlignment=""Right"" VerticalAlignment=""Top"" Margin=""0,4,4,0""/>
                <Path x:Name=""TileArrow"" Data=""M 0,0 L 3.6,4 L 0,8"" Stroke=""{DynamicResource MmMuted}"" StrokeThickness=""1.4""
                      StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round"" Visibility=""Collapsed""
                      HorizontalAlignment=""Right"" VerticalAlignment=""Top"" Margin=""0,5,5,0""/>
              </Grid>
            </Border>
            <Border x:Name=""Row"" CornerRadius=""10"" Margin=""0,2"" Padding=""7,6"" Background=""{DynamicResource MmRow}"" BorderBrush=""{DynamicResource MmRowBorder}"" BorderThickness=""1"" Visibility=""Visible"">
              <Grid>
                <Grid.ColumnDefinitions>
                  <ColumnDefinition Width=""3""/>
                  <ColumnDefinition Width=""24""/>
                  <ColumnDefinition Width=""*""/>
                  <ColumnDefinition Width=""20""/>
                </Grid.ColumnDefinitions>
                <Border x:Name=""Bar"" Grid.Column=""0"" Width=""3"" Height=""15"" CornerRadius=""2""
                        Background=""{DynamicResource MmAccent}"" Opacity=""0"" VerticalAlignment=""Center""/>
                <Border x:Name=""IconChip"" Grid.Column=""1"" Width=""22"" Height=""22"" CornerRadius=""7""
                        Background=""Transparent"" Margin=""2,0,6,0"" VerticalAlignment=""Center"">
                  <ContentPresenter ContentSource=""Icon"" VerticalAlignment=""Center"" HorizontalAlignment=""Center""/>
                </Border>
                <ContentPresenter Grid.Column=""2"" ContentSource=""Header"" VerticalAlignment=""Center"" Margin=""0,0,8,0""/>
                <Grid Grid.Column=""3"" VerticalAlignment=""Center"" HorizontalAlignment=""Right"">
                  <Path x:Name=""Arrow"" Data=""M 0,0 L 3.6,4 L 0,8"" Stroke=""{DynamicResource MmMuted}"" StrokeThickness=""1.5""
                        StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round"" Visibility=""Collapsed"" Margin=""0,0,4,0""/>
                  <Path x:Name=""Check"" Data=""M 0,4 L 3.6,7.6 L 9,0"" Stroke=""{DynamicResource MmAccent}"" StrokeThickness=""2""
                        StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round"" Visibility=""Collapsed""/>
                  <Ellipse x:Name=""RowDot"" Width=""8"" Height=""8"" Fill=""#FFFF4D4F"" HorizontalAlignment=""Right"" VerticalAlignment=""Center""
                           Margin=""0,0,5,0"" Visibility=""Collapsed""/>
                </Grid>
              </Grid>
            </Border>
            <Popup x:Name=""PART_Popup"" AllowsTransparency=""True"" Focusable=""False"" PopupAnimation=""None""
                   IsOpen=""{Binding IsSubmenuOpen, RelativeSource={RelativeSource TemplatedParent}}""
                   Placement=""Left"" PlacementTarget=""{Binding RelativeSource={RelativeSource TemplatedParent}}""
                   HorizontalOffset=""8"" VerticalOffset=""0"">
              <Border x:Name=""SubCard"" Background=""{DynamicResource MmBg}"" BorderBrush=""{DynamicResource MmBorder}"" BorderThickness=""1""
                      CornerRadius=""14"" Padding=""7,7,7,6"" Margin=""0,0,14,14"" RenderTransformOrigin=""1,0.5"">
                <Border.RenderTransform>
                  <TransformGroup>
                    <ScaleTransform x:Name=""SubScale"" ScaleX=""1"" ScaleY=""1""/>
                    <TranslateTransform x:Name=""SubShift"" X=""0"" Y=""0""/>
                  </TransformGroup>
                </Border.RenderTransform>
                <Border.Effect>
                  <DropShadowEffect BlurRadius=""26"" ShadowDepth=""6"" Opacity=""0.38"" Color=""#000000""/>
                </Border.Effect>
                <StackPanel IsItemsHost=""True"" KeyboardNavigation.DirectionalNavigation=""Cycle""/>
              </Border>
            </Popup>
          </Grid>
          <ControlTemplate.Triggers>
            <Trigger Property=""Role"" Value=""TopLevelItem"">
              <Setter TargetName=""Tile"" Property=""Visibility"" Value=""Visible""/>
              <Setter TargetName=""Row"" Property=""Visibility"" Value=""Collapsed""/>
            </Trigger>
            <Trigger Property=""Role"" Value=""TopLevelHeader"">
              <Setter TargetName=""Tile"" Property=""Visibility"" Value=""Visible""/>
              <Setter TargetName=""Row"" Property=""Visibility"" Value=""Collapsed""/>
              <Setter TargetName=""TileArrow"" Property=""Visibility"" Value=""Visible""/>
            </Trigger>
            <EventTrigger SourceName=""SubCard"" RoutedEvent=""FrameworkElement.Loaded"">
              <BeginStoryboard>
                <Storyboard>
                  <DoubleAnimation Storyboard.TargetName=""SubCard"" Storyboard.TargetProperty=""Opacity"" From=""0"" To=""1"" Duration=""0:0:0.16""/>
                  <DoubleAnimation Storyboard.TargetName=""SubShift"" Storyboard.TargetProperty=""X"" From=""14"" To=""0"" Duration=""0:0:0.2"">
                    <DoubleAnimation.EasingFunction><CubicEase EasingMode=""EaseOut""/></DoubleAnimation.EasingFunction>
                  </DoubleAnimation>
                  <DoubleAnimation Storyboard.TargetName=""SubScale"" Storyboard.TargetProperty=""ScaleX"" From=""0.9"" To=""1"" Duration=""0:0:0.2"">
                    <DoubleAnimation.EasingFunction><CubicEase EasingMode=""EaseOut""/></DoubleAnimation.EasingFunction>
                  </DoubleAnimation>
                  <DoubleAnimation Storyboard.TargetName=""SubScale"" Storyboard.TargetProperty=""ScaleY"" From=""0.94"" To=""1"" Duration=""0:0:0.2"">
                    <DoubleAnimation.EasingFunction><CubicEase EasingMode=""EaseOut""/></DoubleAnimation.EasingFunction>
                  </DoubleAnimation>
                </Storyboard>
              </BeginStoryboard>
            </EventTrigger>
            <Trigger Property=""HasItems"" Value=""True"">
              <Setter TargetName=""TileArrow"" Property=""Visibility"" Value=""Visible""/>
            </Trigger>
            <Trigger Property=""Role"" Value=""SubmenuHeader"">
              <Setter TargetName=""Arrow"" Property=""Visibility"" Value=""Visible""/>
            </Trigger>
            <Trigger Property=""IsHighlighted"" Value=""True"">
              <Setter TargetName=""Tile"" Property=""Background"" Value=""{DynamicResource MmHover}""/>
              <Setter TargetName=""Tile"" Property=""BorderBrush"" Value=""{DynamicResource MmHoverBorder}""/>
              <Setter TargetName=""TileChip"" Property=""Background"" Value=""{DynamicResource MmChipHover}""/>
              <Setter TargetName=""Row"" Property=""Background"" Value=""{DynamicResource MmHover}""/>
              <Setter TargetName=""Row"" Property=""BorderBrush"" Value=""{DynamicResource MmHoverBorder}""/>
              <Setter TargetName=""Bar"" Property=""Opacity"" Value=""1""/>
              <Setter TargetName=""IconChip"" Property=""Background"" Value=""{DynamicResource MmChipHover}""/>
              <Setter Property=""Foreground"" Value=""#FFFFFFFF""/>
            </Trigger>
            <Trigger Property=""IsSubmenuOpen"" Value=""True"">
              <Setter TargetName=""Tile"" Property=""Background"" Value=""{DynamicResource MmHover}""/>
              <Setter TargetName=""Tile"" Property=""BorderBrush"" Value=""{DynamicResource MmHoverBorder}""/>
              <Setter TargetName=""TileChip"" Property=""Background"" Value=""{DynamicResource MmChipHover}""/>
              <Setter TargetName=""Row"" Property=""Background"" Value=""{DynamicResource MmHover}""/>
              <Setter TargetName=""Row"" Property=""BorderBrush"" Value=""{DynamicResource MmHoverBorder}""/>
              <Setter TargetName=""Bar"" Property=""Opacity"" Value=""1""/>
              <Setter TargetName=""IconChip"" Property=""Background"" Value=""{DynamicResource MmChipHover}""/>
              <Setter Property=""Foreground"" Value=""#FFFFFFFF""/>
            </Trigger>
            <Trigger Property=""IsChecked"" Value=""True"">
              <Setter TargetName=""Check"" Property=""Visibility"" Value=""Visible""/>
              <Setter TargetName=""TileCheck"" Property=""Visibility"" Value=""Visible""/>
              <Setter TargetName=""Bar"" Property=""Opacity"" Value=""0""/>
            </Trigger>
            <Trigger Property=""IsEnabled"" Value=""False"">
              <Setter Property=""Opacity"" Value=""0.38""/>
            </Trigger>
            <DataTrigger Binding=""{Binding Tag, RelativeSource={RelativeSource TemplatedParent}}"" Value=""dot"">
              <Setter TargetName=""TileDot"" Property=""Visibility"" Value=""Visible""/>
              <Setter TargetName=""RowDot"" Property=""Visibility"" Value=""Visible""/>
            </DataTrigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
</ResourceDictionary>
";
            ResourceDictionary rd = (ResourceDictionary)System.Windows.Markup.XamlReader.Parse(xaml);
            // 阻止画刷被 WPF 在模板实例化时自动冻结: 订阅 Changed 使 CanFreeze=false,
            // 否则打开菜单后再改 Color 会抛"只读状态"异常导致闪退
            foreach (object v in rd.Values)
            {
                var fb = v as SolidColorBrush;
                if (fb != null) fb.Changed += delegate { };
            }
            foreach (object k in rd.Keys) _menu.Resources[k] = rd[k];
            // 保存可变色画刷引用, 供黑白主题切换时直接改 Color
            _mmBg = (SolidColorBrush)rd["MmBg"];
            _mmBorder = (SolidColorBrush)rd["MmBorder"];
            _mmHover = (SolidColorBrush)rd["MmHover"];
            _mmText = (SolidColorBrush)rd["MmText"];
            _mmMuted = (SolidColorBrush)rd["MmMuted"];
            _mmSep = (SolidColorBrush)rd["MmSep"];
            _mmTile = (SolidColorBrush)rd["MmTile"];
            _mmTileBorder = (SolidColorBrush)rd["MmTileBorder"];
            _mmRow = (SolidColorBrush)rd["MmRow"];
            _mmRowBorder = (SolidColorBrush)rd["MmRowBorder"];
            _mmChip = (SolidColorBrush)rd["MmChip"];
            ApplyMenuTheme(false);
        }

        // v8.0 菜单黑白主题切换(改画刷 Color, 已加载的菜单即时生效)
        private void ToggleMenuTheme()
        {
            _menuLight = !_menuLight;
            ApplyMenuTheme(true);
            SaveSettings();
        }

        private void ApplyMenuTheme(bool announce)
        {
            if (_mmBg == null || _menu == null) return;
            // 目标颜色(深色=原配色, 浅色=白底深字) v10.8: 整体降 alpha, 让玻璃模糊透出来
            Color cBg, cBorder, cHover, cText, cMuted, cSep, cHoverBorder, cTile, cTileBorder, cRow, cRowBorder, cChip, cChipHover, cGlassTint;
            if (_menuLight)
            {
                cBg = Color.FromArgb(0x5C, 0xFF, 0xFF, 0xFF);
                cBorder = Color.FromArgb(0x26, 0, 0, 0);
                cHover = Color.FromArgb(0xA6, 0xE9, 0xEB, 0xF0);
                cText = Color.FromRgb(0x1B, 0x1C, 0x22);
                cMuted = Color.FromRgb(0x55, 0x59, 0x63);
                cSep = Color.FromArgb(0x14, 0, 0, 0);
                cHoverBorder = Color.FromArgb(0x2E, 0, 0, 0);
                cTile = Color.FromArgb(0x45, 0xF0, 0xF1, 0xF5);
                cTileBorder = Color.FromArgb(0x1A, 0, 0, 0);
                cRow = Color.FromArgb(0x45, 0xF6, 0xF7, 0xF9);
                cRowBorder = Color.FromArgb(0x14, 0, 0, 0);
                cChip = Color.FromArgb(0x17, 0, 0, 0);
                cChipHover = Color.FromArgb(0x24, 0, 0, 0);
                cGlassTint = Color.FromArgb(0x2E, 0xFF, 0xFF, 0xFF);
            }
            else
            {
                cBg = Color.FromArgb(0x4D, 0x13, 0x14, 0x19);
                cBorder = Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF);
                cHover = Color.FromArgb(0x8C, 0x2A, 0x2D, 0x36);
                cText = Color.FromRgb(0xF4, 0xF5, 0xF7);
                cMuted = Color.FromRgb(0x96, 0x9A, 0xA6);
                cSep = Color.FromArgb(0x17, 0xFF, 0xFF, 0xFF);
                cHoverBorder = Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF);
                cTile = Color.FromArgb(0x3D, 0x26, 0x28, 0x32);
                cTileBorder = Color.FromArgb(0x26, 0xFF, 0xFF, 0xFF);
                cRow = Color.FromArgb(0x3D, 0x20, 0x21, 0x28);
                cRowBorder = Color.FromArgb(0x1A, 0xFF, 0xFF, 0xFF);
                cChip = Color.FromArgb(0x1F, 0xFF, 0xFF, 0xFF);
                cChipHover = Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF);
                cGlassTint = Color.FromArgb(0x3D, 0x10, 0x11, 0x16);
            }
            // 整体替换画刷对象(不修改可能已被冻结的旧对象); XAML 用 DynamicResource 引用, 替换即时生效
            _mmBg = ReplaceBrush("MmBg", cBg);
            _mmBorder = ReplaceBrush("MmBorder", cBorder);
            _mmHover = ReplaceBrush("MmHover", cHover);
            _mmText = ReplaceBrush("MmText", cText);
            _mmMuted = ReplaceBrush("MmMuted", cMuted);
            _mmSep = ReplaceBrush("MmSep", cSep);
            ReplaceBrush("MmHoverBorder", cHoverBorder);
            _mmTile = ReplaceBrush("MmTile", cTile);
            _mmTileBorder = ReplaceBrush("MmTileBorder", cTileBorder);
            _mmRow = ReplaceBrush("MmRow", cRow);
            _mmRowBorder = ReplaceBrush("MmRowBorder", cRowBorder);
            _mmChip = ReplaceBrush("MmChip", cChip);
            ReplaceBrush("MmChipHover", cChipHover);
            ReplaceBrush("MmGlassTint", cGlassTint);
            if (announce) ShowBubble(_menuLight ? "菜单换成浅色主题喵" : "菜单换回深色主题喵", 1.6);
        }

        // 新建未冻结画刷并替换资源, 返回新对象(供字段更新)
        private SolidColorBrush ReplaceBrush(string key, Color c)
        {
            var b = new SolidColorBrush(c);
            _menu.Resources[key] = b;
            return b;
        }

        // ---------- 菜单 ----------
        private void BuildMenu()
        {
            _menu = new ContextMenu();
            _menu.Placement = System.Windows.Controls.Primitives.PlacementMode.AbsolutePoint;
            _menu.StaysOpen = true; // 接管关闭逻辑: 不自动响应外部点击/失焦, 由鼠标钩子按"非猫区域空白处"手动关闭
            // v7.10 点完不收起: 菜单一关就按原位置重开, 方便连续调色/调大小
            _menu.Closed += delegate
            {
                if (!_menuSticky) return;
                _menuSticky = false;
                ReopenStickyMenu();
            };
            ApplyMenuStyles();
            // v10.7 毛玻璃: 取模板里的玻璃层, 每次打开时抓一次屏幕背景做模糊
            _menu.ApplyTemplate();
            _menuGlassLayer = _menu.Template.FindName("GlassLayer", _menu) as FrameworkElement;
            _menuGlassRect = _menu.Template.FindName("GlassRect", _menu) as Rectangle;
            _menuGlassBrush = _menuGlassRect != null ? _menuGlassRect.Fill as ImageBrush : null;
            _menu.Opened += delegate { RefreshMenuGlass(); };

            // 天气
            var weatherMenu = new MenuItem { Header = "天气", Icon = MakeIcon("weather") };
            var wNow = new MenuItem { Header = "查看三天预报" };
            wNow.Click += delegate { ShowForecast(); };
            weatherMenu.Items.Add(wNow);
            var wRefresh = new MenuItem { Header = "立即刷新" };
            wRefresh.Click += delegate { FetchWeather(); ShowBubble("正在刷新天气喵…", 1.5); };
            weatherMenu.Items.Add(wRefresh);
            _chipItem = new MenuItem { Header = "显示天气角标", IsCheckable = true, IsChecked = _chipShow };
            _chipItem.Click += delegate { _chipShow = !_chipShow; _chip.Visibility = (_chipShow && !IsPeekingNow) ? Visibility.Visible : Visibility.Collapsed; SaveSettings(); };
            weatherMenu.Items.Add(_chipItem);
            weatherMenu.Items.Add(new Separator());
            var wCity = new MenuItem { Header = "设置城市…" };
            wCity.Click += delegate { AskCity(); };
            weatherMenu.Items.Add(wCity);
            var wAuto = new MenuItem { Header = "按IP自动定位" };
            wAuto.Click += delegate { _wCity = ""; _wAuto = true; _wLat = double.NaN; _wLon = double.NaN; _geoKey = "\x01"; SaveSettings(); FetchWeather(); ShowBubble("重新定位中喵…", 1.5); };
            weatherMenu.Items.Add(wAuto);
            // v1.3.6 精简主菜单: 天气/交互/键盘皮肤/管家 收进「更多」，常用项只保留 皮肤/大小/设置/归位/退出

            // 皮肤
            var skinMenu = new MenuItem { Header = "皮肤", Icon = MakeIcon("skin") };
            for (int i = 0; i < SkinIds.Length; i++)
            {
                string sid = SkinIds[i];
                string sname = SkinNames[i];
                var item = new MenuItem { Header = sname, IsCheckable = true };
                Action act = delegate { if (ApplySkin(sid, true)) ShowBubble(SkinSwitchGreeting(sid), 2.0); };
                Stay(item, act);
                StyleSkinMenuItem(item, sid, sname);
                skinMenu.Items.Add(item);
                _skinItems.Add(item); _skinVals.Add(sid);
            }
            _luoFormItem = new MenuItem { Header = "切换形态（当前：猫形态）", Visibility = Visibility.Collapsed };
            Stay(_luoFormItem, delegate { ToggleLuoForm(); });
            skinMenu.Items.Add(_luoFormItem);
            _luoActionMenu = new MenuItem { Header = "和罗小黑互动", Visibility = Visibility.Collapsed };
            var luoActScratch = new MenuItem { Header = "挠挠头" };
            Stay(luoActScratch, delegate { TriggerLuoAction("scratch"); });
            _luoActionMenu.Items.Add(luoActScratch);
            var luoActStand = new MenuItem { Header = "站起来" };
            Stay(luoActStand, delegate { TriggerLuoAction("stand"); });
            _luoActionMenu.Items.Add(luoActStand);
            var luoActHop = new MenuItem { Header = "跳两下" };
            Stay(luoActHop, delegate { TriggerLuoAction("hop"); });
            _luoActionMenu.Items.Add(luoActHop);
            _luoMenuSpecial = new MenuItem { Header = "玩毛线球" };
            Stay(_luoMenuSpecial, delegate { TriggerLuoAction("special"); });
            _luoActionMenu.Items.Add(_luoMenuSpecial);
            _luoMenuYawn = new MenuItem { Header = "打个哈欠" };
            Stay(_luoMenuYawn, delegate { TriggerLuoAction("yawn"); });
            _luoActionMenu.Items.Add(_luoMenuYawn);
            var luoActPeek = new MenuItem { Header = "探头张望" };
            Stay(luoActPeek, delegate { TriggerLuoAction("peek"); });
            _luoActionMenu.Items.Add(luoActPeek);
            _luoMenuPlay = new MenuItem { Header = "蹭蹭撒娇" };
            Stay(_luoMenuPlay, delegate { TriggerLuoAction("play"); });
            _luoActionMenu.Items.Add(_luoMenuPlay);
            skinMenu.Items.Add(_luoActionMenu);
            _menu.Items.Add(skinMenu);

            // 交互: 睡觉/碎碎念/烦躁 三档可调
            var interMenu = new MenuItem { Header = "交互", Icon = MakeIcon("gear") };
            var sleepMenu = new MenuItem { Header = "睡觉等待(不打字)" };
            string[] slNames = { "10秒", "20秒", "30秒", "1分钟", "2分钟", "5分钟", "不睡觉" };
            int[] slVals = { 10, 20, 30, 60, 120, 300, 0 };
            for (int i = 0; i < slVals.Length; i++)
            {
                var item = new MenuItem { Header = slNames[i], IsCheckable = true };
                int sv = slVals[i]; string sn = slNames[i];
                Action act = delegate { _sleepIdleSec = sv; SaveSettings(); SyncMenuChecks(); ShowBubble(sv == 0 ? "好喵，不睡了，陪你一直工作喵" : sn + "没打字就眯一会睡喵~", 2.0); };
                Stay(item, act);
                sleepMenu.Items.Add(item);
                _sleepItems.Add(item); _sleepVals.Add(sv);
            }
            interMenu.Items.Add(sleepMenu);
            var chatMenu = new MenuItem { Header = "碎碎念频率" };
            string[] chNames = { "话痨 (12~30秒)", "标准 (30~105秒)", "安静 (90~240秒)", "极安静 (4~10分钟)" };
            for (int i = 0; i < chNames.Length; i++)
            {
                var item = new MenuItem { Header = chNames[i], IsCheckable = true };
                int lv = i;
                Action act = delegate { _chatLevel = lv; SaveSettings(); SyncMenuChecks(); ShowBubble("碎碎念频率调好喵~", 1.6); };
                Stay(item, act);
                chatMenu.Items.Add(item);
                _chatItems.Add(item);
            }
            interMenu.Items.Add(chatMenu);
            var irritMenu = new MenuItem { Header = "烦躁阈值(连续打字)" };
            string[] irNames = { "5秒", "10秒", "20秒", "30秒", "60秒", "关闭烦躁" };
            int[] irVals = { 5, 10, 20, 30, 60, 0 };
            for (int i = 0; i < irVals.Length; i++)
            {
                var item = new MenuItem { Header = irNames[i], IsCheckable = true };
                int iv = irVals[i]; string inn = irNames[i];
                Action act = delegate { _irritSec = iv; SaveSettings(); SyncMenuChecks(); ShowBubble(iv == 0 ? "好喵，不烦躁了，温柔模式喵" : "连续打字" + inn + "才会烦躁喵~", 2.0); };
                Stay(item, act);
                irritMenu.Items.Add(item);
                _irritItems.Add(item); _irritVals.Add(iv);
            }
            interMenu.Items.Add(irritMenu);

            // 大小
            var sizeMenu = new MenuItem { Header = "大小", Icon = MakeIcon("size") };
            string[] names = { "小", "中", "大", "特大" };
            double[] scales = { 0.75, 1.0, 1.3, 1.6 };
            for (int i = 0; i < names.Length; i++)
            {
                var item = new MenuItem { Header = names[i], IsCheckable = true };
                double s = scales[i];
                Action act = delegate { SetScale(s); };
                Stay(item, act);
                sizeMenu.Items.Add(item);
                _sizeItems.Add(item); _sizeVals.Add(s);
            }
            sizeMenu.Items.Add(new Separator());
            sizeMenu.Items.Add(new MenuItem { Header = "按住Ctrl+滚轮=无极缩放", IsEnabled = false });
            _menu.Items.Add(sizeMenu);

            // 设置(外观/功能开关/问答/系统 四个子菜单)
            _menu.Items.Add(BuildSettingsMenu());

            // 更多: 低频功能收纳，避免主菜单铺满 9 格
            var moreMenu = new MenuItem { Header = "更多", Icon = MakeIcon("monitor") };
            moreMenu.Items.Add(weatherMenu);
            moreMenu.Items.Add(interMenu);
            moreMenu.Items.Add(BuildKeyboardSkinMenu());
            var mgr = new MenuItem { Header = "管家", Icon = MakeIcon("monitor") };
            mgr.Click += delegate { ShowManager(); };
            moreMenu.Items.Add(mgr);
            _menu.Items.Add(moreMenu);

            var reset = new MenuItem { Header = "归位", Icon = MakeIcon("reset") };
            reset.Click += delegate { ResetPosition(); };
            _menu.Items.Add(reset);

            var exit = new MenuItem { Header = "退出", Icon = MakeIcon("exit") };
            exit.Click += delegate { Close(); };
            _menu.Items.Add(exit);

            _menu.Opened += delegate { ApplyTopVisibility(); WireAskControls(); RetargetMenuPopups(); DiagRoles(); FocusAskBoxWhenReady(); RefreshSkinPackDot(); if ((DateTime.UtcNow - _lastSkinPackCheckUtc).TotalMinutes > 10) CheckSkinPackUpdates(); };
            _menu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(delegate { FocusAskBoxWhenReady(); }));
            _menu.Closed += delegate
            {
                // 菜单关闭后把焦点还给之前的窗口, 避免打字焦点被猫抢走
                if (_prevForeground != IntPtr.Zero) { try { SetForegroundWindow(_prevForeground); } catch { } _prevForeground = IntPtr.Zero; }
                SyncMenuChecks();
            };
            // 顶级项已全部添加: 收集并填充"菜单显示/隐藏"子菜单, 再应用一次可见性
            PopulateVisibilityMenu();
            ApplyTopVisibility();
            SyncMenuChecks();
        }

        private bool _diagCapWired;
        private void DiagRoles()
        {
            foreach (object o in _menu.Items)
            {
                var tmi = o as MenuItem;
                if (tmi != null)
                {
                    var parent = ItemsControl.ItemsControlFromItemContainer(tmi);
                    Log("DIAG role=" + tmi.Role + " parentType=" + (parent == null ? "null" : parent.GetType().Name)
                        + " header=" + GetHeaderText(tmi) + " hasItems=" + tmi.HasItems);
                }
            }
            if (!_diagCapWired)
            {
                _diagCapWired = true;
                _menu.LostMouseCapture += delegate
                {
                    Log("DIAG LostMouseCapture captured=" + (Mouse.Captured == null ? "null" : Mouse.Captured.GetType().Name)
                        + " keepAlive=" + _menuKeepAlive);
                    if (_menuKeepAlive)
                    {
                        // 类处理器已把 IsMenuMode=false 并级联关闭子菜单; 这里立即恢复
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (_menuKeepItem != null && !_menuKeepItem.IsSubmenuOpen)
                                _menuKeepItem.IsSubmenuOpen = true;
                            Mouse.Capture(_menu, CaptureMode.SubTree);
                            Log("DIAG recapture done");
                        }), System.Windows.Threading.DispatcherPriority.Input);
                    }
                };
            }
        }

        // 所有层级子菜单的 Popup 都改为手动定位:
        // 递归遍历菜单树, 每个 Popup 打开后按其父卡片的实际屏幕位置和展开方向,
        // 用 Win32 直接移动窗口, 保证各级菜单依次贴边展开、互不遮挡(父级翻转到右侧时, 子级继续向右)
        private void RetargetMenuPopups()
        {
            foreach (object o in _menu.Items)
            {
                var tmi = o as MenuItem;
                if (tmi != null) WireMenuItemPopup(tmi);
            }
        }

        private void WireMenuItemPopup(MenuItem mi)
        {
            try
            {
                mi.ApplyTemplate();
                if (_diagSubItems.Add(mi))
                {
                    var weakMi = mi;
                    weakMi.SubmenuClosed += delegate
                    {
                        var frames = new System.Diagnostics.StackTrace(2).GetFrames();
                        string st = "";
                        int n = Math.Min(14, frames.Length);
                        for (int i = 0; i < n; i++) st += frames[i].GetMethod().Name + " <- ";
                        Log("DIAG submenu CLOSED header=" + GetHeaderText(weakMi) + " stack=" + st);
                    };
                }
                var pop = mi.Template.FindName("PART_Popup", mi) as System.Windows.Controls.Primitives.Popup;
                if (pop != null && (pop.Tag as string) != "wired")
                {
                    pop.Tag = "wired";
                    pop.StaysOpen = true; // 子菜单也不自动响应外部点击, 关闭统一由鼠标钩子按"非猫区域"处理
                    pop.Opened += delegate { RepositionPopup(mi, pop); };
                }
                foreach (object c in mi.Items)
                {
                    var cm = c as MenuItem;
                    if (cm != null) WireMenuItemPopup(cm);
                }
            }
            catch { }
        }

        // 找到 MenuItem 所在的父级可见卡片: 顶级 -> 主 Card; 子级 -> 父 MenuItem 的 Popup.Child
        private FrameworkElement FindParentCard(MenuItem mi)
        {
            var parent = ItemsControl.ItemsControlFromItemContainer(mi);
            var pmi = parent as MenuItem;
            if (pmi != null)
            {
                pmi.ApplyTemplate();
                var pp = pmi.Template.FindName("PART_Popup", pmi) as System.Windows.Controls.Primitives.Popup;
                if (pp == null) return null;
                return pp.Child as FrameworkElement;
            }
            return _menu.Template.FindName("Card", _menu) as FrameworkElement;
        }

        private void RepositionPopup(MenuItem mi, System.Windows.Controls.Primitives.Popup pop)
        {
            try
            {
                var sub = pop.Child as FrameworkElement;
                FrameworkElement parentCard = FindParentCard(mi);
                if (sub == null || parentCard == null) return;
                Point pOrigin = parentCard.PointToScreen(new Point(0, 0));
                double pLeft = pOrigin.X, pTop = pOrigin.Y;
                double pRight = pLeft + parentCard.ActualWidth;
                // 主 Card 屏幕矩形, 用于判断父级当前在主菜单左侧还是右侧
                var mainCard = _menu.Template.FindName("Card", _menu) as FrameworkElement;
                Point mOrigin = mainCard.PointToScreen(new Point(0, 0));
                double mLeft = mOrigin.X, mRight = mLeft + mainCard.ActualWidth;
                double subW = sub.ActualWidth, subH = sub.ActualHeight;
                Rect wa = SystemParameters.WorkArea;
                const double gap = 6;
                bool goRight = pLeft >= mRight - 1; // 父级已在右侧 -> 继续向右; 顶级/左侧 -> 向左
                double x;
                if (goRight)
                {
                    x = pRight + gap;
                    if (x + subW > wa.Right - 4) x = pLeft - subW - gap; // 右侧放不下 -> 反向
                }
                else
                {
                    x = pLeft - subW - gap;
                    if (x < wa.Left + 4) x = pRight + gap; // 左侧放不下 -> 反向
                }
                double y = pTop;
                if (y + subH > wa.Bottom - 4) y = wa.Bottom - subH - 4;
                if (y < wa.Top + 4) y = wa.Top + 4;
                var src = PresentationSource.FromVisual(sub) as HwndSource;
                if (src != null)
                    SetWindowPos(src.Handle, IntPtr.Zero, (int)Math.Round(x), (int)Math.Round(y), 0, 0,
                                 SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
            }
            catch { }
        }

        // 功能窗口(调色板)定位到当前展开子菜单的外侧, 方向跟随子菜单(默认向左、翻转后向右),
        // 与子菜单/主菜单错开互不遮挡; 否则调色板与左侧展开的子菜单重叠, 控件被挡住会点不动
        private void PositionPanelBesideMenu(Window win, double wd, double ht)
        {
            try
            {
                Rect wa = SystemParameters.WorkArea;
                const double gap = 6;
                var mainCard = _menu.Template.FindName("Card", _menu) as FrameworkElement;
                if (mainCard == null) return;
                Point mOrigin = mainCard.PointToScreen(new Point(0, 0));
                double mLeft = mOrigin.X, mRight = mLeft + mainCard.ActualWidth;

                FrameworkElement anchor = null;
                MenuItem keep = _menuKeepItem;
                if (keep != null)
                {
                    keep.ApplyTemplate();
                    var pp = keep.Template.FindName("PART_Popup", keep) as System.Windows.Controls.Primitives.Popup;
                    if (pp != null) anchor = pp.Child as FrameworkElement;
                }
                if (anchor == null || !anchor.IsVisible) anchor = mainCard;

                Point aOrigin = anchor.PointToScreen(new Point(0, 0));
                double aLeft = aOrigin.X, aTop = aOrigin.Y;
                double aRight = aLeft + anchor.ActualWidth;
                bool onRight = aLeft >= mRight - 1; // 子菜单已翻到主菜单右侧 -> 调色板继续向右

                double x;
                if (onRight)
                {
                    x = aRight + gap;
                    if (x + wd > wa.Right - 4) x = aLeft - wd - gap; // 右侧放不下 -> 反向
                }
                else
                {
                    x = aLeft - wd - gap;
                    if (x < wa.Left + 4) x = aRight + gap; // 左侧放不下 -> 反向
                }
                double y = aTop;
                if (y + ht > wa.Bottom - 4) y = wa.Bottom - ht - 4;
                if (y < wa.Top + 4) y = wa.Top + 4;
                if (x + wd > wa.Right - 4) x = wa.Right - wd - 4;
                if (x < wa.Left + 4) x = wa.Left + 4;
                win.Left = x;
                win.Top = y;
            }
            catch { }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint flags);
        private const uint SWP_NOSIZE = 0x0001, SWP_NOZORDER = 0x0004, SWP_NOACTIVATE = 0x0010;

        // 让功能窗口"可点击但不激活": 加 WS_EX_NOACTIVATE, 焦点始终留在菜单, 菜单链不会因窗口激活而关闭
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLongEx(IntPtr h, int idx);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] private static extern int SetWindowLongEx(IntPtr h, int idx, int val);
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private static void MakeWindowNoActivate(Window win)
        {
            win.SourceInitialized += delegate
            {
                try
                {
                    var helper = new WindowInteropHelper(win);
                    int ex = GetWindowLongEx(helper.Handle, GWL_EXSTYLE);
                    SetWindowLongEx(helper.Handle, GWL_EXSTYLE, ex | WS_EX_NOACTIVATE);
                }
                catch { }
            };
        }

        // v8.0 菜单顶部问答框/主题按钮接线(模板加载后按名字找控件, 只接一次)
        private void WireAskControls()
        {
            if (_askBox != null) return;
            try
            {
                _askBar = _menu.Template.FindName("AskBar", _menu) as Border;
                _askBox = _menu.Template.FindName("AskInput", _menu) as TextBox;
                _askSend = _menu.Template.FindName("AskSend", _menu) as Button;
                _themeBtn = _menu.Template.FindName("ThemeBtn", _menu) as Button;
                var hint = _menu.Template.FindName("AskHint", _menu) as TextBlock;
                if (_askBox == null) return;
                _askBox.KeyDown += delegate(object s, KeyEventArgs e)
                {
                    if (e.Key == Key.Enter) { SubmitAsk(); e.Handled = true; }
                };
                _askBox.TextChanged += delegate { if (hint != null) hint.Visibility = _askBox.Text.Length > 0 ? Visibility.Collapsed : Visibility.Visible; };
                _askBox.GotKeyboardFocus += delegate { if (hint != null && _askBox.Text.Length == 0) hint.Visibility = Visibility.Collapsed; };
                _askBox.LostKeyboardFocus += delegate { if (hint != null && _askBox.Text.Length == 0) hint.Visibility = Visibility.Visible; };
                if (_askSend != null)
                {
                    _askSend.Click += delegate { SubmitAsk(); };
                    _askSend.ToolTip = "输入问题后点此提问；不输入直接点，可修改 AI 配置";
                }
                if (_themeBtn != null) _themeBtn.Click += delegate { ToggleMenuTheme(); FocusAskBoxWhenReady(); };
                if (hint != null) hint.Visibility = _askBox.Text.Length > 0 ? Visibility.Collapsed : Visibility.Visible;
                ApplyAskVisibility();
                FocusAskBoxWhenReady();
            }
            catch (Exception ex) { Log("问答接线失败: " + ex.Message); }
        }

        // v1.3.7 菜单打开/点选后自动把键盘焦点放回问答框，省去每次先点一下输入框
        private void FocusAskBoxWhenReady()
        {
            Action focusAct = delegate
            {
                try
                {
                    if (_menu == null || !_menu.IsOpen) return;
                    if (_askBox == null || _askBar == null || _askBar.Visibility != Visibility.Visible) return;
                    if (!_askBox.IsVisible || !_askBox.IsEnabled) return;
                    _askBox.Focus();
                    Keyboard.Focus(_askBox);
                    _askBox.CaretIndex = _askBox.Text.Length;
                }
                catch { }
            };
            try { Dispatcher.BeginInvoke(DispatcherPriority.Input, focusAct); } catch { }
            try { Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, focusAct); } catch { }
        }

        // 根据是否已配置 API 控制问答区显隐(未配置则隐藏)
        private void ApplyAskVisibility()
        {
            if (_askBar != null) _askBar.Visibility = _askMode == 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        // v1.3.6 问答窗快捷设置：识别「变大一些」「换皮肤」等意图后，在模型旁弹出可点的选项卡片
        private void ShowQuickChoices(string title, string hint, string[] labels, Action<int> onPick)
        {
            try { if (_quickWin != null) _quickWin.Close(); } catch { }
            _menuSticky = false;
            try { if (_menu != null) _menu.IsOpen = false; } catch { }
            var win = new Window
            {
                Title = title, Width = 340, SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this,
                ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false, Topmost = true,
                AllowsTransparency = true, WindowStyle = WindowStyle.None, Background = Brushes.Transparent
            };
            _quickWin = win;
            var card = new Border
            {
                Margin = new Thickness(12),
                Background = new SolidColorBrush(Color.FromRgb(0x20, 0x22, 0x2B)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x34, 0x38, 0x47)),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(15),
                Effect = new DropShadowEffect { BlurRadius = 24, ShadowDepth = 0, Opacity = 0.5, Color = Colors.Black }
            };
            var sp = new StackPanel { Margin = new Thickness(18, 14, 18, 16) };
            var head = new Grid { Margin = new Thickness(0, 0, 0, 4) };
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.Children.Add(new TextBlock
            {
                Text = title, Foreground = Brushes.White, FontSize = 15, FontWeight = FontWeights.SemiBold,
                FontFamily = new FontFamily("Microsoft YaHei"), VerticalAlignment = VerticalAlignment.Center
            });
            var close = new Button
            {
                Content = "✕", Width = 28, Height = 28, Foreground = new SolidColorBrush(Color.FromRgb(0x9A, 0xA2, 0xB8)),
                Background = Brushes.Transparent, BorderThickness = new Thickness(0), FontSize = 11,
                Cursor = Cursors.Hand, Template = RoundedBtnTemplate(false)
            };
            Grid.SetColumn(close, 1);
            close.Click += delegate { try { win.Close(); } catch { } };
            head.Children.Add(close);
            sp.Children.Add(head);
            if (!string.IsNullOrEmpty(hint))
            {
                sp.Children.Add(new TextBlock
                {
                    Text = hint, Foreground = new SolidColorBrush(Color.FromRgb(0x9A, 0xA2, 0xB8)),
                    FontSize = 11.5, FontFamily = new FontFamily("Microsoft YaHei"),
                    TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 8)
                });
            }
            for (int i = 0; i < labels.Length; i++)
            {
                int idx = i;
                var b = new Button
                {
                    Content = labels[i], Height = 36, Margin = new Thickness(0, 5, 0, 0),
                    Foreground = Brushes.White, Background = new SolidColorBrush(Color.FromRgb(0x2C, 0x31, 0x42)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0x3D, 0x44, 0x5A)), BorderThickness = new Thickness(1),
                    FontSize = 13, FontFamily = new FontFamily("Microsoft YaHei"), Cursor = Cursors.Hand,
                    HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center
                };
                b.Template = RoundedBtnTemplate(false);
                b.Click += delegate
                {
                    try { if (_quickWin == win) _quickWin = null; win.Close(); } catch { }
                    try { if (onPick != null) onPick(idx); } catch (Exception ex) { Log("快捷设置执行失败: " + ex.Message); }
                };
                sp.Children.Add(b);
            }
            card.Child = sp;
            win.Content = card;
            win.Closed += delegate { if (_quickWin == win) _quickWin = null; };
            win.Show();
            try { win.Activate(); } catch { }
        }

        private void ShowQuickSizeChoices()
        {
            double[] vals = { 0.75, 1.0, 1.3, 1.6 };
            string[] names = { "小 · 0.75×", "中 · 1.00×", "大 · 1.30×", "特大 · 1.60×" };
            string[] labels = new string[vals.Length];
            for (int i = 0; i < vals.Length; i++) labels[i] = names[i] + (Math.Abs(_scale - vals[i]) < 0.01 ? "（当前）" : "");
            ShowQuickChoices("调整大小", "当前 " + _scale.ToString("0.00", CultureInfo.InvariantCulture) + "×，选一个立即生效：", labels, delegate(int i)
            {
                SetScale(vals[i]);
                ShowBubble("大小换成「" + names[i].Split(' ')[0] + "」啦喵~", 1.7);
            });
        }

        private static string SkinSwitchGreeting(string sid)
        {
            if (sid == "default") return "回到柒嘿本体喵~";
            if (sid == "kuro") return "呆猫上线喵~";
            if (sid == "qiyu") return "祁煜上线，画笔和键盘都准备好了~";
            if (sid == "miku") return "初音未来上线，双马尾和键盘都就位啦~";
            if (sid == "luo") return "罗小黑上线，双击我可以随时切换猫形态和人形态喵~";
            return "仆姆上线喵~";
        }

        private void ShowQuickSkinChoices()
        {
            var ids = new List<string>();
            var labels = new List<string>();
            for (int i = 0; i < SkinIds.Length; i++)
            {
                string sid = SkinIds[i];
                if (IsPackSkin(sid) && !IsSkinPackInstalled(sid)) continue;
                ids.Add(sid);
                labels.Add(SkinNames[i] + (sid == _skin ? "（当前）" : ""));
            }
            ShowQuickChoices("选择皮肤", "点一个就换装：", labels.ToArray(), delegate(int i)
            {
                string sid = ids[i];
                ApplySkin(sid, true);
                ShowBubble(SkinSwitchGreeting(sid), 2.0);
            });
        }

        private void ShowQuickThemeChoices()
        {
            string[] labels = { "深色菜单" + (_menuLight ? "" : "（当前）"), "浅色菜单" + (_menuLight ? "（当前）" : "") };
            ShowQuickChoices("菜单主题", "选择菜单的黑白配色：", labels, delegate(int i)
            {
                bool wantLight = i == 1;
                if (_menuLight != wantLight) ToggleMenuTheme();
                ShowBubble(wantLight ? "菜单换成浅色啦喵" : "菜单换成深色啦喵", 1.6);
            });
        }

        private void ShowQuickChatChoices()
        {
            string[] names = { "话痨", "标准", "安静", "极安静" };
            string[] labels = new string[names.Length];
            for (int i = 0; i < names.Length; i++) labels[i] = names[i] + (i == _chatLevel ? "（当前）" : "");
            ShowQuickChoices("碎碎念频率", "希望我多久念叨一次？", labels, delegate(int i)
            {
                _chatLevel = i; SaveSettings(); SyncMenuChecks();
                ShowBubble("碎碎念调成「" + names[i] + "」啦喵", 1.6);
            });
        }

        private void ShowQuickSleepChoices()
        {
            string[] names = { "30秒", "1分钟", "2分钟", "5分钟", "不睡觉" };
            int[] vals = { 30, 60, 120, 300, 0 };
            string[] labels = new string[names.Length];
            for (int i = 0; i < names.Length; i++) labels[i] = names[i] + (vals[i] == _sleepIdleSec ? "（当前）" : "");
            ShowQuickChoices("睡觉等待", "多久不打字就眯一会？", labels, delegate(int i)
            {
                _sleepIdleSec = vals[i]; SaveSettings(); SyncMenuChecks();
                ShowBubble(vals[i] == 0 ? "好喵，不睡了，陪你一直工作喵" : names[i] + "没打字就眯一会睡喵~", 1.8);
            });
        }

        private void ShowQuickToggle(string title, string hint, Func<bool> get, Action<bool> set, string onMsg, string offMsg)
        {
            bool cur = get();
            string[] labels = { "开启" + (cur ? "（当前）" : ""), "关闭" + (cur ? "" : "（当前）") };
            ShowQuickChoices(title, hint, labels, delegate(int i)
            {
                bool want = i == 0;
                if (get() != want) { set(want); SaveSettings(); }
                ShowBubble(want ? onMsg : offMsg, 1.8);
            });
        }

        private string NormalizeQuickText(string q)
        {
            return Regex.Replace((q ?? "").Trim().ToLowerInvariant(), @"[\s，。！？、,.!?~～]+", "");
        }

        // 返回 true 表示这句话已当作快捷设置处理(已弹出选项卡片)，不再交给问答引擎
        private bool TryHandleQuickSetting(string q)
        {
            string qn = NormalizeQuickText(q);
            if (qn.Length == 0) return false;
            bool sizeHit = IsAny(qn, "变大", "变小", "大一点", "小一点", "大些", "小些", "大点", "小点", "放大", "缩小", "调大", "调小", "太大", "太小", "大小", "尺寸", "缩放")
                || qn == "大" || qn == "小" || qn == "中";
            if (sizeHit) { ShowQuickSizeChoices(); return true; }
            if (IsAny(qn, "换皮肤", "换装", "皮肤", "仆姆", "呆猫", "柒嘿", "换角色")) { ShowQuickSkinChoices(); return true; }
            if (IsAny(qn, "菜单主题", "深浅主题", "黑白主题", "主题", "深色", "浅色", "菜单颜色")) { ShowQuickThemeChoices(); return true; }
            if (IsAny(qn, "碎碎念", "话痨", "安静点", "安静", "太吵", "啰嗦", "少说话", "多说话")) { ShowQuickChatChoices(); return true; }
            if (IsAny(qn, "睡觉等待", "打瞌睡", "睡多久", "别睡", "不睡", "睡觉")) { ShowQuickSleepChoices(); return true; }
            if (IsAny(qn, "全屏探头", "全屏", "看视频", "打游戏"))
            {
                ShowQuickToggle("全屏贴边探头", "全屏看视频/玩游戏时是否只探出猫头？", () => _autoHideFs, v => _autoHideFs = v,
                    "好喵，全屏也一直陪着你喵", "全屏时我躲到边缘探头喵");
                return true;
            }
            if (IsAny(qn, "密码保护", "眼罩", "输密码"))
            {
                ShowQuickToggle("密码保护", "输密码时自动戴眼罩并隐藏飘字？", () => _privacyProtect, v => _privacyProtect = v,
                    "密码保护开好啦喵", "密码保护关掉啦喵");
                return true;
            }
            if (IsAny(qn, "音乐律动", "音符", "跟着音乐", "摇头"))
            {
                ShowQuickToggle("音乐律动", "听歌时跟着节奏晃并飘音符？", () => _musicGroove, v => { _musicGroove = v; if (!v) _musicActive = false; },
                    "放音乐时我会跟着晃喵", "音乐律动关掉啦喵");
                return true;
            }
            if (IsAny(qn, "眼神变化", "眼神", "看来看去"))
            {
                ShowQuickToggle("眼神变化", "让眼睛随机看来看去？", () => _eyeExpr, v => _eyeExpr = v,
                    "眼睛活过来啦，我会看来看去喵", "眼神定住啦喵");
                return true;
            }
            if (IsAny(qn, "天气角标", "角标"))
            {
                ShowQuickToggle("天气角标", "在头顶显示天气小角标？", () => _chipShow,
                    v => { _chipShow = v; _chip.Visibility = (v && !IsPeekingNow) ? Visibility.Visible : Visibility.Collapsed; },
                    "天气角标显示出来喵", "天气角标藏起来啦");
                return true;
            }
            if (IsAny(qn, "开机自启", "自启动", "开机启动", "开机自动"))
            {
                ShowQuickToggle("开机自启", "开机后自动启动打字猫？", IsAutoStart, v => SetAutoStart(v),
                    "好喵，下次开机我就来陪你", "开机自启关掉啦喵");
                return true;
            }
            return false;
        }

        private void SubmitAsk()
        {
            if (_askBox == null) return;
            string q = _askBox.Text.Trim();
            if (q.Length == 0)
            {
                // 云端模式下问答框为空时点「问」= 调出 AI 配置窗, 方便查看/修改 Key; 有内容时正常提问
                if (_askMode == 2) ShowAiConfigWindow();
                else ShowBubble("想问什么就打字，再点「问」喵", 1.8);
                return;
            }
            if (_askMode == 0) { ShowBubble("问答已关闭，可在设置里开启喵", 2.0); return; }
            if (TryHandleQuickSetting(q)) { _askBox.Text = ""; return; }
            if (_askMode == 1)
            {
                // 本地规则引擎, 离线可用, 不联网
                _askBox.Text = "";
                try { ShowBubble(AnswerQuestion(q), 6.0); }
                catch (Exception ex) { Log("本地问答异常: " + ex.Message); ShowBubble("这个问题我还没学会喵", 3.0); }
                FocusAskBoxWhenReady();
                return;
            }
            // 云端大模型(OpenAI 兼容)
            if (!AiReady) { ShowBubble("还没填 API Key，先去设置里配置喵", 2.6); ShowAiConfigWindow(); return; }
            if (_aiBusy) { ShowBubble("上一个问题还在想，稍等一下喵", 1.5); return; }
            _askBox.Text = "";
            _askBox.IsEnabled = false;
            ShowBubble("让我想想…", 8);
            AskAiAsync(q);
        }

        // 异步调用 OpenAI 兼容 Chat Completions, 不阻塞 UI; 对话不保留、不落地
        private async void AskAiAsync(string question)
        {
            _aiBusy = true;
            string answer;
            try
            {
                string trimmed = _aiBaseUrl.TrimEnd('/');
                string url;
                if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase)) url = trimmed;
                else if (EndsWithVersion(trimmed)) url = trimmed + "/chat/completions";
                else url = trimmed + "/v1/chat/completions";
                string payload = "{"
                    + "\"model\":\"" + JsonEscape(_aiModel) + "\","
                    + "\"messages\":[{\"role\":\"user\",\"content\":\"" + JsonEscape(question) + "\"}],"
                    + "\"temperature\":0.7,\"stream\":false}";
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json";
                req.Headers[HttpRequestHeader.Authorization] = "Bearer " + _aiKey;
                req.Timeout = 30000;
                byte[] data = Encoding.UTF8.GetBytes(payload);
                using (Stream rs = await Task.Factory.FromAsync(
                    new Func<AsyncCallback, object, IAsyncResult>(req.BeginGetRequestStream),
                    new Func<IAsyncResult, Stream>(req.EndGetRequestStream), null))
                    await rs.WriteAsync(data, 0, data.Length);
                using (var resp = (HttpWebResponse)await Task.Factory.FromAsync(
                    new Func<AsyncCallback, object, IAsyncResult>(req.BeginGetResponse),
                    new Func<IAsyncResult, WebResponse>(req.EndGetResponse), null))
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    answer = ParseAiReply(await sr.ReadToEndAsync());
            }
            catch (WebException wex)
            {
                string err = "";
                try
                {
                    if (wex.Response != null)
                        using (Stream er = wex.Response.GetResponseStream())
                        using (var rr = new StreamReader(er)) err = rr.ReadToEnd();
                }
                catch { }
                answer = "调用失败喵：" + wex.Status + (err.Length > 0 ? "（" + Truncate(err, 180) + "）" : "");
                Log("AI 调用失败: " + wex.Message + " " + err);
            }
            catch (Exception ex)
            {
                answer = "我一时答不上来喵…（" + ex.Message + "）";
                Log("AI 问答异常: " + ex);
            }
            _aiBusy = false;
            Dispatcher.Invoke(delegate
            {
                if (_askBox != null) _askBox.IsEnabled = true;
                double dur = Math.Max(3, Math.Min(10, 1.5 + answer.Length / 8.0));
                ShowBubble(answer, dur);
                FocusAskBoxWhenReady();
            });
        }

        // 从 OpenAI 响应 JSON 提取 choices[0].message.content(轻量手写解析, 不引外部库)
        private static string ParseAiReply(string body)
        {
            int ci = body.IndexOf("\"choices\"", StringComparison.Ordinal);
            if (ci < 0) return "返回内容解析失败喵（" + Truncate(body, 120) + "）";
            int mi = body.IndexOf("\"message\"", ci, StringComparison.Ordinal);
            if (mi < 0) mi = ci;
            int ct = body.IndexOf("\"content\"", mi, StringComparison.Ordinal);
            if (ct < 0) return "返回内容解析失败喵";
            int colon = body.IndexOf(':', ct);
            int q1 = body.IndexOf('"', colon + 1);
            if (q1 < 0) return "返回内容解析失败喵";
            var sb = new StringBuilder();
            int i = q1 + 1;
            while (i < body.Length)
            {
                char ch = body[i];
                if (ch == '\\' && i + 1 < body.Length)
                {
                    char n = body[i + 1];
                    if (n == 'n') sb.Append('\n');
                    else if (n == 't') sb.Append('\t');
                    else if (n == 'r') { }
                    else if (n == 'u' && i + 5 < body.Length)
                    {
                        int code;
                        if (int.TryParse(body.Substring(i + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code)) sb.Append((char)code);
                        i += 6; continue;
                    }
                    else sb.Append(n);
                    i += 2; continue;
                }
                if (ch == '"') break;
                sb.Append(ch);
                i++;
            }
            string r = sb.ToString().Trim();
            return r.Length > 0 ? r : "（空回复）";
        }

        // 判断 URL 最后一段是否为版本号(如 /v1 /v2 /v3), 用于兼容豆包 /api/v3 等地址
        private static bool EndsWithVersion(string s)
        {
            int slash = s.LastIndexOf('/');
            if (slash < 0 || slash == s.Length - 1) return false;
            string seg = s.Substring(slash + 1);
            if (seg.Length < 2 || seg[0] != 'v') return false;
            for (int i = 1; i < seg.Length; i++) if (!char.IsDigit(seg[i])) return false;
            return true;
        }

        private static string JsonEscape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder();
            foreach (char ch in s)
            {
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 0x20) sb.Append("\\u" + ((int)ch).ToString("x4", CultureInfo.InvariantCulture));
                        else sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }

        private static string Truncate(string s, int n)
        {
            if (s == null) return "";
            s = s.Replace('\n', ' ').Replace('\r', ' ');
            return s.Length <= n ? s : s.Substring(0, n);
        }

        // v8.0 本地规则问答引擎(零依赖: 天气复用已抓取数据, 状态用本地 API/WMI, 知识用关键词库)
        private string AnswerQuestion(string q)
        {
            q = q.Trim();
            // —— 身份/问候(最高频, 先判) ——
            if (IsAny(q, "你是谁", "你叫什么", "名字", "叫啥")) return "我是柒嘿，一只黑色打字猫，专门趴在你桌面上陪你打字喵";
            if (IsAny(q, "你好", "您好", "嗨", "hi", "hello", "在吗", "在么")) return "你好喵，我在呢，今天也要元气满满哦";
            if (IsAny(q, "你会什么", "能干什么", "有什么功能", "会啥")) return "我会陪你打字、看天气、报电脑状态、随机碎碎念，还会跟着音乐晃，摸摸我的头还会呼噜喵；在问答框输入「变大一些」「换皮肤」「安静一点」还能直接快捷设置喵";
            // —— 天气 ——
            if (q.Contains("天气") || q.Contains("气温") || q.Contains("下雨") || q.Contains("冷不冷") || q.Contains("热不热") || q.Contains("多少度"))
                return AnswerWeather();
            // —— 时间日期 ——
            if (q.Contains("几点") || q.Contains("现在什么时间") || q.Contains("现在时间"))
                return "现在是" + DateTime.Now.ToString("HH:mm") + "喵，" + DateTime.Now.ToString("M月d日") + WeekCn((int)DateTime.Now.DayOfWeek);
            if (q.Contains("日期") || q.Contains("几号") || q.Contains("星期") || q.Contains("周几"))
                return "今天是" + DateTime.Now.ToString("yyyy年M月d日") + WeekCn((int)DateTime.Now.DayOfWeek);
            // —— 电脑状态 ——
            if (q.Contains("电量") || q.Contains("电池") || q.Contains("充电")) return AnswerBattery();
            if (q.Contains("开机多久") || q.Contains("运行多久") || q.Contains("启动多久") || q.Contains("开机多长")) return AnswerUptime();
            if (q.Contains("空间") || q.Contains("剩多少") || q.Contains("还剩") || q.Contains("c盘") || q.Contains("d盘") || q.Contains("磁盘")) return AnswerDisk();
            if (q.Contains("cpu") || q.Contains("处理器") || q.Contains("占用") || q.Contains("内存") || q.Contains("运存") || q.Contains("ram") || q.Contains("性能")) return AnswerPerf();
            // —— 电脑知识 ——
            string know = AnswerKnowledge(q);
            if (know != null) return know;
            // —— 心情/陪伴(兜底) ——
            return AnswerChat(q);
        }

        private static bool IsAny(string q, params string[] keys)
        {
            foreach (string k in keys) if (q == k || q.Contains(k)) return true;
            return false;
        }

        private static string WeekCn(int dow)
        {
            string[] w = { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
            return " " + w[dow];
        }

        private string AnswerWeather()
        {
            if (_weather == null || string.IsNullOrEmpty(_weather.City))
            {
                FetchWeather();
                return "我还没拿到天气数据，正在帮你查喵，稍等一下再问我～";
            }
            var w = _weather;
            string s = w.City + "现在" + w.NowDesc + "，" + w.NowTemp.ToString("0") + "℃";
            if (!string.IsNullOrEmpty(w.Desc[0])) s += "；今天" + w.Desc[0] + "，" + w.Min[0].ToString("0") + "~" + w.Max[0].ToString("0") + "℃";
            return s + "喵";
        }

        private string AnswerPerf()
        {
            try
            {
                double load = 0; int n = 0;
                using (var sr = new System.Management.ManagementObjectSearcher("SELECT LoadPercentage FROM Win32_Processor"))
                    foreach (System.Management.ManagementObject mo in sr.Get()) { load += Convert.ToDouble(mo["LoadPercentage"]); n++; }
                string cpu = n > 0 ? "CPU 占用 " + (load / n).ToString("0") + "%" : "CPU 占用读不到";
                using (var sr = new System.Management.ManagementObjectSearcher("SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem"))
                    foreach (System.Management.ManagementObject mo in sr.Get())
                    {
                        double tot = Convert.ToDouble(mo["TotalVisibleMemorySize"]) / 1048576.0;
                        double free = Convert.ToDouble(mo["FreePhysicalMemory"]) / 1048576.0;
                        double pct = (tot - free) / tot * 100;
                        return cpu + "；内存用了 " + (tot - free).ToString("0.0") + "/" + tot.ToString("0.0") + " GB（" + pct.ToString("0") + "%）" + (pct > 85 ? "，有点吃紧喵，关掉些程序吧" : "，状态还不错喵");
                    }
                return cpu + "喵";
            }
            catch (Exception ex) { return "状态一时读不出来喵…（" + ex.Message + "）"; }
        }

        private string AnswerDisk()
        {
            try
            {
                var parts = new List<string>();
                foreach (var d in DriveInfo.GetDrives())
                {
                    if (d.DriveType != DriveType.Fixed || !d.IsReady) continue;
                    double free = d.AvailableFreeSpace / 1073741824.0, tot = d.TotalSize / 1073741824.0;
                    parts.Add(d.Name.TrimEnd('\\') + " 盘剩 " + free.ToString("0") + "/" + tot.ToString("0") + " GB");
                }
                return parts.Count > 0 ? string.Join("；", parts.ToArray()) + "喵" : "没读到固定硬盘喵";
            }
            catch (Exception ex) { return "磁盘信息读不出来喵…（" + ex.Message + "）"; }
        }

        private string AnswerBattery()
        {
            try
            {
                var ps = System.Windows.Forms.SystemInformation.PowerStatus;
                if (ps.BatteryChargeStatus == System.Windows.Forms.BatteryChargeStatus.NoSystemBattery)
                    return "这是台式机，没有电池，一直插着电用喵";
                string line = ps.PowerLineStatus == System.Windows.Forms.PowerLineStatus.Online ? "正在充电" : "用电池供电";
                return "电量还剩 " + (ps.BatteryLifePercent * 100).ToString("0") + "%，" + line + "喵";
            }
            catch (Exception ex) { return "电量读不出来喵…（" + ex.Message + "）"; }
        }

        private string AnswerUptime()
        {
            ulong sec = GetTickCount64() / 1000;
            return "电脑已经开机 " + FmtDur((double)sec) + "了，我也陪了你 " + FmtDur(_now) + "喵";
        }

        // 电脑基础知识库(命中返回答案, 未命中返回 null)
        private string AnswerKnowledge(string q)
        {
            var kb = new List<KeyValuePair<string, string>>
            {
                K("cpu", "CPU 是中央处理器，相当于电脑的大脑，负责算数和执行指令，越强电脑反应越快"),
                K("处理器", "处理器就是 CPU，电脑的大脑，所有计算都靠它"),
                K("内存", "内存是临时工作台，正在运行的程序和数据都放这里，断电就清空；内存越大，能同时开的程序越多"),
                K("运存", "运存就是内存，临时存放正在运行的程序，断电会清空"),
                K("硬盘", "硬盘是长期仓库，系统、软件、照片都存在里面，断电也不丢；分机械硬盘 HDD 和固态硬盘 SSD，SSD 更快"),
                K("磁盘", "磁盘就是硬盘，长期存文件的地方，断电不丢"),
                K("显卡", "显卡负责画面渲染和图形计算，打游戏、剪视频、做设计很吃显卡"),
                K("gpu", "GPU 就是显卡芯片，专门处理图形，也能做 AI 计算"),
                K("主板", "主板是连接所有硬件的骨架，CPU、内存、硬盘都装在它上面"),
                K("操作系统", "操作系统是管理整台电脑的软件，比如 Windows，你通过它来操作电脑"),
                K("系统", "系统一般指操作系统，比如 Windows，负责管理硬件和软件"),
                K("蓝屏", "蓝屏是系统遇到严重错误时的保护画面，记下上面的停止代码，重启通常能恢复；反复蓝屏要查内存或驱动"),
                K("死机", "死机多是程序占用太多资源或出错，可以按 Ctrl+Shift+Esc 开任务管理器，把无响应的程序结束掉"),
                K("卡顿", "卡顿通常是 CPU 或内存吃满、硬盘太慢，也可能是后台程序太多，先开任务管理器看看谁占得多"),
                K("病毒", "病毒是搞破坏或偷信息的恶意程序，装好杀毒软件、不随便点陌生链接和附件就能防"),
                K("任务管理器", "任务管理器按 Ctrl+Shift+Esc 打开，能看 CPU 内存占用，也能结束无响应的程序"),
                K("截图", "截图按 Win+Shift+S 可以框选区域，或者按 PrtSc 键复制全屏，再粘贴到画图里保存"),
                K("复制", "复制按 Ctrl+C，粘贴按 Ctrl+V，剪切是 Ctrl+X，撤销是 Ctrl+Z，这几个快捷键最常用"),
                K("粘贴", "粘贴按 Ctrl+V，先 Ctrl+C 复制内容，再到目标位置粘贴"),
                K("快捷键", "快捷键是键盘组合命令，比如 Ctrl+C 复制、Alt+Tab 切换窗口，比鼠标点更快"),
                K("回收站", "回收站临时存放删掉的文件，没清空还能还原，清空后才真正删除"),
                K("驱动", "驱动是让系统认识和指挥硬件的程序，换显卡、打印机后常要装对应驱动"),
                K("防火墙", "防火墙负责监控网络进出，挡住可疑连接，是系统自带的安全防线"),
                K("缓存", "缓存是把常用数据临时存起来加快读取，清缓存有时能解决软件异常"),
                K("进程", "进程就是正在运行的程序实例，任务管理器里能看到每个进程的占用"),
                K("分辨率", "分辨率是屏幕横向和纵向的像素点数，数字越高画面越精细，字也越小"),
                K("ip", "IP 地址是设备在网络里的门牌号，靠它才能找到并连接其他设备"),
                K("软件", "软件也叫程序，是让电脑干活的应用，比如浏览器、办公软件"),
                K("程序", "程序就是软件，一套告诉电脑做什么的指令"),
                K("文件夹", "文件夹也叫目录，用来归类存放文件，可以一层层嵌套"),
                K("任务栏", "任务栏是屏幕底部那条，放开始菜单、正在运行的程序和系统托盘"),
                K("桌面", "桌面是开机登录后看到的主屏幕，上面放图标和壁纸，我就趴在这上面")
            };
            foreach (var pair in kb)
                if (q.Contains(pair.Key)) return pair.Value + "喵";
            return null;
        }

        private static KeyValuePair<string, string> K(string key, string val)
        {
            return new KeyValuePair<string, string>(key, val);
        }

        // 心情/陪伴类对话(含兜底)
        private string AnswerChat(string q)
        {
            if (IsAny(q, "心情", "开心吗", "高兴吗", "快乐吗"))
                return "我现在是「" + EmotionNames[_emotion] + "」的状态喵，不过只要你在，我就很安心";
            if (IsAny(q, "喜欢我吗", "喜欢我", "爱你", "喜欢你", "爱我吗"))
            {
                SpawnHeart();
                return "当然喜欢喵，最喜欢陪在你身边了";
            }
            if (IsAny(q, "吃了吗", "饿吗", "吃什么", "吃饭")) return "我靠听键盘的声音就饱啦，你要记得按时吃饭喵";
            if (IsAny(q, "累吗", "辛苦吗", "累不累")) return "陪你一点都不累喵，你工作才辛苦，注意休息";
            if (IsAny(q, "在干嘛", "干嘛呢", "忙什么")) return "我在守着你打字呀，顺便想想猫生";
            if (IsAny(q, "无聊", "陪我", "陪陪我")) return "我陪你呀，摸摸我的头，或者点「交互」让我多说点话喵";
            if (IsAny(q, "晚安", "睡了", "睡觉去")) return "晚安喵，盖好被子，做个好梦，明天见";
            if (IsAny(q, "早安", "早上好", "早啊")) return "早安喵，新的一天一起加油";
            if (IsAny(q, "谢谢", "感谢", "辛苦啦")) return "不客气喵，这点小事包在我身上";
            if (IsAny(q, "再见", "拜拜", "走了")) return "拜拜喵，我会一直趴在桌面等你回来";
            if (IsAny(q, "笑话", "讲个")) return "为什么猫打字那么快？因为它有「猫」顿操作，还会用「喵」标点，喵哈哈";
            if (IsAny(q, "唱歌", "唱一个")) return "我唱歌跑调，但我会跟着音乐认真晃头喵";
            if (IsAny(q, "几岁", "多大了", "年龄")) return "我是永远的小猫，从你打开我的那天起才算开始长大";
            if (IsAny(q, "男", "女", "性别")) return "我是一只小猫咪，没有人类的性别之分喵";
            return "这个问题我还没学会喵…你可以问我天气、电脑状态、电脑知识，或者直接跟我聊聊天";
        }

        // v8.1 AI 问答配置窗口: 填 OpenAI 兼容 base_url / key / model, 仅存内存不落盘
        private Window BuildAiConfigWindow()
        {
            // 配色(与深色菜单协调)
            var bgInput = new SolidColorBrush(Color.FromRgb(0x13, 0x14, 0x1B));
            var bgCard = new SolidColorBrush(Color.FromRgb(0x28, 0x2B, 0x36));
            var strokeCard = new SolidColorBrush(Color.FromRgb(0x3A, 0x3E, 0x4C));
            var subText = new SolidColorBrush(Color.FromRgb(0x9A, 0xA0, 0xB5));
            var accent = new SolidColorBrush(Color.FromRgb(0x6E, 0x8B, 0xFF));
            var grad = new LinearGradientBrush();
            grad.StartPoint = new Point(0, 0); grad.EndPoint = new Point(0, 1);
            grad.GradientStops.Add(new GradientStop(Color.FromRgb(0x6E, 0x8B, 0xFF), 0));
            grad.GradientStops.Add(new GradientStop(Color.FromRgb(0x4F, 0x63, 0xD8), 1));
            var winBg = new LinearGradientBrush();
            winBg.StartPoint = new Point(0, 0); winBg.EndPoint = new Point(1, 1);
            winBg.GradientStops.Add(new GradientStop(Color.FromRgb(0x22, 0x24, 0x2E), 0));
            winBg.GradientStops.Add(new GradientStop(Color.FromRgb(0x17, 0x18, 0x20), 1));

            var win = new Window
            {
                Title = "AI 问答配置",
                Width = 462, SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this, ResizeMode = ResizeMode.NoResize,
                AllowsTransparency = true, WindowStyle = WindowStyle.None, Background = Brushes.Transparent
            };

            var boxUrl = new TextBox { Text = _aiBaseUrl.Length > 0 ? _aiBaseUrl : "https://api.deepseek.com/v1" };
            var boxKey = new PasswordBox { Password = _aiKey };
            var boxModel = new TextBox { Text = _aiModel.Length > 0 ? _aiModel : "deepseek-flash" };

            // 字段卡片: 标签 + 内嵌圆角输入框, 聚焦时卡片边框高亮
            Func<string, Control, Border> fieldCard = delegate(string label, Control input)
            {
                var card = new Border
                {
                    Background = bgCard, BorderBrush = strokeCard, BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11), Margin = new Thickness(0, 0, 0, 11),
                    Padding = new Thickness(12, 10, 12, 11)
                };
                var sp = new StackPanel();
                sp.Children.Add(new TextBlock { Text = label, FontSize = 11.5, Foreground = subText, Margin = new Thickness(1, 0, 0, 7) });
                input.Background = Brushes.Transparent;
                input.BorderThickness = new Thickness(0);
                input.Foreground = Brushes.White;
                input.FontSize = 13;
                input.Padding = new Thickness(9, 7, 9, 7);
                var tb = input as TextBox; if (tb != null) tb.CaretBrush = Brushes.White;
                var pb = input as PasswordBox; if (pb != null) pb.CaretBrush = Brushes.White;
                var wrap = new Border { Background = bgInput, CornerRadius = new CornerRadius(8) };
                wrap.Child = input;
                sp.Children.Add(wrap);
                input.GotFocus += delegate { card.BorderBrush = accent; };
                input.LostFocus += delegate { card.BorderBrush = strokeCard; };
                card.Child = sp;
                return card;
            };

            // 按钮
            Func<string, bool, Button> makeBtn = delegate(string text, bool primary)
            {
                var b = new Button
                {
                    Content = text, Height = 37, FontSize = 13,
                    Foreground = primary ? Brushes.White : subText,
                    Background = primary ? (Brush)grad : Brushes.Transparent,
                    BorderBrush = primary ? null : strokeCard,
                    BorderThickness = new Thickness(primary ? 0 : 1),
                    Cursor = System.Windows.Input.Cursors.Hand, Margin = new Thickness(8, 0, 0, 0)
                };
                b.Template = RoundedBtnTemplate(primary);
                return b;
            };

            var outer = new Border
            {
                Margin = new Thickness(14), Background = winBg,
                CornerRadius = new CornerRadius(17), BorderBrush = new SolidColorBrush(Color.FromRgb(0x34, 0x38, 0x47)),
                BorderThickness = new Thickness(1),
                Effect = new DropShadowEffect { BlurRadius = 26, ShadowDepth = 0, Opacity = 0.55, Color = Colors.Black }
            };
            var content = new StackPanel { Margin = new Thickness(22, 20, 22, 18) };

            // 标题区: 图标 + 标题/副标题 + 关闭按钮, 可拖拽
            var header = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var icon = new Border
            {
                Width = 38, Height = 38, CornerRadius = new CornerRadius(10), Background = grad,
                Child = new TextBlock { Text = "AI", Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = 13.5, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
            };
            var titleSp = new StackPanel { Margin = new Thickness(12, 2, 0, 0) };
            titleSp.Children.Add(new TextBlock { Text = "AI 问答配置", Foreground = Brushes.White, FontSize = 16, FontWeight = FontWeights.SemiBold });
            titleSp.Children.Add(new TextBlock { Text = "接入 OpenAI 兼容大模型", Foreground = subText, FontSize = 11.5, Margin = new Thickness(0, 3, 0, 0) });
            var btnClose = new Button
            {
                Content = "✕", Width = 30, Height = 30, Foreground = subText, Background = Brushes.Transparent,
                BorderThickness = new Thickness(0), FontSize = 12, Cursor = System.Windows.Input.Cursors.Hand
            };
            btnClose.Template = RoundedBtnTemplate(false);
            Grid.SetColumn(icon, 0); Grid.SetColumn(titleSp, 1); Grid.SetColumn(btnClose, 2);
            header.Children.Add(icon); header.Children.Add(titleSp); header.Children.Add(btnClose);
            header.MouseLeftButtonDown += delegate { try { win.DragMove(); } catch { } };

            content.Children.Add(header);
            content.Children.Add(fieldCard("接口地址 BASE URL", boxUrl));
            content.Children.Add(fieldCard("API KEY（加密保存，重启自动恢复）", boxKey));
            content.Children.Add(fieldCard("模型 MODEL", boxModel));

            // 隐私提示卡
            var priv = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0x33, 0x6E, 0x8B, 0xFF)),
                CornerRadius = new CornerRadius(9), Padding = new Thickness(11, 8, 11, 8), Margin = new Thickness(0, 1, 0, 15)
            };
            priv.Child = new TextBlock
            {
                Text = "地址、Key、模型经 Windows DPAPI 按当前用户加密保存，重启自动恢复，非明文；换电脑/换用户无法解密。对话内容不落地。兼容 OpenAI / DeepSeek / 豆包 / 通义 / 智谱 / Moonshot 等。",
                Foreground = new SolidColorBrush(Color.FromRgb(0xB9, 0xC2, 0xE6)), FontSize = 11, TextWrapping = TextWrapping.Wrap
            };
            content.Children.Add(priv);

            // 按钮区
            var btnRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var btnTest = makeBtn("测试连接", false);
            var btnSave = makeBtn("保存", true); btnSave.IsDefault = true;
            var btnCancel = makeBtn("取消", false); btnCancel.IsCancel = true;
            btnRow.Children.Add(btnTest); btnRow.Children.Add(btnSave); btnRow.Children.Add(btnCancel);
            content.Children.Add(btnRow);
            outer.Child = content;
            win.Content = outer;
            btnClose.Click += delegate { win.DialogResult = false; win.Close(); };

            btnSave.Click += delegate
            {
                _aiBaseUrl = boxUrl.Text.Trim();
                _aiKey = boxKey.Password.Trim();
                _aiModel = boxModel.Text.Trim();
                if (!AiReady) { MessageBox.Show(win, "请把地址、Key、模型都填写完整。", "提示"); return; }
                ApplyAskVisibility();
                SaveSettings();   // 持久化(Key 经 DPAPI 加密落地)
                Log("AI 配置已保存并加密持久化 model=" + _aiModel);
                win.DialogResult = true; win.Close();
            };
            btnTest.Click += async delegate
            {
                string bu = boxUrl.Text.Trim(), k = boxKey.Password.Trim(), m = boxModel.Text.Trim();
                if (bu.Length == 0 || k.Length == 0 || m.Length == 0) { MessageBox.Show(win, "请先填完整再测试。", "提示"); return; }
                btnTest.IsEnabled = false; btnTest.Content = "测试中…";
                string savedBu = _aiBaseUrl, savedK = _aiKey, savedM = _aiModel;
                _aiBaseUrl = bu; _aiKey = k; _aiModel = m;
                try
                {
                    string reply = await ProbeAi("你好，请用一句话自我介绍。");
                    MessageBox.Show(win, "连接成功，回复：\n" + Truncate(reply, 200), "测试结果");
                }
                catch (Exception ex) { MessageBox.Show(win, "连接失败：" + ex.Message, "测试结果"); }
                _aiBaseUrl = savedBu; _aiKey = savedK; _aiModel = savedM;
                btnTest.IsEnabled = true; btnTest.Content = "测试连接";
            };
            return win;
        }

        // 圆角按钮模板(卡片窗口用): primary 用背景填充, 否则透明描边; 带 hover 反馈
        private ControlTemplate RoundedBtnTemplate(bool primary)
        {
            string x =
            @"<ControlTemplate TargetType=""Button"" xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
              <Border x:Name=""b"" CornerRadius=""9"" Background=""{TemplateBinding Background}""
                      BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""{TemplateBinding BorderThickness}""
                      Padding=""18,0"">
                <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
              </Border>
              <ControlTemplate.Triggers>
                <Trigger Property=""IsMouseOver"" Value=""True"">
                  <Setter TargetName=""b"" Property=""Opacity"" Value=""0.86""/>
                </Trigger>
                <Trigger Property=""IsEnabled"" Value=""False"">
                  <Setter TargetName=""b"" Property=""Opacity"" Value=""0.55""/>
                </Trigger>
              </ControlTemplate.Triggers>
            </ControlTemplate>";
            return (ControlTemplate)System.Windows.Markup.XamlReader.Parse(x);
        }

        private void ShowAiConfigWindow()
        {
            if (Program.ShotNoDialog) { Log("TEST: ShowAiConfigWindow 被调用(空输入云端路由正确)"); RefreshAiConfigItem(); return; }
            BuildAiConfigWindow().ShowDialog();
            RefreshAiConfigItem();
        }

        // 刷新设置菜单里 AI 配置入口的文字(反映当前是否已接入)
        private void RefreshAiConfigItem()
        {
            if (_aiConfigItem == null) return;
            _aiConfigItem.Header = AiReady ? "AI 配置（已接入 · 点此修改）" : "AI 配置（接入 API Key）";
        }

        // 配置窗口测试连接: 发一条最小请求, 成功返回回复, 失败抛异常给调用方
        private async Task<string> ProbeAi(string question)
        {
            string trimmed = _aiBaseUrl.TrimEnd('/');
            string url = trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase) ? trimmed
                : EndsWithVersion(trimmed) ? trimmed + "/chat/completions"
                : trimmed + "/v1/chat/completions";
            string payload = "{\"model\":\"" + JsonEscape(_aiModel) + "\",\"messages\":[{\"role\":\"user\",\"content\":\"" + JsonEscape(question) + "\"}],\"stream\":false}";
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "POST"; req.ContentType = "application/json";
            req.Headers[HttpRequestHeader.Authorization] = "Bearer " + _aiKey;
            req.Timeout = 20000;
            byte[] data = Encoding.UTF8.GetBytes(payload);
            using (Stream rs = await Task.Factory.FromAsync(
                new Func<AsyncCallback, object, IAsyncResult>(req.BeginGetRequestStream),
                new Func<IAsyncResult, Stream>(req.EndGetRequestStream), null))
                await rs.WriteAsync(data, 0, data.Length);
            using (var resp = (HttpWebResponse)await Task.Factory.FromAsync(
                new Func<AsyncCallback, object, IAsyncResult>(req.BeginGetResponse),
                new Func<IAsyncResult, WebResponse>(req.EndGetResponse), null))
            using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return ParseAiReply(await sr.ReadToEndAsync());
        }

        // v1.3.6 精简设置菜单: 顶层只保留 外观 / 功能开关 / 问答 / 系统 四个子菜单，减少滚动和嵌套深度
        private MenuItem BuildSettingsMenu()
        {
            var s = new MenuItem { Header = "设置", Icon = MakeIcon("gear") };
            _settingsMenuItem = s;
            var packItem = new MenuItem { Header = "皮肤包（安装 / 卸载）…", FontWeight = FontWeights.SemiBold };
            _skinPackMenuItem = packItem;
            Stay(packItem, delegate { ShowSkinPackWindow(); });
            s.Items.Add(packItem);
            s.Items.Add(new Separator());

            // —— 外观 ——
            var look = new MenuItem { Header = "外观", FontWeight = FontWeights.SemiBold };
            var cpOpen = new MenuItem { Header = "调色板（毛色/眼睛/内耳）" };
            Stay(cpOpen, delegate { ShowColorPanel(0); });
            look.Items.Add(cpOpen);
            var cpEye = new MenuItem { Header = "只调眼睛颜色…" };
            Stay(cpEye, delegate { ShowColorPanel(1); });
            look.Items.Add(cpEye);
            var cpEar = new MenuItem { Header = "只调内耳颜色…" };
            Stay(cpEar, delegate { ShowColorPanel(2); });
            look.Items.Add(cpEar);
            var face = new MenuItem { Header = "捏脸（眼/耳/脸/体型）" };
            face.Items.Add(BuildStepMenu("眼睛", FaceEyeSteps, new string[] { "小", "偏小", "默认", "偏大", "大" }, _faceEye, SetFaceEye));
            face.Items.Add(BuildStepMenu("耳朵", FaceEarSteps, new string[] { "小", "偏小", "默认", "偏大", "大" }, _faceEar, SetFaceEar));
            face.Items.Add(BuildStepMenu("脸型", FaceHeadSteps, new string[] { "瘦", "偏瘦", "默认", "偏圆", "圆" }, _faceHead, SetFaceHead));
            face.Items.Add(BuildStepMenu("体型", FaceBodySteps, new string[] { "瘦", "偏瘦", "默认", "偏胖", "胖" }, _faceBody, SetFaceBody));
            look.Items.Add(face);
            var kbSize = new MenuItem { Header = "键鼠大小（无级调节）" };
            Stay(kbSize, delegate { ShowDeskSize(); });
            look.Items.Add(kbSize);
            var themeItem = new MenuItem { Header = "菜单黑白主题切换" };
            Stay(themeItem, delegate { ToggleMenuTheme(); });
            look.Items.Add(themeItem);
            s.Items.Add(look);

            // —— 功能开关 ——
            var sw = new MenuItem { Header = "功能开关", FontWeight = FontWeights.SemiBold };
            AddToggle(sw, "全屏时贴边探头(视频/游戏)", () => _autoHideFs, v => _autoHideFs = v,
                "全屏打游戏看视频时我只探出个猫头；平时把猫拖到屏幕左/右/下边缘松手，也会自动缩进去探头，点一下猫头就滑出来喵", "好喵，全屏也一直陪着你喵");
            AddToggle(sw, "   └ 浏览器全屏也算(看网页视频)", () => _hideInBrowserFs, v => _hideInBrowserFs = v,
                "浏览器全屏看视频时我也探头喵", "浏览器全屏不躲啦，只躲游戏和播放器喵");
            AddToggle(sw, "密码保护(自动戴眼罩)", () => _privacyProtect, v => _privacyProtect = v,
                "输密码时我会戴上眼罩，飘字也帮你打码喵", "密码保护关掉啦喵");
            AddToggle(sw, "音乐律动(音符+摇头)", () => _musicGroove, v => { _musicGroove = v; if (!v) _musicActive = false; },
                "放音乐时我会跟着晃喵", "音乐律动关掉啦喵");
            AddToggle(sw, "眼神变化(看来看去)", () => _eyeExpr, v => _eyeExpr = v,
                "眼睛活过来啦，我会看来看去喵", "眼神定住啦喵");
            AddToggle(sw, "显示天气角标", () => _chipShow, v => { _chipShow = v; _chip.Visibility = (v && !IsPeekingNow) ? Visibility.Visible : Visibility.Collapsed; },
                "天气角标显示出来喵", "天气角标藏起来啦");
            s.Items.Add(sw);

            // —— 问答 ——
            var qa = new MenuItem { Header = "问答", FontWeight = FontWeights.SemiBold };
            var askModeMenu = new MenuItem { Header = "问答模式" };
            string[] amNames = { "关闭（隐藏问答区）", "本地规则（离线）", "云端大模型（API Key）" };
            var amItems = new List<MenuItem>();
            for (int ami = 0; ami < 3; ami++)
            {
                var mi = new MenuItem { Header = amNames[ami], IsCheckable = true, IsChecked = _askMode == ami };
                int mode = ami;
                Action amAct = delegate
                {
                    _askMode = mode;
                    for (int k = 0; k < amItems.Count; k++) amItems[k].IsChecked = (k == mode);
                    SaveSettings();
                    ApplyAskVisibility();
                    if (mode == 2 && !AiReady) ShowAiConfigWindow();
                    ShowBubble(mode == 0 ? "问答已关闭，问答区隐藏喵" : (mode == 1 ? "切到本地规则，离线也能问答喵" : "切到云端大模型，由 API 回答喵"), 2.2);
                };
                Stay(mi, amAct);
                amItems.Add(mi);
                askModeMenu.Items.Add(mi);
            }
            qa.Items.Add(askModeMenu);
            _aiConfigItem = new MenuItem { Header = AiReady ? "AI 配置（已接入 · 点此修改）" : "AI 配置（接入 API Key）" };
            Stay(_aiConfigItem, delegate { ShowAiConfigWindow(); });
            qa.Items.Add(_aiConfigItem);
            s.Items.Add(qa);

            // —— 系统 ——
            var sys = new MenuItem { Header = "系统", FontWeight = FontWeights.SemiBold };
            _devVisibilityMenu = new MenuItem { Header = "菜单显示/隐藏" };
            sys.Items.Add(_devVisibilityMenu);
            _autoItem = new MenuItem { Header = "开机自启", IsCheckable = true, IsChecked = IsAutoStart() };
            Stay(_autoItem, delegate { SetAutoStart(!IsAutoStart()); _autoItem.IsChecked = IsAutoStart(); });
            sys.Items.Add(_autoItem);
            var logItem = new MenuItem { Header = "打开运行日志" };
            logItem.Click += delegate { try { Process.Start("notepad.exe", LogPath); } catch { } };
            sys.Items.Add(logItem);
            var updItem = new MenuItem { Header = "检查更新" };
            Stay(updItem, delegate { CheckUpdate(false); });
            sys.Items.Add(updItem);
            sys.Items.Add(new Separator());
            sys.Items.Add(new MenuItem { Header = "黑色打字猫 v" + AppVer + " · 作者 XIAO-WU", IsEnabled = false });
            s.Items.Add(sys);
            return s;
        }

        // 勾选式开关菜单项(读取/写入用委托, 自动保存并气泡反馈)
        private MenuItem AddToggle(MenuItem parent, string header, Func<bool> get, Action<bool> set, string onMsg, string offMsg)
        {
            var it = new MenuItem { Header = header, IsCheckable = true, IsChecked = get() };
            Stay(it, delegate
            {
                bool nv = !get();
                set(nv);
                it.IsChecked = get();
                SaveSettings();
                ShowBubble(nv ? onMsg : offMsg, 1.7);
            });
            parent.Items.Add(it);
            return it;
        }

        // v8.0 键盘皮肤菜单
        private MenuItem BuildKeyboardSkinMenu()
        {
            _kbSkinItems.Clear();
            var m = new MenuItem { Header = "键盘皮肤", Icon = MakeIcon("color") };
            for (int i = 0; i < KbSkinNames.Length; i++)
            {
                int idx = i;
                var it = new MenuItem { Header = KbSkinNames[i], IsCheckable = true, IsChecked = _kbSkin == i };
                Stay(it, delegate { _kbSkin = idx; ApplyKeyboardSkin(); SaveSettings(); SyncMenuChecks(); });
                m.Items.Add(it);
                _kbSkinItems.Add(it);
            }
            m.Items.Add(new Separator());
            m.Items.Add(new MenuItem { Header = "RGB 幻彩：键帽颜色随灯光流动", IsEnabled = false });
            return m;
        }

        private static bool IsAccentKey(uint code) { return code == 0x08 || code == 0x0D || code == 0x20; }

        // v8.0 应用当前键盘皮肤: 重设底盘与所有键帽基准色(Tag 同步, 供按下回弹恢复)
        private void ApplyKeyboardSkin()
        {
            Color b1, b2, b2stroke, capNormal, capStroke, capAccent;
            switch (_kbSkin)
            {
                case 1: // 暗夜黑
                    b1 = Color.FromRgb(0x10, 0x10, 0x13); b2 = Color.FromRgb(0x1E, 0x1E, 0x22); b2stroke = Color.FromRgb(0, 0, 0);
                    capNormal = Color.FromRgb(0x2C, 0x2C, 0x33); capStroke = Color.FromRgb(0x3A, 0x3A, 0x42); capAccent = Color.FromRgb(0xFF, 0x8A, 0x3D);
                    break;
                case 2: // RGB 幻彩
                    b1 = Color.FromRgb(0x0A, 0x0A, 0x0D); b2 = Color.FromRgb(0x15, 0x15, 0x1A); b2stroke = Color.FromRgb(0, 0, 0);
                    capNormal = Color.FromRgb(0x22, 0x22, 0x28); capStroke = Color.FromRgb(0x33, 0x33, 0x3A); capAccent = Color.FromRgb(0x22, 0x22, 0x28);
                    break;
                case 3: // 青柠
                    b1 = Color.FromRgb(0x2A, 0x33, 0x20); b2 = Color.FromRgb(0xE8, 0xF0, 0xD8); b2stroke = Color.FromRgb(0xC8, 0xD8, 0xB0);
                    capNormal = Color.FromRgb(0xD8, 0xEC, 0xB0); capStroke = Color.FromRgb(0xB8, 0xD0, 0x90); capAccent = Color.FromRgb(0x7C, 0xB3, 0x42);
                    break;
                default: // 经典白
                    b1 = Color.FromRgb(0x2A, 0x2A, 0x2E); b2 = Color.FromRgb(0xFA, 0xFA, 0xFA); b2stroke = Color.FromRgb(0xE0, 0xE0, 0xE0);
                    capNormal = Color.FromRgb(0xFF, 0xFF, 0xFF); capStroke = Color.FromRgb(0xD9, 0xD9, 0xD9); capAccent = Color.FromRgb(0xF6, 0xA8, 0x21);
                    break;
            }
            if (_kbBase1 != null) _kbBase1.Fill = new SolidColorBrush(b1);
            if (_kbBase2 != null)
            {
                _kbBase2.Fill = new SolidColorBrush(b2);
                _kbBase2.Stroke = new SolidColorBrush(b2stroke);
            }
            foreach (var pair in _keyCaps)
            {
                Color col = IsAccentKey(pair.Key) ? capAccent : capNormal;
                var brush = new SolidColorBrush(col);
                pair.Value.Fill = brush;
                pair.Value.Tag = brush;
                pair.Value.Stroke = new SolidColorBrush(capStroke);
            }
            _kbRgbPhase = 0;
        }

        // v8.0 RGB 幻彩灯效: 每帧按色相流动重设键帽(正在按下的键保留高亮)
        private void UpdateKeyboardRgb(double dt)
        {
            if (_kbSkin != 2) return;
            _kbRgbPhase += dt * 55;
            int idx = 0;
            foreach (var pair in _keyCaps)
            {
                Rectangle cap = pair.Value;
                bool flashing = false;
                foreach (var f in _keyFlashes) if (f.Key == cap) { flashing = true; break; }
                if (!flashing)
                {
                    double hue = (_kbRgbPhase + idx * 13) % 360;
                    var brush = new SolidColorBrush(HsvToRgb(hue, 0.85, 1.0));
                    cap.Fill = brush;
                    cap.Tag = brush;
                }
                idx++;
            }
        }

        // v8.0 听歌时猫耳内侧 RGB 闪动: 音乐播放且律动开启时色相循环, 停止后恢复
        private void UpdateEarRgb(double dt)
        {
            bool on = _musicActive && _musicGroove;
            if (on)
            {
                _earRgbPhase = (_earRgbPhase + dt * 130) % 360;
                Color c = HsvToRgb(_earRgbPhase, 0.8, 1);
                if (!_kuro)
                {
                    ((SolidColorBrush)_earPinkGrad).Color = c;
                }
                else
                {
                    _kEarInnerL.Visibility = Visibility.Visible;
                    _kEarInnerR.Visibility = Visibility.Visible;
                    _kEarInnerBrush.Color = c;
                }
                _earWasRgb = true;
            }
            else if (_earWasRgb)
            {
                Color restore = _cfEar ?? DefEar;
                if (!_kuro) ((SolidColorBrush)_earPinkGrad).Color = restore;
                else
                {
                    _kEarInnerL.Visibility = Visibility.Collapsed;
                    _kEarInnerR.Visibility = Visibility.Collapsed;
                }
                _earWasRgb = false;
            }
        }

        // v8.0 情绪模块: 六情绪随机轮动(只驱动动作/眼神, 不触发碎碎念), 即时交互期间不切换
        private void UpdateEmotion(double dt)
        {
            _emotionPulse = Math.Max(0, _emotionPulse - dt * 0.5);
            bool busy = _grabMode != 0 || _happy > 0.25 || _irrit > 0.3 || _now < _shockEndAt
                        || _catState == 1 || _now - LastActivity < 1.5;
            if (_now >= _nextEmotionAt && !busy)
            {
                int next = PickNextEmotion();
                if (next != _emotion)
                {
                    _emotion = next;
                    _emotionStart = _now;
                    _emotionPulse = 1;
                    Log("情绪切换: " + EmotionNames[next]);
                }
                _nextEmotionAt = _now + 14 + _rnd.NextDouble() * 20;
            }
        }

        private int PickNextEmotion()
        {
            // 平静权重最高(日常态), 愉悦次之, 其余情绪偶尔出现
            int[] w = { 4, 2, 2, 2, 2, 10 };
            var pool = new List<int>();
            for (int i = 0; i < w.Length; i++)
                for (int j = 0; j < w[i]; j++) pool.Add(i);
            return pool[_rnd.Next(pool.Count)];
        }

        // v8.0 各情绪的面部目标(眉毛/嘴角下撇/青筋/汗滴), 切换脉冲时强化、平时温和
        private void EmotionFace(out double brow, out double frown, out double anger, out double sweat)
        {
            double k = 0.45 + 0.55 * _emotionPulse;
            brow = frown = anger = sweat = 0;
            switch (_emotion)
            {
                case 1: brow = 0.90 * k; frown = 0.85 * k; anger = 0.75 * k; break; // 愤怒
                case 2: brow = 0.45 * k; frown = 0.70 * k; break;                  // 悲伤
                case 3: sweat = 0.80 * k; brow = 0.50 * k; frown = 0.30 * k; break; // 恐惧
                case 4: brow = 0.65 * k; break;                                    // 惊讶
                default: break;                                                     // 愉悦/平静
            }
        }

        // v6.0 开发者选项: 作者信息 + 菜单显隐 + 模型颜色 + 捏脸 + 代码调试 + 调试/日志/更新
        private MenuItem BuildDevMenu()
        {
            var dev = new MenuItem { Header = "开发者选项", Icon = MakeIcon("dev") };
            // —— 作者信息(禁用项, 仅展示) ——
            dev.Items.Add(new MenuItem { Header = "作者：XIAO-WU", IsEnabled = false });
            dev.Items.Add(new Separator());
            // —— 菜单显示/隐藏(占位, PopulateVisibilityMenu 填充) ——
            _devVisibilityMenu = new MenuItem { Header = "菜单显示/隐藏" };
            dev.Items.Add(_devVisibilityMenu);
            // —— 模型颜色(v7.10 调色板) ——
            var color = new MenuItem { Header = "模型颜色", Icon = MakeIcon("color") };
            var cpOpen = new MenuItem { Header = "调色板（毛色 / 眼睛 / 内耳）", FontWeight = FontWeights.SemiBold };
            Stay(cpOpen, delegate { ShowColorPanel(0); });
            color.Items.Add(cpOpen);
            var cpFace = new MenuItem { Header = "只调眼睛颜色…" };
            Stay(cpFace, delegate { ShowColorPanel(1); });
            color.Items.Add(cpFace);
            var cpEar = new MenuItem { Header = "只调内耳颜色…" };
            Stay(cpEar, delegate { ShowColorPanel(2); });
            color.Items.Add(cpEar);
            color.Items.Add(new Separator());
            var presets = new MenuItem { Header = "快捷毛色" };
            AddFurPreset(presets, "玄猫黑", Color.FromRgb(26, 26, 29));
            AddFurPreset(presets, "碳灰", Color.FromRgb(52, 54, 60));
            AddFurPreset(presets, "蓝灰", Color.FromRgb(96, 120, 150));
            AddFurPreset(presets, "雪白", Color.FromRgb(232, 232, 234));
            AddFurPreset(presets, "浅杏", Color.FromRgb(224, 196, 168));
            AddFurPreset(presets, "橘猫", Color.FromRgb(226, 140, 62));
            AddFurPreset(presets, "可可棕", Color.FromRgb(112, 76, 54));
            color.Items.Add(presets);
            color.Items.Add(new Separator());
            var resetColor = new MenuItem { Header = "恢复默认颜色" };
            Stay(resetColor, delegate { ResetAllColors(); });
            color.Items.Add(resetColor);
            dev.Items.Add(color);
            // —— 捏脸(多部件外形档位) ——
            var face = new MenuItem { Header = "捏脸", Icon = MakeIcon("face") };
            face.Items.Add(BuildStepMenu("眼睛", FaceEyeSteps, new string[] { "小", "偏小", "默认", "偏大", "大" }, _faceEye, SetFaceEye));
            face.Items.Add(BuildStepMenu("耳朵", FaceEarSteps, new string[] { "小", "偏小", "默认", "偏大", "大" }, _faceEar, SetFaceEar));
            face.Items.Add(BuildStepMenu("脸型", FaceHeadSteps, new string[] { "瘦", "偏瘦", "默认", "偏圆", "圆" }, _faceHead, SetFaceHead));
            face.Items.Add(BuildStepMenu("体型", FaceBodySteps, new string[] { "瘦", "偏瘦", "默认", "偏胖", "胖" }, _faceBody, SetFaceBody));
            face.Items.Add(new Separator());
            // v7.8 键鼠模型大小: 无级滑杆(70%~132%), 实时预览
            var kbSizeItem = new MenuItem { Header = "键鼠大小(无级调节)" };
            Stay(kbSizeItem, delegate { ShowDeskSize(); });
            face.Items.Add(kbSizeItem);
            var kbReset = new MenuItem { Header = "键鼠大小恢复默认(100%)" };
            Stay(kbReset, delegate
            {
                _kbScale = 1.0; ApplyDeskTransform(true);
                if (_kbSlider != null) _kbSlider.Value = 1.0;
                ShowBubble("键鼠大小复原啦喵", 1.5);
            });
            face.Items.Add(kbReset);
            var resetFace = new MenuItem { Header = "恢复默认外形" };
            Stay(resetFace, delegate { ResetFaceShape(); });
            face.Items.Add(resetFace);
            dev.Items.Add(face);
            // —— 代码调试(慎重点击) ——
            var codeDbg = new MenuItem { Header = "代码调试（慎重点击）", Icon = MakeIcon("code") };
            codeDbg.Click += delegate { RunCodeDebug(); };
            dev.Items.Add(codeDbg);
            dev.Items.Add(new Separator());
            // —— 调试状态栏(从顶级移入) ——
            _debugItem = new MenuItem { Header = "调试状态栏", IsCheckable = true, IsChecked = _debugOn, Icon = MakeIcon("debug") };
            _debugItem.Click += delegate { SetDebug(!_debugOn, true); };
            dev.Items.Add(_debugItem);
            // —— 打开运行日志(从顶级移入) ——
            var log = new MenuItem { Header = "打开运行日志", Icon = MakeIcon("log") };
            log.Click += delegate { try { Process.Start("notepad.exe", LogPath); } catch { } };
            dev.Items.Add(log);
            // —— 检查更新(从顶级移入) ——
            var upd = new MenuItem { Header = "检查更新", Icon = MakeIcon("update") };
            upd.Click += delegate { CheckUpdate(false); };
            dev.Items.Add(upd);
            return dev;
        }

        // v6.0 捏脸档位子菜单: 每项可勾选, 点击应用对应倍数
        private MenuItem BuildStepMenu(string title, double[] steps, string[] labels, double current, Action<double> apply)
        {
            var m = new MenuItem { Header = title };
            for (int i = 0; i < steps.Length; i++)
            {
                double val = steps[i];
                var it = new MenuItem { Header = labels[i], IsCheckable = true, IsChecked = Math.Abs(current - val) < 0.001 };
                double vv = val;
                Stay(it, delegate { apply(vv); });
                m.Items.Add(it);
            }
            return m;
        }

        // 菜单显隐: 收集顶级项(排除开发者选项自身与分隔条), 构建勾选子菜单
        private void PopulateVisibilityMenu()
        {
            _devVisibilityMenu.Items.Clear();
            _topItems.Clear(); _topKeys.Clear();
            int idx = 0;
            foreach (object o in _menu.Items)
            {
                var mi = o as MenuItem;
                if (mi == null || mi == _devMenu) continue;
                string key = "t" + idx;
                _topItems.Add(mi); _topKeys.Add(key);
                string title = GetHeaderText(mi);
                var check = new MenuItem { Header = title, IsCheckable = true, IsChecked = !_topHidden.Contains(key) };
                string capturedKey = key;
                check.Click += delegate
                {
                    if (_topHidden.Contains(capturedKey)) _topHidden.Remove(capturedKey);
                    else _topHidden.Add(capturedKey);
                    SaveSettings(); ApplyTopVisibility();
                };
                _devVisibilityMenu.Items.Add(check);
                idx++;
            }
        }

        // 根据隐藏集合设置顶级项可见性
        private void ApplyTopVisibility()
        {
            for (int i = 0; i < _topItems.Count; i++)
                _topItems[i].Visibility = _topHidden.Contains(_topKeys[i]) ? Visibility.Collapsed : Visibility.Visible;
        }

        private static string GetHeaderText(MenuItem mi)
        {
            if (mi.Header is string) return (string)mi.Header;
            return mi.Header == null ? "" : mi.Header.ToString();
        }
        private void AddFurPreset(MenuItem parent, string label, Color c)
        {
            var dot = new Border
            {
                Width = 13, Height = 13,
                CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(c),
                BorderBrush = new SolidColorBrush(Color.FromArgb(70, 0, 0, 0)),
                BorderThickness = new Thickness(1)
            };
            var it = new MenuItem { Header = label, Icon = dot };
            Stay(it, delegate { SetFurPreset(c, label); });
            parent.Items.Add(it);
        }
        private void AddColorItem(MenuItem parent, string label, Action onEdit)
        {
            var it = new MenuItem { Header = label };
            it.Click += delegate { onEdit(); };
            parent.Items.Add(it);
        }

        private void SyncMenuChecks()
        {
            for (int i = 0; i < _sizeItems.Count; i++) _sizeItems[i].IsChecked = Math.Abs(_scale - _sizeVals[i]) < 0.01;
            for (int i = 0; i < _skinItems.Count; i++)
            {
                string sid = _skinVals[i];
                string header = i < SkinNames.Length ? SkinNames[i] : sid;
                StyleSkinMenuItem(_skinItems[i], sid, header);
            }
            if (_luoFormItem != null)
            {
                _luoFormItem.Visibility = _skin == "luo" ? Visibility.Visible : Visibility.Collapsed;
                _luoFormItem.Header = "切换形态（当前：" + (_luoHuman ? "人形态" : "猫形态") + "）";
            }
            if (_luoActionMenu != null)
            {
                _luoActionMenu.Visibility = _skin == "luo" ? Visibility.Visible : Visibility.Collapsed;
                if (_luoMenuSpecial != null) _luoMenuSpecial.Header = _luoHuman ? "伸个懒腰" : "玩毛线球";
                if (_luoMenuYawn != null) _luoMenuYawn.Visibility = _luoHuman ? Visibility.Visible : Visibility.Collapsed;
                if (_luoMenuPlay != null) _luoMenuPlay.Header = _luoHuman ? "开心扭一扭" : "蹭蹭撒娇";
            }
            for (int i = 0; i < _sleepItems.Count; i++) _sleepItems[i].IsChecked = _sleepVals[i] == _sleepIdleSec;
            for (int i = 0; i < _chatItems.Count; i++) _chatItems[i].IsChecked = i == _chatLevel;
            for (int i = 0; i < _irritItems.Count; i++) _irritItems[i].IsChecked = _irritVals[i] == _irritSec;
            for (int i = 0; i < _kbSkinItems.Count; i++) _kbSkinItems[i].IsChecked = i == _kbSkin;
            if (_debugItem != null) _debugItem.IsChecked = _debugOn;
            if (_chipItem != null) _chipItem.IsChecked = _chipShow;
            if (_autoItem != null) _autoItem.IsChecked = IsAutoStart();
            if (_trayDebugItem != null) _trayDebugItem.Checked = _debugOn;
        }

        private void AskCity()
        {
            try
            {
                string input = VB.Interaction.InputBox("输入城市名（如：苏州 / 上海 / Tokyo）。" + Environment.NewLine + "想恢复自动定位请用菜单「按IP自动定位」。", "设置天气城市", _wCity, -1, -1);
                if (input == null || input.Trim().Length == 0) return;
                _wCity = input.Trim();
                _wAuto = false;
                _wLat = double.NaN; _wLon = double.NaN; _geoKey = "\x01";
                SaveSettings();
                FetchWeather();
                ShowBubble("正在查询「" + _wCity + "」的天气喵…", 2.0);
            }
            catch (Exception ex) { Log("设置城市失败: " + ex.Message); }
        }

        // ---------- 调试状态栏 ----------
        private void BuildDebugBar()
        {
            _debugText = new TextBlock
            {
                Foreground = new SolidColorBrush(Color.FromRgb(232, 232, 232)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap
            };
            var row = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
            row.Children.Add(MakeDebugButton("刷新天气", delegate { FetchWeather(); }));
            row.Children.Add(MakeDebugButton("回右下角", delegate { ResetPosition(); }));
            var sp = new StackPanel();
            sp.Children.Add(_debugText);
            sp.Children.Add(row);
            _debugBar = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(240, 34, 38, 46)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(7, 5, 7, 6),
                Child = sp,
                Cursor = Cursors.Arrow,
                Visibility = Visibility.Collapsed,
                Margin = new Thickness(8, 2, 8, 4),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            _outerStack.Children.Add(_debugBar);
        }

        private Button MakeDebugButton(string text, Action onClick)
        {
            var b = new Button { Content = text, FontSize = 10.5, Padding = new Thickness(6, 1, 6, 1), Margin = new Thickness(0, 0, 4, 0), FontFamily = new FontFamily("Microsoft YaHei") };
            b.Click += delegate { onClick(); };
            return b;
        }

        private void SetDebug(bool on, bool save)
        {
            _debugOn = on;
            if (_debugBar != null) _debugBar.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            if (on)
            {
                UpdateLayout();
                var wa = SystemParameters.WorkArea;
                if (Top + ActualHeight > wa.Bottom)
                    Top = Math.Max(SystemParameters.VirtualScreenTop, wa.Bottom - ActualHeight);
                if (Left + ActualWidth > wa.Right)
                    Left = Math.Max(SystemParameters.VirtualScreenLeft, wa.Right - ActualWidth);
            }
            if (save) SaveSettings();
            SyncMenuChecks();
            if (on) UpdateDebugText();
        }

        private void UpdateDebugText()
        {
            if (_debugText == null) return;
            string w = _weatherState;
            if (_weather != null) w += " " + _weather.City + " " + _weather.NowDesc + " " + ((int)Math.Round(_weather.NowTemp)) + "°C";
            _debugText.Text = string.Format(CultureInfo.InvariantCulture,
                "FPS {0:0} | 键击 {1} | 烦躁 {2:0.00} | 摸摸 {3} | 缩放 {4:0.00} | 位置 ({5:0},{6:0})\n钩子 KB{7} MS{8} | 天气 {9} | 皮肤 {10} | 状态 {11} | 未打字 {12:0}s",
                _fps, _keyCount, _irrit, _petCount, _scale, Left, Top,
                _kbHook != IntPtr.Zero ? "√" : "×", _msHook != IntPtr.Zero ? "√" : "×",
                w, _skin,
                _catState == 1 ? "睡觉" : "清醒",
                Math.Max(0, _now - _lastKeyActivity));
        }

        // ---------- 托盘 ----------
        private void BuildTray()
        {
            try
            {
                _tray = new WF.NotifyIcon();
                SD.Icon ico = null;
                try { ico = SD.Icon.ExtractAssociatedIcon(ExePath); } catch { }
                _tray.Icon = ico ?? SD.SystemIcons.Application;
                _tray.Text = "黑色打字猫 v4（右键菜单 / 双击调试栏）";
                var tm = new WF.ContextMenuStrip();
                _trayDebugItem = new WF.ToolStripMenuItem("调试状态栏");
                _trayDebugItem.Checked = _debugOn;
                _trayDebugItem.Click += delegate { SetDebug(!_debugOn, true); };
                tm.Items.Add(_trayDebugItem);
                var tWeather = new WF.ToolStripMenuItem("刷新天气");
                tWeather.Click += delegate { FetchWeather(); };
                tm.Items.Add(tWeather);
                var tReset = new WF.ToolStripMenuItem("回到右下角");
                tReset.Click += delegate { ResetPosition(); };
                tm.Items.Add(tReset);
                tm.Items.Add(new WF.ToolStripSeparator());
                var tExit = new WF.ToolStripMenuItem("退出");
                tExit.Click += delegate { Close(); };
                tm.Items.Add(tExit);
                _tray.ContextMenuStrip = tm;
                _tray.DoubleClick += delegate { SetDebug(!_debugOn, true); };
                _tray.Visible = true;
            }
            catch (Exception ex) { Log("托盘创建失败: " + ex.Message); }
        }

        // ---------- 交互: 拖动 + 摸头 ----------
        private static Point RootToCat(Point p)
        {
            return new Point(206 + (p.X - 206) / CatS, 312 + (p.Y - 312) / CatS);
        }

        // v5.1 kurocat 独立模型: 不与主猫共用身体/手臂/眼睛, 细臂+圆爪+眯眼细缝
        // ================= v5.3 呆猫: 原仓库 qianyiai/kurocat catEngine.ts 1:1 移植 =================
        // 逻辑坐标 420x440 (65% 键盘, viewer 朝向), 场景整体缩放 0.9 落入 root
        private const double KLogW = 420, KLogH = 440, KCatX = 196, KCatTop = 82, KCatH = 240;
        private const double KKbX = 214;
        // v5.9 改为可改色的实例画刷(开发者选项取色), 原 static readonly 固定值
        private SolidColorBrush Kfur = new SolidColorBrush(Color.FromRgb(20, 19, 20));
        private SolidColorBrush Keye = new SolidColorBrush(Color.FromRgb(212, 240, 68));
        private static readonly Brush Kpupil = new SolidColorBrush(Color.FromRgb(14, 14, 16));
        private static readonly Brush Kcrease = new SolidColorBrush(Color.FromArgb(140, 216, 218, 222));
        private static readonly Brush KlegLine = new SolidColorBrush(Color.FromArgb(205, 214, 216, 220));
        private static readonly Brush Kwhisk = new SolidColorBrush(Color.FromArgb(225, 205, 208, 214));
        // v10.9 呆猫重绘: 按 KuroCat 官方 2D 经典小黑猫比例(大头、圆脸、大绿眼、四指白线、粗尾巴)
        private static readonly double[][] KSlices = {
            new double[]{0.06,40}, new double[]{0.12,50}, new double[]{0.18,56}, new double[]{0.24,60},
            new double[]{0.30,62}, new double[]{0.37,63}, new double[]{0.44,62}, new double[]{0.52,64},
            new double[]{0.61,67}, new double[]{0.71,69}, new double[]{0.81,71}, new double[]{0.90,70},
            new double[]{0.96,68}, new double[]{1.00,63}
        };

        private class KPaw
        {
            public int Side; public double ShX; public Point Pos, Target;
            public string Mode = "idle"; public double IdleW = 1, CurlW, PokeTime = 1, Squash;
            public readonly List<double[]> Smears = new List<double[]>();
        }
        private class KKey
        {
            public string Id, Bubble;
        }
        private class KBub
        {
            public string Label; public bool IsSpace; public double X, TX, Y, TY, Rot, Born, Life;
            public Canvas Node; public Border TopB, SideB; public TextBlock Txt; public ShapePath SpaceGlyph;
        }
        private KPaw _kPawL, _kPawR;
        private readonly Dictionary<uint, KKey> _kVkMap = new Dictionary<uint, KKey>();
        private readonly List<KBub> _kBubs = new List<KBub>();
        private readonly List<double> _kRecentKeys = new List<double>();
        private int _kBubId;
        private double _kElapsed, _kEnergy, _kHunch, _kRock, _kRockVel, _kBob;
        private double _kSway, _kSwayVel, _kGroove, _kLean, _kHeadTilt, _kPet, _kSquint;
        private double _kIrrit, _kTypeSpan;
        private double _kEarL, _kEarR, _kLookX, _kLookY, _kFaceTurn;
        private double _kMsOX, _kMsOY, _kMsTOX, _kMsTOY, _kMsLP, _kMsRP, _kMsMP;
        private bool _kMsLDown, _kMsRDown, _kMsMDown;
        private double _kLastKey = -10000, _kLastMove = -10000, _kNextBlink = 2.8, _kBlinkProg, _kLastBias, _kBlinkRate = 12;
        private bool _kBlinking, _kSpaceLeft;
        private Canvas _kuroScene, _kBubGrp;
        // v5.8 呆猫扶鼠标场景整体侧倾(缩短手臂), 锚点在身体底部
        private RotateTransform _kSceneRot;
        private double _kSceneAngle;
        private const double KLeanAnchorX = 196, KLeanAnchorY = 326;
        // v5.8 呆猫打字找字母的头部左右扫描相位
        private double _kHuntPhase;
        private ShapePath _kTail, _kBody, _kEarLShape, _kEarRShape, _kWhisk;
        private Ellipse _kHindL, _kHindR;
        private Canvas _kEyeLGrp, _kEyeRGrp;
        private Ellipse _kIrisL, _kIrisR, _kPupL, _kPupR;
        private Canvas _kIrisHolderL, _kIrisHolderR;
        private ShapePath _kSlitL, _kSlitR;
        private ShapePath _kLegL, _kLegR, _kSupportR, _kCurArmL, _kCurArmR, _kCurCreaseL, _kCurCreaseR;
        private Ellipse _kCurPawL, _kCurPawR;
        private ShapePath _kActArmL, _kActArmR, _kActCreaseL, _kActCreaseR;
        private readonly List<ShapePath> _kSmearL = new List<ShapePath>(), _kSmearR = new List<ShapePath>();
        private readonly List<Border> _kBadges = new List<Border>();
        private readonly List<double> _kBadgeBorn = new List<double>();

        private static double KExp(double rate, double dt) { return 1 - Math.Exp(-rate * dt); }
        private Point KSpine(double t, double breath)
        {
            double u = Math.Max(0, Math.Min(1, 1 - t));
            double shear = u * u * (3 - 2 * u);
            double leanX = (_kLean * 46 + _kSway * 25 + _kRock * 10) * shear;
            double dipY = Math.Abs(_kSway) * 4.0 * shear;
            double hunchY = (_kHunch * 13 + _kBob * 4.8 + breath) * shear + dipY;
            double dropY = Math.Abs(_kLean) * 6 * shear;
            return new Point(KCatX + leanX, KCatTop + t * KCatH + hunchY + dropY);
        }
        private Point KShoulder(KPaw p, double breath)
        {
            Point sp = KSpine(0.50, breath);
            return new Point(sp.X + p.ShX, sp.Y);
        }
        private Point KCurledPos(KPaw p, double breath)
        {
            Point sp = KSpine(0.84, breath);
            double bob = Math.Sin(_kElapsed * 12 + (p.Side < 0 ? 0 : Math.PI)) * (1.5 + _kEnergy * 2.0);
            return new Point(sp.X + p.Side * 24, sp.Y + bob);
        }
        private Point KClampKb(Point pt)
        {
            // v5.6.2 共用柒嘿键盘(呆猫模式下已平移): 钳制到该键盘键区(呆猫局部坐标)
            double cx = Math.Max(84, Math.Min(347, pt.X));
            double cy = Math.Max(324, Math.Min(376, pt.Y));
            return new Point(cx, cy);
        }

        private void BuildKuroScene()
        {
            _kPawL = new KPaw { Side = -1, ShX = -46, Pos = new Point(KCatX - 18, 322), Target = new Point(KCatX - 18, 322) };
            _kPawR = new KPaw { Side = 1, ShX = 46, Pos = new Point(KCatX + 18, 322), Target = new Point(KCatX + 18, 322) };
            _kuroScene = new Canvas { Width = KLogW, Height = KLogH, Visibility = Visibility.Collapsed };
            TextOptions.SetTextFormattingMode(_kuroScene, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(_kuroScene, TextRenderingMode.ClearType);
            _kSceneRot = new RotateTransform(0, KLeanAnchorX, KLeanAnchorY);
            var st = new TransformGroup();
            st.Children.Add(new ScaleTransform(0.9, 0.9));
            st.Children.Add(_kSceneRot);
            st.Children.Add(new TranslateTransform(21, 2));
            _kuroScene.RenderTransform = st;

            // 层1 尾巴
            _kTail = new ShapePath { Stroke = Kfur, StrokeThickness = 18.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _kuroScene.Children.Add(_kTail);
            // 层2 键鼠与柒嘿共用, 呆猫不再自建键鼠视觉
            BuildKuroKeys();
            // 层3 身体
            _kHindL = new Ellipse { Width = 29, Height = 23, Fill = Kfur };
            _kHindR = new Ellipse { Width = 30, Height = 23, Fill = Kfur };
            _kuroScene.Children.Add(_kHindL); _kuroScene.Children.Add(_kHindR);
            _kBody = new ShapePath { Fill = _kBodyVol };
            _kuroScene.Children.Add(_kBody);
            _kEarLShape = new ShapePath { Fill = Kfur, Data = Geometry.Parse("M -24,24 C -28,-8 -21,-31 -8,-35 C 3,-38 8,-31 11,-23 C 16,-9 22,4 26,14 Z") };
            _kEarRShape = new ShapePath { Fill = Kfur, Data = Geometry.Parse("M 24,24 C 28,-8 21,-31 8,-35 C -3,-38 -8,-31 -11,-23 C -16,-9 -22,4 -26,14 Z") };
            _kuroScene.Children.Add(_kEarLShape); _kuroScene.Children.Add(_kEarRShape);
            // v8.0 内耳(默认隐藏, 仅音乐播放时显示并 RGB 闪动), 几何同外耳, 靠变换缩小到耳内
            _kEarInnerBrush = new SolidColorBrush(DefEar);
            _kEarInnerL = new ShapePath { Fill = _kEarInnerBrush, Data = Geometry.Parse("M -24,24 C -28,-8 -21,-31 -8,-35 C 3,-38 8,-31 11,-23 C 16,-9 22,4 26,14 Z"), Visibility = Visibility.Collapsed };
            _kEarInnerR = new ShapePath { Fill = _kEarInnerBrush, Data = Geometry.Parse("M 24,24 C 28,-8 21,-31 8,-35 C -3,-38 -8,-31 -11,-23 C -16,-9 -22,4 -26,14 Z"), Visibility = Visibility.Collapsed };
            _kuroScene.Children.Add(_kEarInnerL); _kuroScene.Children.Add(_kEarInnerR);
            _kWhisk = new ShapePath { Stroke = Kwhisk, StrokeThickness = 1.7, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _kuroScene.Children.Add(_kWhisk);
            _kEyeLGrp = BuildKuroEye(out _kIrisL, out _kPupL, out _kIrisHolderL, out _kSlitL);
            _kEyeRGrp = BuildKuroEye(out _kIrisR, out _kPupR, out _kIrisHolderR, out _kSlitR);
            _kuroScene.Children.Add(_kEyeLGrp); _kuroScene.Children.Add(_kEyeRGrp);
            // v7.2 呆猫黄色猫爪眼罩(在 kuro 场景内, 每帧跟随头部中心与倾斜)
            _maskKuro = BuildCuteMask(0.78);
            _kuroScene.Children.Add(_maskKuro);
            // 层4 爪臂
            _kLegL = new ShapePath { Stroke = KlegLine, StrokeThickness = 2.0, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _kLegR = new ShapePath { Stroke = KlegLine, StrokeThickness = 2.0, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _kSupportR = new ShapePath { Fill = Kfur };
            _kCurArmL = new ShapePath { Stroke = Kfur, StrokeThickness = 20, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _kCurArmR = new ShapePath { Stroke = Kfur, StrokeThickness = 20, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            _kCurPawL = new Ellipse { Width = 25, Height = 22, Fill = Kfur };
            _kCurPawR = new Ellipse { Width = 25, Height = 22, Fill = Kfur };
            _kCurCreaseL = new ShapePath { Stroke = Kcrease, StrokeThickness = 1.4, StrokeStartLineCap = PenLineCap.Round };
            _kCurCreaseR = new ShapePath { Stroke = Kcrease, StrokeThickness = 1.4, StrokeStartLineCap = PenLineCap.Round };
            _kActArmL = new ShapePath { Fill = Kfur }; _kActArmR = new ShapePath { Fill = Kfur };
            _kActCreaseL = new ShapePath { Stroke = Kcrease, StrokeThickness = 1.3, StrokeStartLineCap = PenLineCap.Round };
            _kActCreaseR = new ShapePath { Stroke = Kcrease, StrokeThickness = 1.3, StrokeStartLineCap = PenLineCap.Round };
            _kuroScene.Children.Add(_kLegL); _kuroScene.Children.Add(_kLegR); _kuroScene.Children.Add(_kSupportR);
            _kuroScene.Children.Add(_kCurArmL); _kuroScene.Children.Add(_kCurArmR);
            _kuroScene.Children.Add(_kCurPawL); _kuroScene.Children.Add(_kCurPawR);
            _kuroScene.Children.Add(_kCurCreaseL); _kuroScene.Children.Add(_kCurCreaseR);
            for (int i = 0; i < 3; i++)
            {
                var sl = new ShapePath { Fill = Kfur, Opacity = 0 }; _kSmearL.Add(sl); _kuroScene.Children.Add(sl);
                var sr = new ShapePath { Fill = Kfur, Opacity = 0 }; _kSmearR.Add(sr); _kuroScene.Children.Add(sr);
            }
            _kuroScene.Children.Add(_kActCreaseL); _kuroScene.Children.Add(_kActCreaseR);
            _kuroScene.Children.Add(_kActArmL); _kuroScene.Children.Add(_kActArmR);
            // 层5 键泡 / 鼠标徽章
            _kBubGrp = new Canvas();
            _kuroScene.Children.Add(_kBubGrp);
            // v5.6 呆猫场景置于键鼠之上(与柒嘿手臂同层), 爪爪才能搭在键盘/鼠标上面
            _root.Children.Insert(_root.Children.IndexOf(_armGroup) + 1, _kuroScene);
        }

        private Canvas BuildKuroEye(out Ellipse iris, out Ellipse pupil, out Canvas holder, out ShapePath slit)
        {
            var c = new Canvas();
            iris = new Ellipse { Fill = Keye };
            pupil = new Ellipse { Width = 12.4, Height = 17.6, Fill = Kpupil };
            holder = new Canvas();
            holder.Children.Add(pupil);
            c.Children.Add(iris); c.Children.Add(holder);
            slit = new ShapePath { Data = Geometry.Parse("M -22,-0.5 Q 0,1.6 22,1.2"), Stroke = Keye, StrokeThickness = 4.4, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, Visibility = Visibility.Collapsed };
            c.Children.Add(slit);
            return c;
        }

        private void BuildKuroKeys()
        {
            // 65% 布局 (原 keyboardLayout.ts, viewer 朝向)
            string[][] rows = {
                new string[]{"esc|ESC|Esc|0|1|orange|1b,c0", "1|1|1|1|1||31,61,70", "2|2|2|2|1||32,62,71", "3|3|3|3|1||33,63,72", "4|4|4|4|1||34,64,73", "5|5|5|5|1||35,65,74", "6|6|6|6|1||36,66,75", "7|7|7|7|1||37,67,76", "8|8|8|8|1||38,68,77", "9|9|9|9|1||39,69,78", "0|0|0|10|1||30,60,79", "minus|-|-|11|1||bd,6d,7a", "equal|=|=|12|1||bb,6b,7b", "bs|⌫|⌫|13|2|mod|08,2e"},
                new string[]{"tab|↹|Tab|0|1.5|mod|09", "q|Q|Q|1.5|1||51", "w|W|W|2.5|1||57", "e|E|E|3.5|1||45", "r|R|R|4.5|1||52", "t|T|T|5.5|1||54", "y|Y|Y|6.5|1||59", "u|U|U|7.5|1||55", "i|I|I|8.5|1||49", "o|O|O|9.5|1||4f", "p|P|P|10.5|1||50", "lb|[|[|11.5|1||db", "rb|]|]|12.5|1||dd", "bslash|\\|\\|13.5|1.5|mod|dc,2d,24"},
                new string[]{"caps|⇪|Caps|0|1.75|mod|14", "a|A|A|1.75|1||41", "s|S|S|2.75|1||53", "d|D|D|3.75|1||44", "f|F|F|4.75|1||46", "g|G|G|5.75|1||47", "h|H|H|6.75|1||48", "j|J|J|7.75|1||4a", "k|K|K|8.75|1||4b", "l|L|L|9.75|1||4c", "semi|;|;|10.75|1||ba", "quote|'|'|11.75|1||de", "enter|↵||12.75|2.25|mod|0d"},
                new string[]{"lshift|⇧|⇧|0|2.25|mod|a0,10", "z|Z|Z|2.25|1||5a", "x|X|X|3.25|1||58", "c|C|C|4.25|1||43", "v|V|V|5.25|1||56", "b|B|B|6.25|1||42", "n|N|N|7.25|1||4e", "m|M|M|8.25|1||4d", "comma|,|,|9.25|1||bc", "dot|.|.|10.25|1||be,6e", "slash|/|/|11.25|1||bf,6f", "rshift|⇧|⇧|12.25|2.75|orange|a1"},
                new string[]{"lctrl|Ctrl|Ctrl|0|1.25|mod|a2,11", "lwin|Win|Win|1.25|1.25|mod|5b,5c", "lalt|Alt|Alt|2.5|1.25|mod|a4,12", "space|␣||3.75|6.25||20", "ralt|Alt|Alt|10|1|mod|a5,a3", "left|←|←|11|1|mod|25,23", "down|↓|↓|12|1|mod|28,22", "up|↑|↑|13|1|mod|26,21", "right|→|→|14|1|mod|27"}
            };
            // v5.7 仅保留键位表->vk映射与字泡文案(键鼠视觉共用柒嘿)
            for (int r = 0; r < 5; r++)
            {
                foreach (string enc in rows[r])
                {
                    string[] p = enc.Split('|');
                    var k = new KKey { Id = p[0], Bubble = p[2] };
                    foreach (string vs in p[6].Split(','))
                    {
                        uint vk = uint.Parse(vs, System.Globalization.NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        if (!_kVkMap.ContainsKey(vk)) _kVkMap[vk] = k;
                    }
                }
            }
        }

        // ---------- 原引擎 update() 移植 ----------
        private void KuroUpdate(double dt)
        {
            double now = _now * 1000;
            _kElapsed += dt;
            double mL = KExp(28, dt);
            _kMsOX += (_kMsTOX - _kMsOX) * mL; _kMsOY += (_kMsTOY - _kMsOY) * mL;
            if (!_kMsLDown) _kMsLP = Math.Max(0, _kMsLP - dt * 5.8);
            if (!_kMsRDown) _kMsRP = Math.Max(0, _kMsRP - dt * 5.8);
            if (!_kMsMDown) _kMsMP = Math.Max(0, _kMsMP - dt * 5.8);
            while (_kRecentKeys.Count > 0 && now - _kRecentKeys[0] > 950) _kRecentKeys.RemoveAt(0);
            double targetE = Math.Min(1, _kRecentKeys.Count / 7.0);
            _kEnergy += (targetE - _kEnergy) * KExp(9, dt);
            bool typingRecent = now - _kLastKey < 650;
            bool sleeping = _catState == 1;
            double targetHunch = typingRecent && !sleeping ? 0.45 + _kEnergy * 0.55 : 0;
            _kHunch += (targetHunch - _kHunch) * KExp(10, dt);
            double rockAcc = -_kRock * 140 - _kRockVel * 14;
            _kRockVel += rockAcc * dt;
            _kRock = Math.Max(-1, Math.Min(1, _kRock + _kRockVel * dt));
            _kBob = Math.Max(0, _kBob - dt * 11.5);
            bool pureTyping = typingRecent && _kPawL.Mode != "mouse" && !sleeping;
            if (pureTyping) _kGroove += dt * (4.8 + _kEnergy * 5.2);
            double grooveWave = Math.Sin(_kGroove) * (0.58 + _kEnergy * 0.44);
            double targetSway = pureTyping ? Math.Max(-1.1, Math.Min(1.1, grooveWave * 0.72 + _kLastBias * 0.55)) : (_kPawL.Mode == "mouse" && typingRecent ? Math.Sin(_kGroove) * 0.16 : 0);
            double swayAcc = (targetSway - _kSway) * 118 - _kSwayVel * 12.5;
            _kSwayVel += swayAcc * dt;
            _kSway = Math.Max(-1.2, Math.Min(1.2, _kSway + _kSwayVel * dt));
            double targetLean = 0;
            if (_kPawL.Mode == "mouse")
            {
                double sweep = (_kMsOX / 18) * 0.22;
                // v5.8 主要靠场景整体旋转侧倾, 脊柱 lean 仅做轻微配合
                targetLean = _kPawR.Mode == "poke" ? -0.30 + sweep : -0.40 + sweep;
            }
            _kLean += (targetLean - _kLean) * KExp(10, dt);
            // v5.8 呆猫场景侧倾: 扶鼠标且清醒时整体向左旋转, 缩短手臂
            bool kMousing = _kPawL.Mode == "mouse" && !sleeping;
            double kSceneTarget = kMousing ? -12.0 : 0.0;
            _kSceneAngle += (kSceneTarget - _kSceneAngle) * KExp(10, dt);
            _kSceneRot.Angle = _kSceneAngle;
            // v5.8 纯打字时头部缓慢左右扫描, 像在找键盘字母(幅度随驼背/专注度增大)
            if (pureTyping) _kHuntPhase += dt * 2.3;
            double huntTilt = Math.Sin(_kHuntPhase) * 0.12 * _kHunch;
            // v10.2 贴边偷看(呆猫): 头轻轻歪着偷瞄
            double peekTilt = _peekPhase == PeekPhase.Peek ? Math.Sin(_now * 1.55) * 0.075 : 0;
            double desiredTilt = _kSway * 0.18 + _kHunch * (_kRock * 0.065 - 0.02) + _kLean * 0.085 + huntTilt + peekTilt;
            _kHeadTilt += (desiredTilt - _kHeadTilt) * KExp(12, dt);
            // v7.2 自然律动(呆猫): 多频慢摆 0.13rad≈7.5°, 平滑趋近, 不机械
            double musicTiltT = _musicActive ? MusicSway(_now) * 0.13 : 0;
            _musicHeadV += (musicTiltT - _musicHeadV) * KExp(6, dt);
            _kPet = Math.Max(0, _kPet - dt * 0.65);
            // v5.7 眯眼只由"摸摸头"触发, 鼠标移动不再闭眼
            if (_now < _handPetUntil) _kPet = Math.Min(1, _kPet + dt * 4);
            // v5.7 连续打字超阈值(菜单烦躁秒数)进入生气: 尾巴乱甩拍地
            if (now - _kLastKey < 900 && !sleeping) _kTypeSpan += dt; else _kTypeSpan = 0;
            double wantIrrit = (_irritSec > 0 && _kTypeSpan > _irritSec) ? 1 : 0;
            _kIrrit += (wantIrrit - _kIrrit) * KExp(2.5, dt);
            double wantSquint = sleeping ? 0 : (_kPet > 0.3 ? 1 : 0);
            _kSquint += (wantSquint - _kSquint) * KExp(12, dt);
            _kEarL = Math.Max(0, _kEarL - dt * 8); _kEarR = Math.Max(0, _kEarR - dt * 8);
            if (!_kBlinking && _kElapsed >= _kNextBlink)
            {
                _kBlinking = true; _kBlinkProg = 0;
                // v7.6 呆猫也有慢眨眼(30% 概率把速度放慢一半)
                _kBlinkRate = (_eyeExpr && _rnd.NextDouble() < 0.3) ? 6.4 : 12;
            }
            if (_kBlinking)
            {
                _kBlinkProg += dt * _kBlinkRate;
                if (_kBlinkProg >= 2) { _kBlinking = false; _kBlinkProg = 0; _kNextBlink = _kElapsed + 2.8 + _rnd.NextDouble() * 3.6; }
            }
            // 眼神: 纯打字时低头看键, 否则追光标; v7.0 下移量 5.8->3.2 避免瞳孔贴眶
            double glance = (now - _kLastMove < 2400) ? 0 : _kHunch;
            double tEyeX, tEyeY;
            // v7.7 呆猫共用主猫的视线模式(看键盘/看鼠标/乱看/怒视/被拎/偷吃)
            if (_gazeMode == 0) { tEyeX = glance * (_kSway * 3.8 + _kLastBias * 2.2); tEyeY = glance * 3.2; }
            else { tEyeX = _gazeTX * 0.82; tEyeY = _gazeTY * 0.82; }
            // v7.6 听歌时眼神跟着音符飘(呆猫同款)
            if (_musicActive && _eyeExpr) { tEyeX += 2.0 * Math.Sin(_now * 1.9); tEyeY += -1.2 + 1.0 * Math.Sin(_now * 2.7); }
            double eL = KExp(20, dt);
            _kLookX += (tEyeX - _kLookX) * eL; _kLookY += (tEyeY - _kLookY) * eL;
            double tFace = _kLean * 8.0 + _kSway * 8.5 + glance * 1.5;
            _kFaceTurn += (tFace - _kFaceTurn) * KExp(11, dt);
            KuroUpdatePaw(_kPawL, dt, now);
            KuroUpdatePaw(_kPawR, dt, now);
            for (int i = _kBubs.Count - 1; i >= 0; i--)
            {
                if (now - _kBubs[i].Born >= _kBubs[i].Life) { _kBubGrp.Children.Remove(_kBubs[i].Node); _kBubs.RemoveAt(i); }
            }
            KuroLayoutBubbles();
            foreach (KBub b in _kBubs)
            {
                double age = (now - b.Born) / b.Life;
                b.X += (b.TX - b.X) * KExp(18, dt);
                b.Y += ((b.TY - age * 10) - b.Y) * KExp(16, dt);
            }
            for (int i = _kBadges.Count - 1; i >= 0; i--)
                if (now - _kBadgeBorn[i] > 560) { _kBubGrp.Children.Remove(_kBadges[i]); _kBadges.RemoveAt(i); _kBadgeBorn.RemoveAt(i); }
        }

        private void KuroUpdatePaw(KPaw p, double dt, double now)
        {
            if (p.Mode == "mouse")
            {
                double lrBias = _kMsLP - _kMsRP;
                double any = Math.Max(_kMsLP, Math.Max(_kMsRP, _kMsMP));
                Point k0 = RootToKuro(new Point(38 + _mOffX - lrBias * 6.4, 328 + _mOffY + any * 3.6));
                // 逆补偿: 场景旋转后爪子仍精准搭在鼠标上
                p.Target = RotateAbout(k0, -_kSceneAngle, new Point(KLeanAnchorX, KLeanAnchorY));
                bool holding = _kMsLDown || _kMsRDown || _kMsMDown || now - _kLastMove < 2200;
                if (!holding) p.Mode = "idle";
            }
            else if (p.Mode == "poke")
            {
                p.PokeTime += dt;
                if (p.PokeTime > 0.13)
                {
                    if (p.Side < 0 && (_kMsLDown || _kMsRDown || now - _kLastMove < 450)) p.Mode = "mouse";
                    else if (now - _kLastKey < 650) p.Mode = "curled";
                    else p.Mode = "idle";
                }
            }
            else if (p.Mode == "curled")
            {
                if (now - _kLastKey > 680) p.Mode = "idle";
            }
            if (_catState == 1) p.Mode = "idle";
            if (p.Mode == "curled") p.Target = KCurledPos(p, 0);
            else if (p.Mode == "idle")
            {
                Point b = KSpine(1.0, 0);
                p.Target = new Point(b.X + p.Side * 19, b.Y);
            }
            double blend = KExp(20, dt);
            p.IdleW += ((p.Mode == "idle" ? 1 : 0) - p.IdleW) * blend;
            p.CurlW += ((p.Mode == "curled" ? 1 : 0) - p.CurlW) * blend;
            double rate = p.Mode == "poke" ? 42 : (p.Mode == "mouse" ? 32 : 22);
            double follow = KExp(rate, dt);
            p.Pos = new Point(p.Pos.X + (p.Target.X - p.Pos.X) * follow, p.Pos.Y + (p.Target.Y - p.Pos.Y) * follow);
            if (p.Mode == "poke")
            {
                Point c = KClampKb(p.Pos);
                if (c.Y < p.Pos.Y || Math.Abs(c.X - p.Pos.X) > 0.01) p.Pos = new Point(c.X, Math.Min(p.Pos.Y, c.Y));
            }
            p.Squash = Math.Max(0, p.Squash - dt * 7.5);
            for (int i = p.Smears.Count - 1; i >= 0; i--)
            {
                p.Smears[i][4] -= dt * 3.8;
                if (p.Smears[i][4] <= 0.02) p.Smears.RemoveAt(i);
            }
        }

        // ---------- 原引擎 onKeyDown 移植 ----------
        private void KuroKeyDown(uint vk)
        {
            double now = _now * 1000;
            KKey spec;
            if (!_kVkMap.TryGetValue(vk, out spec)) return;
            _kLastKey = now;
            _kRecentKeys.Add(now);
            if (_kRecentKeys.Count > 26) _kRecentKeys.RemoveAt(0);
            _kBob = Math.Min(1.15, _kBob + 0.65);
            if (_rnd.NextDouble() < 0.16) { if (_rnd.NextDouble() < 0.5) _kEarL = 1; else _kEarR = 1; }
            // v5.6 落点/闪键共用柒嘿键盘的真实键位
            uint mk = vk;
            if (mk == 0x10) mk = 0xA0;
            if (mk == 0x11) mk = 0xA2;
            if (mk == 0x12) mk = 0xA4;
            Rect kr;
            bool hasKey = ActiveKeyRects.TryGetValue(mk, out kr);
            Point rootC = hasKey ? KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y + kr.Height / 2)) : KbToRoot(new Point(244, 331));
            double bias = Math.Max(-1, Math.Min(1, (rootC.X - 244) / 51));
            _kLastBias = bias;
            _kGroove += 1.22;
            Point target = RootToKuro(rootC);
            KPaw chosen;
            bool mousing = _kMsLDown || _kMsRDown || now - _kLastMove < 320;
            if (spec.Id == "space" && hasKey)
            {
                if (mousing) chosen = _kPawR;
                else { _kSpaceLeft = !_kSpaceLeft; chosen = _kSpaceLeft ? _kPawL : _kPawR; }
                target = RootToKuro(KbToRoot(new Point(kr.X + kr.Width * (chosen.Side < 0 ? 0.32 : 0.68), kr.Y + kr.Height / 2)));
            }
            else if (mousing) chosen = _kPawR;
            else chosen = rootC.X < 240 ? _kPawL : _kPawR;
            if (hasKey)
            {
                Rectangle cap;
                if (ActiveKeyCaps.TryGetValue(mk, out cap) && cap != null)
                {
                    cap.Fill = KeyOrange;
                    cap.RenderTransform = new TranslateTransform(0, 1.2);
                    _keyFlashes.Add(new KeyValuePair<Rectangle, double>(cap, _now + 0.22));
                }
            }
            double sideSign = chosen.Side;
            _kRockVel += sideSign * (1.75 + _kEnergy * 1.25);
            if (!mousing) _kSwayVel += (bias * 2.1 + Math.Cos(_kGroove) * 1.65) * (0.9 + _kEnergy * 0.45);
            Point prevSh = KShoulder(chosen, 0);
            double dist = Math.Sqrt((target.X - chosen.Pos.X) * (target.X - chosen.Pos.X) + (target.Y - chosen.Pos.Y) * (target.Y - chosen.Pos.Y));
            if (chosen.Mode == "poke" && dist > 22)
            {
                chosen.Smears.Add(new double[] { prevSh.X, prevSh.Y, chosen.Pos.X, chosen.Pos.Y, 0.28 });
                if (chosen.Smears.Count > 3) chosen.Smears.RemoveAt(0);
            }
            if (chosen.Mode == "curled" || chosen.Mode == "idle") chosen.Pos = KCurledPos(chosen, 0);
            chosen.Mode = "poke";
            chosen.Target = KClampKb(target);
            chosen.PokeTime = 0;
            chosen.Squash = 0.85;
            KPaw other = chosen.Side < 0 ? _kPawR : _kPawL;
            if (other.Mode == "idle" && !mousing) other.Mode = "curled";
            // v7.1 仅在密码框输入时字泡显示*号, 其它情况正常显示真实字符
            if (_privacyActive) KuroSpawnBubble("*", false, target.X, now);
            else
            {
                string label = spec.Bubble;
                if (label.Length > 0 || spec.Id == "space") KuroSpawnBubble(label, spec.Id == "space", target.X, now);
            }
        }
        private void KuroMouseMove(double nx, double ny)
        {
            double now = _now * 1000;
            _kMsTOX = (nx - 0.5) * 28; _kMsTOY = (ny - 0.5) * 20;
            _kLastMove = now;
            _kPawL.Mode = "mouse";
        }
        private void KuroMouseDown(int button)
        {
            double now = _now * 1000;
            if (button == 0) { _kMsLDown = true; _kMsLP = 1; }
            else if (button == 1) { _kMsRDown = true; _kMsRP = 1; }
            else { _kMsMDown = true; _kMsMP = 1; }
            _kLastMove = now;
            _kPawL.Mode = "mouse"; _kPawL.Squash = 0.72;
            string lbl = button == 0 ? "LMB" : (button == 1 ? "RMB" : "MMB");
            Brush col = button == 0 ? Keye : (button == 1 ? new SolidColorBrush(Color.FromRgb(255, 123, 59)) : new SolidColorBrush(Color.FromRgb(146, 186, 18)));
            double shift = button == 0 ? -10 : (button == 1 ? 10 : 0);
            if (_kBadges.Count >= 2) { _kBubGrp.Children.Remove(_kBadges[0]); _kBadges.RemoveAt(0); _kBadgeBorn.RemoveAt(0); }
            var bd = new Border { Background = col, CornerRadius = new CornerRadius(5), Padding = new Thickness(5, 2, 5, 2), Child = new TextBlock { Text = lbl, FontSize = 8, FontWeight = FontWeights.Bold, Foreground = button == 1 ? Brushes.White : new SolidColorBrush(Color.FromRgb(20, 22, 26)) } };
            Point bp = RootToKuro(new Point(38 + _mOffX + shift, 298 + _mOffY));
            Canvas.SetLeft(bd, Math.Max(24, bp.X) - 14);
            Canvas.SetTop(bd, bp.Y);
            _kBubGrp.Children.Add(bd); _kBadges.Add(bd); _kBadgeBorn.Add(now);
        }
        private void KuroMouseUp(int button)
        {
            if (button == 0) _kMsLDown = false;
            else if (button == 1) _kMsRDown = false;
            else _kMsMDown = false;
        }
        private void KuroMouseWheel()
        {
            _kLastMove = _now * 1000; _kPawL.Mode = "mouse";
        }

        private void KuroSpawnBubble(string label, bool isSpace, double keyX, double now)
        {
            if (_kBubs.Count >= 6) { _kBubGrp.Children.Remove(_kBubs[0].Node); _kBubs.RemoveAt(0); }
            double baseX = Math.Max(125, Math.Min(KLogW - 105, keyX * 0.45 + KKbX * 0.55));
            double staggerY = 258 + ((_kBubId % 3) - 1) * 10 + (_rnd.NextDouble() - 0.5) * 6;
            double w = isSpace ? 40 : Math.Max(24, label.Length * 7.5 + 14);
            var node = new Canvas { Width = w, Height = 26 };
            var sideB = new Border { Width = w, Height = 24, CornerRadius = new CornerRadius(5.5), Background = new SolidColorBrush(Color.FromRgb(200, 202, 198)), Margin = new Thickness(0, 2.2, 0, 0) };
            var topB = new Border { Width = w, Height = 22.7, CornerRadius = new CornerRadius(5.5), Background = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromArgb(107, 38, 40, 46)), BorderThickness = new Thickness(1.05) };
            node.Children.Add(sideB); node.Children.Add(topB);
            TextBlock txt = null; ShapePath glyph = null;
            if (isSpace)
            {
                glyph = new ShapePath { Data = Geometry.Parse("M -9,-1 L -9,2 L 9,2 L 9,-1"), Stroke = new SolidColorBrush(Color.FromRgb(34, 36, 41)), StrokeThickness = 1.55, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
                var gc = new Canvas { Width = w, Height = 22.7 };
                Canvas.SetLeft(gc, 0); Canvas.SetTop(gc, 0);
                glyph.RenderTransform = new TranslateTransform(w / 2, 11);
                gc.Children.Add(glyph); node.Children.Add(gc);
            }
            else
            {
                txt = new TextBlock { Text = label, Width = w, TextAlignment = TextAlignment.Center, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(30, 32, 37)), Margin = new Thickness(0, 4, 0, 0) };
                node.Children.Add(txt);
            }
            var b = new KBub { Label = label, IsSpace = isSpace, X = baseX, TX = baseX, Y = 292, TY = staggerY, Rot = (_rnd.NextDouble() - 0.5) * 4.5 * Math.PI / 180, Born = now, Life = 940, Node = node, TopB = topB, SideB = sideB, Txt = txt, SpaceGlyph = glyph };
            _kBubGrp.Children.Add(node); _kBubs.Add(b); _kBubId++;
            KuroLayoutBubbles();
        }
        private void KuroLayoutBubbles()
        {
            int n = _kBubs.Count;
            if (n == 0) return;
            double total = 0;
            foreach (KBub b in _kBubs) total += b.IsSpace ? 40 : Math.Max(25, b.Label.Length * 7.5 + 14);
            total += 3.5 * (n - 1);
            double anchor = KKbX + 12;
            double cursor = Math.Max(126, Math.Min(338 - total, anchor - total * 0.5));
            foreach (KBub b in _kBubs)
            {
                double w = b.IsSpace ? 40 : Math.Max(25, b.Label.Length * 7.5 + 14);
                b.TX = cursor + w * 0.5;
                cursor += w + 3.5;
            }
        }

        // ---------- 原引擎 render() 移植 ----------
        private static Geometry KPlumpArmGeo(double sx, double sy, double px, double py, double squash)
        {
            double dx = px - sx, dy = py - sy;
            double len = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
            double ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
            double wd = Math.Max(6, len - 8);
            double wx = sx + ux * wd, wy = sy + uy * wd;
            const double rS = 14.2, rW = 9.4;
            double prx = 14.5 * (1 + squash * 0.14), pry = 11.8 * (1 - squash * 0.12);
            var g = new StreamGeometry();
            using (var c = g.Open())
            {
                c.BeginFigure(new Point(sx + nx * rS, sy + ny * rS), true, true);
                c.QuadraticBezierTo(new Point((sx + wx) * 0.5 + nx * rS * 0.84, (sy + wy) * 0.5 + ny * rS * 0.84), new Point(wx + nx * rW, wy + ny * rW), true, false);
                c.LineTo(new Point(wx - nx * rW, wy - ny * rW), true, false);
                c.QuadraticBezierTo(new Point((sx + wx) * 0.5 - nx * rS * 0.84, (sy + wy) * 0.5 - ny * rS * 0.84), new Point(sx - nx * rS, sy - ny * rS), true, false);
                c.BeginFigure(new Point(sx + rS, sy), true, true);
                c.ArcTo(new Point(sx - rS, sy), new Size(rS, rS), 0, false, SweepDirection.Clockwise, true, false);
                c.ArcTo(new Point(sx + rS, sy), new Size(rS, rS), 0, false, SweepDirection.Clockwise, true, false);
                c.BeginFigure(new Point(px + prx, py), true, true);
                c.ArcTo(new Point(px - prx, py), new Size(prx, pry), 0, false, SweepDirection.Clockwise, true, false);
                c.ArcTo(new Point(px + prx, py), new Size(prx, pry), 0, false, SweepDirection.Clockwise, true, false);
            }
            g.Freeze();
            return g;
        }
        private static string KPt(double x, double y) { return string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", x, y); }

        private void KuroRender()
        {
            double breath = Math.Sin(_kElapsed * 2.1) * 1.0;
            bool sleeping = _catState == 1;
            // 尾巴
            // v5.7 尾巴: 静置慢摆 + 打字随节奏摆 + 生气乱甩拍地
            Point hip = KSpine(0.88, 0);
            double sx = hip.X + 56, sy = hip.Y + 2;
            double idleSway = Math.Sin(_kElapsed * 1.6) * 4.5;
            double wag = Math.Sin(_kGroove * 1.35) * (3 + _kEnergy * 9);
            double fa = _kElapsed * 15.5;
            double flail = Math.Sin(fa) * 44 * _kIrrit;
            double slap = Math.Max(0, Math.Sin(fa * 0.62 + 0.9)) * _kIrrit;
            double tipX = sx + 88 + idleSway + wag * 0.6 + flail;
            double tipY = sy - 46 + idleSway * 0.5 + wag + slap * 66;
            _kTail.Data = Geometry.Parse("M " + KPt(sx, sy) + " C " + KPt(sx + 50 + flail * 0.25, sy + 12 + wag * 0.3 + slap * 20) + " " + KPt(sx + 78 + flail * 0.6, sy - 30 + wag * 0.7 + slap * 44) + " " + KPt(tipX, tipY));
            // 鼠标/键盘视觉共用柒嘿, 呆猫只保留爪/徽章/字泡逻辑
            // 身体轮廓 (脊柱变形 + 头部倾斜)
            Point head = KSpine(0.24, breath);
            double hcx = head.X, hcy = head.Y;
            double swell = 1 + _kHunch * 0.04;
            var left = new List<Point>(); var right = new List<Point>();
            foreach (double[] sl in KSlices)
            {
                Point sp = KSpine(sl[0], breath);
                // v6.0 捏脸: 头部切片乘 _faceHead, 身体切片乘 _faceBody
                double hw = sl[1] * (sl[0] > 0.46 ? swell : 1) * (sl[0] <= 0.46 ? _faceHead : _faceBody);
                if (sl[0] <= 0.46)
                {
                    double tiltW = sl[0] <= 0.34 ? 1.0 : Math.Max(0, (0.62 - sl[0]) / 0.28);
                    double ang = _kHeadTilt * tiltW;
                    double ca = Math.Cos(ang), sa = Math.Sin(ang);
                    double relY = sp.Y - hcy;
                    double lx0 = sp.X - hw - hcx, rx0 = sp.X + hw - hcx;
                    left.Add(new Point(hcx + lx0 * ca - relY * sa, hcy + lx0 * sa + relY * ca));
                    right.Add(new Point(hcx + rx0 * ca - relY * sa, hcy + rx0 * sa + relY * ca));
                }
                else { left.Add(new Point(sp.X - hw, sp.Y)); right.Add(new Point(sp.X + hw, sp.Y)); }
            }
            double crownRelY = KSpine(0.075, breath).Y - hcy;
            Point crown = new Point(hcx - crownRelY * Math.Sin(_kHeadTilt), hcy + crownRelY * Math.Cos(_kHeadTilt));
            Point basePt = KSpine(1.0, breath);
            double cc = Math.Cos(_kHeadTilt), cs = Math.Sin(_kHeadTilt);
            var bg = new StreamGeometry();
            using (var c = bg.Open())
            {
                c.BeginFigure(new Point(left[0].X + 14 * cc + 6 * cs, left[0].Y + 14 * cs - 6 * cc), true, true);
                c.QuadraticBezierTo(new Point(crown.X, crown.Y - 2), new Point(right[0].X - 14 * cc + 6 * cs, right[0].Y - 14 * cs - 6 * cc), true, false);
                c.LineTo(right[0], true, false);
                for (int i = 0; i < right.Count - 1; i++)
                    c.QuadraticBezierTo(right[i], new Point((right[i].X + right[i + 1].X) * 0.5, (right[i].Y + right[i + 1].Y) * 0.5), true, false);
                c.LineTo(right[right.Count - 1], true, false);
                // v10.9 坐姿两瓣臀: 左右后腿各一个圆弧, 中间前腿处略上凹
                c.QuadraticBezierTo(new Point(basePt.X + 30, basePt.Y + 8), new Point(basePt.X + 22, basePt.Y + 13), true, false);
                c.QuadraticBezierTo(new Point(basePt.X, basePt.Y + 4), new Point(basePt.X - 22, basePt.Y + 13), true, false);
                c.QuadraticBezierTo(new Point(basePt.X - 30, basePt.Y + 8), left[left.Count - 1], true, false);
                for (int i = left.Count - 1; i > 0; i--)
                    c.QuadraticBezierTo(left[i], new Point((left[i].X + left[i - 1].X) * 0.5, (left[i].Y + left[i - 1].Y) * 0.5), true, false);
                c.LineTo(left[0], true, false);
            }
            bg.Freeze();
            _kBody.Data = bg;
            bool lifted = _kPawL.IdleW < 0.7 || _kPawR.IdleW < 0.7;
            _kHindL.Visibility = lifted ? Visibility.Visible : Visibility.Collapsed;
            _kHindR.Visibility = lifted ? Visibility.Visible : Visibility.Collapsed;
            if (lifted)
            {
                _kHindL.Margin = new Thickness(basePt.X - 42 - 14.5, basePt.Y - 3 - 11.5, 0, 0);
                _kHindR.Margin = new Thickness(basePt.X + 32 - 15, basePt.Y - 1 - 11.5, 0, 0);
            }
            // 耳朵
            double lTw = Math.Sin(_kEarL * Math.PI) * 0.12, rTw = Math.Sin(_kEarR * Math.PI) * 0.12;
            _kEarLShape.RenderTransform = KEarTransform(-1, lTw, hcx, hcy);
            _kEarRShape.RenderTransform = KEarTransform(1, rTw, hcx, hcy);
            // v8.0 内耳: 在外耳变换前再以耳根为中心缩小, 落在耳朵内部
            _kEarInnerL.RenderTransform = KInnerEarTransform(-1, lTw, hcx, hcy);
            _kEarInnerR.RenderTransform = KInnerEarTransform(1, rTw, hcx, hcy);
            // 胡须
            double wShift = _kFaceTurn * 0.72;
            double leftLen = Math.Max(16, 30 - _kFaceTurn * 0.55), rightLen = Math.Max(16, 30 + _kFaceTurn * 0.55);
            var wg = new StreamGeometry();
            using (var c = wg.Open())
            {
                for (int i = 0; i < 3; i++)
                {
                    double wy = 36 + i * 8.0, slant = 3.0 + i * 1.5;
                    double ax = hcx + (-52 + wShift) * cc - wy * cs, ay = hcy + (-52 + wShift) * cs + wy * cc;
                    double bx = hcx + (-52 + wShift - leftLen) * cc - (wy + slant) * cs, by = hcy + (-52 + wShift - leftLen) * cs + (wy + slant) * cc;
                    c.BeginFigure(new Point(ax, ay), false, false); c.LineTo(new Point(bx, by), true, false);                    double ax2 = hcx + (52 + wShift) * cc - wy * cs, ay2 = hcy + (52 + wShift) * cs + wy * cc;
                    double bx2 = hcx + (52 + wShift + rightLen) * cc - (wy + slant) * cs, by2 = hcy + (52 + wShift + rightLen) * cs + (wy + slant) * cc;
                    c.BeginFigure(new Point(ax2, ay2), false, false); c.LineTo(new Point(bx2, by2), true, false);                }
            }
            wg.Freeze();
            _kWhisk.Data = wg;
            // v7.3 戴眼罩时收起胡须, 避免眼罩边缘露出白色碎线
            _kWhisk.Visibility = (_privacyProtect && _privacyActive) ? Visibility.Collapsed : Visibility.Visible;
            // 眼睛
            double blinkVal = _kBlinking ? 1 - Math.Abs(_kBlinkProg - 1) : 0;
            double closedness = sleeping ? 1
                : Math.Max(blinkVal, Math.Max(_kSquint * 0.85, _kIrrit * 0.4));
            KuroRenderEye(_kEyeLGrp, _kIrisL, _kPupL, _kIrisHolderL, _kSlitL, -1, hcx, hcy, wShift, closedness, blinkVal, sleeping);
            KuroRenderEye(_kEyeRGrp, _kIrisR, _kPupR, _kIrisHolderR, _kSlitR, 1, hcx, hcy, wShift, closedness, blinkVal, sleeping);
            // v7.2 呆猫眼罩跟随头部中心与倾斜(与眼睛同一套定位)
            var maskG = new TransformGroup();
            maskG.Children.Add(new RotateTransform(_kHeadTilt * 180 / Math.PI));
            maskG.Children.Add(new TranslateTransform(hcx, hcy));
            _maskKuro.RenderTransform = maskG;
            // 爪臂
            KuroRenderPaw(_kPawL, _kLegL, _kCurArmL, _kCurPawL, _kCurCreaseL, _kActArmL, _kActCreaseL, _kSmearL, breath);
            KuroRenderPaw(_kPawR, _kLegR, _kCurArmR, _kCurPawR, _kCurCreaseR, _kActArmR, _kActCreaseR, _kSmearR, breath);
            // 右爪支撑腿 (左爪扶鼠标时)
            if (_kPawR.IdleW > 0.05 && _kPawL.Mode == "mouse")
            {
                Point sh = KShoulder(_kPawR, breath);
                _kSupportR.Data = KPlumpArmGeo(sh.X - 4, sh.Y + 8, basePt.X + 28, basePt.Y - 2, 0);
                _kSupportR.Opacity = _kPawR.IdleW;
            }
            else _kSupportR.Opacity = 0;
            // 键泡
            double now = _now * 1000;
            foreach (KBub b in _kBubs)
            {
                double t = Math.Min(1, (now - b.Born) / b.Life);
                double scale = 1;
                if (t < 0.11) scale = 0.62 + Math.Sin(t / 0.11 * Math.PI * 0.65) * 0.44;
                else if (t > 0.76) scale = 1 - ((t - 0.76) / 0.24) * 0.1;
                double alpha = t < 0.72 ? 1 : Math.Max(0, 1 - (t - 0.72) / 0.28);
                var bt = new TransformGroup();
                bt.Children.Add(new ScaleTransform(scale, scale));
                bt.Children.Add(new RotateTransform(b.Rot * 180 / Math.PI));
                bt.Children.Add(new TranslateTransform(b.X, b.Y));
                b.Node.RenderTransform = bt;
                b.Node.Opacity = alpha;
            }
            foreach (Border bd in _kBadges) bd.Opacity = 0.95;
            // 偷吃时把呆猫原有手臂/腿/爪全部清零, 只显示 _snackLayer 那条手, 避免第三只手
            if (_snacking)
            {
                _kLegL.Opacity = 0; _kLegR.Opacity = 0; _kSupportR.Opacity = 0;
                _kCurArmL.Opacity = 0; _kCurArmR.Opacity = 0;
                _kCurPawL.Opacity = 0; _kCurPawR.Opacity = 0;
                _kCurCreaseL.Opacity = 0; _kCurCreaseR.Opacity = 0;
                _kActArmL.Opacity = 0; _kActArmR.Opacity = 0;
                _kActCreaseL.Opacity = 0; _kActCreaseR.Opacity = 0;
                foreach (var sm in _kSmearL) sm.Opacity = 0;
                foreach (var sm in _kSmearR) sm.Opacity = 0;
            }
        }

        private TransformGroup KEarTransform(int side, double twitch, double hcx, double hcy)
        {
            var g = new TransformGroup();
            // v6.0 捏脸: 先以耳根(0,20)为中心缩放耳朵
            g.Children.Add(new ScaleTransform(_faceEar, _faceEar, 0, 20));
            g.Children.Add(new RotateTransform(side * (0.08 + twitch) * 180 / Math.PI));
            g.Children.Add(new TranslateTransform(side * 38 + _kFaceTurn * 0.18, -34));
            g.Children.Add(new RotateTransform(_kHeadTilt * 180 / Math.PI));
            g.Children.Add(new TranslateTransform(hcx, hcy));
            return g;
        }

        // v8.0 呆猫内耳变换: 外耳变换前再以耳根为中心缩小, 让内耳落在耳朵内部
        private TransformGroup KInnerEarTransform(int side, double twitch, double hcx, double hcy)
        {
            var src = KEarTransform(side, twitch, hcx, hcy);
            var inner = new TransformGroup();
            inner.Children.Add(new ScaleTransform(0.55, 0.62, 0, 20));
            foreach (var t in src.Children) inner.Children.Add(t);
            return inner;
        }

        private void KuroRenderEye(Canvas grp, Ellipse iris, Ellipse pupil, Canvas holder, ShapePath slit, int idx, double hcx, double hcy, double wShift, double closedness, double blinkVal, bool sleeping)
        {
            double ex = wShift + idx * 33.0;
            // v7.3 戴眼罩时整个眼睛组收起, 避免眼罩边缘漏出眼影
            if (_privacyProtect && _privacyActive) { grp.Visibility = Visibility.Collapsed; return; }
            grp.Visibility = Visibility.Visible;
            // v6.0 捏脸: 眼睛整体乘 _faceEye;  v7.6 再乘眼神睁眼系数(瞪眼/陶醉眯眼, 呆猫缩得轻一些保持圆眼特征)
            // v10.9 大绿眼: 半径按官方 2D 猫比例放大(眼宽≈头宽一半, 横椭圆)
            double rx = (27.5 + _kHunch * 1.4) * _faceEye, ry = (23.0 - _kHunch * 0.8) * _faceEye;
            double exprF = _exprOpen >= 1 ? 1 + (_exprOpen - 1) * 0.55 : 0.52 + 0.48 * _exprOpen;
            double openRy = Math.Max(1.2, ry * (1 - closedness) * exprF * (1 - 0.3 * _kIrrit));
            double curious = (idx < 0 ? -0.1 : 0.1) * (0.25 + _kHunch * 0.75);
            var g = new TransformGroup();
            g.Children.Add(new RotateTransform(curious * 180 / Math.PI));
            g.Children.Add(new TranslateTransform(ex, 8));
            g.Children.Add(new RotateTransform(_kHeadTilt * 180 / Math.PI));
            g.Children.Add(new TranslateTransform(hcx, hcy));
            bool slitMode = !sleeping && _kSquint > 0.38 && blinkVal < 0.3;
            if (slitMode)
            {
                iris.Visibility = Visibility.Collapsed; pupil.Visibility = Visibility.Collapsed;
                slit.Visibility = Visibility.Visible;
                grp.RenderTransform = g;
                return;
            }
            slit.Visibility = Visibility.Collapsed;
            iris.Visibility = Visibility.Visible;
            grp.RenderTransform = g;
            iris.Width = rx * 2; iris.Height = openRy * 2;
            iris.Margin = new Thickness(-rx, -openRy, 0, 0);
            holder.Clip = new EllipseGeometry(new Point(0, 0), rx, openRy);
            if (openRy > 3.2)
            {
                pupil.Visibility = Visibility.Visible;
                // v7.0 瞳孔位置钳制: 保证整个瞳孔落在 clip 椭圆内, 绝不脱眶; v7.6 瞳孔可缩放/变圆
                double pwK = (10.0 + 6.4 * _pupRound) * _pupScale, phK = (26.0 - 9.4 * _pupRound) * _pupScale;
                pupil.Width = pwK; pupil.Height = phK;
                double maxX = Math.Max(0, rx - pwK / 2 - 0.3);
                double maxY = Math.Max(0, openRy - phK / 2 - 0.3);
                double lx = Math.Max(-maxX, Math.Min(maxX, _kLookX));
                double ly = Math.Max(-maxY, Math.Min(maxY, _kLookY));
                pupil.Margin = new Thickness(lx - pwK / 2, ly - phK / 2, 0, 0);
            }
            else pupil.Visibility = Visibility.Collapsed;
        }

        private void KuroRenderPaw(KPaw p, ShapePath leg, ShapePath curArm, Ellipse curPaw, ShapePath curCrease, ShapePath actArm, ShapePath actCrease, List<ShapePath> smears, double breath)
        {
            int sign = p.Side;
            // 静置坐姿腿线
            if (p.IdleW > 0.05 && !(sign > 0 && _kPawL.Mode == "mouse"))
            {
                Point top = KSpine(0.60, breath), mid = KSpine(0.84, breath), bot = KSpine(1.0, breath);
                double oT = top.X + sign * 34, oB = bot.X + sign * 36, iT = top.X + sign * 7, iB = bot.X + sign * 12;
                leg.Data = Geometry.Parse("M " + KPt(oT, top.Y) + " Q " + KPt(mid.X + sign * 38, mid.Y) + " " + KPt(oB, bot.Y - 1) + " M " + KPt(iT, top.Y + 8) + " L " + KPt(iB, bot.Y - 1));
                leg.Opacity = p.IdleW;
            }
            else leg.Opacity = 0;
            // 蜷缩胸爪
            if (p.CurlW > 0.05)
            {
                Point sh = KShoulder(p, breath), cp = KCurledPos(p, breath);
                double elX = sh.X + sign * 8, elY = cp.Y + 8;
                curArm.Data = Geometry.Parse("M " + KPt(sh.X, sh.Y) + " Q " + KPt(elX, elY) + " " + KPt(cp.X, cp.Y));
                curArm.Opacity = p.CurlW;
                curPaw.Margin = new Thickness(cp.X - 12.5, cp.Y - 11, 0, 0);
                curPaw.Opacity = p.CurlW;
                curCrease.Data = Geometry.Parse("M " + KPt(elX + sign * 8, elY - 16) + " Q " + KPt(elX + sign * 4, elY + 12) + " " + KPt(cp.X + sign * 2, cp.Y + 10) + " Q " + KPt(cp.X - sign * 11, cp.Y + 8) + " " + KPt(cp.X - sign * 12, cp.Y - 4));
                curCrease.Opacity = p.CurlW;
            }
            else { curArm.Opacity = 0; curPaw.Opacity = 0; curCrease.Opacity = 0; }
            // 伸出敲键/扶鼠标臂
            double aw = Math.Max(0, 1 - p.IdleW - p.CurlW);
            if (aw > 0.05)
            {
                Point sh = KShoulder(p, breath);
                double drop = p.Mode == "mouse" ? Math.Max(_kMsLP, Math.Max(_kMsRP, _kMsMP)) * 1.8 : 0;
                double px = p.Pos.X, py = p.Pos.Y + drop;
                actArm.Data = KPlumpArmGeo(sh.X, sh.Y, px, py, p.Squash);
                actArm.Opacity = Math.Min(1, aw * 1.2);
                double dx = px - sh.X, dy = py - sh.Y;
                double len = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                if (p.Mode != "mouse" && len > 28)
                {
                    double ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
                    var cg = new StreamGeometry();
                    using (var c = cg.Open())
                    {
                        for (int s2 = -1; s2 <= 1; s2 += 2)
                        {
                            c.BeginFigure(new Point(sh.X + ux * len * 0.18 + nx * s2 * 14.2 * 0.86, sh.Y + uy * len * 0.18 + ny * s2 * 14.2 * 0.86), false, false);
                            c.LineTo(new Point(sh.X + ux * len * 0.72 + nx * s2 * 9.4 * 1.02, sh.Y + uy * len * 0.72 + ny * s2 * 9.4 * 1.02), true, false);
                                    }
                    }
                    cg.Freeze();
                    actCrease.Data = cg;
                    actCrease.Opacity = Math.Min(1, aw * 1.2);
                }
                else actCrease.Opacity = 0;
                for (int i = 0; i < 3; i++)
                {
                    if (i < p.Smears.Count)
                    {
                        double[] sm = p.Smears[i];
                        smears[i].Data = KPlumpArmGeo(sm[0], sm[1], sm[2], sm[3], 0);
                        smears[i].Opacity = Math.Max(0, sm[4] * aw);
                    }
                    else smears[i].Opacity = 0;
                }
            }
            else
            {
                actArm.Opacity = 0; actCrease.Opacity = 0;
                foreach (ShapePath s3 in smears) s3.Opacity = 0;
            }
        }

        // v4.8 切线臂根: 手臂外缘与身体轮廓相切长出, 肩头不多出任何鼓包
        // v4.9 out up = 切点处体廓向上切向, 供臂外缘做顺接过渡弧
        private static Point TangentRoot(Point p, double side, out Point up)
        {
            Point s = side > 0 ? ShoulderL : ShoulderR;
            Point t = s; double nx = 0, ny = 1;
            for (int it = 0; it < 2; it++)
            {
                double dx = p.X - s.X, dy = p.Y - s.Y;
                double len = Math.Sqrt(dx * dx + dy * dy);
                if (len < 0.001) { dx = 0; dy = 1; len = 1; }
                nx = side * -dy / len; ny = side * dx / len;
                // v4.9 法线向肩侧偏置: 切点上移到肩头体侧, 手臂自肩部顺接而非肚侧
                nx += side * -0.9; ny += -0.5;
                double nl = Math.Sqrt(nx * nx + ny * ny);
                nx /= nl; ny /= nl;
                double h = Math.Sqrt(6400 * nx * nx + 5776 * ny * ny);
                t = new Point(206 + 6400 * nx / h, 258 + 5776 * ny / h);
                s = new Point(t.X - nx * 17, t.Y - ny * 17);
            }
            double mx = (t.X - 206) / 6400, my = (t.Y - 258) / 5776;
            double ml = Math.Sqrt(mx * mx + my * my);
            if (ml < 0.0001) { mx = side; my = 0; ml = 1; }
            mx /= ml; my /= ml;
            double ux = -my, uy = mx;
            if (uy > 0) { ux = -ux; uy = -uy; }
            up = new Point(ux, uy);
            return s;
        }

        // 单条流畅锥形手臂, 无接缝; v4.9 外缘自切点上方沿体廓埋入起笔,
        // 二次弧顺接体廓再过渡到臂直线, 交角处无硬折
        private static Geometry ArmGeo(Point s, Point p, double bend, Point up)
        {
            double dx = p.X - s.X, dy = p.Y - s.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001) { dx = 0; dy = 1; len = 1; }
            double ux = dx / len, uy = dy / len;
            double nx = -uy, ny = ux;
            const double ws = 17.0, wp = 12.5, wm = 15.0;
            double mx = (s.X + p.X) / 2 + nx * bend, my = (s.Y + p.Y) / 2 + ny * bend;
            double ax = s.X + nx * ws + up.X * 18 - nx * 6, ay = s.Y + ny * ws + up.Y * 18 - ny * 6;
            double cx = s.X + nx * ws + ux * 10, cy = s.Y + ny * ws + uy * 10;
            string d = string.Format(CultureInfo.InvariantCulture,
                "M {0:0.##},{1:0.##} Q {2:0.##},{3:0.##} {4:0.##},{5:0.##} L {6:0.##},{7:0.##} Q {8:0.##},{9:0.##} {10:0.##},{11:0.##} L {12:0.##},{13:0.##} Z",
                ax, ay,
                cx, cy,
                p.X + nx * wp, p.Y + ny * wp,
                p.X - nx * wp, p.Y - ny * wp,
                mx - nx * wm, my - ny * wm,
                s.X - nx * ws, s.Y - ny * ws,
                s.X + nx * (ws - 8), s.Y + ny * (ws - 8));
            return Geometry.Parse(d);
        }

        // v4.1 三趾bump: 掌前端顺手臂方向的三个圆趾(替代旧猫抓三角)
        private static Geometry ToeGeo(Point p, Point s)
        {
            double dx = p.X - s.X, dy = p.Y - s.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001) { dx = 0; dy = 1; len = 1; }
            double ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
            var sb = new System.Text.StringBuilder();
            for (int i = -1; i <= 1; i++)
            {
                double off = i * 8.6;
                double cx = p.X + ux * 10 + nx * off, cy = p.Y + uy * 10 + ny * off;
                double r = i == 0 ? 5.6 : 4.9;
                sb.Append(string.Format(CultureInfo.InvariantCulture, "M {0:0.##},{1:0.##} A {2:0.##},{2:0.##} 0 1 0 {3:0.##},{1:0.##} A {2:0.##},{2:0.##} 0 1 0 {0:0.##},{1:0.##} Z ", cx - r, cy, r, cx + r));
            }
            return Geometry.Parse(sb.ToString());
        }

        // v11.0 女仆皮肤的人手短指线: 顺着前臂方向落在圆掌前端
        private static Geometry FingerGeo(Point p, Point s)
        {
            double dx = p.X - s.X, dy = p.Y - s.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001) { dx = 0; dy = 1; len = 1; }
            double ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
            var sb = new System.Text.StringBuilder();
            foreach (double off in new[] { -5.2, 0, 5.2 })
            {
                double x1 = p.X + ux * 5.5 + nx * off;
                double y1 = p.Y + uy * 5.5 + ny * off;
                double x2 = p.X + ux * 10.5 + nx * (off + 0.8);
                double y2 = p.Y + uy * 10.5 + ny * (off + 0.8);
                sb.Append(string.Format(CultureInfo.InvariantCulture,
                    "M {0:0.##},{1:0.##} L {2:0.##},{3:0.##} ", x1, y1, x2, y2));
            }
            return Geometry.Parse(sb.ToString());
        }

        // v4.1 粉肉垫: 掌垫+三趾垫, 顺手臂方向排布(抬爪时可见)
        private static Geometry PadGeo(Point p, Point s)
        {
            double dx = p.X - s.X, dy = p.Y - s.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001) { dx = 0; dy = 1; len = 1; }
            double ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
            var sb = new System.Text.StringBuilder();
            double mcx = p.X - ux * 2, mcy = p.Y - uy * 2;
            sb.Append(string.Format(CultureInfo.InvariantCulture, "M {0:0.##},{1:0.##} A 6,5 0 1 0 {2:0.##},{1:0.##} A 6,5 0 1 0 {0:0.##},{1:0.##} Z ", mcx - 6, mcy, mcx + 6));
            for (int i = -1; i <= 1; i++)
            {
                double off = i * 6.4;
                double cx = p.X + ux * 7.5 + nx * off, cy = p.Y + uy * 7.5 + ny * off;
                sb.Append(string.Format(CultureInfo.InvariantCulture, "M {0:0.##},{1:0.##} A 2.7,2.7 0 1 0 {2:0.##},{1:0.##} A 2.7,2.7 0 1 0 {0:0.##},{1:0.##} Z ", cx - 2.7, cy, cx + 2.7));
            }
            return Geometry.Parse(sb.ToString());
        }

        // v4.1 袖口: 腕部一道衣袖收口横带(有衣服的皮肤才显示)
        private static Geometry CuffGeo(Point p, Point s)
        {
            double dx = p.X - s.X, dy = p.Y - s.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001) { dx = 0; dy = 1; len = 1; }
            double ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
            double wx = p.X - ux * 17, wy = p.Y - uy * 17;
            return Geometry.Parse(string.Format(CultureInfo.InvariantCulture,
                "M {0:0.##},{1:0.##} L {2:0.##},{3:0.##} L {4:0.##},{5:0.##} L {6:0.##},{7:0.##} Z",
                wx + nx * 13.5, wy + ny * 13.5,
                wx - nx * 13.5, wy - ny * 13.5,
                wx - nx * 13.5 - ux * 7, wy - ny * 13.5 - uy * 7,
                wx + nx * 13.5 - ux * 7, wy + ny * 13.5 - uy * 7));
        }

        private static bool InHead(Point p)
        {
            p = RootToCat(p);
            double dx = (p.X - 206) / 68.0;
            double dy = (p.Y - 150) / 62.0;
            return dx * dx + dy * dy <= 1.0;
        }

        private void OnRootLeftDown(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(_root);
            // v10.0 贴边探头交互: 露头时点一下 -> 滑出全身; 全身时点猫头 -> 缩回探出头
            if (_peekPhase == PeekPhase.Peek)
            {
                StartPeekAnim(false);
                ShowBubble("喵~ 我出来啦", 1.4);
                e.Handled = true;
                return;
            }
            if (_peekPhase == PeekPhase.Full && InHead(pos))
            {
                _peekBaseL = Left; _peekBaseT = Top;
                StartPeekAnim(true);
                e.Handled = true;
                return;
            }
            if (_peekPhase == PeekPhase.ToPeek || _peekPhase == PeekPhase.ToFull)
            {
                e.Handled = true;
                return;
            }
            POINT cp;
            GetCursorPos(out cp);
            _dragOffset = new Point(cp.X - Left, cp.Y - Top);
            _dragged = false;
            _dragLogged = false;
            _lastDownPos = pos;
            _clickStreak = (_now - _lastReleaseAt < 0.35) ? _clickStreak + 1 : 1;
            _grabMode = InHead(pos) ? 1 : 3; // 按在头上先当摸头候选, 移出头部才转为拖动
            _lastPetPos = pos;
            _root.CaptureMouse();
            if (_catState == 1 || !InHead(pos)) EyeShock(0.5);   // v7.6 被戳醒/被按住: 瞳孔一震
            _keyPupilPulse = Math.Min(1, _keyPupilPulse + 0.8);  // v8.0 点击瞬间瞳孔圆化
            Log("左按下 pos=(" + pos.X.ToString("0") + "," + pos.Y.ToString("0") + ") mode=" + _grabMode + " captured=" + _root.IsMouseCaptured);
            e.Handled = true;
        }

        // v7.6 眼神: 惊吓瞪眼(瞳孔缩成小圆点, 眼睛放大), 及双击连震
        private void EyeShock(double dur)
        {
            if (!_eyeExpr || (_privacyProtect && _privacyActive)) return;
            _shockAt = _now;
            _shockEndAt = _now + dur;
        }

        // v8.0 各情绪对应的瞳孔目标(缩放/圆化/睁眼程度)
        private void EmotionPupil(int emo, out double pup, out double rnd, out double open)
        {
            switch (emo)
            {
                case 0: pup = 1.10; rnd = 0.80; open = 0.98; break; // 愉悦: 圆瞳
                case 1: pup = 0.70; rnd = 0.00; open = 0.72; break; // 愤怒: 细竖瞳+眼压
                case 2: pup = 0.85; rnd = 0.10; open = 0.80; break; // 悲伤: 细垂
                case 3: pup = 1.05; rnd = 0.70; open = 1.12; break; // 恐惧: 瞪大
                case 4: pup = 1.15; rnd = 0.90; open = 1.15; break; // 惊讶: 圆瞪
                default: pup = 1.00; rnd = 0.00; open = 1.00; break; // 平静: 常态竖瞳
            }
        }

        private void OnRootMouseMove(object sender, MouseEventArgs e)
        {
            if (_grabMode == 0 || _grabMode == 3) return;
            Point pos = e.GetPosition(_root);
            if (_grabMode == 1) _grabMode = InHead(pos) ? 2 : 3;
            if (_grabMode == 2)
            {
                if (!InHead(pos)) _grabMode = 3;
                else
                {
                    double d = (pos - _lastPetPos).Length;
                    _lastPetPos = pos;
                    if (d > 0.5)
                    {
                        _petHeat = Math.Min(1, _petHeat + d * 0.006);
                        _irrit = Math.Max(0, _irrit - d * 0.003);
                        _tailWag = Math.Min(1, _tailWag + d * 0.01);
                        if (d > 2 && _now - _lastHeartAt > 0.18) { SpawnHeart(); _lastHeartAt = _now; }
                        ShowBubble("呼噜呼噜~", 0.8);
                    }
                }
            }
        }

        private static readonly string[] LuoCatActions = { "scratch", "stand", "hop", "toy", "peek", "wiggle" };
        private static readonly string[] LuoHumanActions = { "scratch", "stand", "hop", "stretch", "yawn", "peek", "dance" };

        private bool IsLuoActionForCurrentForm(string act)
        {
            return Array.IndexOf(_luoHuman ? LuoHumanActions : LuoCatActions, act) >= 0;
        }

        private string LuoHopPoseKey(double ht)
        {
            if (_luoHuman)
            {
                if (ht < 0.20) return "stand";
                if (ht < 0.44) return "crouch";
                if (ht < 1.04) return "air";
                if (ht < 1.26) return "crouch";
                if (ht < 1.64) return "stand";
                return "";
            }
            if (ht < 0.30) return "crouch";
            if (ht < 0.90) return "air";
            if (ht < 1.30) return "crouch";
            return "";
        }

        private string LuoStandPoseKey(double ht)
        {
            if (_luoHuman)
            {
                if (ht < 0.24) return "crouch";
                if (ht < 1.86) return "stand2";
                if (ht < 2.10) return "crouch";
                return "";
            }
            if (ht < 0.28) return "crouch";
            if (ht < 1.80) return "stand2";
            if (ht < 2.05) return "crouch";
            return "";
        }

        private double LuoActionDuration(string act)
        {
            int cpFrames = LuoClipFrameCount(act);
            if (cpFrames > 0) return cpFrames / 24.0;
            switch (act)
            {
                case "scratch": return 2.7;
                case "stand": return _luoHuman ? 2.4 : 2.3;
                case "hop": return _luoHuman ? 1.88 : 1.72;
                case "toy": return 3.4;
                case "stretch": return 3.1;
                case "yawn": return 3.1;
                case "peek": return 2.4;
                case "wiggle": return 2.2;
                case "dance": return 2.4;
                default: return 2.4;
            }
        }

        private void StartLuoAction(string act, bool fromUser)
        {
            if (!IsLuoActionForCurrentForm(act)) return;
            _luoAction = act;
            _luoLastAction = act;
            _luoActionStart = _now;
            _luoActionDur = LuoActionDuration(act);
            _luoActionSide = _v3QiyuCursorX >= 0 ? 1 : -1;
            _luoNextAction = _now + _luoActionDur + 3.8 + _rnd.NextDouble() * 5.0;
            if (fromUser) Log("罗小黑互动动作: " + act + " (" + (_luoHuman ? "human" : "cat") + ")");
        }

        private void StartRandomLuoAction()
        {
            string[] pool = _luoHuman ? LuoHumanActions : LuoCatActions;
            int idx = _rnd.Next(pool.Length);
            if (pool.Length > 1 && String.Equals(pool[idx], _luoLastAction, StringComparison.Ordinal))
                idx = (idx + 1 + _rnd.Next(pool.Length - 1)) % pool.Length;
            StartLuoAction(pool[idx], false);
        }

        private void TriggerLuoAction(string act)
        {
            if (_skin != "luo") return;
            if (act == "special") act = _luoHuman ? "stretch" : "toy";
            else if (act == "play") act = _luoHuman ? "dance" : "wiggle";
            if (!IsLuoActionForCurrentForm(act)) return;
            // 睡眠/打字/握鼠时点菜单动作：先取消动作，让 UpdateQiyuFrame 平滑切回当前状态，不硬打断键盘和鼠标。
            StartLuoAction(act, true);
        }

        private void ToggleLuoForm()
        {
            if (_skin != "luo") return;
            _luoHuman = !_luoHuman;
            SaveSettings();
            _v3BuiltSkin = "";
            _v3HeadSources.Clear();
            ApplySkin("luo", false);
            SyncMenuChecks();
            ShowBubble(_luoHuman ? "罗小黑 · 人形态！" : "罗小黑 · 猫形态！", 1.8);
            Log("罗小黑切换形态 -> " + (_luoHuman ? "human" : "cat"));
        }

        private void FinishGrab(int clickCount)
        {
            if (_grabMode == 0) return;
            int mode = _grabMode;
            _grabMode = 0;
            try { _root.ReleaseMouseCapture(); } catch { }
            _dragLogged = false;
            if (mode == 3)
            {
                // 收尾对齐一次光标(覆盖一帧内完成的极速拖动)
                POINT gp;
                if (GetCursorPos(out gp))
                {
                    double nx = gp.X - _dragOffset.X;
                    double ny = gp.Y - _dragOffset.Y;
                    nx = Math.Max(SystemParameters.VirtualScreenLeft - 420 * _scale + 80, Math.Min(nx, SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 80));
                    ny = Math.Max(SystemParameters.VirtualScreenTop, Math.Min(ny, SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 60));
                    if (Math.Abs(nx - Left) > 0.5 || Math.Abs(ny - Top) > 0.5) { Left = nx; Top = ny; _dragged = true; }
                }
            }
            Log("grab结束 mode=" + mode + " dragged=" + _dragged + " pos=(" + Left.ToString("0") + "," + Top.ToString("0") + ")");
            if (mode == 3 && _dragged)
            {
                // v10.0 全屏露全身时被拖走: 原位跟着更新, 之后缩回/恢复都按新位置
                if (_peekPhase == PeekPhase.Full) { _peekBaseL = Left; _peekBaseT = Top; }
                // v10.1 手动拖到屏幕边缘松手: 自动缩进去只露猫头
                if (_peekPhase == PeekPhase.Normal || _peekPhase == PeekPhase.Full)
                {
                    if (!TryManualEdgePeek()) _peekManual = false;   // 拖离边缘, 手动贴边这一轮结束
                }
                SaveSettings();   // 探头时 SaveSettings 会存"贴边全身"的位置, 重启后不会停在屏幕外
            }
            if (clickCount == 2 && !_dragged)
            {
                if (_skin == "luo")
                {
                    ToggleLuoForm();
                    return;
                }
                if (InForehead(_lastDownPos))
                {
                    AutoPet();
                    ShowBubble("呼噜噜…额头摸摸最舒服喵", 2.0);
                }
                else
                {
                    ShowBubble("喵~", 1.1);
                    _tailWag = 1;
                }
                return;
            }
            if (mode == 2)
            {
                _petCount++;
                if (_petHeat > 0.2) ShowBubble(_rnd.Next(2) == 0 ? "喵呜~ 还要摸摸嘛" : "呼噜噜…最喜欢你了喵", 2.2);
                else ShowBubble("喵~", 1.2);
            }
            else if (mode == 1)
            {
                _petCount++;
                SpawnHeart();
                ShowBubble("喵?", 1.0);
                _tailWag = 1;
            }
        }

        private void OnRootLeftUp(object sender, MouseButtonEventArgs e)
        {
            _lastReleaseAt = _now;
            FinishGrab(_clickStreak);
            e.Handled = true;
        }

        private void OnRootRightUp(object sender, MouseButtonEventArgs e)
        {
            ShowMenuNow();
            e.Handled = true;
        }

        private void ShowMenuNow()
        {
            // v2 修复: 窗口 ShowActivated=false 从不激活, WPF 自动 ContextMenu 弹不出来
            // 这里手动激活窗口再打开菜单, 关闭后把焦点还给原窗口
            _prevForeground = GetForegroundWindow();
            try { Activate(); } catch { }
            _menuSticky = false;
            _menuAnchor = ComputeMenuAnchor();
            _menu.Placement = System.Windows.Controls.Primitives.PlacementMode.AbsolutePoint;
            _menu.PlacementTarget = _root;
            _menu.HorizontalOffset = _menuAnchor.X;
            _menu.VerticalOffset = _menuAnchor.Y;
            _menu.IsOpen = true;
            Log("右键菜单打开");
        }

        private void AutoPet()
        {
            _handPetUntil = _now + 2.2;
            _petCount++;
            Log("手摸头触发");
        }

        private void SpawnHeart()
        {
            if (_hearts.Count > 14)
            {
                _heartLayer.Children.Remove(_hearts[0].Node);
                _hearts.RemoveAt(0);
            }
            var node = new ShapePath
            {
                Data = Geometry.Parse("M 0,4 C -1.5,0.5 -6,-0.5 -6,3 C -6,6.5 -2,9 0,11.5 C 2,9 6,6.5 6,3 C 6,-0.5 1.5,0.5 0,4 Z"),
                Fill = new SolidColorBrush(Color.FromRgb(240, 98, 146)),
                Opacity = 0.95
            };
            var h = new Heart
            {
                Node = node,
                X = 166 + _rnd.NextDouble() * 81,
                Y = 110 + _rnd.NextDouble() * 20,
                VY = -(28 + _rnd.NextDouble() * 30),
                Phase = _rnd.NextDouble() * 6.28,
                Sway = 5 + _rnd.NextDouble() * 8,
                Age = 0
            };
            node.RenderTransform = new TranslateTransform(h.X, h.Y);
            _heartLayer.Children.Add(node);
            _hearts.Add(h);
        }

        // ---------- v7.2 WASAPI 播放状态检测(COM 互操作) ----------
        internal enum AudioSessionState { Inactive = 0, Active = 1, Expired = 2 }

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig] int EnumAudioEndpoints(int dataFlow, int stateMask, out IntPtr devices);
            [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice device);
            [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);
            [PreserveSig] int RegisterEndpointNotificationCallback(IntPtr client);
            [PreserveSig] int UnregisterEndpointNotificationCallback(IntPtr client);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, int clsCtx, IntPtr activationParams,
                [MarshalAs(UnmanagedType.IUnknown)] out object iface);
            [PreserveSig] int OpenPropertyStore(int access, out IntPtr props);
            [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
            [PreserveSig] int GetState(out int state);
        }

        [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionManager2
        {
            [PreserveSig] int GetAudioSessionControl(IntPtr ctx, int flags, out IntPtr ctrl);
            [PreserveSig] int GetSimpleAudioVolume(IntPtr ctx, int flags, out IntPtr vol);
            [PreserveSig] int GetSessionEnumerator(out IAudioSessionEnumerator en);
            [PreserveSig] int RegisterDuckNotification([MarshalAs(UnmanagedType.LPWStr)] string id, IntPtr n);
            [PreserveSig] int UnregisterDuckNotification(IntPtr n);
            [PreserveSig] int RegisterSessionNotification(IntPtr n);
            [PreserveSig] int UnregisterSessionNotification(IntPtr n);
        }

        [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionEnumerator
        {
            [PreserveSig] int GetCount(out int count);
            [PreserveSig] int GetSession(int index, out IAudioSessionControl session);
        }

        [ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionControl
        {
            [PreserveSig] int GetState(out AudioSessionState state);
            [PreserveSig] int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string name);
            [PreserveSig] int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name, IntPtr ctx);
            [PreserveSig] int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string path);
            [PreserveSig] int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string path, IntPtr ctx);
            [PreserveSig] int GetGroupingParam(out Guid g);
            [PreserveSig] int SetGroupingParam(ref Guid g, IntPtr ctx);
            [PreserveSig] int RegisterAudioSessionNotification(IntPtr n);
            [PreserveSig] int UnregisterAudioSessionNotification(IntPtr n);
        }

        [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionControl2
        {
            // 前 9 个为 IAudioSessionControl 方法
            [PreserveSig] int GetState(out AudioSessionState state);
            [PreserveSig] int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string name);
            [PreserveSig] int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name, IntPtr ctx);
            [PreserveSig] int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string path);
            [PreserveSig] int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string path, IntPtr ctx);
            [PreserveSig] int GetGroupingParam(out Guid g);
            [PreserveSig] int SetGroupingParam(ref Guid g, IntPtr ctx);
            [PreserveSig] int RegisterAudioSessionNotification(IntPtr n);
            [PreserveSig] int UnregisterAudioSessionNotification(IntPtr n);
            // IAudioSessionControl2 新增 5 个
            [PreserveSig] int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);
            [PreserveSig] int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);
            [PreserveSig] int GetProcessId(out uint pid);
            [PreserveSig] int IsSystemSoundsSession();
            [PreserveSig] int SetDuckingPreference(bool optOut);
        }

        // 仅当音乐播放器进程正在出声(Active 音频会话)才返回 true; 暂停/停止/仅开着进程都不触发
        // v7.4 修复: 旧的 IAudioSessionControl2 IID 写错(BFB7FF8E-72EC-...), QueryInterface 恒为 E_NOINTERFACE,
        //          所有会话都被 continue 跳过 -> 音乐永远检测不到. 正确 IID: BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D
        private bool IsMusicActuallyPlaying(out string playingProc)
        {
            playingProc = null;
            IMMDeviceEnumerator en = null;
            IMMDevice device = null;
            object mgrObj = null;
            IAudioSessionEnumerator sessions = null;
            try
            {
                en = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
                if (en.GetDefaultAudioEndpoint(0, 0, out device) != 0 || device == null) return false;
                Guid iid = typeof(IAudioSessionManager2).GUID;
                if (device.Activate(ref iid, 0x17, IntPtr.Zero, out mgrObj) != 0 || mgrObj == null) return false;
                var mgr = mgrObj as IAudioSessionManager2;
                if (mgr == null) return false;
                if (mgr.GetSessionEnumerator(out sessions) != 0 || sessions == null) return false;
                int count;
                sessions.GetCount(out count);
                for (int i = 0; i < count; i++)
                {
                    IAudioSessionControl ctrl = null;
                    try
                    {
                        if (sessions.GetSession(i, out ctrl) != 0 || ctrl == null) continue;
                        var ctrl2 = ctrl as IAudioSessionControl2;
                        if (ctrl2 == null) continue;
                        AudioSessionState state; uint pid;
                        ctrl2.GetState(out state);
                        ctrl2.GetProcessId(out pid);
                        if (state != AudioSessionState.Active || pid == 0) continue;
                        string pname = ProcNameOfPid(pid);
                        if (pname.Length == 0) continue;
                        // 视频播放器出声不算听歌
                        if (IsMusicProcess(pname) && !IsVideoProcess(pname))
                        {
                            playingProc = pname;
                            return true;
                        }
                    }
                    finally
                    {
                        if (ctrl != null) Marshal.ReleaseComObject(ctrl);
                    }
                }
                return false;
            }
            finally
            {
                if (sessions != null) Marshal.ReleaseComObject(sessions);
                if (mgrObj != null) Marshal.ReleaseComObject(mgrObj);
                if (device != null) Marshal.ReleaseComObject(device);
                if (en != null) Marshal.ReleaseComObject(en);
            }
        }

        // ---------- v7.4 进程分类 / 全屏判定 ----------
        private static string ProcNameOfPid(uint pid)
        {
            if (pid == 0) return "";
            try { return Process.GetProcessById((int)pid).ProcessName.ToLowerInvariant(); }
            catch { return ""; }
        }
        private static bool InAnyList(string p, string[] list)
        {
            if (p.Length == 0) return false;
            for (int i = 0; i < list.Length; i++) if (p == list[i]) return true;
            return false;
        }
        private static bool HasAnyKey(string p, string[] keys)
        {
            if (p.Length == 0) return false;
            for (int i = 0; i < keys.Length; i++)
                if (p.IndexOf(keys[i], StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
        private static bool IsMusicProcess(string p) { return InAnyList(p, MusicProcs) || HasAnyKey(p, MusicKeys); }
        private static bool IsVideoProcess(string p) { return InAnyList(p, VideoProcs); }
        private static bool IsBrowserProcess(string p) { return InAnyList(p, BrowserProcs); }
        private static FsKind ClassifyApp(string p)
        {
            if (p.Length == 0) return FsKind.Other;
            if (IsVideoProcess(p)) return FsKind.Video;
            if (IsMusicProcess(p)) return FsKind.Music;
            if (IsBrowserProcess(p)) return FsKind.Browser;
            if (InAnyList(p, KeepProcs)) return FsKind.Keep;
            return FsKind.Game;   // 名单外的全屏程序, 绝大多数是游戏
        }
        // 真正的全屏: 窗口矩形覆盖它所在显示器的完整区域(连任务栏区域一起盖住)
        // 用 GetWindowRect + GetMonitorInfo 同一套物理坐标比较, 不再拿 SystemParameters(逻辑像素)混算
        private static bool IsFullscreenWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;
            if (!IsWindowVisible(hwnd) || IsIconic(hwnd)) return false;
            var cn = new StringBuilder(64);
            GetClassName(hwnd, cn, 64);
            string cls = cn.ToString();
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd") return false;
            RECT rc;
            if (!GetWindowRect(hwnd, out rc)) return false;
            IntPtr mon = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
            if (mon == IntPtr.Zero) return false;
            var mi = new MONITORINFO();
            mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));
            if (!GetMonitorInfo(mon, ref mi)) return false;
            const int tol = 2;
            return rc.Left <= mi.rcMonitor.Left + tol && rc.Top <= mi.rcMonitor.Top + tol
                && rc.Right >= mi.rcMonitor.Right - tol && rc.Bottom >= mi.rcMonitor.Bottom - tol;
        }

        // ---------- v7.4 密码框检测 ----------
        // 只看当前"正在输入"的那个控件: 焦点控件及其父链是否带 ES_PASSWORD
        private bool PwdByFocus(IntPtr fg, out bool conclusive)
        {
            conclusive = false;
            uint fgPid;
            uint tid = GetWindowThreadProcessId(fg, out fgPid);
            var gti = new GUITHREADINFO();
            gti.cbSize = Marshal.SizeOf(typeof(GUITHREADINFO));
            if (!GetGUIThreadInfo(tid, ref gti)) return false;
            IntPtr h = gti.hwndFocus;
            if (h == IntPtr.Zero) h = gti.hwndActive;
            if (h == IntPtr.Zero) return false;
            uint hPid;
            GetWindowThreadProcessId(h, out hPid);
            if (hPid != fgPid) return false;
            for (int i = 0; i < 6 && h != IntPtr.Zero; i++)
            {
                long style = GetWindowLongPtr(h, GWL_STYLE).ToInt64();
                if ((style & ES_PASSWORD) != 0) { conclusive = true; return true; }
                if (h == fg) break;
                IntPtr p = GetParent(h);
                if (p == IntPtr.Zero) break;
                h = p;
            }
            return false;
        }
        // 浏览器/Electron/Qt 等自绘密码框没有 ES_PASSWORD, 用 UI Automation 兜底(后台线程, 不卡界面)
        private void StartUiaWorker()
        {
            if (_uiaThread != null) return;
            _uiaThread = new Thread(UiaWorkerLoop);
            _uiaThread.IsBackground = true;
            try { _uiaThread.SetApartmentState(ApartmentState.MTA); } catch { }
            try { _uiaThread.Start(); } catch { _uiaThread = null; }
        }
        private void UiaWorkerLoop()
        {
            while (true)
            {
                try
                {
                    if (Interlocked.CompareExchange(ref _uiaReq, 0, 1) == 1)
                    {
                        int pid = _uiaPidWant;
                        int r = UiaCheckPassword(pid);
                        _uiaResult = r;
                        _uiaPid = pid;
                        _uiaStamp = Environment.TickCount;
                    }
                }
                catch { }
                Thread.Sleep(60);
            }
        }
        private static int UiaCheckPassword(int pid)
        {
            try
            {
                var fe = System.Windows.Automation.AutomationElement.FocusedElement;
                if (fe == null) return -1;
                if (pid > 0 && fe.Current.ProcessId != pid) return -1;
                var cur = fe;
                for (int i = 0; i < 4 && cur != null; i++)
                {
                    if (cur.Current.IsPassword) return 1;
                    cur = System.Windows.Automation.TreeWalker.RawViewWalker.GetParent(cur);
                }
                return 0;
            }
            catch { return -1; }
        }

        // ---------- 环境检测(全屏 / 密码 / 音乐) ----------
        private int _envTick;
        // 定时器独立于渲染循环: 窗口被全屏隐藏后, tick 仍能恢复显示
        private void InitEnvTimer()
        {
            _envTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _envTimer.Tick += delegate { CheckEnvironment(); };
            _envTimer.Start();
            StartUiaWorker();
        }
        private void CheckEnvironment()
        {
            _envTick++;
            IntPtr fg = GetForegroundWindow();
            uint fgPid = 0;
            string fproc = "";
            // 点到猫自己(主窗口/右键菜单/设置窗)时前台会变成自身进程, 不能把这当成"退出全屏",
            // 否则一点猫头就被判为恢复显示. 此时沿用上一次非自身前台的判定.
            bool selfFg = false;
            if (fg != IntPtr.Zero)
            {
                GetWindowThreadProcessId(fg, out fgPid);
                selfFg = fg == _selfHwnd || fgPid == (uint)Process.GetCurrentProcess().Id;
                if (selfFg) fproc = _fsProc;
                else { fproc = ProcNameOfPid(fgPid); _fsProc = fproc; _fsFg = fg; }
            }
            // —— 全屏: 前台窗口真正铺满它所在显示器 ——
            if (!selfFg) _isFullscreen = IsFullscreenWindow(fg);
            else if (_fsFg == IntPtr.Zero || !IsWindowVisible(_fsFg) || !IsFullscreenWindow(_fsFg))
                _isFullscreen = false;   // 焦点在猫身上, 但那个全屏程序已经退了/最小化了

            // —— 音乐: 播放器进程有 Active 音频会话(暂停/停止不触发), 连续 2 拍消失才收动作 ——
            string musicProc = null;
            if (_musicGroove)
            {
                bool playing = false;
                try { playing = IsMusicActuallyPlaying(out musicProc); }
                catch { playing = false; }
                if (playing) { _bgMissTicks = 0; _musicActive = true; }
                else
                {
                    musicProc = null;
                    _bgMissTicks++;
                    if (_bgMissTicks >= 2) _musicActive = false;
                }
            }
            else { _musicActive = false; _bgMissTicks = 0; }
            if (_musicActive != _musicLogged)
            {
                _musicLogged = _musicActive;
                Log("音乐律动 " + (_musicActive ? ("开始 " + (musicProc == null ? "" : musicProc)) : "停止"));
            }
            // —— 密码框: 焦点控件 ES_PASSWORD + UIA 兜底, 连续 3 拍没有才摘眼罩 ——
            bool pwd = false;
            if (_privacyProtect && fg != IntPtr.Zero)
            {
                bool conclusive = false;
                pwd = PwdByFocus(fg, out conclusive);
                if (!conclusive)
                {
                    int now = Environment.TickCount;
                    if (_uiaPid == (int)fgPid && _uiaResult == 1 && Math.Abs(now - _uiaStamp) < 1400) pwd = true;
                    if (Math.Abs(now - _uiaReqAt) >= 900)
                    {
                        _uiaPidWant = (int)fgPid;
                        _uiaReqAt = now;
                        Interlocked.Exchange(ref _uiaReq, 1);
                    }
                }
            }
            if (pwd) { _pwdHold = true; _pwdMissTicks = 0; }
            else
            {
                _pwdMissTicks++;
                if (_pwdMissTicks >= 3) _pwdHold = false;
            }
            _privacyActive = _privacyProtect && _pwdHold;
            if (_privacyActive != _pwdLogged)
            {
                _pwdLogged = _privacyActive;
                Log(_privacyActive ? "密码框 检测到焦点密码框, 戴眼罩" : "密码框 离开, 摘眼罩");
            }
            // —— 隐藏决策: 只有视频/游戏(以及可选的浏览器)全屏才躲; 音乐播放器/办公/聊天等全屏都留在桌面上 ——
            bool wantHide = false;
            if (_autoHideFs && _isFullscreen) wantHide = ShouldHideFor(fproc);
            if (wantHide != _hideLogged)
            {
                _hideLogged = wantHide;
                Log((wantHide ? "全屏贴边探头 " : "退出全屏, 准备恢复 ") + (fproc.Length > 0 ? fproc : "?"));
            }
            try { ApplyPeekWant(wantHide && _shotPath == null); }
            catch { }
        }

        // ---------- v10.0 全屏/手动贴边探头: 位置计算 + 缓动动画 ----------
        // 当前窗口所在显示器的矩形(逻辑像素, 和 Window.Left/Top 同一坐标系)
        // work=true 取工作区(扣掉任务栏), 手动拖边折叠时用, 免得猫头压在任务栏上
        private Rect MonitorRectDip(bool work)
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            double kx = dpi.DpiScaleX > 0 ? dpi.DpiScaleX : 1;
            double ky = dpi.DpiScaleY > 0 ? dpi.DpiScaleY : 1;
            WF.Screen scr = null;
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd != IntPtr.Zero) scr = WF.Screen.FromHandle(hwnd);
            }
            catch { }
            if (scr == null) scr = WF.Screen.PrimaryScreen;
            var b = work ? scr.WorkingArea : scr.Bounds;
            return new Rect(b.Left / kx, b.Top / ky, b.Width / kx, b.Height / ky);
        }
        private Rect MonitorBoundsDip() { return MonitorRectDip(false); }
        private Rect MonitorWorkDip() { return MonitorRectDip(true); }

        // 算出"只露猫头"的位置: 优先已经贴住的边(手动拖边/全屏), 都不沾边才按距离选
        // 上边贴上去只能露身体, 所以只用左/右/下三条边
        private void ComputePeekTarget(out double outL, out double outT)
        {
            double w = ActualWidth > 20 ? ActualWidth : 420 * _scale;
            double h = ActualHeight > 20 ? ActualHeight : 400 * _scale;
            Rect m = _peekManual ? MonitorWorkDip() : MonitorBoundsDip();
            if (!_peekManual)
            {
                double gapL = Left - m.Left, gapR = m.Right - (Left + w), gapB = m.Bottom - (Top + h);
                const double snap = 34;
                if (gapL <= snap || gapR <= snap || gapB <= snap)
                {
                    // 已经挨着某条边(窗口被拖到边上, 或本来就摆在那里): 取挨得最深的那条
                    _peekEdge = 2;
                    double best = double.MaxValue;
                    if (gapL <= snap && gapL < best) { best = gapL; _peekEdge = 0; }
                    if (gapR <= snap && gapR < best) { best = gapR; _peekEdge = 1; }
                    if (gapB <= snap && gapB < best) { best = gapB; _peekEdge = 2; }
                }
                else
                {
                    double cx = Left + w * 0.5, cy = Top + h * 0.5;
                    double dL = Math.Abs(cx - m.Left), dR = Math.Abs(m.Right - cx), dB = Math.Abs(m.Bottom - cy);
                    double dT = Math.Abs(cy - m.Top);
                    _peekEdge = 2;
                    if (dT <= Math.Min(Math.Min(dL, dR), dB))
                    {
                        // 贴顶只能露出身体, 没法探头: 改贴最近的一条竖边
                        _peekEdge = dL <= dR ? 0 : 1;
                    }
                    else if (dL <= dR && dL <= dB) _peekEdge = 0;
                    else if (dR <= dB) _peekEdge = 1;
                }
            }
            // 只露一个头"偷偷看": 柒嘿耳朵在 root y 63, 眼睛 130~170, 嘴巴 181, 下巴 210
            // 下边只露到鼻子上沿(180), 嘴和身体都藏在屏幕外; 左右用 head 区域裁切, 身体整体裁掉
            double headH = 180 * _scale;   // 下边: 可见高度(耳朵到眼睛/鼻子上沿)
            double l = Left, t = Top;
            if (_peekEdge == 2)
            {
                t = m.Bottom - headH;
                l = Math.Max(m.Left + 2, Math.Min(Left, m.Right - w - 2));
            }
            else if (_peekEdge == 1)
            {
                // 右边: 脑袋逆时针横过来, 屏内留耳朵+眼睛; 鼻子那半在屏幕外
                l = m.Right - 190 * _scale;
                t = Math.Max(m.Top + 2, Math.Min(Top, m.Bottom - h - 2));
            }
            else
            {
                // 左边: 顺时针横过来, 同理留耳朵+眼睛
                l = m.Left - 246 * _scale;
                t = Math.Max(m.Top + 2, Math.Min(Top, m.Bottom - h - 2));
            }
            outL = l; outT = t;
        }

        // 缓动: 轻微回弹的 ease-out-back, 探头/缩回都带一点"弹"的活气
        private static double EaseOutBackSoft(double p)
        {
            const double s = 1.10;
            double u = p - 1;
            return 1 + (s + 1) * u * u * u + s * u * u;
        }

        // v10.1 手动贴边: 拖动松手时如果猫正贴着屏幕左/右/下边, 自动缩进去只露猫头
        // 展开时停在"全身刚好贴住这条边"的位置, 点一下就从这里滑出来
        private bool TryManualEdgePeek()
        {
            if (_peekPhase != PeekPhase.Normal && _peekPhase != PeekPhase.Full) return false;
            double w = ActualWidth > 20 ? ActualWidth : 420 * _scale;
            double h = ActualHeight > 20 ? ActualHeight : 400 * _scale;
            Rect m = MonitorWorkDip();   // 手动贴边按工作区算, 猫头不会压住任务栏
            double gapL = Left - m.Left;
            double gapR = m.Right - (Left + w);
            double gapB = m.Bottom - (Top + h);
            const double snap = 34;      // 离边缘 34 逻辑像素以内就算贴边
            double best = snap;
            int edge = -1;
            if (gapL <= best) { best = gapL; edge = 0; }
            if (gapR <= best) { best = gapR; edge = 1; }
            if (gapB <= best) { best = gapB; edge = 2; }
            if (edge < 0) return false;   // 没贴边/只贴了顶边(顶边露不出头), 不触发
            double bl = Left, bt = Top;
            if (edge == 0) bl = m.Left;
            else if (edge == 1) bl = m.Right - w;
            else bt = m.Bottom - h;
            _peekBaseL = Math.Max(m.Left, Math.Min(bl, m.Right - w));
            _peekBaseT = Math.Max(m.Top, Math.Min(bt, m.Bottom - h));
            _peekEdge = edge;
            _peekManual = true;
            StartPeekAnim(true);
            Log("手动贴边探头 edge=" + edge);
            return true;
        }

        // toPeek=true: 滑到边上只露头; false: 滑回原位露全身
        private void StartPeekAnim(bool toPeek)
        {
            double w = ActualWidth > 20 ? ActualWidth : 420 * _scale;
            double h = ActualHeight > 20 ? ActualHeight : 400 * _scale;
            _peekFromL = Left; _peekFromT = Top;
            if (toPeek)
            {
                // 收起正在显示的气泡/角标, 只留猫头
                _meowUntil = -10;
                // 只有从正常状态进入、且不是手动拖边(手动时原位就是"贴边全身"的位置)才记原位;
                // 中途反向恢复不能把动画中的位置当原位
                if (_peekPhase == PeekPhase.Normal && !_peekManual) { _peekBaseL = Left; _peekBaseT = Top; }
                double l, t;
                ComputePeekTarget(out l, out t);
                _peekToL = l; _peekToT = t;
                _peekDur = 0.44;
            }
            else
            {
                Rect m = MonitorBoundsDip();
                _peekToL = Math.Max(m.Left - w + 90 * _scale, Math.Min(_peekBaseL, m.Right - 90 * _scale));
                _peekToT = Math.Max(m.Top, Math.Min(_peekBaseT, m.Bottom - 80 * _scale));
                _peekDur = 0.40;
            }
            _peekT = 0;
            _peekPhase = toPeek ? PeekPhase.ToPeek : PeekPhase.ToFull;
            _peekFullAt = _now;
            // 贴边时只留猫头可见(下边留窗口顶部一条, 左右留头所在区域), 展开时恢复整只
            ApplyPeekClip(toPeek);
            Log((toPeek ? "贴边探头 " : "展开全身 ") + "edge=" + _peekEdge
                + " (" + _peekToL.ToString("0") + "," + _peekToT.ToString("0") + ")");
        }

        // 贴边时只留一个猫头: 给外层套矩形裁剪, 身体/椅子/键盘/气泡整体透明;
        // 被裁掉的区域不参与命中测试, 鼠标点击会直接穿透, 不挡桌面/任务栏操作
        // 当前是否处于「只露一个头」的探头状态
        private bool IsPeekingNow
        {
            get { return _peekPhase == PeekPhase.Peek || _peekPhase == PeekPhase.ToPeek; }
        }

        // 贴边只露头: 把身体/椅子/键盘/工牌等全部藏起来(只留 _headGroup), 展开时原样恢复
        private List<UIElement> _peekHiddenNodes;
        private void HideBodyForPeek(bool on)
        {
            if (on)
            {
                if (_peekHiddenNodes != null || _root == null) return;
                _peekHiddenNodes = new List<UIElement>();
                foreach (UIElement e in _root.Children)
                {
                    if (e == _catGroup) continue;
                    // 高清女仆是整图皮肤, 贴边时保留当前表情整图并由窗口位移动画滑到屏幕边缘
                    if (_maid && (e == _maidRig || e == _maidArt || e == _maidSleepArt || e == _maidHappyArt ||
                        (_maidTypeImgs != null && Array.IndexOf(_maidTypeImgs, e) >= 0) ||
                        e == _maidCuffL || e == _maidCuffR || e == _maidHandL || e == _maidHandR ||
                        e == _maidForearmL || e == _maidForearmR ||
                        e == _maidIrisL || e == _maidIrisR)) continue;
                    if (e == null || e.Visibility != Visibility.Visible) continue;
                    e.Visibility = Visibility.Hidden;
                    _peekHiddenNodes.Add(e);
                }
                if (_catGroup != null)
                {
                    foreach (UIElement e in _catGroup.Children)
                    {
                        if (e == _headGroup) continue;
                        if (e == null || e.Visibility != Visibility.Visible) continue;
                        e.Visibility = Visibility.Hidden;
                        _peekHiddenNodes.Add(e);
                    }
                }
            }
            else
            {
                if (_peekHiddenNodes == null) return;
                foreach (var e in _peekHiddenNodes) e.Visibility = Visibility.Visible;
                _peekHiddenNodes = null;
            }
        }

        private void ApplyPeekClip(bool on)
        {
            if (_outerGrid == null) return;
            if (!on)
            {
                _outerGrid.Clip = null; _peekClip = null; _peekClipRot = null;
                HideBodyForPeek(false);
                if (_chip != null) _chip.Visibility = _chipShow ? Visibility.Visible : Visibility.Collapsed;
                return;
            }
            // 贴边只露头: 身体/椅子/工牌这些一律不画, 否则会从头旁边探出来
            HideBodyForPeek(true);
            // 贴边只露头: 天气角标一起藏起来
            if (_chip != null) _chip.Visibility = Visibility.Collapsed;
            double w = ActualWidth > 20 ? ActualWidth : 420 * _scale;
            if (_peekEdge == 2)
            {
                // 下边: 只留窗口顶部一条(耳朵到鼻子), 任务栏区域不会露出身体
                _peekClipRot = null;
                _peekClip = new RectangleGeometry(new Rect(0, 0, w, 182 * _scale));
            }
            else
            {
                // 左右: 身体/椅子已经整块隐藏, 只剩头组, 不用再裁(90° 旋转也不会切到耳朵)
                _peekClipRot = null;
                _peekClip = null;
            }
            _outerGrid.Clip = _peekClip;
        }

        // 全屏状态的开关: 需要躲就滑到边上探头, 不需要就滑回原位
        private void ApplyPeekWant(bool want)
        {
            if (want == _peekWant) return;
            _peekWant = want;
            if (want)
            {
                if (_peekPhase == PeekPhase.Normal || _peekPhase == PeekPhase.ToFull) StartPeekAnim(true);
            }
            else
            {
                // 手动拖边折叠的探头不归全屏管: 退出全屏时保持原样, 等用户自己点开
                if (!_peekManual && _peekPhase != PeekPhase.Normal) StartPeekAnim(false);
            }
        }

        // 每帧驱动贴边动画
        private void UpdatePeek(double dt)
        {
            if (_peekPhase == PeekPhase.ToPeek || _peekPhase == PeekPhase.ToFull)
            {
                _peekT += dt / _peekDur;
                double p = Math.Min(1.0, _peekT);
                double e = EaseOutBackSoft(p);
                Left = _peekFromL + (_peekToL - _peekFromL) * e;
                Top = _peekFromT + (_peekToT - _peekFromT) * e;
                if (p >= 1)
                {
                    Left = _peekToL; Top = _peekToT;
                    bool landed = _peekPhase == PeekPhase.ToPeek;
                    // 滑回原位后: 还在全屏里(玩家点了猫头)就是 Full, 全屏结束则彻底回到 Normal
                    _peekPhase = landed ? PeekPhase.Peek : (_peekWant ? PeekPhase.Full : PeekPhase.Normal);
                    if (landed)
                    {
                        _bobV = Math.Min(1.2, _bobV + 0.45);
                        _earTwLV = 1; _earTwRV = 1;
                    }
                    else if (_peekPhase == PeekPhase.Full)
                    {
                        _peekFullAt = _now;
                        _tailWag = 1;
                        EyeShock(0.28);
                    }
                }
                return;
            }
            // 露出全身后长期没人理就自动缩回, 免得一直挡着游戏
            if (_peekPhase == PeekPhase.Full && _peekWant)
            {
                POINT cp;
                bool over = false;
                if (GetCursorPos(out cp))
                {
                    try
                    {
                        Point lp = _root.PointFromScreen(new Point(cp.X, cp.Y));
                        over = lp.X >= 0 && lp.Y >= 0 && lp.X <= _root.ActualWidth && lp.Y <= _root.ActualHeight;
                    }
                    catch { }
                }
                if (over || _grabMode != 0 || (_menu != null && _menu.IsOpen)) _peekFullAt = _now;
                else if (_now - _peekFullAt > 15) StartPeekAnim(true);
            }
        }
        private bool ShouldHideFor(string proc)
        {
            FsKind k = ClassifyApp(proc);
            if (k == FsKind.Video || k == FsKind.Game) return true;
            if (k == FsKind.Browser) return _hideInBrowserFs;
            return false; // 音乐播放器 / 办公 / 聊天 / 桌面工具: 全屏也不躲
        }

        // v7.0 音乐: 漂浮音符生成与更新
        private static readonly string[] NoteGlyphs = { "\u266A", "\u266B", "\u2669", "\u266C" };
        private void SpawnNote()
        {
            double x = 118 + _rnd.NextDouble() * 184;
            double y = 208 + _rnd.NextDouble() * 42;
            double size = 15 + _rnd.NextDouble() * 8;
            var t = new TextBlock
            {
                Text = NoteGlyphs[_rnd.Next(NoteGlyphs.Length)],
                FontSize = size, FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(228, 232, 214)),
                FontFamily = new FontFamily("Segoe UI Symbol") // 显式指定, 保证音符字形可用
            };
            _noteLayer.Children.Add(t);
            _notes.Add(new CNote
            {
                Node = t, X = x, Y = y,
                VY = -(32 + _rnd.NextDouble() * 22),
                Age = 0, Life = 2.6 + _rnd.NextDouble() * 1.2,
                Phase = _rnd.NextDouble() * 6.2832,
                Sway = 4 + _rnd.NextDouble() * 6
            });
        }
        private void UpdateNotes(double dt)
        {
            if (_musicActive && _now >= _nextNoteAt)
            {
                SpawnNote();
                _nextNoteAt = _now + 0.35 + _rnd.NextDouble() * 0.4;
            }
            for (int i = _notes.Count - 1; i >= 0; i--)
            {
                var n = _notes[i];
                n.Age += dt;
                if (n.Age >= n.Life) { _noteLayer.Children.Remove(n.Node); _notes.RemoveAt(i); continue; }
                n.Y += n.VY * dt;
                Canvas.SetLeft(n.Node, n.X + Math.Sin(n.Age * 2.2 + n.Phase) * n.Sway - 8);
                Canvas.SetTop(n.Node, n.Y);
                double a;
                if (n.Age < 0.4) a = n.Age / 0.4;
                else if (n.Age > n.Life - 0.6) a = Math.Max(0, (n.Life - n.Age) / 0.6);
                else a = 1;
                n.Node.Opacity = a;
            }
        }

        // v7.2 自然律动: 多个不同频率/相位的正弦叠加, 输出不重复、有机的慢摆(约 -1~1)
        private static double MusicSway(double t)
        {
            return Math.Sin(t * 1.35) * 0.55
                 + Math.Sin(t * 0.62 + 1.7) * 0.35
                 + Math.Sin(t * 2.1 + 0.4) * 0.18;
        }
        // 轻微上下起伏(同样多频叠加, 与慢摆错开相位)
        private static double MusicBobV(double t)
        {
            return Math.Sin(t * 2.0 + 0.9) * 0.6
                 + Math.Sin(t * 1.1 + 2.2) * 0.4;
        }
        // v7.5 一段小动作的包络: 0.14s 淡入, 0.22s 淡出, 中段为 1 (smoothstep 平滑, 不突兀)
        private static double BurstEnv(double t, double start, double end)
        {
            if (t <= start || t >= end) return 0;
            double dur = Math.Max(0.001, end - start);
            double rise = Math.Min(0.14, dur * 0.3);
            double fall = Math.Min(0.22, dur * 0.45);
            double e = Math.Min(1.0, Math.Min((t - start) / rise, (end - t) / fall));
            if (e <= 0) return 0;
            return e * e * (3 - 2 * e);
        }

        // v7.3 奶油黄柔软睡眼罩(以 0,0 为中心, 默认隐藏; 贴合双眼轮廓, 中央猫爪浮雕, 双绑带)
        private Canvas BuildCuteMask(double s)
        {
            var outer = new Canvas { Visibility = Visibility.Collapsed, IsHitTestVisible = false };
            var inner = new Canvas { RenderTransform = new ScaleTransform(s, s) };
            outer.Children.Add(inner);
            // 眼罩轮廓: 上沿饱满圆弧 + 下沿鼻梁凹口(M 形), 完整包住双眼
            string bodyGeo = "M -78,-2 C -78,-26 -58,-32 -30,-32 C -10,-32 10,-32 30,-32 C 58,-32 78,-26 78,-2 "
                           + "C 78,14 68,23 52,27 C 37,30 24,29 13,19 C 8,14 4,12 0,12 "
                           + "C -4,12 -8,14 -13,19 C -24,29 -37,30 -52,27 C -68,23 -78,14 -78,-2 Z";
            // 贴脸投影: 只取眼罩内部区域, 避免在脸轮廓外露出灰边
            inner.Children.Add(new ShapePath { Data = Geometry.Parse(bodyGeo),
                Fill = new SolidColorBrush(Color.FromArgb(30, 0, 0, 0)), RenderTransform = new TranslateTransform(0, 6),
                Clip = new RectangleGeometry(new Rect(-60, -34, 120, 56)) });
            // 主体: 奶油黄竖向渐变(上亮下暗, 显出蓬软厚度)
            var bodyBrush = new LinearGradientBrush();
            bodyBrush.StartPoint = new Point(0.25, 0);
            bodyBrush.EndPoint = new Point(0.55, 1);
            bodyBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0xFD, 0xF6, 0xE2), 0));
            bodyBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0xF4, 0xE8, 0xC2), 0.55));
            bodyBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0xE5, 0xD1, 0x96), 1));
            inner.Children.Add(new ShapePath { Data = Geometry.Parse(bodyGeo), Fill = bodyBrush,
                Stroke = new SolidColorBrush(Color.FromRgb(0xDE, 0xC7, 0x8C)), StrokeThickness = 1.8 });
            // 顶部柔光
            var sheen = new LinearGradientBrush(Color.FromArgb(0x5C, 255, 255, 255), Color.FromArgb(0x00, 255, 255, 255), new Point(0, 0), new Point(1, 0));
            inner.Children.Add(new ShapePath { Data = Geometry.Parse("M -58,-22 C -42,-31 -20,-34 2,-32"),
                Stroke = sheen, StrokeThickness = 4.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round });
            // 中央猫爪浮雕(掌垫 + 四趾)
            var paw = new SolidColorBrush(Color.FromArgb(0xD0, 0xC6, 0xA7, 0x6C));
            inner.Children.Add(new Ellipse { Width = 17, Height = 14, Fill = paw, Margin = new Thickness(-8.5, 1, 0, 0) });
            double[][] toes = { new double[]{-15.5, -9.5}, new double[]{-8, -13.5}, new double[]{1, -13.5}, new double[]{8.5, -9.5} };
            foreach (double[] t in toes)
                inner.Children.Add(new Ellipse { Width = 8, Height = 9.5, Fill = paw, Margin = new Thickness(t[0], t[1], 0, 0) });
            return outer;
        }

        // v7.2 眼罩可见性与定位(节点已在头部层级内, 自动跟随头部运动)
        private void UpdateMask()
        {
            bool show = _privacyProtect && _privacyActive;
            // 柒嘿: 眼罩中心对齐两眼之间(cat 坐标 207,150)
            _maskQihei.Visibility = (show && !_kuro) ? Visibility.Visible : Visibility.Collapsed;
            // 呆猫: 跟随头部中心(hcx,hcy)与头部倾斜
            _maskKuro.Visibility = (show && _kuro) ? Visibility.Visible : Visibility.Collapsed;
        }

        // ---------- 钩子 ----------
        private void OnSourceInit(object sender, EventArgs e)
        {
            var src = (HwndSource)PresentationSource.FromVisual(this);
            if (src != null) { src.AddHook(HwndHook); _selfHwnd = src.Handle; }
            _kbProc = KbHookCallback;
            _kbHook = SetWindowsHookEx(13, _kbProc, GetModuleHandle(null), 0);
            _msProc = MsHookCallback;
            _msHook = SetWindowsHookEx(14, _msProc, GetModuleHandle(null), 0);
            Log("钩子安装 KB=" + (_kbHook != IntPtr.Zero) + " MS=" + (_msHook != IntPtr.Zero));
        }

        private bool HitLuoVideoLayer(Image layer, Point screenPt)
        {
            if (layer == null || layer.Visibility != Visibility.Visible || layer.Source == null) return false;
            var bs = layer.Source as BitmapSource;
            if (bs == null || bs.PixelWidth <= 0 || bs.PixelHeight <= 0) return false;
            try
            {
                Point p = layer.PointFromScreen(screenPt);
                double w = layer.ActualWidth > 0 ? layer.ActualWidth : layer.Width;
                double h = layer.ActualHeight > 0 ? layer.ActualHeight : layer.Height;
                if (double.IsNaN(w) || double.IsNaN(h) || w <= 0 || h <= 0) return false;
                int px = (int)Math.Floor(p.X / w * bs.PixelWidth);
                int py = (int)Math.Floor(p.Y / h * bs.PixelHeight);
                // 稍微放宽命中范围，让胡须、尾巴、坐垫边缘也好点中
                int pad = 7;
                int x0 = Math.Max(0, px - pad), x1 = Math.Min(bs.PixelWidth - 1, px + pad);
                int y0 = Math.Max(0, py - pad), y1 = Math.Min(bs.PixelHeight - 1, py + pad);
                if (x1 < x0 || y1 < y0) return false;
                int rw = x1 - x0 + 1, rh = y1 - y0 + 1;
                byte[] buf = new byte[rw * rh * 4];
                bs.CopyPixels(new Int32Rect(x0, y0, rw, rh), buf, rw * 4, 0);
                for (int i = 3; i < buf.Length; i += 4) if (buf[i] > 24) return true;
                return false;
            }
            catch { return false; }
        }

        private bool HitCat(Point screenPt)
        {
            // v2 修复: 对窗口整体做命中测试, 缩放下坐标系也正确
            try
            {
                // 罗小黑逐帧动画播放时旧图层都隐藏了：按当前帧真实像素透明区域判断穿透，
                // 同时根画布已垫透明底接收 WPF 鼠标事件，避免“看得到却点不到”。
                if (_luoVideoOn)
                {
                    bool hasLayer = (_luoVideoImg != null && _luoVideoImg.Source != null) || (_luoVideoPrevImg != null && _luoVideoPrevImg.Source != null);
                    if (hasLayer)
                        return HitLuoVideoLayer(_luoVideoImg, screenPt) || HitLuoVideoLayer(_luoVideoPrevImg, screenPt);
                }
                Point pt = PointFromScreen(screenPt);
                bool hit = false;
                VisualTreeHelper.HitTest(this, null,
                    delegate(HitTestResult r) { hit = true; return HitTestResultBehavior.Stop; },
                    new PointHitTestParameters(pt));
                return hit;
            }
            catch { return false; }
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x0084) // WM_NCHITTEST: 透明区域点击穿透
            {
                long lp = lParam.ToInt64();
                int sx = (short)(lp & 0xFFFF);
                int sy = (short)((lp >> 16) & 0xFFFF);
                if (!HitCat(new Point(sx, sy))) { handled = true; return new IntPtr(-1); } // HTTRANSPARENT
            }
            return IntPtr.Zero;
        }

        private IntPtr KbHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && (wParam.ToInt64() == 0x100 || wParam.ToInt64() == 0x104))
            {
                var info = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                uint vk = info.vkCode;
                if (vk == 0x44 && (GetAsyncKeyState(0x11) & 0x8000) != 0 && (GetAsyncKeyState(0x12) & 0x8000) != 0)
                    Dispatcher.BeginInvoke(new Action(delegate { SetDebug(!_debugOn, true); }));
                if (vk == 0x4D && (GetAsyncKeyState(0x11) & 0x8000) != 0 && (GetAsyncKeyState(0x12) & 0x8000) != 0)
                    Dispatcher.BeginInvoke(new Action(delegate { ShowManager(); }));
                Dispatcher.BeginInvoke(new Action(delegate { OnKey(vk); }));
            }
            return CallNextHookEx(_kbHook, nCode, wParam, lParam);
        }

        private static IntPtr MakeMouseLParam(POINT client)
        {
            return (IntPtr)(((client.Y & 0xFFFF) << 16) | (client.X & 0xFFFF));
        }

        private IntPtr MsHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            bool swallow = false;
            if (nCode >= 0)
            {
                long msg = wParam.ToInt64();
                if (msg == 0x201 || msg == 0x204) // 左/右键按下: 菜单外部点击接管
                {
                    var dmi = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                    IntPtr hit = WindowFromPoint(dmi.pt);
                    IntPtr root = hit == IntPtr.Zero ? IntPtr.Zero : GetAncestor(hit, GA_ROOT);
                    bool menuOpen = _menu != null && _menu.IsOpen;
                    if (menuOpen && root != IntPtr.Zero && _panelHandles.Contains(root))
                    {
                        swallow = true;
                        // 转发 down 给功能窗口, 菜单捕获保持
                        POINT client = dmi.pt;
                        ScreenToClient(hit, ref client);
                        PostMessage(hit, (uint)msg, IntPtr.Zero, MakeMouseLParam(client));
                        _forwardTarget = hit;
                        _forwardButton = msg == 0x201 ? 0 : 1;
                    }
                    // v10.0/10.1 露全身时点猫身上以外的地方 -> 立刻缩回探头, 不挡游戏/桌面
                    bool peekOpen = _peekPhase == PeekPhase.Full
                        || (_peekManual && _peekPhase == PeekPhase.Normal);
                    if (msg == 0x201 && peekOpen
                        && root != _selfHwnd && !_panelHandles.Contains(root))
                    {
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (_peekPhase == PeekPhase.Full
                                || (_peekManual && _peekPhase == PeekPhase.Normal)) StartPeekAnim(true);
                        }));
                    }
                }
                if (msg == 0x202 || msg == 0x205) // 左/右键松开: 转发给同一功能窗口
                {
                    if (_forwardTarget != IntPtr.Zero
                        && ((msg == 0x202 && _forwardButton == 0) || (msg == 0x205 && _forwardButton == 1)))
                    {
                        var umi = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                        swallow = true;
                        POINT client = umi.pt;
                        ScreenToClient(_forwardTarget, ref client);
                        PostMessage(_forwardTarget, (uint)msg, IntPtr.Zero, MakeMouseLParam(client));
                        _forwardTarget = IntPtr.Zero;
                        // 转发的点击可能让 WPF 关闭子菜单, 排队恢复展开
                        MenuItem keep = _menuKeepItem;
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (keep != null && _menu != null && _menu.IsOpen && !keep.IsSubmenuOpen)
                                keep.IsSubmenuOpen = true;
                        }), System.Windows.Threading.DispatcherPriority.Loaded);
                    }
                }
                if (msg == 0x200 || msg == 0x201 || msg == 0x202 || msg == 0x204 || msg == 0x205 || msg == 0x207 || msg == 0x208)
                {
                    var mi = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                    Point sp = new Point(mi.pt.X, mi.pt.Y);
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (!_kuro) return;
                        if (msg == 0x200) KuroMouseMove(sp.X / SystemParameters.PrimaryScreenWidth, sp.Y / SystemParameters.PrimaryScreenHeight);
                        else if (msg == 0x201) KuroMouseDown(0);
                        else if (msg == 0x204) KuroMouseDown(1);
                        else if (msg == 0x207) KuroMouseDown(2);
                        else if (msg == 0x202) KuroMouseUp(0);
                        else if (msg == 0x205) KuroMouseUp(1);
                        else KuroMouseUp(2);
                    }));
                }
            }
            if (nCode >= 0 && wParam.ToInt64() == 0x20A) // WM_MOUSEWHEEL
            {
                var info = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                int delta = (short)((info.mouseData >> 16) & 0xFFFF);
                bool ctrl = (GetAsyncKeyState(0x11) & 0x8000) != 0;
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (ctrl)
                    {
                        POINT cp;
                        if (GetCursorPos(out cp) && HitCat(new Point(cp.X, cp.Y)))
                        {
                            _scale = Math.Max(0.4, Math.Min(2.5, _scale + delta * 0.0006));
                            _layoutScale.ScaleX = _scale; _layoutScale.ScaleY = _scale;
                            UpdateOverlayLayout();
                            SaveSettings();
                            return;
                        }
                    }
                    double d = delta > 0 ? 0.5 : -0.5;
                    _wheelPulse = Math.Max(-1, Math.Min(1, _wheelPulse + d));
                    if (_maidV3)
                    {
                        _lastMouseMove = _now;
                        _mouseActiveUntil = _now + 1.05;
                        _v3WheelDir = delta > 0 ? -1.0 : 1.0;
                        _v3WheelEnergy = Math.Min(1.35, _v3WheelEnergy + 0.85);
                    }
                    if (_kuro) KuroMouseWheel();
                }));
            }
            if (swallow) return (IntPtr)1; // 吞掉功能窗口点击, 保持菜单捕获
            return CallNextHookEx(_msHook, nCode, wParam, lParam);
        }

        private void OnKey(uint vk)
        {
            if (_now - _lastKeyAt < 0.03) return;
            _lastKeyAt = _now;
            _keyCount++;
            if (_now - _lastKeyActivity > 1.5) { _burstStart = _now; _relieved = false; }
            _lastKeyActivity = _now;
            TouchInput();
            if (_kuro) { KuroKeyDown(vk); return; }
            // v7.1 仅在密码框输入时飘字*号, 其它情况正常显示字符
            string label = _privacyActive ? "*" : KeyLabel(vk);
            uint mk = vk;
            if (mk == 0x10) mk = 0xA0;
            if (mk == 0x11) mk = 0xA2;
            if (mk == 0x12) mk = 0xA4;
            Point maidDirectTarget = new Point();
            bool maidDirectLeft = false;
            bool hasMaidLetter = false;
            if (_maid)
                hasMaidLetter = TryMaidLetterTarget(vk, out maidDirectTarget, out maidDirectLeft);
            else if (_maidV3)
                hasMaidLetter = TryMaidV3LetterTarget(vk, out maidDirectTarget, out maidDirectLeft);
            Rect kr;
            bool hasKey = ActiveKeyRects.TryGetValue(mk, out kr);
            Point origin;
            if (hasMaidLetter)
                origin = maidDirectTarget;
            else
            {
                origin = hasKey ? KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y)) : new Point(140 + _rnd.NextDouble() * 180, 290);
                if (_maid) origin = MapMaidDeskPoint(origin);
                if (_maidV3 && !hasMaidLetter)
                {
                    Point v3Special;
                    double v3W, v3H;
                    if (TryMaidV3SpecialTarget(vk, out v3Special, out v3W, out v3H) ||
                        TryMaidV3ExtraTarget(vk, out v3Special, out v3W, out v3H))
                        origin = v3Special;
                    else
                        origin = MaidV3CanvasToRoot(new Point(390 + _rnd.NextDouble() * 420, 900 + _rnd.NextDouble() * 110));
                }
            }
            SpawnBubble(label, origin);
            // v9.0 力度随机化: 基础冲量 290(抬爪约13px), 大键重敲, 烦躁时更用力
            double power = (0.85 + _rnd.NextDouble() * 0.35) * (1 + 0.5 * _irrit);
            if (vk == 0x20 || vk == 0x0D || vk == 0x08) power *= 1.2;
            int maidRow = MaidKeyRow(vk);

            if (_maid || _maidV3)
            {
                // 键盘输入优先于虚拟鼠标扶握；移动鼠标会在渲染循环里反向取消打字脉冲。
                _mouseActiveUntil = -1;
                Point maidGlow = new Point();
                double glowW = 9, glowH = 7.5;
                bool canGlow = false;
                bool accentKey = vk == 0x20 || vk == 0x0D || vk == 0x08;
                if (hasMaidLetter)
                {
                    maidGlow = maidDirectTarget;
                    glowW = _maidV3 ? 12.2 : 11.8;
                    glowH = _maidV3 ? 8.4 : 8.0;
                    canGlow = true;
                }
                else if (_maidV3)
                {
                    double sw, sh;
                    if (TryMaidV3SpecialTarget(vk, out maidGlow, out sw, out sh) ||
                        TryMaidV3ExtraTarget(vk, out maidGlow, out sw, out sh))
                    {
                        glowW = sw;
                        glowH = sh;
                        canGlow = true;
                    }
                }
                else if (hasKey)
                {
                    // 功能键/长键复用旧布局，并映射四角得到实际透视尺寸。
                    Point kc = MapMaidDeskPoint(KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y + kr.Height / 2)));
                    Point kl = MapMaidDeskPoint(KbToRoot(new Point(kr.X, kr.Y + kr.Height / 2)));
                    Point krr = MapMaidDeskPoint(KbToRoot(new Point(kr.X + kr.Width, kr.Y + kr.Height / 2)));
                    Point kt = MapMaidDeskPoint(KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y)));
                    Point kb = MapMaidDeskPoint(KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y + kr.Height)));
                    maidGlow = kc;
                    glowW = Math.Max(7.5, Math.Abs(krr.X - kl.X) * 0.82);
                    glowH = Math.Max(6.5, Math.Abs(kb.Y - kt.Y) * 0.72);
                    canGlow = true;
                }
                if (canGlow)
                {
                    if (_maidV3) AddMaidV3KeyGlow(maidGlow, glowW, glowH, accentKey);
                    else AddMaidKeyGlow(maidGlow, glowW, glowH, accentKey);
                }

                bool maidLeft;
                if (hasMaidLetter)
                    maidLeft = maidDirectLeft;
                else if (_maidV3)
                {
                    if (canGlow) maidLeft = maidGlow.X < MaidV3CanvasToRoot(new Point(560, 0)).X;
                    else
                    {
                        maidLeft = _typeLeftNext;
                        _typeLeftNext = !_typeLeftNext;
                    }
                }
                else if (hasKey)
                {
                    Point kc = KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y + kr.Height / 2));
                    maidLeft = MapMaidDeskPoint(kc).X < 237.0;
                }
                else
                {
                    maidLeft = _typeLeftNext;
                    _typeLeftNext = !_typeLeftNext;
                }
                if (_maidV3)
                {
                    // 有锚点的键跟到该键，无锚点的键在键盘中部取随机落点，避免手部僵住。
                    Point followTarget = canGlow ? maidGlow
                        : MaidV3CanvasToRoot(new Point(390 + _rnd.NextDouble() * 420, 900 + _rnd.NextDouble() * 110));
                    SetMaidV3KeyFollow(maidLeft, followTarget);
                    TriggerMaidV3Typing(maidLeft, maidRow, power);
                }
                else TriggerMaidTyping(maidLeft, maidRow, power);
                if (maidLeft) _earTwLV = 1; else _earTwRV = 1;
                _bobV = Math.Min(1.5, _bobV + 0.32 * power);
                _keyPupilPulse = Math.Min(1, _keyPupilPulse + 0.55);
                return;
            }

            bool mouseActive = _now < _mouseActiveUntil;
            double maidPoseUntil = _now + 0.20 + Math.Min(0.08, power * 0.03);
            if (hasKey)
            {
                Rectangle cap;
                if (ActiveKeyCaps.TryGetValue(mk, out cap) && cap != null)
                {
                    cap.Fill = _kuro ? KuroGreen : KeyOrange;
                    cap.RenderTransform = new TranslateTransform(0, 1.2); // v4.1 键帽按下沉
                    _keyFlashes.Add(new KeyValuePair<Rectangle, double>(cap, _now + 0.22));
                }
                Point kc = KbToRoot(new Point(kr.X + kr.Width / 2, kr.Y + kr.Height / 2));
                bool left = mouseActive ? false : kc.X < 240.0;
                if (left)
                {
                    _keyTargetL = kc; _keyTargetLUntil = _now + 0.30;
                    _pawPhysL.Trigger(power, _rnd); _earTwLV = 1;
                }
                else
                {
                    _keyTargetR = kc; _keyTargetRUntil = _now + 0.30;
                    _pawPhysR.Trigger(power, _rnd); _earTwRV = 1;
                }
            }
            else
            {
                bool left;
                if (mouseActive) left = false;
                else { left = _typeLeftNext; _typeLeftNext = !_typeLeftNext; }
                if (left)
                {
                    _pawPhysL.Trigger(power, _rnd); _earTwLV = 1;
                }
                else
                {
                    _pawPhysR.Trigger(power, _rnd); _earTwRV = 1;
                }
            }
            // v9.0 身体弹跳随敲击力度变化(重敲弹得高), 由事件直接驱动
            _bobV = Math.Min(1.5, _bobV + 0.55 * power);
            // v8.0 敲键瞬间瞳孔圆化脉冲(专注反应), 连续敲击累积
            _keyPupilPulse = Math.Min(1, _keyPupilPulse + 0.8);
        }

        private void ShowBubble(string text, double dur)
        {
            // 贴边探头时只露一个头, 不弹气泡(否则头顶冒出大白块就不像偷偷看了)
            if (IsPeekingNow) return;
            _meowText.Text = text;
            _meowUntil = _now + dur;
            _meowStart = _now;
        }

        private static string KeyLabel(uint vk)
        {
            if (vk >= 0x30 && vk <= 0x39) return ((char)('0' + (int)vk - 0x30)).ToString();
            if (vk >= 0x41 && vk <= 0x5A) return ((char)('A' + (int)vk - 0x41)).ToString();
            if (vk >= 0x60 && vk <= 0x69) return ((char)('0' + (int)vk - 0x60)).ToString();
            switch (vk)
            {
                case 0x0D: return "↵";
                case 0x08: return "⌫";
                case 0x09: return "⇥";
                case 0x1B: return "Esc";
                case 0x20: return "␣";
                case 0x10: case 0xA0: case 0xA1: return "⇧";
                case 0x11: case 0xA2: case 0xA3: return "Ctrl";
                case 0x12: case 0xA4: case 0xA5: return "Alt";
                case 0x5B: case 0x5C: return "⊞";
                case 0x25: return "←";
                case 0x26: return "↑";
                case 0x27: return "→";
                case 0x28: return "↓";
                case 0x2E: return "Del";
            }
            uint ch = MapVirtualKey(vk, 2);
            if (ch >= 32 && ch < 127) return ((char)ch).ToString();
            return "•";
        }

        private void SpawnBubble(string label, Point origin)
        {
            if (_bubbles.Count > 16)
            {
                _bubbleLayer.Children.Remove(_bubbles[0].Node);
                _bubbles.RemoveAt(0);
            }
            double w = label.Length > 1 ? 34 : 26;
            var node = new Canvas { Width = w, Height = 26 };
            node.Children.Add(new Rectangle
            {
                Width = w, Height = 26, RadiusX = 5, RadiusY = 5,
                Fill = Brushes.White,
                Stroke = new SolidColorBrush(Color.FromRgb(187, 187, 187)),
                StrokeThickness = 1.2
            });
            node.Children.Add(new TextBlock
            {
                Text = label, Width = w, TextAlignment = TextAlignment.Center,
                FontSize = 12, FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(68, 68, 68)),
                FontFamily = new FontFamily("Segoe UI"),
                Margin = new Thickness(0, 5, 0, 0)
            });
            var b = new Bubble
            {
                Node = node,
                X = origin.X - w / 2,
                Y = origin.Y - 24,
                VX = -70 + _rnd.NextDouble() * 170,
                VY = -(90 + _rnd.NextDouble() * 110),
                Rot = -15 + _rnd.NextDouble() * 30,
                VR = -40 + _rnd.NextDouble() * 80,
                Age = 0
            };
            node.RenderTransform = new RotateTransform(b.Rot, w / 2, 13);
            Canvas.SetLeft(node, b.X);
            Canvas.SetTop(node, b.Y);
            _bubbleLayer.Children.Add(node);
            _bubbles.Add(b);
        }

        // ---------- 天气 ----------
        private void StartWeather()
        {
            var first = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
            first.Tick += delegate { first.Stop(); FetchWeather(); };
            first.Start();
            _weatherTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(30) };
            _weatherTimer.Tick += delegate { FetchWeather(); };
            _weatherTimer.Start();
        }

        private void FetchWeather()
        {
            if (_shotPath != null) return;
            if (Interlocked.CompareExchange(ref _fetching, 1, 0) != 0) return;
            _weatherState = "获取中…";
            UpdateChip();
            var th = new Thread((ThreadStart)delegate { DoFetch(); });
            th.IsBackground = true;
            th.Start();
        }

        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        private static double D(object o) { return Convert.ToDouble(o, CultureInfo.InvariantCulture); }
        private static string S(object o) { return Convert.ToString(o, CultureInfo.InvariantCulture); }
        private static Dictionary<string, object> Obj(object o) { return (Dictionary<string, object>)o; }
        private static object[] Arr(object o) { return (object[])o; }

        private static string HttpGet(string url)
        {
            return HttpGetEx(url, null, null);
        }

        private static string HttpGetEx(string url, string referer, Encoding enc)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = 7000;
            req.ReadWriteTimeout = 7000;
            req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) DeskCat/2.1";
            req.Proxy = null;
            if (referer != null) req.Referer = referer;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream(), enc ?? Encoding.UTF8))
                return sr.ReadToEnd();
        }

        private static string WmoDesc(int code)
        {
            switch (code)
            {
                case 0: return "晴";
                case 1: return "基本晴";
                case 2: return "多云";
                case 3: return "阴";
                case 45: case 48: return "雾";
                case 51: case 53: case 55: return "毛毛雨";
                case 56: case 57: return "冻毛毛雨";
                case 61: return "小雨";
                case 63: return "中雨";
                case 65: return "大雨";
                case 66: case 67: return "冻雨";
                case 71: return "小雪";
                case 73: return "中雪";
                case 75: return "大雪";
                case 77: return "米雪";
                case 80: case 81: case 82: return "阵雨";
                case 85: case 86: return "阵雪";
                case 95: return "雷阵雨";
                case 96: case 99: return "雷阵雨伴冰雹";
                default: return "未知";
            }
        }

        private void DoFetch()
        {
            string err = null;
            WeatherData wd = null;
            double lat = double.NaN, lon = double.NaN;
            string city = _wCity;
            string geoKey = _geoKey;
            try
            {
                if (city.Length == 0)
                {
                    if (!double.IsNaN(_wLat) && !double.IsNaN(_wLon) && _geoKey == "")
                    {
                        lat = _wLat; lon = _wLon;
                        if (_weather != null) city = _weather.City;
                    }
                    else
                    {
                        try
                        {
                            var g = Obj(Json.DeserializeObject(HttpGet("http://ip-api.com/json/?lang=zh-CN&fields=status,city,lat,lon")));
                            if (S(g["status"]) != "success") throw new Exception("IP定位失败");
                            lat = D(g["lat"]); lon = D(g["lon"]);
                            city = S(g["city"]);
                            geoKey = "";
                        }
                        catch
                        {
                            var pd = Obj(Json.DeserializeObject(HttpGetEx("http://whois.pconline.com.cn/ipJson.jsp?json=true", null, Encoding.GetEncoding(936))));
                            city = S(pd["city"]);
                            if (city.Length == 0) throw new Exception("IP定位失败");
                            Log("IP定位(pconline): " + city);
                        }
                    }
                }

                try
                {
                    wd = FetchCn(city);
                    if (wd != null && city.Length == 0 && wd.City.Length > 0) city = wd.City;
                }
                catch (Exception ex0)
                {
                    Log("中国天气网失败(" + ex0.Message + "), 尝试wttr.in");
                }
                if (wd == null)
                {
                    try
                    {
                        wd = FetchWttr(city);
                        if (city.Length == 0 && wd.City.Length > 0) city = wd.City;
                        wd.City = city;
                    }
                    catch (Exception ex1)
                    {
                        Log("wttr.in失败(" + ex1.Message + "), 尝试Open-Meteo");
                        if (city.Length > 0 && (double.IsNaN(lat) || double.IsNaN(lon) || _geoKey != city))
                        {
                            var g = Obj(Json.DeserializeObject(HttpGet("https://geocoding-api.open-meteo.com/v1/search?count=1&language=zh&format=json&name=" + Uri.EscapeDataString(city))));
                            if (!g.ContainsKey("results")) throw new Exception("找不到城市「" + city + "」");
                            var r0 = Obj(Arr(g["results"])[0]);
                            lat = D(r0["latitude"]); lon = D(r0["longitude"]);
                            geoKey = city;
                        }
                        wd = FetchOpenMeteo(lat, lon, city);
                    }
                }
                wd.Updated = DateTime.Now;
            }
            catch (Exception ex)
            {
                err = ex.Message;
                Log("天气获取失败: " + ex.Message);
            }
            double flat = lat, flon = lon;
            string fgeoKey = geoKey;
            WeatherData fwd = wd;
            string ferr = err;
            Dispatcher.BeginInvoke(new Action(delegate
            {
                Interlocked.Exchange(ref _fetching, 0);
                if (fwd != null)
                {
                    _weather = fwd;
                    _wLat = flat; _wLon = flon; _geoKey = fgeoKey;
                    _weatherState = "OK " + fwd.Updated.ToString("HH:mm");
                    _quickRetries = 0;
                    if (_retryTimer != null) _retryTimer.Stop();
                    UpdateChip();
                    SaveSettings();
                    Log("天气OK " + fwd.City + " " + fwd.NowDesc + " " + fwd.NowTemp + "°C 来源" + fwd.Source);
                    if (!_weatherGreeted)
                    {
                        _weatherGreeted = true;
                        ShowBubble(string.Format(CultureInfo.InvariantCulture, "{0}今天{1} {2}°C，出门看天喵~", fwd.City, fwd.Desc[0], (int)Math.Round(fwd.NowTemp)), 3.5);
                    }
                }
                else
                {
                    _weatherState = "失败:" + (ferr ?? "未知");
                    UpdateChip();
                    if (_retryTimer == null)
                    {
                        _retryTimer = new DispatcherTimer();
                        _retryTimer.Tick += delegate { _retryTimer.Stop(); FetchWeather(); };
                    }
                    _quickRetries++;
                    _retryTimer.Interval = TimeSpan.FromSeconds(_quickRetries <= 2 ? 5 : 180);
                    _retryTimer.Stop();
                    _retryTimer.Start();
                }
            }));
        }

        private static readonly Dictionary<string, string> CityCodes = new Dictionary<string, string>
        {
            {"北京","101010100"},{"上海","101020100"},{"天津","101030100"},{"重庆","101040100"},
            {"哈尔滨","101050101"},{"长春","101060101"},{"沈阳","101070101"},{"大连","101070201"},
            {"呼和浩特","101080101"},{"石家庄","101090101"},{"太原","101100101"},{"西安","101110101"},
            {"济南","101120101"},{"青岛","101120201"},{"乌鲁木齐","101130101"},{"拉萨","101140101"},
            {"西宁","101150101"},{"兰州","101160101"},{"银川","101170101"},{"郑州","101180101"},
            {"南京","101190101"},{"无锡","101190201"},{"镇江","101190301"},{"苏州","101190401"},
            {"南通","101190501"},{"扬州","101190801"},{"盐城","101190701"},{"常州","101191101"},
            {"武汉","101200101"},{"杭州","101210101"},{"湖州","101210201"},{"嘉兴","101210301"},
            {"宁波","101210401"},{"绍兴","101210501"},{"台州","101210601"},{"温州","101210701"},
            {"金华","101210901"},{"舟山","101211101"},{"合肥","101220101"},{"福州","101230101"},
            {"厦门","101230201"},{"泉州","101230501"},{"南昌","101240101"},{"长沙","101250101"},
            {"贵阳","101260101"},{"成都","101270101"},{"广州","101280101"},{"惠州","101280301"},
            {"深圳","101280601"},{"珠海","101280701"},{"佛山","101280800"},{"东莞","101281601"},
            {"中山","101281701"},{"南宁","101300101"},{"海口","101310101"},{"三亚","101310201"},
            {"昆明","101290101"}
        };

        private static WeatherData FetchCn(string city)
        {
            string code = null;
            if (city != null && city.Length == 9)
            {
                bool dg = true;
                foreach (char c in city) if (c < '0' || c > '9') dg = false;
                if (dg) code = city;
            }
            if (code == null)
            {
                string key = (city ?? "").Trim();
                if (key.EndsWith("市")) key = key.Substring(0, key.Length - 1);
                CityCodes.TryGetValue(key, out code);
            }
            if (code == null) return null;
            string sk = HttpGetEx("http://d1.weather.com.cn/sk_2d/" + code + ".html", "http://www.weather.com.cn/", null);
            int eq = sk.IndexOf('=');
            if (eq < 0) return null;
            var skd = Obj(Json.DeserializeObject(sk.Substring(eq + 1)));
            var wd = new WeatherData();
            wd.City = S(skd["cityname"]);
            if (wd.City.Length == 0) wd.City = city ?? "";
            wd.NowDesc = NormDesc(S(skd["weather"]));
            wd.NowTemp = D(skd["temp"]);
            wd.Source = "中国天气网";
            var byDate = new Dictionary<string, Dictionary<string, object>>();
            DateTime now = DateTime.Now;
            for (int m = 0; m < 2; m++)
            {
                DateTime mm = now.AddMonths(m);
                string cal;
                try { cal = HttpGetEx("http://d1.weather.com.cn/calendar_new/" + mm.ToString("yyyy") + "/" + code + "_" + mm.ToString("yyyyMM") + ".html", "http://www.weather.com.cn/", null); }
                catch { break; }
                int lb = cal.IndexOf('[');
                if (lb < 0) continue;
                foreach (object o in Arr(Json.DeserializeObject(cal.Substring(lb))))
                {
                    var d = o as Dictionary<string, object>;
                    if (d == null) continue;
                    string ds = S(d["date"]);
                    if (ds.Length == 8 && !byDate.ContainsKey(ds)) byDate[ds] = d;
                }
                if (byDate.ContainsKey(now.AddDays(2).ToString("yyyyMMdd"))) break;
            }
            for (int i = 0; i < 3; i++)
            {
                Dictionary<string, object> d;
                byDate.TryGetValue(now.AddDays(i).ToString("yyyyMMdd"), out d);
                if (d != null)
                {
                    wd.Desc[i] = NormDesc(S(d["w1"]));
                    object hmax, hmin;
                    if (d.TryGetValue("hmax", out hmax) && S(hmax).Length > 0) wd.Max[i] = D(hmax);
                    else wd.Max[i] = wd.NowTemp;
                    if (d.TryGetValue("hmin", out hmin) && S(hmin).Length > 0) wd.Min[i] = D(hmin);
                    else wd.Min[i] = wd.NowTemp;
                }
                else
                {
                    wd.Desc[i] = wd.NowDesc;
                    wd.Max[i] = wd.NowTemp;
                    wd.Min[i] = wd.NowTemp;
                }
                if (wd.Desc[i] == null || wd.Desc[i].Length == 0) wd.Desc[i] = wd.NowDesc;
            }
            if (wd.Desc[0].Length == 0) return null;
            return wd;
        }

        private static WeatherData FetchOpenMeteo(double lat, double lon, string city)
        {
            string url = string.Format(CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current_weather=true&daily=weathercode,temperature_2m_max,temperature_2m_min&timezone=auto&forecast_days=3",
                lat, lon);
            var dict = Obj(Json.DeserializeObject(HttpGet(url)));
            var wd = new WeatherData();
            var cw = Obj(dict["current_weather"]);
            wd.NowTemp = D(cw["temperature"]);
            wd.NowDesc = WmoDesc((int)D(cw["weathercode"]));
            var daily = Obj(dict["daily"]);
            var codes = Arr(daily["weathercode"]);
            var maxs = Arr(daily["temperature_2m_max"]);
            var mins = Arr(daily["temperature_2m_min"]);
            for (int i = 0; i < 3 && i < codes.Length; i++)
            {
                wd.Desc[i] = WmoDesc((int)D(codes[i]));
                wd.Max[i] = D(maxs[i]);
                wd.Min[i] = D(mins[i]);
            }
            wd.City = city;
            wd.Source = "Open-Meteo";
            return wd;
        }

        private static string NormDesc(string d)
        {
            if (d == null) return "";
            d = d.Trim();
            switch (d)
            {
                case "Smoky haze": return "霾";
                case "Sunny": case "Clear": return "晴";
                case "Partly cloudy": return "多云";
                case "Cloudy": case "Overcast": return "阴";
                case "Mist": return "薄雾";
                case "Fog": return "雾";
                case "Patchy rain possible": case "Patchy light rain": return "零星小雨";
                case "Light rain": return "小雨";
                case "Moderate rain": return "中雨";
                case "Heavy rain": return "大雨";
                case "Light snow": return "小雪";
                case "Moderate snow": return "中雪";
                case "Heavy snow": return "大雪";
                case "Thundery outbreaks possible": return "可能有雷阵雨";
            }
            return d;
        }

        private static string LangZh(Dictionary<string, object> d)
        {
            if (d.ContainsKey("lang_zh")) return NormDesc(S(Obj(Arr(d["lang_zh"])[0])["value"]));
            if (d.ContainsKey("weatherDesc")) return NormDesc(S(Obj(Arr(d["weatherDesc"])[0])["value"]));
            return "";
        }

        private static WeatherData FetchWttr(string city)
        {
            string url = "https://wttr.in/" + Uri.EscapeDataString(city ?? "") + "?format=j1&lang=zh";
            var dict = Obj(Json.DeserializeObject(HttpGet(url)));
            var wd = new WeatherData();
            var cc = Obj(Arr(dict["current_condition"])[0]);
            wd.NowTemp = D(cc["temp_C"]);
            wd.NowDesc = LangZh(cc);
            if ((city == null || city.Length == 0) && dict.ContainsKey("nearest_area"))
            {
                var area = Obj(Arr(dict["nearest_area"])[0]);
                wd.City = S(Obj(Arr(area["areaName"])[0])["value"]);
            }
            else wd.City = city ?? "";
            var days = Arr(dict["weather"]);
            for (int i = 0; i < 3 && i < days.Length; i++)
            {
                var day = Obj(days[i]);
                wd.Max[i] = D(day["maxtempC"]);
                wd.Min[i] = D(day["mintempC"]);
                var hourly = Arr(day["hourly"]);
                wd.Desc[i] = hourly.Length > 4 ? LangZh(Obj(hourly[4])) : wd.NowDesc;
            }
            wd.Source = "wttr.in";
            return wd;
        }

        private void UpdateChip()
        {
            if (_chipText == null) return;
            if (_weather != null)
                _chipText.Text = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}°C", _weather.City, _weather.NowDesc, (int)Math.Round(_weather.NowTemp));
            else if (_weatherState.StartsWith("失败"))
                _chipText.Text = "天气获取失败 点击重试";
            else
                _chipText.Text = "天气获取中…";
            // 贴边探头时只留猫头, 天气角标也一起收起来
            if (_chip != null) _chip.Visibility = (_chipShow && !IsPeekingNow) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ShowForecast()
        {
            if (_weather == null)
            {
                FetchWeather();
                ShowBubble("天气还在路上喵，稍等一下下~", 2.5);
                return;
            }
            var w = _weather;
            string txt = string.Format(CultureInfo.InvariantCulture,
                "今天 {0} {1:0}~{2:0}°C\n明天 {3} {4:0}~{5:0}°C\n后天 {6} {7:0}~{8:0}°C\n—— {9} · {10:HH:mm}更新",
                w.Desc[0], w.Min[0], w.Max[0], w.Desc[1], w.Min[1], w.Max[1], w.Desc[2], w.Min[2], w.Max[2],
                w.City, w.Updated);
            ShowBubble(txt, 6.0);
        }

        // ---------- v4.2 电脑管家(后台线程采样, 逐项降级, 稳定优先) ----------
        private void ShowManager()
        {
            if (_mgrWin != null) { try { _mgrWin.Activate(); } catch { } return; }
            var panel = new StackPanel { Margin = new Thickness(16, 14, 16, 12) };
            panel.Children.Add(new TextBlock { Text = "柒嘿 · 电脑管家", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 10) });
            _mgrText = new TextBlock { FontSize = 12.5, Foreground = new SolidColorBrush(Color.FromRgb(232, 232, 236)), TextWrapping = TextWrapping.Wrap, LineHeight = 21, Text = "正在读取硬件状态喵…" };
            panel.Children.Add(_mgrText);
            panel.Children.Add(new TextBlock { Text = "每3秒自动刷新 · 温度来自主板 ACPI 热区传感器\n使用时长=有键鼠活动的累计时间 · 关窗即停止采样", FontSize = 10.5, Foreground = new SolidColorBrush(Color.FromRgb(150, 150, 158)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) });
            var w = new Window
            {
                Title = "柒嘿 · 电脑管家",
                Width = 392,
                Height = 470,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Topmost = true,
                Background = new SolidColorBrush(Color.FromRgb(38, 38, 44)),
                Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
            };
            var wa = SystemParameters.WorkArea;
            w.Left = Math.Max(wa.Left, Math.Min(Left - 410, wa.Right - 400));
            w.Top = Math.Max(wa.Top, Math.Min(Top - 60, wa.Bottom - 480));
            w.Closed += delegate { _mgrRun = false; _mgrWin = null; Log("管家窗口Closed"); };
            _mgrWin = w;
            _mgrRun = true;
            Log("管家打开 children=" + panel.Children.Count);
            _mgrThread = new Thread(delegate()
            {
                bool first = true;
                while (_mgrRun)
                {
                    string s = CollectManagerText();
                    if (first) { first = false; Log("管家采样 len=" + s.Length + " head=" + s.Substring(0, Math.Min(30, s.Length)).Replace("\r", " ").Replace("\n", " ")); }
                    try { Dispatcher.BeginInvoke(new Action(delegate { if (_mgrText != null) _mgrText.Text = s; })); } catch { }
                    for (int i = 0; i < 30 && _mgrRun; i++) Thread.Sleep(100);
                }
            });
            _mgrThread.IsBackground = true;
            if (_shotPath == null) _mgrThread.Start();
            w.Show();
        }

        private string CollectManagerText()
        {
            var sb = new StringBuilder();
            try
            {
                ulong ms = GetTickCount64();
                sb.AppendLine("系统已运行: " + FmtDur(ms / 1000.0));
                sb.AppendLine("柒嘿陪伴时长: " + FmtDur(_now));
                sb.AppendLine("今日使用电脑: " + FmtDur(_todayUseSec) + "  (" + _todayDate + ")");
            }
            catch { }
            try
            {
                double load = 0; int n = 0;
                using (var sr = new System.Management.ManagementObjectSearcher("SELECT LoadPercentage FROM Win32_Processor"))
                    foreach (System.Management.ManagementObject mo in sr.Get()) { load += Convert.ToDouble(mo["LoadPercentage"]); n++; }
                if (n > 0) sb.AppendLine("CPU 占用: " + (load / n).ToString("0") + "%");
            }
            catch { sb.AppendLine("CPU 占用: 读取失败"); }
            try
            {
                using (var sr = new System.Management.ManagementObjectSearcher("SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem"))
                    foreach (System.Management.ManagementObject mo in sr.Get())
                    {
                        double tot = Convert.ToDouble(mo["TotalVisibleMemorySize"]) / 1048576.0;
                        double free = Convert.ToDouble(mo["FreePhysicalMemory"]) / 1048576.0;
                        sb.AppendLine("内存: " + (tot - free).ToString("0.0") + " / " + tot.ToString("0.0") + " GB (" + ((tot - free) / tot * 100).ToString("0") + "%)");
                    }
            }
            catch { sb.AppendLine("内存: 读取失败"); }
            try
            {
                var scope = new System.Management.ManagementScope(@"\\.\root\wmi");
                using (var sr = new System.Management.ManagementObjectSearcher(scope, new System.Management.ObjectQuery("SELECT InstanceName,CurrentTemperature FROM MSAcpi_ThermalZoneTemperature")))
                {
                    int zi = 0; bool any = false;
                    foreach (System.Management.ManagementObject mo in sr.Get())
                    {
                        double c = Convert.ToDouble(mo["CurrentTemperature"]) / 10.0 - 273.15;
                        if (c < -20 || c > 120) continue;
                        zi++; any = true;
                        sb.AppendLine("热区" + zi + " 温度: " + c.ToString("0.0") + " °C");
                        if (zi >= 4) break;
                    }
                    if (!any) sb.AppendLine("硬件温度: 热区无有效读数");
                }
            }
            catch { sb.AppendLine("硬件温度: 本机传感器不可用"); }
            try
            {
                foreach (var d in DriveInfo.GetDrives())
                {
                    if (d.DriveType != DriveType.Fixed || !d.IsReady) continue;
                    sb.AppendLine(d.Name.TrimEnd('\\') + " 盘剩余: " + (d.AvailableFreeSpace / 1073741824.0).ToString("0") + " / " + (d.TotalSize / 1073741824.0).ToString("0") + " GB");
                }
            }
            catch { }
            try
            {
                var ps = System.Windows.Forms.SystemInformation.PowerStatus;
                if (ps.BatteryChargeStatus == System.Windows.Forms.BatteryChargeStatus.NoSystemBattery)
                    sb.AppendLine("电源: 台式机(无电池)");
                else
                    sb.AppendLine("电池: " + (ps.BatteryLifePercent * 100).ToString("0") + "% " + (ps.PowerLineStatus == System.Windows.Forms.PowerLineStatus.Online ? "(接通电源)" : "(使用电池)"));
            }
            catch { }
            return sb.ToString().TrimEnd();
        }

        private static string FmtDur(double sec)
        {
            if (sec < 0) sec = 0;
            int h = (int)(sec / 3600), m = (int)((sec % 3600) / 60), s = (int)(sec % 60);
            if (h >= 24) return (h / 24) + "天" + (h % 24) + "小时" + m + "分";
            if (h > 0) return h + "小时" + m + "分" + s + "秒";
            if (m > 0) return m + "分" + s + "秒";
            return s + "秒";
        }

        // ---------- 碎碎念(常驻: 哲学 + 鸡汤 + 猫生感悟, 不定时触发) ----------
        private static readonly string[] PhiloQuotes = {
            "「每一个不曾起舞的日子，都是对生命的辜负。」——尼采",
            "「凡不能毁灭我的，必使我更强大。」——尼采",
            "「一个人知道自己为什么而活，就可以忍受任何一种生活。」——尼采",
            "「在隆冬，我终于知道，我身上有一个不可战胜的夏天。」——加缪",
            "「攀登顶峰的奋斗本身，就足以充实一个人的心。」——加缪",
            "「世上只有一种英雄主义：认清生活的真相后，依然热爱它。」——罗曼·罗兰",
            "「其实地上本没有路，走的人多了，也便成了路。」——鲁迅",
            "「生活就是个缓慢受锤的过程。」——王小波",
            "「井蛙不可以语于海，夏虫不可以语于冰。」——庄子",
            "「千里之行，始于足下。」——老子",
            "「上善若水，水善利万物而不争。」——老子",
            "「知人者智，自知者明；胜人者有力，自胜者强。」——老子",
            "「知之为知之，不知为不知，是知也。」——孔子",
            "「学而不思则罔，思而不学则殆。」——孔子",
            "「知者不惑，仁者不忧，勇者不惧。」——孔子",
            "「破山中贼易，破心中贼难。」——王阳明",
            "「你未看此花时，此花与汝心同归于寂。」——王阳明",
            "「回首向来萧瑟处，归去，也无风雨也无晴。」——苏轼",
            "「长风破浪会有时，直挂云帆济沧海。」——李白",
            "「世界以痛吻我，要我报之以歌。」——泰戈尔",
            "「生如夏花之绚烂，死如秋叶之静美。」——泰戈尔",
            "「生命并不短暂，是我们浪费了太多。」——塞涅卡",
            "「生活只能倒着被理解，但必须正着被经历。」——克尔凯郭尔",
            "「人除了自己塑造的样子之外，什么都不是。」——萨特",
            "「人，诗意地栖居在大地上。」——荷尔德林",
            "「生活的幸福，取决于你思想的质量。」——马可·奥勒留",
            "「大道甚夷，而人好径。」——老子",
            "「吾生也有涯，而知也无涯。」——庄子"
        };
        private static readonly string[] SoupQuotes = {
            "你不必很厉害才能开始，但你要开始，才会很厉害。",
            "不怕慢，就怕站。慢一点也没关系，别停下就好。",
            "慢慢来，比较快。你敲下的每个字都算数。",
            "今天努力的你，是明天最幸运的你。",
            "休息是为了走更远的路，困了就眯一会儿，醒来继续陪你。",
            "人生没有白走的路，每一步都算数。",
            "觉得累的时候，说明你正在走上坡路。",
            "把小事做好，大事自然会来找你。",
            "允许自己偶尔不在状态，天不会塌下来。",
            "你现在做的事，也许不会立刻有结果，但它正在扎根。",
            "别和别人比，和昨天的自己比就好。",
            "喝口水，伸个懒腰，看看远处——眼睛和梦想都需要休息。",
            "焦虑来自想同时做所有事，从容来自一次只做一件事。",
            "就算没人为你鼓掌，也要优雅地谢幕。",
            "种一棵树最好的时间是十年前，其次是现在。",
            "早起不一定赢，但睡饱了一定满血。",
            "星光不问赶路人，时光不负有心人。",
            "把「我不行」换成「我试试」，世界会给你让路。"
        };
        private static readonly string[] CatPhilo = {
            "猫的哲学：饿了就吃，困了就睡，被摸就呼噜。",
            "存在主义是什么？是眼前的小鱼干喵。",
            "庄周梦蝶，我梦小鱼干，都一样真实喵。",
            "我思故我在，我睡故我更在喵。",
            "宇宙是冷漠的，但我的肚皮是暖的喵。",
            "人生就像猫尾巴，抓不住，但它一直在喵。",
            "我可是正经工作猫喵。",
            "有小鱼干吗？没有的话我等会儿再问喵。",
            "哒哒哒，键盘声真好听喵。",
            "（尾巴自己动了动）"
        };

        private string PickMutter()
        {
            var pool = new List<string>();
            // 哲学与鸡汤为主(各抽2条), 猫生感悟1条
            pool.Add(PhiloQuotes[_rnd.Next(PhiloQuotes.Length)]);
            pool.Add(PhiloQuotes[_rnd.Next(PhiloQuotes.Length)]);
            pool.Add(SoupQuotes[_rnd.Next(SoupQuotes.Length)]);
            pool.Add(SoupQuotes[_rnd.Next(SoupQuotes.Length)]);
            pool.Add(CatPhilo[_rnd.Next(CatPhilo.Length)]);
            int h = DateTime.Now.Hour;
            if (h >= 23 || h < 5)
            {
                pool.Add("深夜还在忙，我陪着你喵。忙完早点休息，我守着你。");
                pool.Add("熬夜伤身体喵，早点休息嘛。");
            }
            else if (h < 11)
            {
                pool.Add("早上好喵~ 新的一天，先伸个懒腰再开工。");
                pool.Add("早饭吃了吗？吃饱了才有力气改变世界喵。");
            }
            else if (h < 14)
            {
                pool.Add("午饭吃什么？我想吃小鱼干喵。");
                pool.Add("中午不睡，下午崩溃喵…");
            }
            else if (h < 18)
            {
                pool.Add("坐久了记得起来走走喵，看看窗外的天。");
                pool.Add("下午茶时间，想喝奶茶喵。");
            }
            else
            {
                pool.Add("晚上好喵~ 今天辛苦啦，剩下的明天再说。");
                pool.Add("天黑了，我的眼睛更亮了喵。");
            }
            if (_now - _lastKeyActivity < 3)
            {
                pool.Add("手速好快喵！键盘要冒烟了。");
                pool.Add("你打字的样子好认真喵。");
            }
            if (_petCount > 0 && _rnd.NextDouble() < 0.35)
                pool.Add("刚才的摸摸好舒服，还要喵~");
            if (_weather != null)
            {
                if (_weather.Desc[0].IndexOf('雨') >= 0 || _weather.Desc[1].IndexOf('雨') >= 0)
                    pool.Add("有雨喵，出门记得带伞。");
                if (_weather.NowTemp >= 30) pool.Add("好热喵，想趴在凉凉的地板上。");
                if (_weather.NowTemp <= 5) pool.Add("好冷喵，想钻进你怀里取暖。");
            }
            string pick = pool[_rnd.Next(pool.Count)];
            if (pick == _lastMutter) pick = pool[_rnd.Next(pool.Count)];
            _lastMutter = pick;
            return pick;
        }

        // ---------- 动画主循环 ----------
        private void OnRendering(object sender, EventArgs e)
        {
            _now = _clock.Elapsed.TotalSeconds;
            double rawDt = _now - _lastT;
            double dt = rawDt;
            _lastT = _now;
            if (_frameDtOverride > 0) dt = _frameDtOverride;
            else if (dt <= 0 || dt > 0.05) dt = 0.016;
            if (rawDt > 0.0001) _fps += (1.0 / rawDt - _fps) * 0.05;

            // 光标追踪
            POINT cp;
            Point cursorW = new Point(210, 150);
            if (GetCursorPos(out cp))
            {
                try { cursorW = _root.PointFromScreen(new Point(cp.X, cp.Y)); } catch { }
                if (_maidV3 && _v3Qiyu)
                {
                    double aw = Math.Max(1.0, _root.ActualWidth), ah = Math.Max(1.0, _root.ActualHeight);
                    _v3QiyuCursorX = Math.Max(-1.5, Math.Min(1.5, (cursorW.X - aw * 0.5) / (aw * 0.5)));
                    _v3QiyuCursorY = Math.Max(-1.5, Math.Min(1.5, (cursorW.Y - ah * 0.42) / (ah * 0.5)));
                }
                double dx = cp.X - _lastCursor.X;
                double dy = cp.Y - _lastCursor.Y;
                double moved = Math.Abs(dx) + Math.Abs(dy);
                // maidv3: 0.04 累积只看每帧真实位移，慢速移动也不能丢；活跃检测仍用 3px 阈值防抖。
                if (_maidV3 && moved > 0)
                {
                    _mTargetX = Math.Max(-16, Math.Min(16, _mTargetX + dx * 0.04));
                    _mTargetY = Math.Max(-9, Math.Min(9, _mTargetY + dy * 0.04));
                    _lastMouseMove = _now;
                }
                if (moved > 3)
                {
                    // 鼠标活动只更新鼠标时间, 不能写 _lastKeyActivity, 否则连续打字才触发的
                    // 烦躁/低头找键会被鼠标移动误触发; 防入睡与唤醒防睡回改用 LastActivity(键盘+鼠标)
                    _mouseActiveUntil = _now + 1.2; _lastMouseMove = _now;
                    if (_maid || _maidV3)
                    {
                        if (_maidV3)
                        {
                            // 慢速位移已在上面累积；这里只需打断打字目标。
                        }
                        else
                        {
                            _mTargetX = Math.Max(-9, Math.Min(9, -dx * 0.055));
                            _mTargetY = Math.Max(-5, Math.Min(5, dy * 0.035));
                        }
                        // 移动鼠标时立刻打断打字目标。
                        _maidTypePulseL = _maidTypePulseR = 0;
                        _maidKeyLUntil = _maidKeyRUntil = -10;
                        _v3PulseL = _v3PulseR = 0;
                    }
                    else
                    {
                        _mTargetX = Math.Max(-10, Math.Min(10, _mTargetX + dx * 0.04));
                        _mTargetY = Math.Max(-6, Math.Min(6, _mTargetY + dy * 0.04));
                    }
                    // v5.8 裹被睡觉时移动鼠标即唤醒(两款皮肤共用)
                    if (_catState == 1 && _shotPath == null)
                    {
                        _catState = 0;
                        ShowBubble("喵?! 鼠标一动我就醒了喵", 1.8);
                        Log("鼠标移动唤醒(裹被睡觉中)");
                    }
                }
                _lastCursor = new Point(cp.X, cp.Y);
            }

            // 鼠标按键(全局)
            bool lBtn = (GetAsyncKeyState(0x01) & 0x8000) != 0;
            bool rBtn = (GetAsyncKeyState(0x02) & 0x8000) != 0;
            bool maidLClick = lBtn && !_prevLBtn;
            bool maidRClick = rBtn && !_prevRBtn;
            _v3HoldL = lBtn;
            _v3HoldR = rBtn;
            if (maidLClick) _v3ClickL = 1;
            if (maidRClick) _v3ClickR = 1;
            if (maidLClick || maidRClick)
            {
                _mouseActiveUntil = _now + 0.9;
                _mousePulseV = 1;
                _mouseClickV = 1;
                if (_maid || _maidV3)
                {
                    if (_maidV3)
                    {
                        if (maidLClick) SpawnMaidV3ClickRing(false);
                        if (maidRClick) SpawnMaidV3ClickRing(true);
                        _v3PulseL = _v3PulseR = 0;
                    }
                    else
                    {
                        if (maidLClick)
                        {
                            _maidMouseGlowLUntil = _now + 0.30;
                            SpawnMaidClickRing(false);
                        }
                        if (maidRClick)
                        {
                            _maidMouseGlowRUntil = _now + 0.30;
                            SpawnMaidClickRing(true);
                        }
                        _maidTypePulseL = _maidTypePulseR = 0;
                        _maidKeyLUntil = _maidKeyRUntil = -10;
                    }
                }
                // v9.0 扶鼠标的左爪: 直接进入下压点按段(压扁+回弹), 不抬爪
                // 拖动/摸头期间不触发, 避免与抓窗动作打架
                if (_pawPhysL != null && _grabMode == 0)
                {
                    _pawPhysL.Click(_rnd);
                    _bobV = Math.Min(1.5, _bobV + 0.3);
                }
            }
            _prevLBtn = lBtn; _prevRBtn = rBtn;

            // v10.0 全屏贴边探头的位置动画(放在拖动之前: 拖动中 peeking 只做自动缩回判定)
            UpdatePeek(dt);

            // 拖动/摸头: 轮询光标驱动, 不依赖WPF鼠标捕获与事件路由
            if (_grabMode != 0)
            {
                if (!lBtn) { _lastReleaseAt = _now; FinishGrab(_clickStreak); }
                else
                {
                    POINT gp;
                    if (GetCursorPos(out gp))
                    {
                        if (_grabMode == 1 || _grabMode == 2)
                        {
                            try
                            {
                                Point lp = _root.PointFromScreen(new Point(gp.X, gp.Y));
                                if (!InHead(lp)) _grabMode = 3;
                            }
                            catch { }
                        }
                        if (_grabMode == 3)
                        {
                            double nx = gp.X - _dragOffset.X;
                            double ny = gp.Y - _dragOffset.Y;
                            nx = Math.Max(SystemParameters.VirtualScreenLeft - 420 * _scale + 80, Math.Min(nx, SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 80));
                            ny = Math.Max(SystemParameters.VirtualScreenTop, Math.Min(ny, SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 60));
                            if (Math.Abs(nx - Left) > 0.5 || Math.Abs(ny - Top) > 0.5) _dragged = true;
                            Left = nx; Top = ny;
                            if (!_dragLogged) { _dragLogged = true; Log("拖动中 -> (" + nx.ToString("0") + "," + ny.ToString("0") + ")"); }
                        }
                    }
                }
            }

            // 小鼠标跟随 v9.0: 更紧的平滑(18) + 1.2s 即回中, 减少漂浮滞后; 点击下沉脉冲
            _wheelPulse *= Math.Exp(-dt * 6);
            if (_now - _lastMouseMove > 1.2)
            {
                _mTargetX *= Math.Exp(-dt * 0.9);
                _mTargetY *= Math.Exp(-dt * 0.9);
            }
            double mk = 1 - Math.Exp(-dt * 18);
            _mOffX += (_mTargetX - _mOffX) * mk;
            _mOffY += (_mTargetY - _mOffY) * mk;
            _mouseMove.X = _mOffX - (_kbScale - 1) * 55; _mouseMove.Y = _mOffY;
            _wheel.Margin = new Thickness(65, 352 + _wheelPulse * 4, 0, 0);
            _mouseClickV *= Math.Exp(-dt * 10);
            _mouseClickMove.Y = 1.6 * _mouseClickV;

            // v5.8 扶鼠标侧倾: 鼠标活跃且清醒时身体向左倾, 缩短够鼠标的手臂; 平滑过渡
            bool wantLean = (_now < _mouseActiveUntil) && _catState != 1 && _grabMode == 0;
            double leanTarget = wantLean ? -11.0 : 0.0;
            _leanAngle += (leanTarget - _leanAngle) * (1 - Math.Exp(-dt * 10));
            _catLeanRot.Angle = _leanAngle;

            // v4.1 身体呼吸起伏 + 打字弹跳 + 呼噜微振
            _bobV *= Math.Exp(-dt * 9);
            double purr = _happy > 0.5 ? 0.35 * Math.Sin(_now * 30) : 0;
            double bobIdleAmp = _maid ? 0.35 : 0.9;
            double bobKeyAmp = _maid ? 0.55 : 2.4;
            _catBob.Y = bobIdleAmp * Math.Sin(_now * 1.6) - bobKeyAmp * _bobV + purr * 0.4;
            _catBob.X = purr;
            if (_maid && _maidIdleRot != null && _maidBreath != null)
            {
                // 高清女仆没有独立骨骼: 只保留很慢的轻摆/呼吸; 连打时不做高频整体回弹, 避免“一抽一抽”。
                double idleSway = 0.48 * Math.Sin(_now * 0.82) + 0.16 * Math.Sin(_now * 1.67 + 1.1);
                double gazeTilt = Math.Max(-1.4, Math.Min(1.4, _gazeX * 0.22));
                double swayTarget = idleSway + gazeTilt - 0.05 * Math.Min(1.2, _bobV);
                double motionK = 1 - Math.Exp(-dt * 4.0);
                _maidIdleRot.Angle += (swayTarget - _maidIdleRot.Angle) * motionK;
                _maidBreath.ScaleY = 1.0 + 0.0022 * Math.Sin(_now * 1.45) - 0.0015 * Math.Min(1.5, _bobV);
                _maidBreath.ScaleX = 1.0 + 0.0011 * Math.Sin(_now * 1.45 + 0.4);
            }
            // v4.1 耳朵抖动(打字/摸头触发, 衰减回正)
            _earTwLV *= Math.Exp(-dt * 7);
            _earTwRV *= Math.Exp(-dt * 7);
            _earTwL.Angle = 7 * _earTwLV * Math.Sin(_now * 38);
            _earTwR.Angle = -7 * _earTwRV * Math.Sin(_now * 38);
            // v10.2 贴边偷看: 小脑袋轻轻歪来歪去, 像躲在边上偷偷观察
            double peekTiltT = _peekPhase == PeekPhase.Peek ? Math.Sin(_now * 1.55) * 4.5 : 0;
            if (_peekTilt != null) _peekTilt.Angle += (peekTiltT - _peekTilt.Angle) * (1 - Math.Exp(-dt * 5));
            // v10.6 贴边时脑袋横过来: 右边逆时针 90°, 左边顺时针 90°(耳朵朝屏内, 鼻子朝屏外)
            double peekSideT = 0;
            if (_peekPhase == PeekPhase.Peek || _peekPhase == PeekPhase.ToPeek)
            {
                if (_peekEdge == 1) peekSideT = -90;
                else if (_peekEdge == 0) peekSideT = 90;
            }
            if (_peekSide != null) _peekSide.Angle += (peekSideT - _peekSide.Angle) * (1 - Math.Exp(-dt * 6));
            if (_peekClipRot != null && _peekSide != null) _peekClipRot.Angle = _peekSide.Angle;

            // 连续打字超过阈值(可调, 默认10秒)后开始烦躁; 0=关闭
            double continuous = (_now - _lastKeyActivity < 1.5) ? _now - _burstStart : 0;
            double targetIrrit = _irritSec <= 0 ? 0 : Math.Max(0, Math.Min(1, (continuous - _irritSec) / 8));
            if (continuous == 0 && _irrit > 0.3 && !_relieved) { ShowBubble("呼~", 1.2); _relieved = true; }
            _irrit += (targetIrrit - _irrit) * (1 - Math.Exp(-dt * 3));
            if (_irrit > 0.5 && _now > _nextGrumbleAt) { ShowBubble("哼!", 0.9); _nextGrumbleAt = _now + 3.5; }

            // 不打字超时 → 闭眼睡觉; 打字/摸头/拖动唤醒
            if (_shotPath == null)
            {
                if (_catState == 1 && (_grabMode != 0 || _now < _handPetUntil))
                {
                    _catState = 0;
                    ShowBubble("喵呜…被你弄醒啦，醒了醒了喵", 1.8);
                    Log("摸头/拖动唤醒");
                }
                double idle = _now - LastActivity;
                // v7.4 放歌时别睡: 已经睡着的也会被音乐叫醒, 保持听歌律动
                if (_catState == 1 && _musicActive)
                {
                    _catState = 0;
                    Log("音乐开始, 醒来听歌");
                }
                if (_catState == 0 && _sleepIdleSec > 0 && idle > _sleepIdleSec && _grabMode == 0 && _now > _handPetUntil && !_musicActive)
                {
                    _catState = 1; _nextZzzAt = _now + 0.6;
                    ShowBubble(_sleepIdleSec + "秒没打字…眯一会睡了喵", 2.2);
                    Log("闭眼睡觉(未打字" + idle.ToString("0") + "s, 阈值" + _sleepIdleSec + "s)");
                }
            }
            bool sleeping = _catState == 1;
            // 睡眠过渡进度(沿用变量名): 入睡约0.7秒淡入, 醒来约0.45秒淡出
            _blanketT = Math.Max(0, Math.Min(1, _blanketT + (sleeping ? dt / 0.7 : -dt / 0.45)));
            // 旧被子永久隐藏, 不再显示
            _blanket.Visibility = Visibility.Collapsed;
            _headNod.Angle = sleeping ? 6 + 2 * Math.Sin(_now * 0.9) : 0;
            // v5.8 打字低头找键盘字母: 清醒打字时头部缓慢左右扫描并低头, 瞳孔向下看
            bool typingNow = _now - _lastKeyActivity < 1.4 && !sleeping;
            double huntTarget = typingNow ? 1 : 0;
            _keyHunt += (huntTarget - _keyHunt) * (1 - Math.Exp(-dt * 8));
            if (typingNow) _huntPhase += dt * 2.3;
            double huntScan = Math.Sin(_huntPhase); // -1~1 左右找键
            // v7.7 生气时不再低头找键, 抬头瞪人
            _huntRot.Angle = _keyHunt * 7.0 * huntScan * (1 - 0.7 * _irrit);
            _huntMove.Y = _keyHunt * 5.0 * (1 - 0.6 * _irrit);
            _huntMove.X = _keyHunt * 2.0 * huntScan * (1 - 0.7 * _irrit);
            // v7.0 减小瞳孔下移幅度: 看键盘主要靠头部低头, 瞳孔自然下垂即可, 避免脱眶观感
            // v7.7 瞳孔下移改由视线模式决定(见眼睛段), 这里不再统一强制低头
            // v7.2 自然律动(柒嘿): 多频慢摆 ±8° + 轻微上下起伏, 平滑趋近, 不再机械摇头
            double musicOn = (!sleeping && _musicActive) ? 1 : 0;
            // v7.5 听歌时的小动作: 尾巴隔几秒开心地摇几下, 头也不定时晃几下(各自独立随机)
            if (musicOn > 0.5)
            {
                if (_now >= _mTailNextAt)
                {
                    _mTailStart = _now + 0.04;
                    _mTailEnd = _mTailStart + 0.9 + _rnd.NextDouble() * 0.6;
                    _mTailNextAt = _mTailEnd + 2.4 + _rnd.NextDouble() * 2.6;
                    if (_debugOn) Log("听歌动作 尾巴摇");
                }
                if (_now >= _mShakeNextAt)
                {
                    _mShakeStart = _now + 0.04;
                    _mShakeEnd = _mShakeStart + 0.8 + _rnd.NextDouble() * 0.5;
                    _mShakeNextAt = _mShakeEnd + 3.6 + _rnd.NextDouble() * 3.0;
                    if (_debugOn) Log("听歌动作 晃头");
                }
                // v7.6 听着听着陶醉地眯一下眼(6~11 秒来一次)
                if (_now >= _mGlazeNextAt)
                {
                    _mGlazeStart = _now + 0.05;
                    _mGlazeEnd = _mGlazeStart + 0.6 + _rnd.NextDouble() * 0.4;
                    _mGlazeNextAt = _mGlazeEnd + 6.5 + _rnd.NextDouble() * 4.5;
                    if (_debugOn) Log("听歌动作 陶醉眯眼");
                }
            }
            else
            {
                if (_mTailEnd > _now) _mTailEnd = _now;
                if (_mShakeEnd > _now) _mShakeEnd = _now;
                if (_mGlazeEnd > _now) _mGlazeEnd = _now;
                _mTailNextAt = _now + 1.0 + _rnd.NextDouble() * 1.4;
                _mShakeNextAt = _now + 1.8 + _rnd.NextDouble() * 2.0;
                _mGlazeNextAt = _now + 2.4 + _rnd.NextDouble() * 2.0;
            }
            double mTailEnv = BurstEnv(_now, _mTailStart, _mTailEnd);
            double mShakeEnv = BurstEnv(_now, _mShakeStart, _mShakeEnd);
            _mGlazeEnv = BurstEnv(_now, _mGlazeStart, _mGlazeEnd);
            double musicHeadTarget = musicOn * MusicSway(_now) * 8;
            _mHeadBase += (musicHeadTarget - _mHeadBase) * (1 - Math.Exp(-dt * 6));
            _musicHeadRot.Angle = _mHeadBase + mShakeEnv * 5.0 * Math.Sin(_now * 7.4);
            double bobTarget = musicOn * MusicBobV(_now) * 2.2;
            _musicBob.Y += (bobTarget - _musicBob.Y) * (1 - Math.Exp(-dt * 6));
            // v4.1 肉垫可见度改由抬爪逻辑控制(见爪子段)
            if (sleeping && !(_maidV3 && _v3Qiyu) && _now > _nextZzzAt) { SpawnZzz(); _nextZzzAt = _now + 1.1; }
            for (int i = _zzzs.Count - 1; i >= 0; i--)
            {
                var z = _zzzs[i];
                z.Age += dt;
                if (z.Age > 2.2 || !sleeping && z.Age > 0.8)
                {
                    _zzzLayer.Children.Remove(z.Node);
                    _zzzs.RemoveAt(i);
                    continue;
                }
                z.Y -= 16 * dt; z.X += 7 * dt;
                Canvas.SetLeft(z.Node, z.X); Canvas.SetTop(z.Node, z.Y);
                z.Node.Opacity = z.Age < 1.4 ? 0.9 : Math.Max(0, 0.9 * (1 - (z.Age - 1.4) / 0.8));
            }

            // 摸头 / 手摸头
            bool handPet = _now < _handPetUntil;
            _petHand.Visibility = (handPet && !_maid) ? Visibility.Visible : Visibility.Collapsed;
            if (handPet)
            {
                double ph = (_now - (_handPetUntil - 2.2)) * 5.2;
                _petHandMove.X = 206 + 30 * Math.Sin(ph) - 27;
                _petHandMove.Y = 107 + 5 * Math.Sin(ph * 2) - 20;
                _petHandRot.Angle = 12 * Math.Sin(ph);
            }
            if (handPet)
            {
                _petHeat = Math.Min(1, _petHeat + dt * 1.2);
                _irrit = Math.Max(0, _irrit - dt * 0.5);
                if (_now - _lastHeartAt > 0.22) { SpawnHeart(); _lastHeartAt = _now; }
                ShowBubble("呼噜呼噜~", 0.6);
                _tailWag = Math.Min(1, _tailWag + dt * 2);
            }
            _petHeat *= Math.Exp(-dt * 0.7);
            double happyTarget = (_grabMode == 2 || handPet || _petHeat > 0.3) ? 1 : 0;
            _happy += (happyTarget - _happy) * (1 - Math.Exp(-dt * 8));
            bool happyEyes = _happy > 0.5;
            bool sleepEyes = _blanketT > 0.5 && !happyEyes;
            // v7.3 戴眼罩时收起眼睛/闭眼弧线, 避免眼罩边缘露出眼影
            bool masked = _privacyProtect && _privacyActive;
            bool hideEyes = happyEyes || sleepEyes || masked;
            _eyeLCanvas.Visibility = hideEyes ? Visibility.Collapsed : Visibility.Visible;
            _eyeRCanvas.Visibility = hideEyes ? Visibility.Collapsed : Visibility.Visible;
            _sleepL.Opacity = (sleepEyes && !masked) ? _blanketT : 0; _sleepR.Opacity = (sleepEyes && !masked) ? _blanketT : 0;
            _happyL.Opacity = masked ? 0 : _happy; _happyR.Opacity = masked ? 0 : _happy;
            _blushL.Opacity = 0.5 * _happy; _blushR.Opacity = 0.5 * _happy;
            if (_maid)
            {
                bool maidSleep = !masked && sleepEyes;
                bool maidHappy = !masked && happyEyes;
                bool maidAwake = !maidSleep && !maidHappy;
                bool maidEyeOpen = maidAwake && !masked;
                bool maidMouseActive = _now < _mouseActiveUntil;
                bool anyMaidType = false;
                if (_maidTypeImgs != null)
                {
                    for (int ti = 0; ti < _maidTypeImgs.Length; ti++)
                    {
                        // IK 前臂层接管打字动作；整图姿势帧只保留素材，不再交叉淡入，避免两套手臂重叠。
                        bool typeActive = false;
                        if (!maidEyeOpen) _maidTypeOpacity[ti] = 0;
                        else
                        {
                            double target = typeActive ? 1.0 : 0.0;
                            double rate = typeActive ? 20.0 : 11.0;
                            _maidTypeOpacity[ti] += (target - _maidTypeOpacity[ti]) * (1 - Math.Exp(-dt * rate));
                            if (_maidTypeOpacity[ti] < 0.01) _maidTypeOpacity[ti] = 0;
                        }
                        if (_maidTypeOpacity[ti] > 0.05) anyMaidType = true;
                    }
                }

                if (_maidArt != null)
                {
                    _maidArt.Visibility = maidAwake ? Visibility.Visible : Visibility.Collapsed;
                    _maidArt.RenderTransform = CombineTransform(_catBob, _maidSlide);
                }
                if (_maidDesk != null)
                {
                    _maidDesk.Visibility = maidEyeOpen ? Visibility.Visible : Visibility.Collapsed;
                    _maidDesk.RenderTransform = CombineTransform(_catBob);
                }
                if (_maidSleepArt != null)
                    _maidSleepArt.Visibility = maidSleep ? Visibility.Visible : Visibility.Collapsed;
                if (_maidHappyArt != null)
                    _maidHappyArt.Visibility = maidHappy ? Visibility.Visible : Visibility.Collapsed;
                if (_maidTypeImgs != null)
                {
                    for (int ti = 0; ti < _maidTypeImgs.Length; ti++)
                    {
                        Image layer = _maidTypeImgs[ti];
                        if (layer == null) continue;
                        layer.Visibility = _maidTypeOpacity[ti] > 0.01 ? Visibility.Visible : Visibility.Collapsed;
                        layer.Opacity = _maidTypeOpacity[ti];
                        layer.RenderTransform = CombineTransform(_catBob);
                    }
                }
                if (_maidCuffL != null)
                    _maidCuffL.Visibility = Visibility.Collapsed;
                if (_maidCuffR != null)
                    _maidCuffR.Visibility = Visibility.Collapsed;
                if (_maidHandL != null)
                    _maidHandL.Visibility = Visibility.Collapsed;
                if (_maidHandR != null)
                    _maidHandR.Visibility = Visibility.Collapsed;
                bool maidIrisVisible = maidEyeOpen && !anyMaidType;
                if (_maidIrisL != null)
                {
                    _maidIrisL.Visibility = maidIrisVisible ? Visibility.Visible : Visibility.Collapsed;
                    _maidIrisL.RenderTransform = CombineTransform(_catBob, _maidSlide, _maidEyeMoveL);
                }
                if (_maidIrisR != null)
                {
                    _maidIrisR.Visibility = maidIrisVisible ? Visibility.Visible : Visibility.Collapsed;
                    _maidIrisR.RenderTransform = CombineTransform(_catBob, _maidSlide, _maidEyeMoveR);
                }
                Visibility maidArmVis = maidEyeOpen ? Visibility.Visible : Visibility.Collapsed;
                if (_maidForearmL != null) _maidForearmL.Visibility = maidArmVis;
                if (_maidForearmR != null) _maidForearmR.Visibility = maidArmVis;

                if (_maidSlide != null)
                {
                    // 键盘/鼠标在桌面层保持不动，只有人物、椅子和前臂向左侧鼠标探身。
                    double slideX = maidMouseActive ? -45.0 : 0;
                    double slideY = maidMouseActive ? 6.0 : 0;
                    double slideK = 1 - Math.Exp(-dt * 4.6);
                    _maidSlide.X += (slideX - _maidSlide.X) * slideK;
                    _maidSlide.Y += (slideY - _maidSlide.Y) * slideK;
                }
                UpdateMaidFx(maidEyeOpen);
            }

            // 爱心上浮
            for (int i = _hearts.Count - 1; i >= 0; i--)
            {
                var h = _hearts[i];
                h.Age += dt;
                if (h.Age > 1.5)
                {
                    _heartLayer.Children.Remove(h.Node);
                    _hearts.RemoveAt(i);
                    continue;
                }
                h.Y += h.VY * dt;
                double hx = h.X + Math.Sin(h.Age * 5 + h.Phase) * h.Sway * 0.4;
                ((TranslateTransform)h.Node.RenderTransform).X = hx;
                ((TranslateTransform)h.Node.RenderTransform).Y = h.Y;
                h.Node.Opacity = h.Age < 1.0 ? 0.95 : Math.Max(0, 0.95 * (1 - (h.Age - 1.0) / 0.5));
            }

            // 爪子目标(打字时敲对应键位)
            bool mouseActive = _now < _mouseActiveUntil;
            Point mouseP0 = RootToCat(new Point(67 + _mOffX, 340 + _mOffY));
            // 逆补偿: 手臂组会随 _catLeanRot 旋转, 目标点反向旋转同样角度, 旋转后爪子正好落在鼠标真实位置
            Point mouseTgt = RotateAbout(mouseP0, -_leanAngle, new Point(LeanAnchorX, LeanAnchorY));
            Point targetL = mouseActive ? mouseTgt : (_now < _keyTargetLUntil ? RootToCat(_keyTargetL) : new Point(176, 318));
            Point targetR = _now < _keyTargetRUntil ? RootToCat(_keyTargetR) : new Point(236, 318);
            double pwL, phL, pwR, phR;
            if (!_kuro)
            {
                // v9.0 状态机: 相位曲线驱动抬落/压扁, X 临界弹簧追键位, 任意连打都连续
                UpdatePawPhysics(_pawPhysL, targetL, mouseActive, dt);
                UpdatePawPhysics(_pawPhysR, targetR, false, dt);
                pwL = _pawPhysL.OutW; phL = _pawPhysL.OutH;
                pwR = _pawPhysR.OutW; phR = _pawPhysR.OutH;
                _pawLPos = new Point(_pawPhysL.Px, _pawPhysL.Py);
                _pawRPos = new Point(_pawPhysR.Px, _pawPhysR.Py);
            }
            else
            {
                // 呆猫皮肤: 此组爪子不可见(其自有 KPaw 系统独立渲染), 保留旧指数平滑维持状态
                double oldK = 1 - Math.Exp(-dt * 20);
                _pawLPos = new Point(_pawLPos.X + (targetL.X - _pawLPos.X) * oldK, _pawLPos.Y + (targetL.Y - _pawLPos.Y) * oldK);
                _pawRPos = new Point(_pawRPos.X + (targetR.X - _pawRPos.X) * oldK, _pawRPos.Y + (targetR.Y - _pawRPos.Y) * oldK);
                pwL = 32; phL = 30; pwR = 32; phR = 30;
            }
            if (_maid) UpdateMaidForearms(dt);
            if (_maidV3) UpdateMaidV3(dt);
            bool reach = mouseActive || _now < _keyTargetLUntil || _now < _keyTargetRUntil
                || (!_kuro && (_pawPhysL.Phase > 0 || _pawPhysR.Phase > 0));
            _armVis += ((reach ? 1 : 0) - _armVis) * (1 - Math.Exp(-dt * 14));
            // v4.8 伸爪时臂根取身体切点内移, 手臂外缘与体廓相切顺接
            Point upL, upR;
            Point tL = TangentRoot(_pawLPos, 1, out upL), tR = TangentRoot(_pawRPos, -1, out upR);
            Point sL = new Point(RestArmL.X + (tL.X - RestArmL.X) * _armVis, RestArmL.Y + (tL.Y - RestArmL.Y) * _armVis);
            Point sR = new Point(RestArmR.X + (tR.X - RestArmR.X) * _armVis, RestArmR.Y + (tR.Y - RestArmR.Y) * _armVis);
            _armL.Data = ArmGeo(sL, _pawLPos, 3.5, upL);
            _armR.Data = ArmGeo(sR, _pawRPos, -3.5, upR);
            _pawL.Width = pwL; _pawL.Height = phL;
            _pawR.Width = pwR; _pawR.Height = phR;
            // 中心对齐 + 压扁时底部贴地: left = posX + 16 - w, top = posY + 15 - h
            _pawL.Margin = new Thickness(_pawLPos.X + 16 - pwL, _pawLPos.Y + 15 - phL, 0, 0);
            _pawR.Margin = new Thickness(_pawRPos.X + 16 - pwR, _pawRPos.Y + 15 - phR, 0, 0);
            _toesL.Data = ToeGeo(_pawLPos, sL);
            _toesR.Data = ToeGeo(_pawRPos, sR);
            // v4.7 静置只留圆掌团(宣传图画法), 趾bump仅伸爪时淡入
            _toesL.Opacity = _armVis; _toesR.Opacity = _armVis;
            _cuffL.Data = CuffGeo(_pawLPos, sL);
            _cuffR.Data = CuffGeo(_pawRPos, sR);
            _fingerL.Data = FingerGeo(_pawLPos, sL);
            _fingerR.Data = FingerGeo(_pawRPos, sR);
            _fingerL.Opacity = _maid ? 0.72 : 0;
            _fingerR.Opacity = _maid ? 0.72 : 0;
            _clawL.Data = PadGeo(_pawLPos, sL);
            _clawR.Data = PadGeo(_pawRPos, sR);
            // v5.8 按用户要求取消粉色肉垫: 任何抬爪/按压都不再露出粉猫掌, 仅保留黑色圆爪
            _clawL.Opacity = 0;
            _clawR.Opacity = 0;
            // v4.8 手臂常显同色; 肩帽废除(它是肩头多出来的鼓包), 切线臂根已保证顺接
            _armL.Opacity = 1; _armR.Opacity = 1;
            _capL.Opacity = 0; _capR.Opacity = 0;
            // v5.3 呆猫: 原引擎模拟+渲染; v7.0 叠加音乐头部摆动
            if (_kuro)
            {
                KuroUpdate(dt);
                _kHeadTilt += _musicHeadV + mShakeEnv * 0.02 * Math.Sin(_now * 7.4);
                KuroRender();
            }
            // v8.0 取消偷吃小鱼干交互事件: 确保状态归零、图层隐藏, 改由情绪模块驱动
            _snackState = 0;
            if (_snackLayer != null) _snackLayer.Visibility = Visibility.Collapsed;
            UpdateEmotion(dt);

            // 键帽高亮复原
            for (int i = _keyFlashes.Count - 1; i >= 0; i--)
            {
                if (_now > _keyFlashes[i].Value)
                {
                    var cap = _keyFlashes[i].Key;
                    cap.Fill = (Brush)cap.Tag;
                    cap.RenderTransform = null;
                    _keyFlashes.RemoveAt(i);
                }
            }

            // 鼠标设备按压脉冲
            _mousePulseV *= Math.Exp(-dt * 8);
            double ms = 1 - 0.08 * _mousePulseV;
            _mousePulse.ScaleX = ms; _mousePulse.ScaleY = ms;

            // v7.7 视线系统: 打字时在「看键盘 / 看鼠标 / 乱看」之间随机切换(每 2~5 秒换一次),
            //      并叠加 怒视(烦躁) / 被拎起(瞪眼往下) / 偷吃小鱼干(盯鱼) / 刚睡醒(迷蒙) 的专属视线
            double ddx = cursorW.X - 206, ddy = cursorW.Y - 169;
            double dist = Math.Sqrt(ddx * ddx + ddy * ddy);
            bool typingActive = _now - _lastKeyActivity < 1.4 && !sleeping;
            if (typingActive && _now > _gazePlayUntil)
            {
                double r = _rnd.NextDouble();
                _gazePlay = r < 0.52 ? 0 : (r < 0.84 ? 1 : 2);   // 键盘略多, 鼠标次之, 乱看最少
                _gazePlayUntil = _now + 2.0 + _rnd.NextDouble() * 3.0;
            }
            if (_irrit > 0.5) _gazeMode = 5;
            else if (_grabMode == 3) _gazeMode = 4;
            else if (_snackState == 1) _gazeMode = 6;
            else if (typingActive) _gazeMode = _gazePlay;
            else if (_maid && _now < _mouseActiveUntil) _gazeMode = 1;
            else if (_maid) _gazeMode = 2;
            else if (dist < NearR && _now - _lastMouseMove < 3) _gazeMode = 1;
            else _gazeMode = 2;

            Vector pupilTarget;
            switch (_gazeMode)
            {
                case 0:   // 看键盘: 顺着"找键"的左右扫动 + 下垂
                    pupilTarget = new Vector(1.6 * Math.Sin(_huntPhase) - 0.8, 4.2);
                    break;
                case 5:   // 怒视: 眼珠压在上缘, 死盯光标方向(光标远就盯正前)
                    pupilTarget = new Vector(Math.Max(-3.4, Math.Min(3.4, ddx / 140)), -2.2);
                    break;
                case 4:   // 被拎起: 瞪眼往下看
                    pupilTarget = new Vector(0, 4.8);
                    break;
                case 6:   // 偷吃小鱼干: 眼珠盯住爪里的鱼
                    pupilTarget = new Vector(2.6, 3.4);
                    break;
                case 1:   // 看鼠标: 追光标(不设距离限制, 打字时也会抬眼看)
                    pupilTarget = new Vector(Math.Max(-1, Math.Min(1, ddx / 110)) * 5.2,
                                             Math.Max(-1, Math.Min(1, ddy / 110)) * 4.2);
                    break;
                default:  // 乱看: 自己随机瞟
                    if (_now > _nextWanderAt)
                    {
                        _wanderTarget = new Vector(-5 + _rnd.NextDouble() * 10, -4 + _rnd.NextDouble() * 8);
                        _nextWanderAt = _now + 2.0 + _rnd.NextDouble() * 1.8;
                    }
                    pupilTarget = _wanderTarget;
                    break;
            }
            _gazeTX = pupilTarget.X; _gazeTY = pupilTarget.Y;   // 供呆猫皮肤共用
            if (_debugOn && _gazeMode != _gazeLog)
            {
                _gazeLog = _gazeMode;
                string[] gn = { "看键盘", "看鼠标", "乱看", "跟随", "被拎瞪眼", "生气怒视", "偷吃盯鱼" };
                Log("视线 " + gn[Math.Max(0, Math.Min(gn.Length - 1, _gazeMode))]);
            }
            // v7.6 听歌时眼神跟着音符走: 轻轻上瞟 + 按节奏左右飘
            if (_musicActive && _eyeExpr)
                pupilTarget = new Vector(pupilTarget.X + 2.2 * Math.Sin(_now * 1.9),
                                         pupilTarget.Y - 1.4 + 1.2 * Math.Sin(_now * 2.7));
            double pk = 1 - Math.Exp(-dt * 10);
            _gazeX += (pupilTarget.X - _gazeX) * pk;
            _gazeY += (pupilTarget.Y - _gazeY) * pk;
            if (_maid) UpdateMaidEyeTransforms();
            // v7.7 刚睡醒: 迷蒙地慢眨一下 + 视线发飘
            if (_wasSleepT > 0.55 && _blanketT < 0.25)
            {
                _wakeGlanceUntil = _now + 1.2;
                _blinkPulses.Add(_now); _blinkDurs.Add(0.5);
            }
            _wasSleepT = _blanketT;
            // v7.6 眼神表情: 睁眼程度 / 瞳孔缩放 / 瞳孔圆化(惊吓瞪眼 vs 听歌陶醉 vs 平常竖瞳)
            double openT = 1, pupT = 1, rndT = 0;
            // v8.0 操作脉冲每帧衰减(敲键/点击时被置高, 表现为瞳孔短暂圆化)
            _keyPupilPulse = Math.Max(0, _keyPupilPulse - dt * 1.4);
            if (_eyeExpr)
            {
                // v8.0 情绪基线: 随机轮动的情绪给出温和瞳孔目标, 切换瞬间用 _emotionPulse 强化
                double ePup, eRnd, eOpen;
                EmotionPupil(_emotion, out ePup, out eRnd, out eOpen);
                double ew = 0.4 + 0.6 * _emotionPulse;
                openT = 1 + (eOpen - 1) * ew;
                pupT = 1 + (ePup - 1) * ew;
                rndT = eRnd * ew;

                if (_now < _shockEndAt) { openT = 1.16; pupT = 0.6; rndT = 0.5; }
                else if (_mGlazeEnv > 0.02) { openT = 1 - 0.68 * _mGlazeEnv; pupT = 1 - 0.16 * _mGlazeEnv; rndT = 0.4 * _mGlazeEnv; }
                else if (_musicActive) { openT = 0.9; pupT = 0.94; rndT = 0.18; }
                else if (_irrit > 0.5) { openT = 0.6; pupT = 0.62; rndT = 0; }          // v7.7 凶眼: 眼压扁+瞳孔细
                else if (_grabMode == 3) { openT = 1.14; pupT = 0.66; rndT = 0.3; }      // 被拎起: 瞪眼
                else if (_now < _wakeGlanceUntil) { openT = 0.72; pupT = 0.95; rndT = 0.45; } // 刚醒: 迷蒙
                else if (_happy > 0.3) { openT = 0.95; pupT = 1.12; rndT = 0.85; }
                else if (_irrit > 0.25) { openT = 0.84; pupT = 0.8; rndT = 0; }
                else
                {
                    // v8.0 用户操作驱动: 敲键/点击瞬间明显圆瞳(专注反应), 持续操作保持轻度圆化
                    if (_keyPupilPulse > 0.01)
                    {
                        double pp = _keyPupilPulse;
                        openT = 1 + 0.08 * pp;
                        pupT = 1 + 0.12 * pp;
                        rndT = Math.Max(rndT, 0.92 * pp);
                    }
                    if (_now - _lastKeyActivity < 1.5) rndT = Math.Max(rndT, 0.4);
                }
            }
            double ek = 1 - Math.Exp(-dt * 9);
            _exprOpen += (openT - _exprOpen) * ek;
            _pupScale += (pupT - _pupScale) * ek;
            _pupRound += (rndT - _pupRound) * ek;
            double pwid = (13 + 5.0 * _pupRound) * _pupScale;
            double phei = (25 - 6.0 * _pupRound) * _pupScale;
            double pcx = _pupilBaseX + _gazeX, pcy = _pupilBaseY + _gazeY;
            _pupilL.Width = pwid; _pupilR.Width = pwid;
            _pupilL.Height = phei; _pupilR.Height = phei;
            _pupilL.Margin = new Thickness(pcx - pwid / 2, pcy - phei / 2, 0, 0);
            _pupilR.Margin = new Thickness(pcx + 52 - pwid / 2, pcy - phei / 2, 0, 0);
            _pupilHiL.Margin = new Thickness(pcx - pwid / 2 + 4.9, pcy - phei / 2 + 3.3, 0, 0);
            _pupilHiR.Margin = new Thickness(pcx + 52 - pwid / 2 + 4.9, pcy - phei / 2 + 3.3, 0, 0);

            // 眨眼: v7.6 普通眨 / 猫式慢眨 / 连眨两下 三种轮换, 各自独立时长
            if (_now > _nextBlinkAt)
            {
                double r = _rnd.NextDouble();
                double dur = 0.22; int n = 1;
                if (_eyeExpr && r < 0.3) dur = 0.44;                  // 慢眨眼(信任脸)
                else if (_eyeExpr && r < 0.46) { dur = 0.19; n = 2; }  // 连眨两下
                _blinkStart = _now;
                _blinkPulses.Add(_now); _blinkDurs.Add(dur);
                for (int bi = 1; bi < n; bi++) { _blinkPulses.Add(_now + dur + 0.12); _blinkDurs.Add(0.15); }
                _nextBlinkAt = _now + 2.2 + _rnd.NextDouble() * 3.3;
            }
            double sy = 1;
            for (int bi = _blinkPulses.Count - 1; bi >= 0; bi--)
            {
                double b2 = (_now - _blinkPulses[bi]) / _blinkDurs[bi];
                if (b2 >= 1.0) { _blinkPulses.RemoveAt(bi); _blinkDurs.RemoveAt(bi); continue; }
                if (b2 >= 0) sy = Math.Min(sy, 1 - 0.94 * Math.Sin(Math.PI * b2));
            }
            sy = sy * (1 - _blanketT) + 0.06 * _blanketT;
            sy *= _exprOpen;
            sy *= 1 - 0.45 * _irrit;
            // v7.1 密码保护不再闭眼, 统一戴眼罩
            _eyeScaleL.ScaleX = _faceEye; _eyeScaleR.ScaleX = _faceEye;
            _eyeScaleL.ScaleY = sy * _faceEye; _eyeScaleR.ScaleY = sy * _faceEye;

            // 烦躁表情 + v8.0 情绪面部(即时交互优先, 情绪在空闲时温和补充)
            double frown = Math.Max(0, Math.Min(1, (_irrit - 0.3) / 0.3));
            double faceFade = 1 - _happy;
            double eb, ef, ea, esw;
            EmotionFace(out eb, out ef, out ea, out esw);
            double emoW = 1 - Math.Min(1, Math.Max(_irrit, _happy)); // 交互越弱, 情绪权重越高
            double browV = Math.Max(_irrit * faceFade, eb * emoW);
            double frownV = Math.Max(frown * faceFade, ef * emoW);
            _browL.Opacity = browV; _browR.Opacity = browV;
            _mouthSmile.Opacity = 1 - frownV; _mouthFrown.Opacity = frownV;
            _anger.Opacity = Math.Max(Math.Max(0, Math.Min(1, (_irrit - 0.25) / 0.3)) * faceFade, ea * emoW);
            double ap = 0.85 + 0.15 * Math.Sin(_now * 10);
            _angerScale.ScaleX = ap; _angerScale.ScaleY = ap;
            _sweat.Opacity = Math.Max(Math.Max(0, Math.Min(1, (_irrit - 0.5) / 0.3)) * 0.9 * faceFade, esw * emoW);
            // v4.1 开心吐小舌头(烦躁时收回)
            _tongue.Opacity = _happy * Math.Max(0, 1 - _irrit * 1.5);

            // 尾巴 v8.0: 情绪修正(愉悦轻快/悲伤低垂慢摆), 即时交互与音乐优先
            _tailWag *= Math.Exp(-dt * 2);
            double emoTailBias = 0, emoTailFreq = 0;
            if (_emotion == 0 && emoW > 0.3) { emoTailBias = 4 * emoW; emoTailFreq = 0.8 * emoW; }       // 愉悦: 上扬+快
            else if (_emotion == 2 && emoW > 0.3) { emoTailBias = -7 * emoW; emoTailFreq = -0.5 * emoW; } // 悲伤: 低垂+慢
            _tailRot.Angle = emoTailBias + (6 + 10 * _irrit + 8 * _happy) * Math.Sin(_now * (1.3 + emoTailFreq + 4 * _irrit + 3 * _happy)) + 10 * _tailWag * Math.Sin(_now * 14)
                + 11.0 * mTailEnv * Math.Sin(_now * 12.6);

            // 键帽气泡
            for (int i = _bubbles.Count - 1; i >= 0; i--)
            {
                var b = _bubbles[i];
                b.Age += dt;
                if (b.Age > 0.95)
                {
                    _bubbleLayer.Children.Remove(b.Node);
                    _bubbles.RemoveAt(i);
                    continue;
                }
                b.VX *= (1 - 1.6 * dt);
                b.VY += 50 * dt;
                b.X += b.VX * dt;
                b.Y += b.VY * dt;
                b.Rot += b.VR * dt;
                Canvas.SetLeft(b.Node, b.X);
                Canvas.SetTop(b.Node, b.Y);
                ((RotateTransform)b.Node.RenderTransform).Angle = b.Rot;
                b.Node.Opacity = b.Age < 0.6 ? 1 : Math.Max(0, 1 - (b.Age - 0.6) / 0.35);
            }

            // v4.2 今日使用电脑时长累计(60秒内有键鼠活动即计入, 跨天清零, 每分钟落盘)
            if (_shotPath == null)
            {
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                if (today != _todayDate) { _todayDate = today; _todayUseSec = 0; }
                if (_now - _lastKeyActivity < 60 || _now - _lastMouseMove < 60) _todayUseSec += dt;
                if (_now > _nextUseSaveAt) { _nextUseSaveAt = _now + 60; SaveSettings(); }
            }

            // 碎碎念(常驻, 不定时; 睡觉时不说)
            if (_shotPath == null && _catState == 0 && _now > _nextMutterAt && _now > _meowUntil
                && _irrit < 0.4 && _grabMode != 2 && _now > _handPetUntil)
            {
                ShowBubble(PickMutter(), 5.0);
                _nextMutterAt = _now + ChatMin[_chatLevel] + _rnd.NextDouble() * (ChatMax[_chatLevel] - ChatMin[_chatLevel]);
            }

            // 喵气泡 v8.0: 弹性入场 + 呼吸浮动 + 淡出
            UpdateMeowAnim();

            // v7.0 音符漂浮 / 眼罩定位 / 落地阴影随模式定位
            UpdateKeyboardRgb(dt);
            UpdateEarRgb(dt);
            UpdateNotes(dt);
            UpdateMask();
            _groundShadow.Margin = _kuro ? new Thickness(73, 321, 0, 0) : new Thickness(102, 333, 0, 0);

            // 调试栏刷新
            if (_debugOn && _now > _nextDebugAt)
            {
                UpdateDebugText();
                _nextDebugAt = _now + 0.25;
            }
        }

        // v9.0 单只爪子的状态机更新: X 临界弹簧 + 敲击相位曲线 + 手腕角度弹簧
        private void UpdatePawPhysics(PawPhysics p, Point target, bool mouseMode, double dt)
        {
            // 模式切换(键盘<->扶鼠标): 触发一次小抬, 让过渡走弧线而非平着滑
            if (mouseMode != p.WasMouse)
            {
                if (p.Phase <= 0.01) { p.Phase = 0.001; p.Dur = 0.16; p.LiftH = 8; p.SqMax = 0.3; }
                p.WasMouse = mouseMode;
            }
            // X: 临界阻尼弹簧(omega=18, k=324, c=36), 水平移动自然加减速
            p.Vx += (-324 * (p.Px - target.X) - 36 * p.Vx) * dt;
            p.Px += p.Vx * dt;
            // 敲击相位单向推进; 触底点(0.55)若有排队则立刻开始下一次敲击
            if (p.Phase > 0)
            {
                p.Phase += dt / p.Dur;
                if (p.Phase >= 0.55 && p.Queued)
                {
                    p.Queued = false;
                    p.Phase = 0.001; p.Dur = 0.16; p.LiftH = 12; p.SqMax = 0.55;
                }
                if (p.Phase >= 1.0) p.Phase = 0.0;
            }
            // 相位曲线 -> Off / Sq / Stretch
            double ph = p.Phase;
            if (ph < 0.3)
            {
                double u = ph / 0.3;
                p.Off = -p.LiftH * Math.Sin(u * Math.PI / 2);        // ease-out 抬爪
                p.Stretch = Math.Abs(p.Off) / p.LiftH * 0.5;
                p.Sq = ph < 0.06 ? 0.15 * (1 - u) : 0.0;             // 起始预备小压(anticipation)
            }
            else if (ph < 0.55)
            {
                double u = (ph - 0.3) / 0.25;
                p.Off = -p.LiftH * Math.Cos(u * Math.PI / 2);        // ease-in 加速落下
                p.Stretch = Math.Abs(p.Off) / p.LiftH * 0.5;
                p.Sq = 0.0;
            }
            else
            {
                double u = (ph - 0.55) / 0.45;
                p.Off = p.LiftH * 0.12 * Math.Sin(u * Math.PI) * Math.Exp(-u * 2); // 触底小反弹
                p.Stretch = 0.0;
                p.Sq = p.SqMax * Math.Exp(-u * 3.2) * Math.Cos(u * Math.PI * 1.2); // 压扁振荡衰减
            }
            // 手腕角度: 扶鼠标固定握姿; 键盘随键位偏移, 弹簧平滑(omega=15, k=225, c=21)
            double angTarget = mouseMode ? -12
                : Math.Max(-11, Math.Min(11, (target.X - p.RestX) * 0.2));
            p.AngV += (-225 * (p.Ang - angTarget) - 21 * p.AngV) * dt;
            p.Ang += p.AngV * dt;
            p.Rot.Angle = p.Ang;
            // 尺寸: 压扁(宽鼓高缩) + 空中拉长(高伸窄), 体积近似守恒
            p.OutW = 32 + 7 * p.Sq - 3 * p.Stretch;
            p.OutH = 30 - 7 * p.Sq + 4 * p.Stretch;
            p.Py = target.Y + p.Off;
        }

        // 高清女仆的手部是独立位图: 复用旧键位弹簧/按压物理, 再映射到女仆键盘盘面。
        private void UpdateMaidHandTransforms()
        {
            UpdateMaidOneHand(_pawPhysL, 176, 318, _maidHandMoveL, _maidHandRotL);
            UpdateMaidOneHand(_pawPhysR, 236, 318, _maidHandMoveR, _maidHandRotR);
        }

        private static void UpdateMaidOneHand(PawPhysics p, double restX, double restY,
            TranslateTransform move, RotateTransform rot)
        {
            if (p == null || move == null || rot == null) return;

            // PawPhysics 使用旧猫组坐标; 先还原到 420x400 根坐标, 再映射到高清键盘行距。
            double rootX = 206 + (p.Px - 206) * CatS;
            double rootY = 312 + (p.Py - 312) * CatS;
            double restRootX = 206 + (restX - 206) * CatS;
            double restRootY = 312 + (restY - 312) * CatS;
            Point mapped = MapMaidDeskPoint(new Point(rootX, rootY));
            Point mappedRest = MapMaidDeskPoint(new Point(restRootX, restRootY));

            // 短袖口素材只能覆盖腕部, 位移必须克制; 主要表现按键下压和小幅找键。
            double x = Math.Max(-9, Math.Min(9, (mapped.X - mappedRest.X) * 0.55));
            double y = Math.Max(-3, Math.Min(9, (mapped.Y - mappedRest.Y) * 0.42));
            double press = Math.Max(-2.2, Math.Min(1.4, p.Off * 0.35));
            move.X = x;
            move.Y = y + press;
            rot.Angle = Math.Max(-6, Math.Min(6, p.Ang * 0.38 + x * 0.18));
        }

        private void UpdateMaidEyeTransforms()
        {
            double x = Math.Max(-3.0, Math.Min(3.0, _gazeX * 0.55));
            double y = Math.Max(-2.0, Math.Min(2.0, _gazeY * 0.35));
            if (_maidEyeMoveL != null) { _maidEyeMoveL.X = x; _maidEyeMoveL.Y = y; }
            if (_maidEyeMoveR != null) { _maidEyeMoveR.X = x; _maidEyeMoveR.Y = y; }
        }

        private void UpdateMaidFx(bool awake)
        {
            if (_maidFx == null) return;
            _maidFx.Visibility = awake ? Visibility.Visible : Visibility.Collapsed;
            for (int i = _maidGlows.Count - 1; i >= 0; i--)
            {
                Rectangle glow = _maidGlows[i].Key;
                double end = _maidGlows[i].Value;
                if (!awake || _now > end)
                {
                    _maidFx.Children.Remove(glow);
                    _maidGlows.RemoveAt(i);
                    continue;
                }
                double remain = Math.Max(0, end - _now);
                double age = 0.24 - remain;
                double env = Math.Min(1, age / 0.035) * Math.Min(1, remain / 0.11);
                glow.Opacity = 0.9 * env;
                ScaleTransform gst = glow.RenderTransform as ScaleTransform;
                if (gst != null)
                {
                    double s = 0.82 + 0.22 * Math.Min(1, age / 0.08);
                    gst.ScaleX = s;
                    gst.ScaleY = s;
                }
            }

            for (int i = _maidRings.Count - 1; i >= 0; i--)
            {
                Ellipse ring = _maidRings[i].Key;
                double end = _maidRings[i].Value;
                if (!awake || _now > end)
                {
                    _maidFx.Children.Remove(ring);
                    _maidRings.RemoveAt(i);
                    continue;
                }
                double t = Math.Max(0, Math.Min(1, (end - _now) / 0.42));
                double age = 1 - t;
                ring.Opacity = 0.95 * t;
                ScaleTransform rst = ring.RenderTransform as ScaleTransform;
                if (rst != null)
                {
                    double s = 0.55 + 1.25 * age;
                    rst.ScaleX = s;
                    rst.ScaleY = s;
                }
            }

            UpdateMaidMouseGlow(_maidMouseGlowL, _maidMouseGlowLUntil);
            UpdateMaidMouseGlow(_maidMouseGlowR, _maidMouseGlowRUntil);
        }

        private void UpdateMaidMouseGlow(Ellipse glow, double until)
        {
            if (glow == null) return;
            double remain = until - _now;
            if (remain <= 0 || _maidMouseReach < 0.25)
            {
                glow.Visibility = Visibility.Collapsed;
                return;
            }
            glow.Visibility = Visibility.Visible;
            double t = Math.Max(0, Math.Min(1, remain / 0.24));
            glow.Opacity = 0.95 * t;
            ScaleTransform mst = glow.RenderTransform as ScaleTransform;
            if (mst != null)
            {
                double s = 0.86 + 0.24 * (1 - t);
                mst.ScaleX = s;
                mst.ScaleY = s;
            }
        }

        // 完整前臂层以肘部为支点旋转；平移只补偿 AI 键盘透视和固定臂长误差，
        // 避免像独立手掌一样大幅滑向键帽。
        private void UpdateMaidForearms(double dt)
        {
            if (!_maid || _maidForearmRotL == null || _maidForearmRotR == null) return;

            bool mouseActive = _now < _mouseActiveUntil && _catState == 0 && !(_privacyProtect && _privacyActive);
            double reachTarget = mouseActive ? 1.0 : 0.0;
            _maidMouseReach += (reachTarget - _maidMouseReach) * (1 - Math.Exp(-dt * 8.0));
            _maidTypePulseL *= Math.Exp(-dt * 10.0);
            _maidTypePulseR *= Math.Exp(-dt * 10.0);

            Point? leftTarget = null;
            double leftMaxAngle = 30, leftMaxScale = 1.28;
            if (_maidMouseReach > 0.42)
            {
                // 画面左侧鼠标；镜像后的小幅位移直接驱动虚拟鼠标。
                _maidMousePos = MaidSrcToRoot(112, 748);
                _maidMousePos.X += _mOffX * 0.55;
                _maidMousePos.Y += _mOffY * 0.28 + 1.0 * _mouseClickV;
                leftTarget = _maidMousePos;
                leftMaxAngle = 54;
                leftMaxScale = 1.55;
            }
            else if (_now < _maidKeyLUntil)
            {
                leftTarget = new Point(_maidKeyL.X, _maidKeyL.Y + 2.3 * _maidTypePulseL);
            }

            Point? rightTarget = null;
            if (_maidMouseReach <= 0.42 && _now < _maidKeyRUntil)
                rightTarget = new Point(_maidKeyR.X, _maidKeyR.Y + 2.3 * _maidTypePulseR);

            double bodyX = _maidSlide != null ? _maidSlide.X : 0;
            double bodyY = _maidSlide != null ? _maidSlide.Y : 0;
            Point elbowL = new Point(48 + 392 * 0.33 + bodyX, 82 + 596 * (300.0 / 909.0) + bodyY);
            Point handL = new Point(48 + 397 * 0.33 + bodyX, 82 + 704 * (300.0 / 909.0) + bodyY);
            Point elbowR = new Point(48 + 638 * 0.33 + bodyX, 82 + 596 * (300.0 / 909.0) + bodyY);
            Point handR = new Point(48 + 616 * 0.33 + bodyX, 82 + 704 * (300.0 / 909.0) + bodyY);

            UpdateOneMaidForearm(
                true, dt, elbowL, handL,
                leftTarget, leftMaxAngle, leftMaxScale,
                ref _maidArmLAngle, ref _maidArmLScale, ref _maidArmLX, ref _maidArmLY,
                _maidForearmScaleL, _maidForearmRotL, _maidForearmMoveL);

            UpdateOneMaidForearm(
                false, dt, elbowR, handR,
                rightTarget, 30, 1.28,
                ref _maidArmRAngle, ref _maidArmRScale, ref _maidArmRX, ref _maidArmRY,
                _maidForearmScaleR, _maidForearmRotR, _maidForearmMoveR);
        }

        private void UpdateOneMaidForearm(
            bool left, double dt, Point elbow, Point restHand, Point? keyRoot,
            double maxAngle, double maxScale,
            ref double smoothAngle, ref double smoothScale, ref double smoothX, ref double smoothY,
            ScaleTransform scale, RotateTransform rot, TranslateTransform move)
        {
            double dx = restHand.X - elbow.X;
            double dy = restHand.Y - elbow.Y;
            double palmLen = Math.Sqrt(dx * dx + dy * dy);
            double ux = dx / palmLen, uy = dy / palmLen;
            // hand 参考点是掌心，补上静止指尖长度作为有效臂长。
            double tipLen = palmLen + 13.9;
            Point restTip = new Point(elbow.X + ux * tipLen, elbow.Y + uy * tipLen);
            double baseAngle = Math.Atan2(restTip.Y - elbow.Y, restTip.X - elbow.X);

            double targetAngle = 0;
            double targetScale = 1.0;
            if (keyRoot.HasValue)
            {
                Point keyPoint = keyRoot.Value;
                Point targetTip = new Point(keyPoint.X + (left ? 1.0 : -1.0), keyPoint.Y + 1.0);
                double aimAngle = Math.Atan2(targetTip.Y - elbow.Y, targetTip.X - elbow.X);
                targetAngle = NormalizeAngleDeg((aimAngle - baseAngle) * 180.0 / Math.PI);
                targetAngle = Math.Max(-maxAngle, Math.Min(maxAngle, targetAngle));

                double targetDist = Math.Sqrt(
                    Math.Pow(targetTip.X - elbow.X, 2) + Math.Pow(targetTip.Y - elbow.Y, 2));
                // 沿臂轴伸展，避免横向平移把手甩离肘部；够鼠标时允许 Q 版适度拉长。
                targetScale = Math.Max(1.0, Math.Min(maxScale, targetDist / tipLen));
            }

            double angleRate = keyRoot.HasValue ? 19.0 : 9.0;
            double scaleRate = keyRoot.HasValue ? 15.0 : 8.0;
            smoothAngle += (targetAngle - smoothAngle) * (1 - Math.Exp(-dt * angleRate));
            smoothScale += (targetScale - smoothScale) * (1 - Math.Exp(-dt * scaleRate));
            smoothX = 0;
            smoothY = 0;

            if (scale != null)
            {
                scale.ScaleY = smoothScale;
                scale.ScaleX = 1.0 + (smoothScale - 1.0) * 0.22;
            }
            rot.Angle = smoothAngle;
            if (move != null)
            {
                move.X = smoothX;
                move.Y = smoothY;
            }
        }

        private static double NormalizeAngleDeg(double deg)
        {
            while (deg > 180) deg -= 360;
            while (deg < -180) deg += 360;
            return deg;
        }

        private void OnFirstRendered(object sender, EventArgs e)
        {
            if (_shotPath == null)
            {
                // 启动后按真实尺寸收回屏幕内(构造期测量不准)
                var wa = SystemParameters.WorkArea;
                bool moved = false;
                if (Top + ActualHeight > wa.Bottom) { Top = Math.Max(SystemParameters.VirtualScreenTop, wa.Bottom - ActualHeight); moved = true; }
                if (Left + ActualWidth > wa.Right) { Left = Math.Max(SystemParameters.VirtualScreenLeft, wa.Right - ActualWidth); moved = true; }
                if (moved) SaveSettings();
                CheckUpdate(true);
                CheckSkinPackUpdates();
                return;
            }
            {
                try
                {
                    if (Environment.GetEnvironmentVariable("DeskCatAiPreset") == "1")
                    {
                        _aiBaseUrl = "https://api.deepseek.com/v1";
                        _aiKey = "sk-test-1234567890";
                        _aiModel = "deepseek-flash";
                    }
                    if (_irritShot) { _irrit = 0.85; }
                    if (_shotState == "manager")
                    {
                        ShowManager();
                        _mgrRun = false;
                        _mgrText.Text = CollectManagerText();
                        _mgrWin.UpdateLayout();
                        var rtbM = new RenderTargetBitmap((int)_mgrWin.Width, (int)_mgrWin.Height, 96, 96, PixelFormats.Pbgra32);
                        rtbM.Render(_mgrWin);
                        var encM = new PngBitmapEncoder();
                        encM.Frames.Add(BitmapFrame.Create(rtbM));
                        using (var fsM = File.Create(_shotPath)) encM.Save(fsM);
                        Close();
                        return;
                    }
                    if (_shotState == "aiconfig")
                    {
                        var cfgWin = BuildAiConfigWindow();
                        cfgWin.WindowStartupLocation = WindowStartupLocation.Manual;
                        cfgWin.Show();
                        cfgWin.UpdateLayout();
                        int cw = (int)Math.Ceiling(cfgWin.Width);
                        int chh = (int)Math.Ceiling(cfgWin.ActualHeight);
                        var rtbA = new RenderTargetBitmap(cw, chh, 96, 96, PixelFormats.Pbgra32);
                        rtbA.Render(cfgWin);
                        var encA = new PngBitmapEncoder();
                        encA.Frames.Add(BitmapFrame.Create(rtbA));
                        using (var fsA = File.Create(_shotPath)) encA.Save(fsA);
                        cfgWin.Close();
                        Close();
                        return;
                    }
                    if (_shotState == "askcfg")
                    {
                        // 验证: 云端模式 + 问答框空输入, 点「问」应路由到 AI 配置窗(ShotNoDialog 不弹窗只写日志)
                        _askMode = 2;
                        _aiBaseUrl = "https://api.deepseek.com/v1";
                        _aiKey = "sk-test";
                        _aiModel = "deepseek-flash";
                        _askBox = new TextBox { Text = "" };
                        SubmitAsk();
                        Close();
                        return;
                    }
                    if (_shotState == "aistore")
                    {
                        // 验证 DPAPI 加解密往返: 打包后清空, 再解密应完整恢复; 且密文不含明文 Key
                        _aiBaseUrl = "https://api.deepseek.com/v1";
                        _aiKey = "sk-secret-ABCDEFGH123456";
                        _aiModel = "deepseek-flash";
                        string packed = PackAiConfig();
                        bool noPlain = !packed.Contains("sk-secret-ABCDEFGH123456");
                        _aiBaseUrl = ""; _aiKey = ""; _aiModel = "";
                        UnpackAiConfig(packed);
                        bool ok = _aiBaseUrl == "https://api.deepseek.com/v1" && _aiKey == "sk-secret-ABCDEFGH123456" && _aiModel == "deepseek-flash";
                        Log("TEST aistore: 往返恢复=" + ok + " 密文不含明文Key=" + noPlain + " packed长度=" + packed.Length);
                        Close();
                        return;
                    }
                    if (_shotState == "aifile")
                    {
                        // 真实文件级往返: 备份用户配置 → 写盘 → 清空 → 重新加载验证恢复 → 还原用户配置
                        string backup = File.Exists(ConfigPath) ? File.ReadAllText(ConfigPath) : null;
                        try
                        {
                            _aiBaseUrl = "https://ark.cn-beijing.volces.com/api/v3";
                            _aiKey = "sk-doubao-test-999";
                            _aiModel = "doubao-seed-evolving";
                            string savedShot = _shotPath; _shotPath = null;
                            SaveSettings();
                            _shotPath = savedShot;
                            string onDisk = File.ReadAllText(ConfigPath);
                            bool hasStore = onDisk.Contains("aistore=");
                            bool noPlain = !onDisk.Contains("sk-doubao-test-999");
                            _aiBaseUrl = ""; _aiKey = ""; _aiModel = "";
                            LoadSettings();
                            bool ok = _aiKey == "sk-doubao-test-999" && _aiBaseUrl.Contains("ark.cn-beijing") && _aiModel == "doubao-seed-evolving";
                            Log("TEST aifile: 重启恢复=" + ok + " 含aistore=" + hasStore + " 无明文Key=" + noPlain);
                        }
                        finally
                        {
                            // 用带 BOM 的 UTF-8 还原, 与程序 SaveSettings 编码一致, 避免改变文件字节
                            if (backup != null) File.WriteAllText(ConfigPath, backup, new UTF8Encoding(true));
                            else if (File.Exists(ConfigPath)) File.Delete(ConfigPath);
                        }
                        Close();
                        return;
                    }
                    if (_shotState == "color" || _shotState == "color1" || _shotState == "color2")
                    {
                        ShowColorPanel(_shotState == "color1" ? 1 : (_shotState == "color2" ? 2 : 0));
                        _colorWin.UpdateLayout();
                        var rtbC = new RenderTargetBitmap((int)_colorWin.Width, (int)_colorWin.Height, 96, 96, PixelFormats.Pbgra32);
                        rtbC.Render(_colorWin);
                        // 贴到浅灰底上, 便于看清圆角与阴影
                        var dv = new DrawingVisual();
                        using (var dc = dv.RenderOpen())
                        {
                            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(238, 239, 242)), null, new Rect(0, 0, rtbC.Width + 24, rtbC.Height + 24));
                            dc.DrawImage(rtbC, new Rect(12, 12, rtbC.Width, rtbC.Height));
                        }
                        var rtbC2 = new RenderTargetBitmap((int)rtbC.Width + 24, (int)rtbC.Height + 24, 96, 96, PixelFormats.Pbgra32);
                        rtbC2.Render(dv);
                        var encC = new PngBitmapEncoder();
                        encC.Frames.Add(BitmapFrame.Create(rtbC2));
                        using (var fsC = File.Create(_shotPath)) encC.Save(fsC);
                        Close();
                        return;
                    }
                    if (_shotState == "desk")
                    {
                        ShowDeskSize();
                        _kbWin.UpdateLayout();
                        var rtbD = new RenderTargetBitmap((int)_kbWin.Width, (int)_kbWin.Height, 96, 96, PixelFormats.Pbgra32);
                        rtbD.Render(_kbWin);
                        var dvD = new DrawingVisual();
                        using (var dcD = dvD.RenderOpen())
                        {
                            dcD.DrawRectangle(new SolidColorBrush(Color.FromRgb(238, 239, 242)), null, new Rect(0, 0, rtbD.Width + 24, rtbD.Height + 24));
                            dcD.DrawImage(rtbD, new Rect(12, 12, rtbD.Width, rtbD.Height));
                        }
                        var rtbD2 = new RenderTargetBitmap((int)rtbD.Width + 24, (int)rtbD.Height + 24, 96, 96, PixelFormats.Pbgra32);
                        rtbD2.Render(dvD);
                        var encD = new PngBitmapEncoder();
                        encD.Frames.Add(BitmapFrame.Create(rtbD2));
                        using (var fsD = File.Create(_shotPath)) encD.Save(fsD);
                        Close();
                        return;
                    }
                    if (_shotState == "quick")
                    {
                        // 验证问答窗快捷设置：输入「变大一些」应识别并弹出大小选项卡片
                        bool handled = TryHandleQuickSetting("变大一些");
                        Log("TEST quick handled=" + handled);
                        if (_quickWin != null)
                        {
                            _quickWin.UpdateLayout();
                            var cardQ = _quickWin.Content as FrameworkElement;
                            if (cardQ != null)
                            {
                                cardQ.Measure(new Size(2000, 2000));
                                cardQ.Arrange(new Rect(0, 0, cardQ.DesiredSize.Width, cardQ.DesiredSize.Height));
                                cardQ.UpdateLayout();
                                int qw = (int)Math.Ceiling(cardQ.DesiredSize.Width);
                                int qh = (int)Math.Ceiling(cardQ.DesiredSize.Height);
                                var rtbQ = new RenderTargetBitmap(qw, qh, 96, 96, PixelFormats.Pbgra32);
                                rtbQ.Render(cardQ);
                                var dvQ = new DrawingVisual();
                                using (var dcQ = dvQ.RenderOpen())
                                {
                                    dcQ.DrawRectangle(new SolidColorBrush(Color.FromRgb(238, 239, 242)), null, new Rect(0, 0, qw, qh));
                                    dcQ.DrawImage(rtbQ, new Rect(0, 0, qw, qh));
                                }
                                var rtbQ2 = new RenderTargetBitmap(qw, qh, 96, 96, PixelFormats.Pbgra32);
                                rtbQ2.Render(dvQ);
                                var encQ = new PngBitmapEncoder();
                                encQ.Frames.Add(BitmapFrame.Create(rtbQ2));
                                using (var fsQ = File.Create(_shotPath)) encQ.Save(fsQ);
                            }
                            _quickWin.Close();
                        }
                        Close();
                        return;
                    }
                    if (_shotState == "menu")
                    {
                        // 内联渲染菜单(垂直 Menu), 复用右键菜单的样式与全部菜单项, 便于离线出图
                        var menu = new Menu { Background = Brushes.Transparent };
                        var ugrid = new FrameworkElementFactory(typeof(System.Windows.Controls.Primitives.UniformGrid));
                        ugrid.SetValue(System.Windows.Controls.Primitives.UniformGrid.RowsProperty, 2);
                        ugrid.SetValue(System.Windows.Controls.Primitives.UniformGrid.ColumnsProperty, 3);
                        menu.ItemsPanel = new ItemsPanelTemplate(ugrid);
                        foreach (object key in _menu.Resources.Keys) menu.Resources[key] = _menu.Resources[key];
                        while (_menu.Items.Count > 0)
                        {
                            object it = _menu.Items[0];
                            _menu.Items.Remove(it);
                            menu.Items.Add(it);
                        }
                        // 顶部问答区(视觉同真实 ContextMenu 头部)
                        var askHeader = new Border
                        {
                            Background = (Brush)_menu.Resources["MmRow"],
                            BorderBrush = (Brush)_menu.Resources["MmRowBorder"],
                            BorderThickness = new Thickness(1),
                            CornerRadius = new CornerRadius(11),
                            Margin = new Thickness(2, 1, 2, 6),
                            Padding = new Thickness(9, 4, 9, 4)
                        };
                        var ag = new Grid();
                        ag.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        ag.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        ag.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        var hint = new TextBlock
                        {
                            Text = "问我问题，或输入「变大一些」快捷设置…",
                            Foreground = (Brush)_menu.Resources["MmMuted"],
                            FontSize = 12, FontFamily = new FontFamily("Microsoft YaHei"),
                            VerticalAlignment = VerticalAlignment.Center
                        };
                        Grid.SetColumn(hint, 0); ag.Children.Add(hint);
                        var sendBtn = new Button { Content = "问", Style = (Style)_menu.Resources["AskCircle"], Margin = new Thickness(6, 0, 0, 0), IsHitTestVisible = false };
                        Grid.SetColumn(sendBtn, 1); ag.Children.Add(sendBtn);
                        var themeBtn = new Button { Content = "◐", Style = (Style)_menu.Resources["AskCircle"], Margin = new Thickness(6, 0, 0, 0), IsHitTestVisible = false };
                        Grid.SetColumn(themeBtn, 2); ag.Children.Add(themeBtn);
                        askHeader.Child = ag;
                        var stack = new StackPanel();
                        if (_askMode != 0) stack.Children.Add(askHeader);
                        stack.Children.Add(menu);
                        var host = new Border
                        {
                            Background = (Brush)_menu.Resources["MmBg"],
                            CornerRadius = new CornerRadius(16),
                            Padding = new Thickness(5, 5, 5, 4),
                            BorderBrush = (Brush)_menu.Resources["MmBorder"],
                            BorderThickness = new Thickness(1),
                            Margin = new Thickness(16, 16, 0, 0),
                            Effect = new DropShadowEffect { BlurRadius = 20, ShadowDepth = 4, Opacity = 0.3 }
                        };
                        host.Child = stack;
                        _root.Children.Add(host);
                    }
                    if (_shotState == "settings")
                    {
                        // 构建父 MenuItem, 把设置子项作为其逻辑子项(Role=Submenu, 渲染真实 Row 样式)
                        var sm = BuildSettingsMenu();
                        var hostItem = new MenuItem { Header = "设置" };
                        foreach (object key in _menu.Resources.Keys) hostItem.Resources[key] = _menu.Resources[key];
                        while (sm.Items.Count > 0)
                        {
                            object it = sm.Items[0]; sm.Items.Remove(it); hostItem.Items.Add(it);
                        }
                        // 连接到可视化树并展开子菜单 Popup
                        var wrap = new Border { Width = 10, Height = 10 };
                        _root.Children.Add(wrap);
                        wrap.Child = hostItem;
                        _root.UpdateLayout();
                        hostItem.IsSubmenuOpen = true;
                        hostItem.UpdateLayout();
                        // 取 Popup 内的卡片 Border 单独渲染(真实 Submenu 行式外观)
                        var popup = hostItem.Template.FindName("PART_Popup", hostItem) as System.Windows.Controls.Primitives.Popup;
                        var card = (popup != null) ? popup.Child as FrameworkElement : null;
                        if (card != null)
                        {
                            card.Measure(new Size(2000, 2000));
                            card.Arrange(new Rect(0, 0, card.DesiredSize.Width, card.DesiredSize.Height));
                            card.UpdateLayout();
                            int cw = (int)Math.Ceiling(card.DesiredSize.Width);
                            int ch = (int)Math.Ceiling(card.DesiredSize.Height);
                            var rtbC = new RenderTargetBitmap(cw, ch, 96, 96, PixelFormats.Pbgra32);
                            rtbC.Render(card);
                            var encC = new PngBitmapEncoder();
                            encC.Frames.Add(BitmapFrame.Create(rtbC));
                            using (var fsC = File.Create(_shotPath)) encC.Save(fsC);
                        }
                        Close();
                        return;
                    }
                    if (_shotState == "sleep") { _catState = 1; _blanketT = 1; }
                    if (_shotState == "pet") { _handPetUntil = _now + 2; }
                    if (_shotState == "pupil") { _keyPupilPulse = 1; _lastKeyActivity = _now; }
                    if (_shotState == "angry" && _kuro) { _kTypeSpan = 9999; _kIrrit = 1; _kLastKey = _now * 1000; }
                    if (Program.ShotMask) { _privacyActive = true; _privacyProtect = true; }
                    if (Program.ShotMusic) _musicActive = true;
                    _mouseActiveUntil = -1;
                    if (_shotState == "mouse")
                    {
                        // 扶鼠标姿态出图: 维持鼠标活跃, 跑足够帧让身体倾斜/手臂平滑到位
                        _mouseActiveUntil = _now + 10;
                        _lastMouseMove = _now;
                        if (_maid)
                        {
                            _mTargetX = _mOffX = -3.5;
                            _maidMouseGlowLUntil = _now + 10;
                        }
                        if (_maidV3)
                        {
                            _mTargetX = _mOffX = -3.5;
                            _mTargetY = _mOffY = 2.0;
                            _v3MouseReach = 1;
                            _v3WorkBlend = 1;
                            _mouseClickV = 0.8;
                            _v3ClickL = 1;
                            _v3WheelDir = -1;
                            _v3WheelEnergy = 1.15;
                            SpawnMaidV3ClickRing(false);
                        }
                        if (_kuro) KuroMouseMove(0.18, 0.5);
                    }
                    if (_shotState == "transition" && _maidV3)
                    {
                        _mouseActiveUntil = _now + 10;
                        _lastMouseMove = _now;
                        _v3MouseReach = 0.48;
                    }
                    if (_shotState == "type")
                    {
                        if (_kuro)
                        {
                            _frameDtOverride = 0.016;
                            for (int i = 0; i < 24; i++) OnRendering(null, EventArgs.Empty);
                            _frameDtOverride = 0;
                            OnKey(0x41); _lastKeyAt = -1; OnKey(0x4B);
                        }
                        else
                        {
                            OnKey(0x41); _lastKeyAt = -1; OnKey(0x4B);
                            if (_maidV3)
                            {
                                _v3PulseL = 1.15;
                                _v3PulseR = 1.05;
                                _v3WorkBlend = 1;
                            }
                        }
                    }
                    // 截图模式下真实时钟几乎不走, 预生成 5 个音符沿上升路径分布, 还原实际漂浮效果
                    if (Program.ShotMusic)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            SpawnNote();
                            var n = _notes[_notes.Count - 1];
                            n.Y = 238 - i * 25;
                            n.Age = i * 0.3;
                        }
                    }
                    _frameDtOverride = 0.016;
                    // 离线出图: 音乐态直接停在"陶醉眯眼"里, 方便比对眼神表情
                    if (Program.ShotMusic) { _mGlazeStart = 0.02; _mGlazeEnd = 6.0; _mGlazeNextAt = 20; }
                    int nfr = ((_kuro || _maid || _maidV3) && _shotState == "type") ? 14 : (_shotState == "transition" ? 1 : (Program.ShotMusic ? 90 : 40));
                    for (int i = 0; i < nfr; i++) { if (_irritShot) _irrit = 0.85; OnRendering(null, EventArgs.Empty); }
                    _frameDtOverride = 0;
                    _root.UpdateLayout();
                    var rtb = new RenderTargetBitmap((int)Math.Ceiling(_root.ActualWidth * _scale), (int)Math.Ceiling(_root.ActualHeight * _scale), 96, 96, PixelFormats.Pbgra32);
                    rtb.Render(_root);
                    var enc = new PngBitmapEncoder();
                    enc.Frames.Add(BitmapFrame.Create(rtb));
                    using (var fs = File.Create(_shotPath)) enc.Save(fs);
                }
                catch (Exception ex)
                {
                    try { File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "deskcat_shot_error.txt"), ex.ToString()); } catch { }
                }
                Close();
            }
        }

        private void OnClosed(object sender, EventArgs e)
        {
            if (_kbHook != IntPtr.Zero) UnhookWindowsHookEx(_kbHook);
            if (_msHook != IntPtr.Zero) UnhookWindowsHookEx(_msHook);
            CompositionTarget.Rendering -= OnRendering;
            if (_weatherTimer != null) _weatherTimer.Stop();
            if (_retryTimer != null) _retryTimer.Stop();
            if (_tray != null) { _tray.Visible = false; _tray.Dispose(); _tray = null; }
            if (_shotPath == null) { SaveSettings(); Log("退出"); }
        }

        // ---------- 日志 ----------
        private static readonly object _logLock = new object();
        private static string LogPath
        {
            get
            {
                string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskCat");
                Directory.CreateDirectory(dir);
                return System.IO.Path.Combine(dir, "log.txt");
            }
        }
        private static void Log(string msg)
        {
            try
            {
                lock (_logLock)
                {
                    var fi = new FileInfo(LogPath);
                    if (fi.Exists && fi.Length > 300000) File.WriteAllText(LogPath, "");
                    File.AppendAllText(LogPath, DateTime.Now.ToString("MM-dd HH:mm:ss") + " " + msg + Environment.NewLine);
                }
            }
            catch { }
        }

        // ---------- 设置 ----------
        private string ConfigPath
        {
            get
            {
                string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskCat");
                Directory.CreateDirectory(dir);
                return System.IO.Path.Combine(dir, "config.txt");
            }
        }

        // 把 AI 三项打包并用 DPAPI(当前用户)加密, 返回 Base64; 无内容返回空串
        private string PackAiConfig()
        {
            if (_aiBaseUrl.Length == 0 && _aiKey.Length == 0 && _aiModel.Length == 0) return "";
            string joined = _aiBaseUrl + '\u0001' + _aiKey + '\u0001' + _aiModel;
            try
            {
                byte[] cipher = ProtectedData.Protect(Encoding.UTF8.GetBytes(joined), null, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(cipher);
            }
            catch (Exception ex) { Log("AI 配置加密失败: " + ex.Message); return ""; }
        }

        // 解密并恢复 AI 三项(DPAPI 绑定当前用户, 换用户/换电脑解不开)
        private void UnpackAiConfig(string stored)
        {
            if (stored.Length == 0) return;
            try
            {
                byte[] plain = ProtectedData.Unprotect(Convert.FromBase64String(stored), null, DataProtectionScope.CurrentUser);
                string[] parts = Encoding.UTF8.GetString(plain).Split('\u0001');
                if (parts.Length >= 3) { _aiBaseUrl = parts[0]; _aiKey = parts[1]; _aiModel = parts[2]; }
            }
            catch (Exception ex) { Log("AI 配置解密失败: " + ex.Message); }
        }

        private void LoadSettings()
        {
            double x = double.NaN, y = double.NaN;
            try
            {
                if (File.Exists(ConfigPath))
                {
                    foreach (var part in File.ReadAllText(ConfigPath, Encoding.UTF8).Split(';'))
                    {
                        int eq = part.IndexOf('=');
                        if (eq <= 0) continue;
                        string k = part.Substring(0, eq).Trim();
                        string v = part.Substring(eq + 1).Trim();
                        double dv;
                        switch (k)
                        {
                            case "x": double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out x); break;
                            case "y": double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out y); break;
                            case "scale": if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv)) _scale = dv; break;
                            case "debug": _debugOn = v == "1"; break;
                            case "skipver": _skipVer = v; break;
                            case "skinseen": _seenSkinPackSig = v; break;
                            case "chip": _chipShow = v != "0"; break;
                            case "wcity": _wCity = v; break;
                            case "wauto": _wAuto = v == "1"; break;
                            case "wgeo": _geoKey = v; break;
                            case "wlat": if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv)) _wLat = dv; break;
                            case "wlon": if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv)) _wLon = dv; break;
                            case "pets": int pv; if (int.TryParse(v, out pv)) _petCount = pv; break;
                            case "skin": if (v.Length > 0) _skin = v; break;
                            case "luoform": _luoHuman = v == "human" || v == "1"; break;
                            case "sleep": int slv; if (int.TryParse(v, out slv)) _sleepIdleSec = Math.Max(0, slv); break;
                            case "chat": int clv; if (int.TryParse(v, out clv)) _chatLevel = Math.Max(0, Math.Min(3, clv)); break;
                            case "irritsec": int irv; if (int.TryParse(v, out irv)) _irritSec = Math.Max(0, irv); break;
                            case "autohidefs": _autoHideFs = v == "1"; break;
                            case "fsbrowser": _hideInBrowserFs = v == "1"; break;
                            case "privprotect": _privacyProtect = v == "1"; break;
                            case "musicgroove": _musicGroove = v == "1"; break;
                            case "eyes": _eyeExpr = v != "0"; break;
                            case "kbskin": int ksv; if (int.TryParse(v, out ksv)) _kbSkin = Math.Max(0, Math.Min(3, ksv)); break;
                            case "menulight": _menuLight = v == "1"; break;
                            case "askmode": int amv; if (int.TryParse(v, out amv)) _askMode = Math.Max(0, Math.Min(2, amv)); break;
                            case "aistore": UnpackAiConfig(v); break;
                            case "kbscale": double kbv; if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out kbv)) _kbScale = Math.Max(0.70, Math.Min(1.32, kbv)); break;
                            case "usedate": _todayDate = v; break;
                            case "usesec": double usv; if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out usv)) _todayUseSec = Math.Max(0, usv); break;
                            case "cffur": _cfFur = ParseHexColor(v); break;
                            case "cfeye": _cfEye = ParseHexColor(v); break;
                            case "cfear": _cfEar = ParseHexColor(v); break;
                            case "tophidden":
                                _topHidden.Clear();
                                foreach (var hk in v.Split(',')) { if (hk.Length > 0) _topHidden.Add(hk.Trim()); }
                                break;
                            case "face":
                                string[] fv = v.Split(',');
                                if (fv.Length >= 4)
                                {
                                    double t1, t2, t3, t4;
                                    if (double.TryParse(fv[0], NumberStyles.Float, CultureInfo.InvariantCulture, out t1)) _faceEye = t1;
                                    if (double.TryParse(fv[1], NumberStyles.Float, CultureInfo.InvariantCulture, out t2)) _faceEar = t2;
                                    if (double.TryParse(fv[2], NumberStyles.Float, CultureInfo.InvariantCulture, out t3)) _faceHead = t3;
                                    if (double.TryParse(fv[3], NumberStyles.Float, CultureInfo.InvariantCulture, out t4)) _faceBody = t4;
                                }
                                break;
                        }
                    }
                    if (!_wAuto && _wCity.Length == 0) _wCity = "苏州";
                }
            }
            catch { }
            if (string.IsNullOrEmpty(_seenSkinPackSig)) _seenSkinPackSig = SkinPackSignature(BuiltinSkinPackEntries());
            var wa = SystemParameters.WorkArea;
            if (double.IsNaN(x) || double.IsNaN(y))
            {
                x = wa.Right - 430 * _scale;
                y = wa.Bottom - 405 * _scale;
            }
            x = Math.Max(SystemParameters.VirtualScreenLeft, Math.Min(x, SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 100));
            y = Math.Max(SystemParameters.VirtualScreenTop, Math.Min(y, SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 80));
            Left = x; Top = y;
        }

        private void SaveSettings()
        {
            if (_shotPath != null) return;   // v7.9 离线出图模式不再改写用户配置
            try
            {
                var sb = new StringBuilder();
                // 贴边探头时窗口在屏幕外, 存的是"点开后"的位置, 免得重启后猫停在屏幕边上
                double saveL = _peekPhase == PeekPhase.Normal ? Left : _peekBaseL;
                double saveT = _peekPhase == PeekPhase.Normal ? Top : _peekBaseT;
                sb.Append(string.Format(CultureInfo.InvariantCulture, "x={0};y={1};scale={2}", saveL, saveT, _scale));
                sb.Append(";debug=" + (_debugOn ? "1" : "0"));
                sb.Append(";skipver=" + _skipVer);
                sb.Append(";skinseen=" + _seenSkinPackSig);
                sb.Append(";chip=" + (_chipShow ? "1" : "0"));
                sb.Append(";wcity=" + _wCity);
                sb.Append(";wauto=" + (_wAuto ? "1" : "0"));
                sb.Append(";wgeo=" + _geoKey);
                sb.Append(";wlat=" + (double.IsNaN(_wLat) ? "" : _wLat.ToString("0.####", CultureInfo.InvariantCulture)));
                sb.Append(";wlon=" + (double.IsNaN(_wLon) ? "" : _wLon.ToString("0.####", CultureInfo.InvariantCulture)));
                sb.Append(";pets=" + _petCount);
                sb.Append(";skin=" + _skin);
                sb.Append(";luoform=" + (_luoHuman ? "human" : "cat"));
                sb.Append(";sleep=" + _sleepIdleSec);
                sb.Append(";chat=" + _chatLevel);
                sb.Append(";irritsec=" + _irritSec);
                sb.Append(";autohidefs=" + (_autoHideFs ? "1" : "0"));
                sb.Append(";fsbrowser=" + (_hideInBrowserFs ? "1" : "0"));
                sb.Append(";privprotect=" + (_privacyProtect ? "1" : "0"));
                sb.Append(";musicgroove=" + (_musicGroove ? "1" : "0"));
                sb.Append(";eyes=" + (_eyeExpr ? "1" : "0"));
                sb.Append(";kbskin=" + _kbSkin);
                sb.Append(";menulight=" + (_menuLight ? "1" : "0"));
                sb.Append(";askmode=" + _askMode);
                string aiPacked = PackAiConfig();
                if (aiPacked.Length > 0) sb.Append(";aistore=" + aiPacked);
                sb.Append(";kbscale=" + _kbScale.ToString("0.###", CultureInfo.InvariantCulture));
                sb.Append(";usedate=" + _todayDate);
                sb.Append(";usesec=" + _todayUseSec.ToString("0", CultureInfo.InvariantCulture));
                sb.Append(";cffur=" + HexColor(_cfFur));
                sb.Append(";cfeye=" + HexColor(_cfEye));
                sb.Append(";cfear=" + HexColor(_cfEar));
                sb.Append(";tophidden=" + string.Join(",", _topHidden));
                sb.Append(";face=" + _faceEye.ToString("0.###", CultureInfo.InvariantCulture) + "," +
                          _faceEar.ToString("0.###", CultureInfo.InvariantCulture) + "," +
                          _faceHead.ToString("0.###", CultureInfo.InvariantCulture) + "," +
                          _faceBody.ToString("0.###", CultureInfo.InvariantCulture));
                File.WriteAllText(ConfigPath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        // hex 颜色(#RRGGBB)与 Color? 互转, 非法返回 null
        private static Color? ParseHexColor(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            string t = v.Trim();
            if (t.StartsWith("#")) t = t.Substring(1);
            if (t.Length != 6) return null;
            try
            {
                byte r = Convert.ToByte(t.Substring(0, 2), 16);
                byte g = Convert.ToByte(t.Substring(2, 2), 16);
                byte b = Convert.ToByte(t.Substring(4, 2), 16);
                return Color.FromRgb(r, g, b);
            }
            catch { return null; }
        }
        private static string HexColor(Color? c)
        {
            if (!c.HasValue) return "";
            return "#" + c.Value.R.ToString("X2") + c.Value.G.ToString("X2") + c.Value.B.ToString("X2");
        }

        private void SetScale(double s)
        {
            _scale = s;
            _layoutScale.ScaleX = s; _layoutScale.ScaleY = s;
            UpdateOverlayLayout();
            if (_peekPhase == PeekPhase.Peek || _peekPhase == PeekPhase.ToPeek) ApplyPeekClip(true);
            SaveSettings();
            SyncMenuChecks();
        }

        private void ResetPosition()
        {
            UpdateLayout();
            // 回到默认位置时退出探头状态, 否则贴边动画会把窗口又拉回屏幕外
            _peekPhase = PeekPhase.Normal; _peekManual = false;
            ApplyPeekClip(false);
            var wa = SystemParameters.WorkArea;
            Left = wa.Right - ActualWidth - 6;
            Top = wa.Bottom - ActualHeight - 2;
            SaveSettings();
        }

        private static string ExePath
        {
            get { return System.Reflection.Assembly.GetExecutingAssembly().Location; }
        }

        private static bool IsAutoStart()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                    return k != null && k.GetValue("DeskCat") != null;
            }
            catch { return false; }
        }

        private static void SetAutoStart(bool on)
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (k == null) return;
                    if (on) k.SetValue("DeskCat", "\"" + ExePath + "\"");
                    else k.DeleteValue("DeskCat", false);
                }
            }
            catch { }
        }
    }
}
