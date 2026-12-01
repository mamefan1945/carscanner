package crc646d6c741326b53b9d;

import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class OnScreenResultListener implements IGCUserPeer, androidx.car.app.OnScreenResultListener {
    public static final String __md_methods = "n_onScreenResult:(Ljava/lang/Object;)V:GetOnScreenResult_Ljava_lang_Object_Handler:AndroidX.Car.App.IOnScreenResultListenerInvoker, Xamarin.AndroidX.Car.App.App\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.AndroidAuto.OnScreenResultListener, CarScannerMaui.Droid", OnScreenResultListener.class, __md_methods);
    }

    public OnScreenResultListener() {
        if (getClass() == OnScreenResultListener.class) {
            TypeManager.Activate("CarScannerMaui.Droid.AndroidAuto.OnScreenResultListener, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_onScreenResult(Object obj);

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

    @Override // androidx.car.app.OnScreenResultListener
    public void onScreenResult(Object obj) {
        n_onScreenResult(obj);
    }
}
