package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class pz {
    public static final i02 a = new i02("UNDEFINED");
    public static final i02 REUSABLE_CLAIMED = new i02("REUSABLE_CLAIMED");

    public static final void a(Object obj, Continuation continuation) {
        if (!(continuation instanceof oz)) {
            continuation.resumeWith(obj);
            return;
        }
        oz ozVar = (oz) continuation;
        Throwable thA = sl1.a(obj);
        Object spVar = thA == null ? obj : new sp(thA, false);
        if (c(ozVar.dispatcher, ozVar.continuation.getContext())) {
            ozVar._state = spVar;
            ozVar.resumeMode = 1;
            b(ozVar.dispatcher, ozVar.continuation.getContext(), ozVar);
            return;
        }
        d22.INSTANCE.getClass();
        m60 m60VarA = d22.a();
        if (m60VarA.b >= 4294967296L) {
            ozVar._state = spVar;
            ozVar.resumeMode = 1;
            m60VarA.J(ozVar);
            return;
        }
        m60VarA.K(true);
        try {
            fn0 fn0Var = (fn0) ozVar.continuation.getContext().get(fn0.Key);
            if (fn0Var == null || fn0Var.a()) {
                Continuation<Object> continuation2 = ozVar.continuation;
                Object obj2 = ozVar.countOrElement;
                CoroutineContext context = continuation2.getContext();
                Object objC = b22.c(context, obj2);
                s82 s82VarC = objC != b22.NO_THREAD_ELEMENTS ? ys.c(continuation2, context, objC) : null;
                try {
                    ozVar.continuation.resumeWith(obj);
                    if (s82VarC == null || s82VarC.d0()) {
                        b22.a(context, objC);
                    }
                } catch (Throwable th) {
                    if (s82VarC == null || s82VarC.d0()) {
                        b22.a(context, objC);
                    }
                    throw th;
                }
            } else {
                ozVar.resumeWith(d72.h(fn0Var.q()));
            }
            while (m60VarA.M()) {
            }
        } catch (Throwable th2) {
            try {
                ozVar.k(th2);
            } finally {
                m60VarA.I(true);
            }
        }
    }

    public static final void b(at atVar, CoroutineContext coroutineContext, Runnable runnable) {
        try {
            atVar.dispatch(coroutineContext, runnable);
        } catch (Throwable th) {
            throw new nz(th, atVar, coroutineContext);
        }
    }

    public static final boolean c(at atVar, CoroutineContext coroutineContext) throws nz {
        try {
            return atVar.G(coroutineContext);
        } catch (Throwable th) {
            throw new nz(th, atVar, coroutineContext);
        }
    }
}
