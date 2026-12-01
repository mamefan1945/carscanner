package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.d;
import kotlin.coroutines.e;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract /* synthetic */ class oh {
    public static rx1 a(CoroutineScope coroutineScope, CoroutineContext coroutineContext, tt ttVar, Function2 function2, int i) {
        if ((i & 1) != 0) {
            coroutineContext = h.INSTANCE;
        }
        if ((i & 2) != 0) {
            ttVar = tt.DEFAULT;
        }
        CoroutineContext coroutineContextB = ys.b(coroutineScope, coroutineContext);
        ttVar.getClass();
        rx1 br0Var = ttVar == tt.LAZY ? new br0(coroutineContextB, function2) : new rx1(coroutineContextB, true);
        br0Var.b0(ttVar, br0Var, function2);
        return br0Var;
    }

    public static final Object b(CoroutineContext coroutineContext, Function2 function2, Continuation continuation) throws Throwable {
        Unsafe unsafe;
        long j;
        CoroutineContext context = continuation.getContext();
        CoroutineContext coroutineContextPlus = !((Boolean) coroutineContext.fold(Boolean.FALSE, new ip((byte) 2))).booleanValue() ? context.plus(coroutineContext) : ys.a(context, coroutineContext, false);
        in0.b(coroutineContextPlus);
        if (coroutineContextPlus == context) {
            er1 er1Var = new er1(continuation, coroutineContextPlus);
            return vo.p(er1Var, true, er1Var, function2);
        }
        d dVar = e.Key;
        if (im0.c(coroutineContextPlus.get(dVar), context.get(dVar))) {
            s82 s82Var = new s82(continuation, coroutineContextPlus);
            CoroutineContext coroutineContext2 = s82Var.c;
            Object objC = b22.c(coroutineContext2, null);
            try {
                return vo.p(s82Var, true, s82Var, function2);
            } finally {
                b22.a(coroutineContext2, objC);
            }
        }
        qz qzVar = new qz(continuation, coroutineContextPlus);
        try {
            pz.a(w82.INSTANCE, pl0.v(pl0.d(qzVar, qzVar, function2)));
            do {
                unsafe = qb.a;
                j = qz.d;
                int intVolatile = unsafe.getIntVolatile(qzVar, j);
                if (intVolatile != 0) {
                    if (intVolatile != 2) {
                        my1.k("Already suspended");
                        return null;
                    }
                    Object objA = qn0.a(qzVar.G());
                    if (objA instanceof sp) {
                        throw ((sp) objA).cause;
                    }
                    return objA;
                }
            } while (!unsafe.compareAndSwapInt(qzVar, j, 0, 1));
            return qt.COROUTINE_SUSPENDED;
        } catch (Throwable th) {
            Throwable th2 = th;
            if (th2 instanceof nz) {
                th2 = ((nz) th2).a;
            }
            qzVar.resumeWith(new rl1(th2));
            throw th2;
        }
    }
}
