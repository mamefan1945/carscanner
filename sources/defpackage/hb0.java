package defpackage;

import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.model.ModelLoader;
import com.bumptech.glide.signature.ObjectKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hb0 implements ModelLoader {
    @Override // com.bumptech.glide.load.model.ModelLoader
    public final ModelLoader.LoadData buildLoadData(Object obj, int i, int i2, Options options) {
        fb0 fb0Var = (fb0) obj;
        return new ModelLoader.LoadData(new ObjectKey(Integer.toString(fb0Var.a) + fb0Var.b + String.valueOf(fb0Var.c) + fb0Var.d.toString()), new gb0(fb0Var));
    }

    @Override // com.bumptech.glide.load.model.ModelLoader
    public final boolean handles(Object obj) {
        return true;
    }
}
