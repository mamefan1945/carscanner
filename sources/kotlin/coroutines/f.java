package kotlin.coroutines;

import defpackage.im0;
import defpackage.ip;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class f {
    public static Object a(g gVar, Object obj, Function2 function2) {
        function2.getClass();
        return function2.invoke(obj, gVar);
    }

    public static g b(g gVar, CoroutineContext.Key key) {
        key.getClass();
        if (im0.c(gVar.getKey(), key)) {
            return gVar;
        }
        return null;
    }

    public static CoroutineContext c(g gVar, CoroutineContext.Key key) {
        key.getClass();
        return im0.c(gVar.getKey(), key) ? h.INSTANCE : gVar;
    }

    public static CoroutineContext d(g gVar, CoroutineContext coroutineContext) {
        coroutineContext.getClass();
        return coroutineContext == h.INSTANCE ? gVar : (CoroutineContext) coroutineContext.fold(gVar, new ip((byte) 1));
    }
}
