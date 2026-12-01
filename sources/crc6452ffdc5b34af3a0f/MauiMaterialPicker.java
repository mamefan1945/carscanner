package crc6452ffdc5b34af3a0f;

import android.content.Context;
import android.util.AttributeSet;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiMaterialPicker extends MauiMaterialPickerBase implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MauiMaterialPicker, Microsoft.Maui", MauiMaterialPicker.class, "");
    }

    public MauiMaterialPicker(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == MauiMaterialPicker.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiMaterialPicker, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    @Override // crc6452ffdc5b34af3a0f.MauiMaterialPickerBase, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.MauiMaterialPickerBase, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    public MauiMaterialPicker(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == MauiMaterialPicker.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiMaterialPicker, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public MauiMaterialPicker(Context context) {
        super(context);
        if (getClass() == MauiMaterialPicker.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiMaterialPicker, Microsoft.Maui", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
