package crc64b5e713d400f589b7;

import android.graphics.Shader;
import android.graphics.drawable.ShapeDrawable;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class RadialGradientShaderFactory extends ShapeDrawable.ShaderFactory implements IGCUserPeer {
    public static final String __md_methods = "n_resize:(II)Landroid/graphics/Shader;:GetResize_IIHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Graphics.RadialGradientShaderFactory, Microsoft.Maui", RadialGradientShaderFactory.class, "n_resize:(II)Landroid/graphics/Shader;:GetResize_IIHandler\n");
    }

    public RadialGradientShaderFactory() {
        if (getClass() == RadialGradientShaderFactory.class) {
            TypeManager.Activate("Microsoft.Maui.Graphics.RadialGradientShaderFactory, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    private native Shader n_resize(int i, int i2);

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

    @Override // android.graphics.drawable.ShapeDrawable.ShaderFactory
    public Shader resize(int i, int i2) {
        return n_resize(i, i2);
    }
}
