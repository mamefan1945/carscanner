package defpackage;

import android.util.Log;
import android.view.ViewGroup;
import android.webkit.RenderProcessGoneDetail;
import android.webkit.WebResourceRequest;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import java.util.Locale;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fy2 extends WebViewClient {
    public final /* synthetic */ zy2 a;

    public /* synthetic */ fy2(zy2 zy2Var) {
        Objects.requireNonNull(zy2Var);
        this.a = zy2Var;
    }

    @Override // android.webkit.WebViewClient
    public final void onLoadResource(WebView webView, String str) {
        int i = zy2.d;
        if (str == null || !str.startsWith("consent://")) {
            return;
        }
        this.a.b.c(str);
    }

    @Override // android.webkit.WebViewClient
    public final void onPageFinished(WebView webView, String str) {
        zy2 zy2Var = this.a;
        if (zy2Var.c) {
            return;
        }
        Log.d("UserMessagingPlatform", "Wall html loaded.");
        zy2Var.c = true;
    }

    @Override // android.webkit.WebViewClient
    public final void onReceivedError(WebView webView, int i, String str, String str2) {
        j03 j03Var = this.a.b;
        Locale locale = Locale.US;
        j03Var.g.b(new xb3(2, "WebResourceError(" + i + ", " + str2 + "): " + str));
    }

    @Override // android.webkit.WebViewClient
    public final boolean onRenderProcessGone(WebView webView, RenderProcessGoneDetail renderProcessGoneDetail) {
        if (webView == null) {
            return true;
        }
        String str = true != renderProcessGoneDetail.didCrash() ? "was stopped by system" : "crashed";
        Log.w("UserMessagingPlatform", "WebView render process " + str + ". Renderer priority at exit: " + renderProcessGoneDetail.rendererPriorityAtExit());
        ViewGroup viewGroup = (ViewGroup) webView.getParent();
        if (viewGroup != null) {
            viewGroup.removeView(webView);
        }
        webView.destroy();
        return true;
    }

    @Override // android.webkit.WebViewClient
    public final boolean shouldOverrideUrlLoading(WebView webView, WebResourceRequest webResourceRequest) {
        String string = webResourceRequest.getUrl().toString();
        int i = zy2.d;
        if (string == null || !string.startsWith("consent://")) {
            return false;
        }
        this.a.b.c(string);
        return true;
    }

    @Override // android.webkit.WebViewClient
    public final boolean shouldOverrideUrlLoading(WebView webView, String str) {
        int i = zy2.d;
        if (str == null || !str.startsWith("consent://")) {
            return false;
        }
        this.a.b.c(str);
        return true;
    }
}
