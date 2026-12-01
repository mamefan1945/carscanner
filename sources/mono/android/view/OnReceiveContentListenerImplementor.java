package mono.android.view;

import android.view.ContentInfo;
import android.view.OnReceiveContentListener;
import android.view.View;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class OnReceiveContentListenerImplementor implements IGCUserPeer, OnReceiveContentListener {
    public static final String __md_methods = "n_onReceiveContent:(Landroid/view/View;Landroid/view/ContentInfo;)Landroid/view/ContentInfo;:GetOnReceiveContent_Landroid_view_View_Landroid_view_ContentInfo_Handler:Android.Views.IOnReceiveContentListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.IOnReceiveContentListenerImplementor, Mono.Android", OnReceiveContentListenerImplementor.class, __md_methods);
    }

    public OnReceiveContentListenerImplementor() {
        if (getClass() == OnReceiveContentListenerImplementor.class) {
            TypeManager.Activate("Android.Views.IOnReceiveContentListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native ContentInfo n_onReceiveContent(View view, ContentInfo contentInfo);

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

    public ContentInfo onReceiveContent(View view, ContentInfo contentInfo) {
        return n_onReceiveContent(view, contentInfo);
    }
}
