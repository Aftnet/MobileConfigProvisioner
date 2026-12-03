using Android.Content;
using Android.Views;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Hosting;
using MvvmCross.Platforms.Android.Presenters.Attributes;
using MvvmCross.Platforms.Android.Views;
using Provisioner.Android.Services;
using Provisioner.Shared.Services;
using System.Diagnostics.CodeAnalysis;

namespace Provisioner.Android.Views
{
    [MvxActivityPresentation]
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    [RequiresUnreferencedCode("")]
    public class Main : MvxActivity<Shared.ViewModels.Main>, View.IOnApplyWindowInsetsListener
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            
            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.activity_main);
            var toolBar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(Resource.Id.toolbar)!;
            SetSupportActionBar(toolBar);

            foreach (var i in new[] { Resource.Id.toolbar, Resource.Id.pickProfileButton })
            {
                var view = FindViewById<View>(i)!;
                view.SetOnApplyWindowInsetsListener(this);
            }

            using (var set = CreateBindingSet())
            {
                set.Bind(FindViewById<Button>(Resource.Id.pickProfileButton)).To(d => d.PickProfile);
            }
        }

        public WindowInsets OnApplyWindowInsets(View v, WindowInsets insets)
        {
            if (v.Id == Resource.Id.toolbar)
            {
                var insetMetrics = insets.GetInsetsIgnoringVisibility(WindowInsets.Type.StatusBars());
                v.LayoutParameters!.Height += insetMetrics.Top;
                v.SetPadding(insetMetrics.Left, insetMetrics.Top, insetMetrics.Right, insetMetrics.Bottom);
            }
            else if(v.Id == Resource.Id.pickProfileButton)
            {
                var insetMetrics = insets.GetInsetsIgnoringVisibility(WindowInsets.Type.NavigationBars());
                var layoutParams = v.LayoutParameters as LinearLayout.LayoutParams;
                layoutParams?.BottomMargin = insetMetrics.Bottom;
            }

            return WindowInsets.Consumed;
        }

        protected override void OnStart()
        {
            base.OnStart();

            var profilePicker = MvxHost.Current?.Services.GetRequiredService<IProfilePicker>() as ProfilePicker ?? throw new ApplicationException();
            profilePicker.Activity = this;
            var wifiProvisioner = MvxHost.Current?.Services.GetRequiredService<IWifiProvisioner>() as WifiProvisioner ?? throw new ApplicationException();
            wifiProvisioner.Activity = this;
        }

        protected override void OnStop()
        {
            var profilePicker = MvxHost.Current?.Services.GetRequiredService<IProfilePicker>() as ProfilePicker ?? throw new ApplicationException();
            profilePicker.Activity = null;
            var wifiProvisioner = MvxHost.Current?.Services.GetRequiredService<IWifiProvisioner>() as WifiProvisioner ?? throw new ApplicationException();
            wifiProvisioner.Activity = null;

            base.OnStop();
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
        {
            var profilePicker = MvxHost.Current?.Services.GetRequiredService<IProfilePicker>() as ProfilePicker ?? throw new ApplicationException();
            profilePicker.OnActivityResult(requestCode, resultCode, data);
            var wifiProvisioner = MvxHost.Current?.Services.GetRequiredService<IWifiProvisioner>() as WifiProvisioner ?? throw new ApplicationException();
            wifiProvisioner.OnActivityResult(requestCode, resultCode, data);

            base.OnActivityResult(requestCode, resultCode, data);
        }
    }
}
