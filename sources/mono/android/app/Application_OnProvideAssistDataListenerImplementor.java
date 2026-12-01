package mono.android.app;

import android.app.Activity;
import android.app.Application;
import android.os.Bundle;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Application_OnProvideAssistDataListenerImplementor implements IGCUserPeer, Application.OnProvideAssistDataListener {
    public static final String __md_methods = "n_onProvideAssistData:(Landroid/app/Activity;Landroid/os/Bundle;)V:GetOnProvideAssistData_Landroid_app_Activity_Landroid_os_Bundle_Handler:Android.App.Application+IOnProvideAssistDataListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.Application+IOnProvideAssistDataListenerImplementor, Mono.Android", Application_OnProvideAssistDataListenerImplementor.class, __md_methods);
    }

    public Application_OnProvideAssistDataListenerImplementor() {
        if (getClass() == Application_OnProvideAssistDataListenerImplementor.class) {
            TypeManager.Activate("Android.App.Application+IOnProvideAssistDataListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onProvideAssistData(Activity activity, Bundle bundle);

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

    @Override // android.app.Application.OnProvideAssistDataListener
    public void onProvideAssistData(Activity activity, Bundle bundle) {
        n_onProvideAssistData(activity, bundle);
    }
}
