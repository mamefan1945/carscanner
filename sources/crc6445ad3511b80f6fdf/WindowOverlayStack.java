package crc6445ad3511b80f6fdf;

import android.content.Context;
import android.util.AttributeSet;
import android.view.KeyEvent;
import android.view.MotionEvent;
import android.widget.FrameLayout;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WindowOverlayStack extends FrameLayout implements IGCUserPeer {
    public static final String __md_methods = "n_dispatchKeyEvent:(Landroid/view/KeyEvent;)Z:GetDispatchKeyEvent_Landroid_view_KeyEvent_Handler\nn_dispatchTouchEvent:(Landroid/view/MotionEvent;)Z:GetDispatchTouchEvent_Landroid_view_MotionEvent_Handler\nn_onAttachedToWindow:()V:GetOnAttachedToWindowHandler\nn_onDetachedFromWindow:()V:GetOnDetachedFromWindowHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Syncfusion.Maui.Toolkit.Internals.WindowOverlayStack, Syncfusion.Maui.Toolkit", WindowOverlayStack.class, __md_methods);
    }

    public WindowOverlayStack(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        if (getClass() == WindowOverlayStack.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.WindowOverlayStack, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

    private native boolean n_dispatchKeyEvent(KeyEvent keyEvent);

    private native boolean n_dispatchTouchEvent(MotionEvent motionEvent);

    private native void n_onAttachedToWindow();

    private native void n_onDetachedFromWindow();

    @Override // android.view.ViewGroup, android.view.View
    public boolean dispatchKeyEvent(KeyEvent keyEvent) {
        return n_dispatchKeyEvent(keyEvent);
    }

    @Override // android.view.ViewGroup, android.view.View
    public boolean dispatchTouchEvent(MotionEvent motionEvent) {
        return n_dispatchTouchEvent(motionEvent);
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

    @Override // android.view.ViewGroup, android.view.View
    public void onAttachedToWindow() {
        n_onAttachedToWindow();
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onDetachedFromWindow() {
        n_onDetachedFromWindow();
    }

    public WindowOverlayStack(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == WindowOverlayStack.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.WindowOverlayStack, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    public WindowOverlayStack(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == WindowOverlayStack.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.WindowOverlayStack, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public WindowOverlayStack(Context context) {
        super(context);
        if (getClass() == WindowOverlayStack.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Internals.WindowOverlayStack, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
