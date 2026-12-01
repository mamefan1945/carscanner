package crc64b5e713d400f589b7;

import android.content.Context;
import com.microsoft.maui.PlatformDrawable;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiDrawable extends PlatformDrawable implements IGCUserPeer {
    public static final String __md_methods = "n_updateClipPath:(II)V:GetUpdateClipPath_IIHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Graphics.MauiDrawable, Microsoft.Maui", MauiDrawable.class, __md_methods);
    }

    public MauiDrawable(Context context) {
        super(context);
        if (getClass() == MauiDrawable.class) {
            TypeManager.Activate("Microsoft.Maui.Graphics.MauiDrawable, Microsoft.Maui", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }

    private native void n_updateClipPath(int i, int i2);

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

    @Override // com.microsoft.maui.PlatformDrawable
    public void updateClipPath(int i, int i2) {
        n_updateClipPath(i, i2);
    }
}
