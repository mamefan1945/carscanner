package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class br0 extends rx1 {
    public final Continuation d;

    public br0(CoroutineContext coroutineContext, Function2 function2) {
        super(coroutineContext, false);
        this.d = pl0.d(this, this, function2);
    }

    @Override // defpackage.pn0
    public final void S() throws Throwable {
        try {
            pz.a(w82.INSTANCE, pl0.v(this.d));
        } catch (Throwable th) {
            th = th;
            if (th instanceof nz) {
                th = ((nz) th).a;
            }
            resumeWith(new rl1(th));
            throw th;
        }
    }
}
