package defpackage;

import androidx.tracing.Trace;
import com.bumptech.glide.Glide;
import com.bumptech.glide.module.AppGlideModule;
import com.bumptech.glide.util.GlideSuppliers;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jk1 implements GlideSuppliers.GlideSupplier {
    public boolean a;
    public final /* synthetic */ Glide b;
    public final /* synthetic */ List c;
    public final /* synthetic */ AppGlideModule d;

    public jk1(Glide glide, List list, AppGlideModule appGlideModule) {
        this.b = glide;
        this.c = list;
        this.d = appGlideModule;
    }

    @Override // com.bumptech.glide.util.GlideSuppliers.GlideSupplier
    public final Object get() {
        if (this.a) {
            my1.k("Recursive Registry initialization! In your AppGlideModule and LibraryGlideModules, Make sure you're using the provided Registry rather calling glide.getRegistry()!");
            return null;
        }
        Trace.beginSection("Glide registry");
        this.a = true;
        try {
            return kk1.a(this.b, this.c, this.d);
        } finally {
            this.a = false;
            Trace.endSection();
        }
    }
}
