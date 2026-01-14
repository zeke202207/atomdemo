using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Language;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace AvaloniaApplication2
{
    public partial class App : Application
    {
        /// <summary>
        /// 应用初始化方法，在框架启动初期执行，用于配置UI组件库（AtomUI）及基础初始化逻辑
        /// </summary>
        public override void Initialize()
        {
            base.Initialize();
            // 初始化AtomUI组件库，配置主题、语言、字体及桌面控件支持
            this.UseAtomUI(builder =>
            {
                builder.WithDefaultLanguageVariant(LanguageVariant.zh_CN);
                builder.WithDefaultTheme(IThemeManager.DEFAULT_THEME_ID);
                builder.UseAlibabaSansFont();
                builder.UseDesktopControls();
                builder.UseDesktopDataGrid();
                builder.UseDesktopColorPicker();
            });
        }


        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}