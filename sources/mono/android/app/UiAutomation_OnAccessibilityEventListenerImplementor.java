package mono.android.app;

import android.app.UiAutomation;
import android.view.accessibility.AccessibilityEvent;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class UiAutomation_OnAccessibilityEventListenerImplementor implements IGCUserPeer, UiAutomation.OnAccessibilityEventListener {
    public static final String __md_methods = "n_onAccessibilityEvent:(Landroid/view/accessibility/AccessibilityEvent;)V:GetOnAccessibilityEvent_Landroid_view_accessibility_AccessibilityEvent_Handler:Android.App.UiAutomation+IOnAccessibilityEventListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.UiAutomation+IOnAccessibilityEventListenerImplementor, Mono.Android", UiAutomation_OnAccessibilityEventListenerImplementor.class, __md_methods);
    }

    public UiAutomation_OnAccessibilityEventListenerImplementor() {
        if (getClass() == UiAutomation_OnAccessibilityEventListenerImplementor.class) {
            TypeManager.Activate("Android.App.UiAutomation+IOnAccessibilityEventListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onAccessibilityEvent(AccessibilityEvent accessibilityEvent);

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

    @Override // android.app.UiAutomation.OnAccessibilityEventListener
    public void onAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        n_onAccessibilityEvent(accessibilityEvent);
    }
}
