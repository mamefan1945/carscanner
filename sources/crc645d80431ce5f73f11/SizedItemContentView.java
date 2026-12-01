package crc645d80431ce5f73f11;

import android.content.Context;
import android.util.AttributeSet;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class SizedItemContentView extends ItemContentView implements IGCUserPeer {
    public static final String __md_methods = "n_onMeasure:(II)V:GetOnMeasure_IIHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Controls.Handlers.Items.SizedItemContentView, Microsoft.Maui.Controls", SizedItemContentView.class, "n_onMeasure:(II)V:GetOnMeasure_IIHandler\n");
    }

    public SizedItemContentView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        if (getClass() == SizedItemContentView.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Handlers.Items.SizedItemContentView, Microsoft.Maui.Controls", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

    private native void n_onMeasure(int i, int i2);

    @Override // crc645d80431ce5f73f11.ItemContentView, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc645d80431ce5f73f11.ItemContentView, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // crc645d80431ce5f73f11.ItemContentView, android.view.View
    public void onMeasure(int i, int i2) {
        n_onMeasure(i, i2);
    }

    public SizedItemContentView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == SizedItemContentView.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Handlers.Items.SizedItemContentView, Microsoft.Maui.Controls", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    public SizedItemContentView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == SizedItemContentView.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Handlers.Items.SizedItemContentView, Microsoft.Maui.Controls", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public SizedItemContentView(Context context) {
        super(context);
        if (getClass() == SizedItemContentView.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Handlers.Items.SizedItemContentView, Microsoft.Maui.Controls", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
