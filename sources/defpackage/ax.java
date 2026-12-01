package defpackage;

import java.util.concurrent.Executor;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ax extends f70 implements Executor {
    public static final ax INSTANCE = new ax();
    public static final at b;

    static {
        z82 z82Var = z82.INSTANCE;
        int i = o02.a;
        if (64 >= i) {
            i = 64;
        }
        b = z82Var.H(pw2.n(i, 12, "kotlinx.coroutines.io.parallelism"));
    }

    @Override // defpackage.at
    public final void F(CoroutineContext coroutineContext, Runnable runnable) {
        b.F(coroutineContext, runnable);
    }

    @Override // defpackage.at
    public final at H(int i) {
        return z82.INSTANCE.H(1);
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        throw new IllegalStateException("Cannot be invoked on Dispatchers.IO");
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        b.dispatch(coroutineContext, runnable);
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        dispatch(h.INSTANCE, runnable);
    }

    @Override // defpackage.at
    public final String toString() {
        return "Dispatchers.IO";
    }

    @Override // defpackage.f70
    public final Executor I() {
        return this;
    }
}
