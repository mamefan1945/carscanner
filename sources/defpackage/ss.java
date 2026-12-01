package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.coroutines.g;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class ss extends je {
    public final CoroutineContext b;
    public transient Continuation c;

    public ss(Continuation continuation) {
        this(continuation, continuation != null ? continuation.getContext() : null);
    }

    @Override // kotlin.coroutines.Continuation
    public CoroutineContext getContext() {
        CoroutineContext coroutineContext = this.b;
        coroutineContext.getClass();
        return coroutineContext;
    }

    @Override // defpackage.je
    public void l() {
        Unsafe unsafe;
        long j;
        Continuation continuation = this.c;
        if (continuation != null && continuation != this) {
            g gVar = getContext().get(e.Key);
            gVar.getClass();
            oz ozVar = (oz) continuation;
            do {
                unsafe = qb.a;
                j = oz.a;
            } while (unsafe.getObjectVolatile(ozVar, j) == pz.REUSABLE_CLAIMED);
            Object objectVolatile = unsafe.getObjectVolatile(ozVar, j);
            gj gjVar = objectVolatile instanceof gj ? (gj) objectVolatile : null;
            if (gjVar != null) {
                gjVar.r();
            }
        }
        this.c = rp.INSTANCE;
    }

    public ss(Continuation continuation, CoroutineContext coroutineContext) {
        super(continuation);
        this.b = coroutineContext;
    }
}
