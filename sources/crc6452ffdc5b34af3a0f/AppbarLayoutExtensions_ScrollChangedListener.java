package crc6452ffdc5b34af3a0f;

import android.view.ViewTreeObserver;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AppbarLayoutExtensions_ScrollChangedListener implements IGCUserPeer, ViewTreeObserver.OnScrollChangedListener {
    public static final String __md_methods = "n_onScrollChanged:()V:GetOnScrollChangedHandler:Android.Views.ViewTreeObserver+IOnScrollChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.AppbarLayoutExtensions+ScrollChangedListener, Microsoft.Maui", AppbarLayoutExtensions_ScrollChangedListener.class, "n_onScrollChanged:()V:GetOnScrollChangedHandler:Android.Views.ViewTreeObserver+IOnScrollChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n");
    }

    public AppbarLayoutExtensions_ScrollChangedListener() {
        if (getClass() == AppbarLayoutExtensions_ScrollChangedListener.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.AppbarLayoutExtensions+ScrollChangedListener, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    private native void n_onScrollChanged();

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

    @Override // android.view.ViewTreeObserver.OnScrollChangedListener
    public void onScrollChanged() {
        n_onScrollChanged();
    }
}
