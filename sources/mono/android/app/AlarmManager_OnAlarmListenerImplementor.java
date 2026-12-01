package mono.android.app;

import android.app.AlarmManager$OnAlarmListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AlarmManager_OnAlarmListenerImplementor implements IGCUserPeer, AlarmManager$OnAlarmListener {
    public static final String __md_methods = "n_onAlarm:()V:GetOnAlarmHandler:Android.App.AlarmManager+IOnAlarmListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.AlarmManager+IOnAlarmListenerImplementor, Mono.Android", AlarmManager_OnAlarmListenerImplementor.class, __md_methods);
    }

    public AlarmManager_OnAlarmListenerImplementor() {
        if (getClass() == AlarmManager_OnAlarmListenerImplementor.class) {
            TypeManager.Activate("Android.App.AlarmManager+IOnAlarmListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onAlarm();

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

    public void onAlarm() {
        n_onAlarm();
    }
}
