package crc646d6c741326b53b9d;

import android.content.Intent;
import androidx.car.app.Screen;
import androidx.car.app.Session;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleObserver;
import androidx.lifecycle.q;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AASession extends Session implements IGCUserPeer, LifecycleObserver {
    public static final String __md_methods = "n_onCreateScreen:(Landroid/content/Intent;)Landroidx/car/app/Screen;:GetOnCreateScreen_Landroid_content_Intent_Handler\nn_OnCreate:()V:__export__\nn_OnStart:()V:__export__\nn_OnResume:()V:__export__\nn_OnPause:()V:__export__\nn_OnStop:()V:__export__\nn_OnDestroy:()V:__export__\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.AndroidAuto.AASession, CarScannerMaui.Droid", AASession.class, __md_methods);
    }

    public AASession() {
        if (getClass() == AASession.class) {
            TypeManager.Activate("CarScannerMaui.Droid.AndroidAuto.AASession, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_OnCreate();

    private native void n_OnDestroy();

    private native void n_OnPause();

    private native void n_OnResume();

    private native void n_OnStart();

    private native void n_OnStop();

    private native Screen n_onCreateScreen(Intent intent);

    @q(Lifecycle.Event.ON_CREATE)
    public void OnCreate() {
        n_OnCreate();
    }

    @q(Lifecycle.Event.ON_DESTROY)
    public void OnDestroy() {
        n_OnDestroy();
    }

    @q(Lifecycle.Event.ON_PAUSE)
    public void OnPause() {
        n_OnPause();
    }

    @q(Lifecycle.Event.ON_RESUME)
    public void OnResume() {
        n_OnResume();
    }

    @q(Lifecycle.Event.ON_START)
    public void OnStart() {
        n_OnStart();
    }

    @q(Lifecycle.Event.ON_STOP)
    public void OnStop() {
        n_OnStop();
    }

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

    @Override // androidx.car.app.Session
    public Screen onCreateScreen(Intent intent) {
        return n_onCreateScreen(intent);
    }
}
