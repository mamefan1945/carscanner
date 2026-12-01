package defpackage;

import androidx.work.impl.utils.futures.AbstractFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o {
    public static final o b = new o(new n("Failure occurred while trying to finish a future.", (byte) 0));
    public final Throwable a;

    public o(Throwable th) {
        boolean z = AbstractFuture.d;
        th.getClass();
        this.a = th;
    }
}
