package mono.android.view;

import android.graphics.Rect;
import android.view.Window$OnRestrictedCaptionAreaChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Window_OnRestrictedCaptionAreaChangedListenerImplementor implements IGCUserPeer, Window$OnRestrictedCaptionAreaChangedListener {
    public static final String __md_methods = "n_onRestrictedCaptionAreaChanged:(Landroid/graphics/Rect;)V:GetOnRestrictedCaptionAreaChanged_Landroid_graphics_Rect_Handler:Android.Views.Window+IOnRestrictedCaptionAreaChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.Window+IOnRestrictedCaptionAreaChangedListenerImplementor, Mono.Android", Window_OnRestrictedCaptionAreaChangedListenerImplementor.class, __md_methods);
    }

    public Window_OnRestrictedCaptionAreaChangedListenerImplementor() {
        if (getClass() == Window_OnRestrictedCaptionAreaChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Views.Window+IOnRestrictedCaptionAreaChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onRestrictedCaptionAreaChanged(Rect rect);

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

    public void onRestrictedCaptionAreaChanged(Rect rect) {
        n_onRestrictedCaptionAreaChanged(rect);
    }
}
