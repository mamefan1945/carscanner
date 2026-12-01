package mono.android.webkit;

import android.graphics.Picture;
import android.webkit.WebView;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WebView_PictureListenerImplementor implements IGCUserPeer, WebView.PictureListener {
    public static final String __md_methods = "n_onNewPicture:(Landroid/webkit/WebView;Landroid/graphics/Picture;)V:GetOnNewPicture_Landroid_webkit_WebView_Landroid_graphics_Picture_Handler:Android.Webkit.WebView+IPictureListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Webkit.WebView+IPictureListenerImplementor, Mono.Android", WebView_PictureListenerImplementor.class, __md_methods);
    }

    public WebView_PictureListenerImplementor() {
        if (getClass() == WebView_PictureListenerImplementor.class) {
            TypeManager.Activate("Android.Webkit.WebView+IPictureListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onNewPicture(WebView webView, Picture picture);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.webkit.WebView.PictureListener
    public void onNewPicture(WebView webView, Picture picture) {
        n_onNewPicture(webView, picture);
    }
}
