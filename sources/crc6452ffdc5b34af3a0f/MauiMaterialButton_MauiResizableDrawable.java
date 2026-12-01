package crc6452ffdc5b34af3a0f;

import android.graphics.drawable.Drawable;
import android.graphics.drawable.LayerDrawable;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiMaterialButton_MauiResizableDrawable extends LayerDrawable implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MauiMaterialButton+MauiResizableDrawable, Microsoft.Maui", MauiMaterialButton_MauiResizableDrawable.class, "");
    }

    public MauiMaterialButton_MauiResizableDrawable(Drawable[] drawableArr) {
        super(drawableArr);
        if (getClass() == MauiMaterialButton_MauiResizableDrawable.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiMaterialButton+MauiResizableDrawable, Microsoft.Maui", "Android.Graphics.Drawables.Drawable[], Mono.Android", this, new Object[]{drawableArr});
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
}
