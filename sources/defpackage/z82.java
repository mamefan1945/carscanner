package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class z82 extends at {
    public static final z82 INSTANCE = new z82();

    @Override // defpackage.at
    public final void F(CoroutineContext coroutineContext, Runnable runnable) {
        hx.INSTANCE.b.c(runnable, true, true);
    }

    @Override // defpackage.at
    public final at H(int i) {
        uy1.b(i);
        return i >= f12.MAX_POOL_SIZE ? this : super.H(i);
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        hx.INSTANCE.b.c(runnable, true, false);
    }

    @Override // defpackage.at
    public final String toString() {
        return "Dispatchers.IO";
    }
}
