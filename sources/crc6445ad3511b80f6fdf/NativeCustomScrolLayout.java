package crc6445ad3511b80f6fdf;

import android.content.Context;
import android.util.AttributeSet;
import android.view.MotionEvent;
import crc6452ffdc5b34af3a0f.MauiScrollView;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class NativeCustomScrolLayout extends MauiScrollView implements IGCUserPeer {
    public static final String __md_methods = "n_onTouchEvent:(Landroid/view/MotionEvent;)Z:GetOnTouchEvent_Landroid_view_MotionEvent_Handler\nn_onGenericMotionEvent:(Landroid/view/MotionEvent;)Z:GetOnGenericMotionEvent_Landroid_view_MotionEvent_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Syncfusion.Maui.Toolkit.Internals.NativeCustomScrolLayout, Syncfusion.Maui.Toolkit", NativeCustomScrolLayout.class, __md_methods);
    }

    public NativeCustomScrolLayout(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == NativeCustomScrolLayout.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.NativeCustomScrolLayout, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    private native boolean n_onGenericMotionEvent(MotionEvent motionEvent);

    private native boolean n_onTouchEvent(MotionEvent motionEvent);

    @Override // crc6452ffdc5b34af3a0f.MauiScrollView, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.MauiScrollView, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // androidx.core.widget.NestedScrollView, android.view.View
    public boolean onGenericMotionEvent(MotionEvent motionEvent) {
        return n_onGenericMotionEvent(motionEvent);
    }

    @Override // crc6452ffdc5b34af3a0f.MauiScrollView, androidx.core.widget.NestedScrollView, android.view.View
    public boolean onTouchEvent(MotionEvent motionEvent) {
        return n_onTouchEvent(motionEvent);
    }

    public NativeCustomScrolLayout(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == NativeCustomScrolLayout.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.NativeCustomScrolLayout, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public NativeCustomScrolLayout(Context context) {
        super(context);
        if (getClass() == NativeCustomScrolLayout.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.NativeCustomScrolLayout, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
