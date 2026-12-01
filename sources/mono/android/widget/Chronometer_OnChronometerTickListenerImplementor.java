package mono.android.widget;

import android.widget.Chronometer;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Chronometer_OnChronometerTickListenerImplementor implements IGCUserPeer, Chronometer.OnChronometerTickListener {
    public static final String __md_methods = "n_onChronometerTick:(Landroid/widget/Chronometer;)V:GetOnChronometerTick_Landroid_widget_Chronometer_Handler:Android.Widget.Chronometer+IOnChronometerTickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Widget.Chronometer+IOnChronometerTickListenerImplementor, Mono.Android", Chronometer_OnChronometerTickListenerImplementor.class, __md_methods);
    }

    public Chronometer_OnChronometerTickListenerImplementor() {
        if (getClass() == Chronometer_OnChronometerTickListenerImplementor.class) {
            TypeManager.Activate("Android.Widget.Chronometer+IOnChronometerTickListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onChronometerTick(Chronometer chronometer);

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

    @Override // android.widget.Chronometer.OnChronometerTickListener
    public void onChronometerTick(Chronometer chronometer) {
        n_onChronometerTick(chronometer);
    }
}
