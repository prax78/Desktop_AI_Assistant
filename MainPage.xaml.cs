using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;

namespace Desktop_Assistant
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
#if WINDOWS
            blazorWebView.HandlerChanged += async (_, _) =>
            {
                if (blazorWebView.Handler?.PlatformView is WebView2 webView2)
                {
                    while (webView2.CoreWebView2 == null)
                    {
                        await Task.Delay(100);
                    }

                    await webView2.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
                            window.scrollToBottom = function () {
                                setTimeout(() => {
                                    const chatWindow = document.querySelector('.chat-window');
                                    if (chatWindow) {
                                        chatWindow.scrollTop = chatWindow.scrollHeight;
                                        console.log('Scrolled to bottom');
                                    }
                                }, 100);
                            };
                            window.scrollReady = true;
                        ");


                }
            };
#endif


        }

    }
}