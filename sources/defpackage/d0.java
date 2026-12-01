package defpackage;

import androidx.concurrent.futures.AbstractResolvableFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d0 {
    public static final d0 c;
    public static final d0 d;
    public final boolean a;
    public final Throwable b;

    static {
        if (AbstractResolvableFuture.d) {
            d = null;
            c = null;
        } else {
            d = new d0(null, false);
            c = new d0(null, true);
        }
    }

    public d0(Throwable th, boolean z) {
        this.a = z;
        this.b = th;
    }
}
