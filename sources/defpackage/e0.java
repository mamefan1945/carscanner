package defpackage;

import androidx.concurrent.futures.AbstractResolvableFuture;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e0 {
    public static final e0 b = new e0(new n("Failure occurred while trying to finish a future.", (byte) 1));
    public final Throwable a;

    public e0(Throwable th) {
        boolean z = AbstractResolvableFuture.d;
        th.getClass();
        this.a = th;
    }
}
