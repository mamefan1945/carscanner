package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class er1 extends k implements rt {
    public final Continuation<Object> uCont;

    public er1(Continuation continuation, CoroutineContext coroutineContext) {
        super(coroutineContext, true);
        this.uCont = continuation;
    }

    @Override // defpackage.pn0
    public final boolean L() {
        return true;
    }

    @Override // defpackage.rt
    public final rt b() {
        Continuation<Object> continuation = this.uCont;
        if (continuation instanceof rt) {
            return (rt) continuation;
        }
        return null;
    }

    @Override // defpackage.pn0
    public void p(Object obj) {
        pz.a(wm3.j(obj), pl0.v(this.uCont));
    }

    @Override // defpackage.pn0
    public void r(Object obj) {
        this.uCont.resumeWith(wm3.j(obj));
    }

    public void c0() {
    }
}
