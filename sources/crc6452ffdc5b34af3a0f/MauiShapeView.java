package crc6452ffdc5b34af3a0f;

import android.content.Context;
import android.util.AttributeSet;
import crc643f2b18b2570eaa5a.PlatformGraphicsView;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiShapeView extends PlatformGraphicsView implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MauiShapeView, Microsoft.Maui", MauiShapeView.class, "");
    }

    public MauiShapeView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        if (getClass() == MauiShapeView.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiShapeView, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

    @Override // crc643f2b18b2570eaa5a.PlatformGraphicsView, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc643f2b18b2570eaa5a.PlatformGraphicsView, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    public MauiShapeView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == MauiShapeView.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiShapeView, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    public MauiShapeView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == MauiShapeView.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiShapeView, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public MauiShapeView(Context context) {
        super(context);
        if (getClass() == MauiShapeView.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiShapeView, Microsoft.Maui", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
