using Android.App;
using Android.Content.PM;
using Android.OS;
using Plugin.NFC;

namespace Watchman
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, 
              ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
              LaunchMode = LaunchMode.SingleTop)]
    [IntentFilter(new[] { Android.Nfc.NfcAdapter.ActionNdefDiscovered }, Categories = new[] { Android.Content.Intent.CategoryDefault })]
    [IntentFilter(new[] { Android.Nfc.NfcAdapter.ActionTagDiscovered }, Categories = new[] { Android.Content.Intent.CategoryDefault })]
    [IntentFilter(new[] { Android.Nfc.NfcAdapter.ActionTechDiscovered }, Categories = new[] { Android.Content.Intent.CategoryDefault })]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            
            // Initialize NFC
            CrossNFC.Init(this);
        }

        protected override void OnResume()
        {
            base.OnResume();
            
            // Start NFC listening when activity resumes
            CrossNFC.OnResume();
        }

        protected override void OnNewIntent(Android.Content.Intent? intent)
        {
            base.OnNewIntent(intent);
            
            // Handle NFC intents
            CrossNFC.OnNewIntent(intent);
        }
    }
}
