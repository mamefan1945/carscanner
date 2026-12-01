package mono.android.view;

import android.view.FrameMetrics;
import android.view.Window;
import android.view.Window$OnFrameMetricsAvailableListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Window_OnFrameMetricsAvailableListenerImplementor implements IGCUserPeer, Window$OnFrameMetricsAvailableListener {
    public static final String __md_methods = "n_onFrameMetricsAvailable:(Landroid/view/Window;Landroid/view/FrameMetrics;I)V:GetOnFrameMetricsAvailable_Landroid_view_Window_Landroid_view_FrameMetrics_IHandler:Android.Views.Window+IOnFrameMetricsAvailableListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.Window+IOnFrameMetricsAvailableListenerImplementor, Mono.Android", Window_OnFrameMetricsAvailableListenerImplementor.class, __md_methods);
    }

    public Window_OnFrameMetricsAvailableListenerImplementor() {
        if (getClass() == Window_OnFrameMetricsAvailableListenerImplementor.class) {
            TypeManager.Activate("Android.Views.Window+IOnFrameMetricsAvailableListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onFrameMetricsAvailable(Window window, FrameMetrics frameMetrics, int i);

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

    public void onFrameMetricsAvailable(Window window, FrameMetrics frameMetrics, int i) {
        n_onFrameMetricsAvailable(window, frameMetrics, i);
    }
}
