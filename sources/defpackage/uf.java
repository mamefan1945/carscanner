package defpackage;

import java.util.concurrent.locks.LockSupport;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class uf extends k {
    public final Thread d;
    public final m60 e;

    public uf(CoroutineContext coroutineContext, Thread thread, m60 m60Var) {
        super(coroutineContext, true);
        this.d = thread;
        this.e = m60Var;
    }

    @Override // defpackage.pn0
    public final void p(Object obj) {
        Thread threadCurrentThread = Thread.currentThread();
        Thread thread = this.d;
        if (im0.c(threadCurrentThread, thread)) {
            return;
        }
        LockSupport.unpark(thread);
    }
}
