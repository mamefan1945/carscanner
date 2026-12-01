package crc6452ffdc5b34af3a0f;

import android.content.Context;
import android.util.AttributeSet;
import com.google.android.material.progressindicator.CircularProgressIndicator;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MaterialActivityIndicator extends CircularProgressIndicator implements IGCUserPeer {
    public static final String __md_methods = "n_onMeasure:(II)V:GetOnMeasure_IIHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MaterialActivityIndicator, Microsoft.Maui", MaterialActivityIndicator.class, "n_onMeasure:(II)V:GetOnMeasure_IIHandler\n");
    }

    public MaterialActivityIndicator(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        if (getClass() == MaterialActivityIndicator.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MaterialActivityIndicator, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new Object[]{context, attributeSet, Integer.valueOf(i)});
        }
    }

    private native void n_onMeasure(int i, int i2);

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

    @Override // com.google.android.material.progressindicator.BaseProgressIndicator, android.widget.ProgressBar, android.view.View
    public void onMeasure(int i, int i2) {
        n_onMeasure(i, i2);
    }

    public MaterialActivityIndicator(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        if (getClass() == MaterialActivityIndicator.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MaterialActivityIndicator, Microsoft.Maui", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new Object[]{context, attributeSet});
        }
    }

    public MaterialActivityIndicator(Context context) {
        super(context);
        if (getClass() == MaterialActivityIndicator.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MaterialActivityIndicator, Microsoft.Maui", "Android.Content.Context, Mono.Android", this, new Object[]{context});
        }
    }
}
