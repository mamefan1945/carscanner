package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class s82 extends er1 {
    public final ThreadLocal d;
    private volatile boolean threadLocalIsSet;

    /* JADX WARN: Illegal instructions before constructor call */
    public s82(Continuation continuation, CoroutineContext coroutineContext) {
        t82 t82Var = t82.INSTANCE;
        super(continuation, coroutineContext.get(t82Var) == null ? coroutineContext.plus(t82Var) : coroutineContext);
        this.d = new ThreadLocal();
        if (continuation.getContext().get(e.Key) instanceof at) {
            return;
        }
        Object objC = b22.c(coroutineContext, null);
        b22.a(coroutineContext, objC);
        f0(coroutineContext, objC);
    }

    @Override // defpackage.er1
    public final void c0() {
        e0();
    }

    public final boolean d0() {
        boolean z = this.threadLocalIsSet && this.d.get() == null;
        this.d.remove();
        return !z;
    }

    public final void e0() {
        if (this.threadLocalIsSet) {
            z91 z91Var = (z91) this.d.get();
            if (z91Var != null) {
                b22.a((CoroutineContext) z91Var.a, z91Var.b);
            }
            this.d.remove();
        }
    }

    public final void f0(CoroutineContext coroutineContext, Object obj) {
        this.threadLocalIsSet = true;
        this.d.set(new z91(coroutineContext, obj));
    }

    @Override // defpackage.er1, defpackage.pn0
    public final void r(Object obj) {
        e0();
        Object objJ = wm3.j(obj);
        Continuation<Object> continuation = this.uCont;
        CoroutineContext context = continuation.getContext();
        Object objC = b22.c(context, null);
        s82 s82VarC = objC != b22.NO_THREAD_ELEMENTS ? ys.c(continuation, context, objC) : null;
        try {
            this.uCont.resumeWith(objJ);
        } finally {
            if (s82VarC == null || s82VarC.d0()) {
                b22.a(context, objC);
            }
        }
    }
}
