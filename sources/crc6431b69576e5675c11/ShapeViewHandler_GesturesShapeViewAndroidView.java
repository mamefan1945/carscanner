package crc6431b69576e5675c11;

import android.content.Context;
import android.util.AttributeSet;
import android.view.MotionEvent;
import crc6452ffdc5b34af3a0f.MauiShapeView;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ShapeViewHandler_GesturesShapeViewAndroidView extends MauiShapeView implements IGCUserPeer {
    public static final String __md_methods = "n_dispatchTouchEvent:(Landroid/view/MotionEvent;)Z:GetDispatchTouchEvent_Landroid_view_MotionEvent_Handler\nn_dispatchGenericMotionEvent:(Landroid/view/MotionEvent;)Z:GetDispatchGenericMotionEvent_Landroid_view_MotionEvent_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("MR.Gestures.Handlers.ShapeViewHandler+GesturesShapeViewAndroidView, MR.Gestures", ShapeViewHandler_GesturesShapeViewAndroidView.class, "n_dispatchTouchEvent:(Landroid/view/MotionEvent;)Z:GetDispatchTouchEvent_Landroid_view_MotionEvent_Handler\nn_dispatchGenericMotionEvent:(Landroid/view/MotionEvent;)Z:GetDispatchGenericMotionEvent_Landroid_view_MotionEvent_Handler\n");
    }

    public ShapeViewHandler_GesturesShapeViewAndroidView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        if (getClass() == ShapeViewHandler_GesturesShapeViewAndroidView.class) {
            TypeManager.Activate("MR.Gestures.Handlers.ShapeViewHandler+GesturesShapeViewAndroidView, MR.Gestures", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

    private native boolean n_dispatchGenericMotionEvent(MotionEvent motionEvent);

    private native boolean n_dispatchTouchEvent(MotionEvent motionEvent);

    @Override // android.view.View
    public boolean dispatchGenericMotionEvent(MotionEvent motionEvent) {
        return n_dispatchGenericMotionEvent(motionEvent);
    }

    @Override // android.view.View
    public boolean dispatchTouchEvent(MotionEvent motionEvent) {
        return n_dispatchTouchEvent(motionEvent);
    }

    @Override // crc6452ffdc5b34af3a0f.MauiShapeView, crc643f2b18b2570eaa5a.PlatformGraphicsView, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.MauiShapeView, crc643f2b18b2570eaa5a.PlatformGraphicsView, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    public ShapeViewHandler_GesturesShapeViewAndroidView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == ShapeViewHandler_GesturesShapeViewAndroidView.class) {
            TypeManager.Activate("MR.Gestures.Handlers.ShapeViewHandler+GesturesShapeViewAndroidView, MR.Gestures", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    public ShapeViewHandler_GesturesShapeViewAndroidView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == ShapeViewHandler_GesturesShapeViewAndroidView.class) {
            TypeManager.Activate("MR.Gestures.Handlers.ShapeViewHandler+GesturesShapeViewAndroidView, MR.Gestures", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public ShapeViewHandler_GesturesShapeViewAndroidView(Context context) {
        super(context);
        if (getClass() == ShapeViewHandler_GesturesShapeViewAndroidView.class) {
            TypeManager.Activate("MR.Gestures.Handlers.ShapeViewHandler+GesturesShapeViewAndroidView, MR.Gestures", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
