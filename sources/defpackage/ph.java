package defpackage;

import java.util.concurrent.locks.LockSupport;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract /* synthetic */ class ph {
    public static final Object a(CoroutineContext coroutineContext, Function2 function2) throws Throwable {
        m60 m60VarA;
        CoroutineContext coroutineContextB;
        long jL;
        if (((e) coroutineContext.get(e.Key)) == null) {
            d22.INSTANCE.getClass();
            m60VarA = d22.a();
            coroutineContextB = ys.b(tg0.INSTANCE, coroutineContext.plus(m60VarA));
        } else {
            d22.INSTANCE.getClass();
            m60VarA = (m60) d22.a.get();
            coroutineContextB = ys.b(tg0.INSTANCE, coroutineContext);
        }
        uf ufVar = new uf(coroutineContextB, Thread.currentThread(), m60VarA);
        ufVar.b0(tt.DEFAULT, ufVar, function2);
        m60 m60Var = ufVar.e;
        if (m60Var != null) {
            int i = m60.e;
            m60Var.K(false);
        }
        while (true) {
            if (m60Var != null) {
                try {
                    jL = m60Var.L();
                } catch (Throwable th) {
                    if (m60Var != null) {
                        int i2 = m60.e;
                        m60Var.I(false);
                    }
                    throw th;
                }
            } else {
                jL = hu0.MAX_VALUE;
            }
            if (!(ufVar.G() instanceof qk0)) {
                break;
            }
            LockSupport.parkNanos(ufVar, jL);
            if (Thread.interrupted()) {
                ufVar.t(new InterruptedException());
            }
        }
        if (m60Var != null) {
            int i3 = m60.e;
            m60Var.I(false);
        }
        Object objA = qn0.a(ufVar.G());
        sp spVar = objA instanceof sp ? (sp) objA : null;
        if (spVar == null) {
            return objA;
        }
        throw spVar.cause;
    }
}
