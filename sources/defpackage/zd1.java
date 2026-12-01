package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class zd1 {
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final Object a(ae1 ae1Var, Function0 function0, ss ssVar) {
        yd1 yd1Var;
        if (ssVar instanceof yd1) {
            yd1Var = (yd1) ssVar;
            int i = yd1Var.f;
            if ((i & Integer.MIN_VALUE) != 0) {
                yd1Var.f = i - Integer.MIN_VALUE;
            } else {
                yd1Var = new yd1(ssVar);
            }
        } else {
            yd1Var = new yd1(ssVar);
        }
        Object obj = yd1Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = yd1Var.f;
        try {
            if (i2 == 0) {
                d72.y(obj);
                CoroutineContext coroutineContext = yd1Var.b;
                coroutineContext.getClass();
                if (coroutineContext.get(fn0.Key) != ae1Var) {
                    my1.k("awaitClose() can only be invoked from the producer context");
                    return null;
                }
                yd1Var.d = function0;
                yd1Var.f = 1;
                gj gjVar = new gj(1, pl0.v(yd1Var));
                gjVar.v();
                ae1Var.c0(new ht0(gjVar, (byte) 1));
                if (gjVar.u() == qtVar) {
                    return qtVar;
                }
            } else {
                if (i2 != 1) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                function0 = yd1Var.d;
                d72.y(obj);
            }
            function0.invoke();
            return w82.INSTANCE;
        } catch (Throwable th) {
            function0.invoke();
            throw th;
        }
    }
}
