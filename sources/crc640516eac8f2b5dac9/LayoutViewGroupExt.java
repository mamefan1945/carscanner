package crc640516eac8f2b5dac9;

import android.content.Context;
import android.graphics.Canvas;
import android.util.AttributeSet;
import android.view.MotionEvent;
import android.view.accessibility.AccessibilityManager;
import crc6452ffdc5b34af3a0f.LayoutViewGroup;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class LayoutViewGroupExt extends LayoutViewGroup implements IGCUserPeer, AccessibilityManager.AccessibilityStateChangeListener {
    public static final String __md_methods = "n_dispatchDraw:(Landroid/graphics/Canvas;)V:GetDispatchDraw_Landroid_graphics_Canvas_Handler\nn_dispatchHoverEvent:(Landroid/view/MotionEvent;)Z:GetDispatchHoverEvent_Landroid_view_MotionEvent_Handler\nn_onSizeChanged:(IIII)V:GetOnSizeChanged_IIIIHandler\nn_onMeasure:(II)V:GetOnMeasure_IIHandler\nn_onLayout:(ZIIII)V:GetOnLayout_ZIIIIHandler\nn_onInterceptTouchEvent:(Landroid/view/MotionEvent;)Z:GetOnInterceptTouchEvent_Landroid_view_MotionEvent_Handler\nn_onDetachedFromWindow:()V:GetOnDetachedFromWindowHandler\nn_requestLayout:()V:GetRequestLayoutHandler\nn_onAccessibilityStateChanged:(Z)V:GetOnAccessibilityStateChanged_ZHandler:Android.Views.Accessibility.AccessibilityManager+IAccessibilityStateChangeListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Syncfusion.Maui.Toolkit.Platform.LayoutViewGroupExt, Syncfusion.Maui.Toolkit", LayoutViewGroupExt.class, __md_methods);
    }

    public LayoutViewGroupExt(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        if (getClass() == LayoutViewGroupExt.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Platform.LayoutViewGroupExt, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

    private native void n_dispatchDraw(Canvas canvas);

    private native boolean n_dispatchHoverEvent(MotionEvent motionEvent);

    private native void n_onAccessibilityStateChanged(boolean z);

    private native void n_onDetachedFromWindow();

    private native boolean n_onInterceptTouchEvent(MotionEvent motionEvent);

    private native void n_onLayout(boolean z, int i, int i2, int i3, int i4);

    private native void n_onMeasure(int i, int i2);

    private native void n_onSizeChanged(int i, int i2, int i3, int i4);

    private native void n_requestLayout();

    @Override // android.view.ViewGroup, android.view.View
    public void dispatchDraw(Canvas canvas) {
        n_dispatchDraw(canvas);
    }

    @Override // android.view.ViewGroup, android.view.View
    public boolean dispatchHoverEvent(MotionEvent motionEvent) {
        return n_dispatchHoverEvent(motionEvent);
    }

    @Override // crc6452ffdc5b34af3a0f.LayoutViewGroup, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.LayoutViewGroup, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.view.accessibility.AccessibilityManager.AccessibilityStateChangeListener
    public void onAccessibilityStateChanged(boolean z) {
        n_onAccessibilityStateChanged(z);
    }

    @Override // crc6452ffdc5b34af3a0f.LayoutViewGroup, android.view.ViewGroup, android.view.View
    public void onDetachedFromWindow() {
        n_onDetachedFromWindow();
    }

    @Override // android.view.ViewGroup
    public boolean onInterceptTouchEvent(MotionEvent motionEvent) {
        return n_onInterceptTouchEvent(motionEvent);
    }

    @Override // crc6452ffdc5b34af3a0f.LayoutViewGroup, android.view.ViewGroup, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        n_onLayout(z, i, i2, i3, i4);
    }

    @Override // crc6452ffdc5b34af3a0f.LayoutViewGroup, android.view.View
    public void onMeasure(int i, int i2) {
        n_onMeasure(i, i2);
    }

    @Override // android.view.View
    public void onSizeChanged(int i, int i2, int i3, int i4) {
        n_onSizeChanged(i, i2, i3, i4);
    }

    @Override // android.view.View, android.view.ViewParent
    public void requestLayout() {
        n_requestLayout();
    }

    public LayoutViewGroupExt(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == LayoutViewGroupExt.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Platform.LayoutViewGroupExt, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public LayoutViewGroupExt(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == LayoutViewGroupExt.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Platform.LayoutViewGroupExt, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    public LayoutViewGroupExt(Context context) {
        super(context);
        if (getClass() == LayoutViewGroupExt.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Platform.LayoutViewGroupExt, Syncfusion.Maui.Toolkit", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
