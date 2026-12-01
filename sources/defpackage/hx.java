package defpackage;

import java.util.concurrent.Executor;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class hx extends f70 {
    public static final hx INSTANCE;
    public ot b;

    static {
        int i = f12.CORE_POOL_SIZE;
        int i2 = f12.MAX_POOL_SIZE;
        long j = f12.IDLE_WORKER_KEEP_ALIVE_NS;
        String str = f12.DEFAULT_SCHEDULER_NAME;
        hx hxVar = new hx();
        hxVar.b = new ot(i, i2, j, str);
        INSTANCE = hxVar;
    }

    @Override // defpackage.at
    public final void F(CoroutineContext coroutineContext, Runnable runnable) {
        ot.i(this.b, runnable, 2);
    }

    @Override // defpackage.at
    public final at H(int i) {
        uy1.b(1);
        return 1 >= f12.CORE_POOL_SIZE ? this : super.H(1);
    }

    @Override // defpackage.f70
    public final Executor I() {
        return this.b;
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        throw new UnsupportedOperationException("Dispatchers.Default cannot be closed");
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        ot.i(this.b, runnable, 6);
    }

    @Override // defpackage.at
    public final String toString() {
        return "Dispatchers.Default";
    }
}
