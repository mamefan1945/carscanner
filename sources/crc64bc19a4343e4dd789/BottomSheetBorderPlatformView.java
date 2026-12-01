package crc64bc19a4343e4dd789;

import android.content.Context;
import android.util.AttributeSet;
import android.view.MotionEvent;
import crc6452ffdc5b34af3a0f.ContentViewGroup;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class BottomSheetBorderPlatformView extends ContentViewGroup implements IGCUserPeer {
    public static final String __md_methods = "n_onInterceptTouchEvent:(Landroid/view/MotionEvent;)Z:GetOnInterceptTouchEvent_Landroid_view_MotionEvent_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Syncfusion.Maui.Toolkit.BottomSheet.BottomSheetBorderPlatformView, Syncfusion.Maui.Toolkit", BottomSheetBorderPlatformView.class, "n_onInterceptTouchEvent:(Landroid/view/MotionEvent;)Z:GetOnInterceptTouchEvent_Landroid_view_MotionEvent_Handler\n");
    }

    public BottomSheetBorderPlatformView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        if (getClass() == BottomSheetBorderPlatformView.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.BottomSheet.BottomSheetBorderPlatformView, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

    private native boolean n_onInterceptTouchEvent(MotionEvent motionEvent);

    @Override // crc6452ffdc5b34af3a0f.ContentViewGroup, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.ContentViewGroup, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.view.ViewGroup
    public boolean onInterceptTouchEvent(MotionEvent motionEvent) {
        return n_onInterceptTouchEvent(motionEvent);
    }

    public BottomSheetBorderPlatformView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == BottomSheetBorderPlatformView.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.BottomSheet.BottomSheetBorderPlatformView, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public BottomSheetBorderPlatformView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == BottomSheetBorderPlatformView.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.BottomSheet.BottomSheetBorderPlatformView, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    public BottomSheetBorderPlatformView(Context context) {
        super(context);
        if (getClass() == BottomSheetBorderPlatformView.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.BottomSheet.BottomSheetBorderPlatformView, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
