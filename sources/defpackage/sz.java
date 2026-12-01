package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class sz {
    public static final int MODE_ATOMIC = 0;
    public static final int MODE_CANCELLABLE = 1;
    public static final int MODE_CANCELLABLE_REUSABLE = 2;
    public static final int MODE_UNDISPATCHED = 4;
    public static final int MODE_UNINITIALIZED = -1;

    public static final void a(gj gjVar, Continuation continuation, boolean z) {
        Object objL = gjVar.l();
        Throwable thI = gjVar.i(objL);
        Object rl1Var = thI != null ? new rl1(thI) : gjVar.j(objL);
        if (!z) {
            continuation.resumeWith(rl1Var);
            return;
        }
        continuation.getClass();
        oz ozVar = (oz) continuation;
        Continuation<Object> continuation2 = ozVar.continuation;
        Object obj = ozVar.countOrElement;
        CoroutineContext context = continuation2.getContext();
        Object objC = b22.c(context, obj);
        s82 s82VarC = objC != b22.NO_THREAD_ELEMENTS ? ys.c(continuation2, context, objC) : null;
        try {
            ozVar.continuation.resumeWith(rl1Var);
        } finally {
            if (s82VarC == null || s82VarC.d0()) {
                b22.a(context, objC);
            }
        }
    }
}
