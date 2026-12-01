package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class et {
    public static final void a(Throwable th, CoroutineContext coroutineContext) {
        if (th instanceof nz) {
            th = ((nz) th).a;
        }
        try {
            ct ctVar = (ct) coroutineContext.get(ct.Key);
            if (ctVar != null) {
                ((o6) ctVar).F(th);
            } else {
                pl0.u(th, coroutineContext);
            }
        } catch (Throwable th2) {
            if (th != th2) {
                RuntimeException runtimeException = new RuntimeException("Exception while trying to handle coroutine exception", th2);
                e03.a(runtimeException, th);
                th = runtimeException;
            }
            pl0.u(th, coroutineContext);
        }
    }
}
