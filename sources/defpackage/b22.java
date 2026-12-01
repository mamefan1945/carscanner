package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class b22 {
    public static final i02 NO_THREAD_ELEMENTS = new i02("NO_THREAD_ELEMENTS");
    public static final ip a = new ip((byte) 7);
    public static final ip b = new ip((byte) 8);
    public static final ip c = new ip((byte) 9);

    public static final void a(CoroutineContext coroutineContext, Object obj) {
        if (obj == NO_THREAD_ELEMENTS) {
            return;
        }
        if (!(obj instanceof g22)) {
            Object objFold = coroutineContext.fold(null, b);
            objFold.getClass();
            ((c22) ((a22) objFold)).b.set(obj);
            return;
        }
        g22 g22Var = (g22) obj;
        a22[] a22VarArr = g22Var.b;
        int length = a22VarArr.length - 1;
        if (length < 0) {
            return;
        }
        while (true) {
            int i = length - 1;
            a22 a22Var = a22VarArr[length];
            a22Var.getClass();
            ((c22) a22Var).b.set(g22Var.a[length]);
            if (i < 0) {
                return;
            } else {
                length = i;
            }
        }
    }

    public static final Object b(CoroutineContext coroutineContext) {
        Object objFold = coroutineContext.fold(0, a);
        objFold.getClass();
        return objFold;
    }

    public static final Object c(CoroutineContext coroutineContext, Object obj) {
        if (obj == null) {
            obj = b(coroutineContext);
        }
        if (obj == 0) {
            return NO_THREAD_ELEMENTS;
        }
        if (obj instanceof Integer) {
            return coroutineContext.fold(new g22(((Number) obj).intValue(), coroutineContext), c);
        }
        c22 c22Var = (c22) ((a22) obj);
        ThreadLocal threadLocal = c22Var.b;
        Object obj2 = threadLocal.get();
        threadLocal.set(c22Var.a);
        return obj2;
    }
}
