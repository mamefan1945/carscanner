package defpackage;

import java.util.concurrent.CancellationException;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class rz extends b12 {
    public int resumeMode;

    public rz(int i) {
        super(0L, false);
        this.resumeMode = i;
    }

    public abstract Continuation e();

    public Throwable i(Object obj) {
        sp spVar = obj instanceof sp ? (sp) obj : null;
        if (spVar != null) {
            return spVar.cause;
        }
        return null;
    }

    public final void k(Throwable th) {
        et.a(new vt("Fatal exception in coroutines machinery for " + this + ". Please read KDoc to 'handleFatalException' method and report this incident to maintainers", th), e().getContext());
    }

    public Object l() {
        return qb.a.getObjectVolatile(this, gj.e);
    }

    @Override // java.lang.Runnable
    public final void run() {
        try {
            Continuation continuationE = e();
            continuationE.getClass();
            oz ozVar = (oz) continuationE;
            Continuation<Object> continuation = ozVar.continuation;
            Object obj = ozVar.countOrElement;
            CoroutineContext context = continuation.getContext();
            Object objC = b22.c(context, obj);
            fn0 fn0Var = null;
            s82 s82VarC = objC != b22.NO_THREAD_ELEMENTS ? ys.c(continuation, context, objC) : null;
            try {
                CoroutineContext context2 = continuation.getContext();
                Object objL = l();
                Throwable thI = i(objL);
                if (thI == null) {
                    int i = this.resumeMode;
                    boolean z = true;
                    if (i != 1 && i != 2) {
                        z = false;
                    }
                    if (z) {
                        fn0Var = (fn0) context2.get(fn0.Key);
                    }
                }
                if (fn0Var != null && !fn0Var.a()) {
                    CancellationException cancellationExceptionQ = fn0Var.q();
                    c(cancellationExceptionQ);
                    continuation.resumeWith(d72.h(cancellationExceptionQ));
                } else if (thI != null) {
                    continuation.resumeWith(new rl1(thI));
                } else {
                    continuation.resumeWith(j(objL));
                }
            } finally {
                if (s82VarC == null || s82VarC.d0()) {
                    b22.a(context, objC);
                }
            }
        } catch (nz e) {
            et.a(e.a, e().getContext());
        } catch (Throwable th) {
            k(th);
        }
    }

    public void c(CancellationException cancellationException) {
    }

    public Object j(Object obj) {
        return obj;
    }
}
