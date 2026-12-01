package crc648e35430423bd4943;

import android.content.Context;
import android.opengl.GLSurfaceView;
import android.util.AttributeSet;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class SKGLSurfaceView extends GLSurfaceView implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("SkiaSharp.Views.Android.SKGLSurfaceView, SkiaSharp.Views.Android", SKGLSurfaceView.class, "");
    }

    public SKGLSurfaceView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == SKGLSurfaceView.class) {
            TypeManager.Activate("SkiaSharp.Views.Android.SKGLSurfaceView, SkiaSharp.Views.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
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

    public SKGLSurfaceView(Context context) {
        super(context);
        if (getClass() == SKGLSurfaceView.class) {
            TypeManager.Activate("SkiaSharp.Views.Android.SKGLSurfaceView, SkiaSharp.Views.Android", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
