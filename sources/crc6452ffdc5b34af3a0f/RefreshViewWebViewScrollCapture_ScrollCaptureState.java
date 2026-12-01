package crc6452ffdc5b34af3a0f;

import android.webkit.JavascriptInterface;
import com.microsoft.maui.RefreshViewJavaScriptInterface;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class RefreshViewWebViewScrollCapture_ScrollCaptureState extends RefreshViewJavaScriptInterface implements IGCUserPeer {
    public static final String __md_methods = "n_setCanScrollUp:(Z)V:GetSetCanScrollUp_ZHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.RefreshViewWebViewScrollCapture+ScrollCaptureState, Microsoft.Maui", RefreshViewWebViewScrollCapture_ScrollCaptureState.class, __md_methods);
    }

    public RefreshViewWebViewScrollCapture_ScrollCaptureState() {
        if (getClass() == RefreshViewWebViewScrollCapture_ScrollCaptureState.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.RefreshViewWebViewScrollCapture+ScrollCaptureState, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    private native void n_setCanScrollUp(boolean z);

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

    @Override // com.microsoft.maui.RefreshViewJavaScriptInterface
    @JavascriptInterface
    public void setCanScrollUp(boolean z) {
        n_setCanScrollUp(z);
    }
}
