package defpackage;

import java.io.Serializable;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract /* synthetic */ class qa0 {
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final Serializable a(Flow flow, FlowCollector flowCollector, ss ssVar) throws Throwable {
        la0 la0Var;
        oj1 oj1Var;
        CancellationException cancellationExceptionQ;
        if (ssVar instanceof la0) {
            la0Var = (la0) ssVar;
            int i = la0Var.f;
            if ((i & Integer.MIN_VALUE) != 0) {
                la0Var.f = i - Integer.MIN_VALUE;
            } else {
                la0Var = new la0(ssVar);
            }
        } else {
            la0Var = new la0(ssVar);
        }
        Object obj = la0Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = la0Var.f;
        if (i2 == 0) {
            d72.y(obj);
            oj1 oj1Var2 = new oj1();
            try {
                na0 na0Var = new na0(flowCollector, oj1Var2, (byte) 0);
                la0Var.d = oj1Var2;
                la0Var.f = 1;
                if (flow.collect(na0Var, la0Var) == qtVar) {
                    return qtVar;
                }
                return null;
            } catch (Throwable th) {
                th = th;
                oj1Var = oj1Var2;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            oj1Var = la0Var.d;
            try {
                d72.y(obj);
                return null;
            } catch (Throwable th2) {
                th = th2;
            }
        }
        Throwable th3 = (Throwable) oj1Var.element;
        if (th3 == null || !th3.equals(th)) {
            CoroutineContext coroutineContext = la0Var.b;
            coroutineContext.getClass();
            fn0 fn0Var = (fn0) coroutineContext.get(fn0.Key);
            if (fn0Var == null || !fn0Var.isCancelled() || (cancellationExceptionQ = fn0Var.q()) == null || !cancellationExceptionQ.equals(th)) {
                if (th3 == null) {
                    return th;
                }
                if (th instanceof CancellationException) {
                    e03.a(th3, th);
                    throw th3;
                }
                e03.a(th, th3);
                throw th;
            }
        }
        throw th;
    }
}
