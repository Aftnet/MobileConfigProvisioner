using Android.Runtime;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.DependencyInjection;
using MvvmCross.Navigation;
using MvvmCross.Platforms.Android.Hosting;
using MvvmCross.Platforms.Android.Views;
using Provisioner.Android.Services;
using Provisioner.Shared.Services;
using Serilog;
using System.Diagnostics.CodeAnalysis;
using static Java.Util.ServiceLoader;

namespace Provisioner.Android;

[Application]
[RequiresUnreferencedCode("")]
public class MainApplication : MvxAndroidApplication
{
    public MainApplication(IntPtr javaReference, JniHandleOwnership transfer)
    : base(javaReference, transfer) { }

    public override void OnCreate()
    {
        base.OnCreate();
        MvxAndroidHostBuilder.CreateBuilder(this)
            .StartWith<Shared.ViewModels.Main>()
            .ConfigureServices(services =>
            {
                services.AddSingleton<IProfileDecoder, ProfileDecoder>();
                services.AddSingleton<IProfilePicker>(new ProfilePicker(ApplicationContext));
                services.AddSingleton<IWifiProvisioner>(new WifiProvisioner(ApplicationContext));
                //services.AddTransient<MvxNavigationService>();
                services.AddLogging(l => l.AddSerilog());
                services.AddMvxViewModels(typeof(Shared.ViewModels.Main).Assembly);
                services.AddMvxAndroidViews(typeof(MainApplication).Assembly);
            })
            .Build()
            .Start()
            .GetAwaiter()
            .GetResult();
    }
}