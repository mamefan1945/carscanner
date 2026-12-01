package defpackage;

import androidx.work.impl.utils.futures.AbstractFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m {
    public static final m c;
    public static final m d;
    public final boolean a;
    public final Throwable b;

    static {
        if (AbstractFuture.d) {
            d = null;
            c = null;
        } else {
            d = new m(null, false);
            c = new m(null, true);
        }
    }

    public m(Throwable th, boolean z) {
        this.a = z;
        this.b = th;
    }
}
