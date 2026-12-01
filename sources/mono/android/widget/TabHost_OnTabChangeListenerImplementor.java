package mono.android.widget;

import android.widget.TabHost;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TabHost_OnTabChangeListenerImplementor implements IGCUserPeer, TabHost.OnTabChangeListener {
    public static final String __md_methods = "n_onTabChanged:(Ljava/lang/String;)V:GetOnTabChanged_Ljava_lang_String_Handler:Android.Widget.TabHost+IOnTabChangeListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Widget.TabHost+IOnTabChangeListenerImplementor, Mono.Android", TabHost_OnTabChangeListenerImplementor.class, __md_methods);
    }

    public TabHost_OnTabChangeListenerImplementor() {
        if (getClass() == TabHost_OnTabChangeListenerImplementor.class) {
            TypeManager.Activate("Android.Widget.TabHost+IOnTabChangeListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onTabChanged(String str);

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

    @Override // android.widget.TabHost.OnTabChangeListener
    public void onTabChanged(String str) {
        n_onTabChanged(str);
    }
}
