package defpackage;

import android.content.Context;
import android.net.ConnectivityManager;
import com.bumptech.glide.util.GlideSuppliers;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uv1 implements GlideSuppliers.GlideSupplier {
    public final /* synthetic */ Context a;

    public uv1(Context context) {
        this.a = context;
    }

    @Override // com.bumptech.glide.util.GlideSuppliers.GlideSupplier
    public final Object get() {
        return (ConnectivityManager) this.a.getSystemService("connectivity");
    }
}
