package crc6452ffdc5b34af3a0f;

import android.content.Context;
import android.view.ContextThemeWrapper;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiMaterialContextThemeWrapper extends ContextThemeWrapper implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MauiMaterialContextThemeWrapper, Microsoft.Maui", MauiMaterialContextThemeWrapper.class, "");
    }

    public MauiMaterialContextThemeWrapper(Context context, int i) {
        super(context, i);
        if (getClass() == MauiMaterialContextThemeWrapper.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiMaterialContextThemeWrapper, Microsoft.Maui", "Android.Content.Context, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, Integer.valueOf(i)});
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
