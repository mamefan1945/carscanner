package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class k extends pn0 implements Continuation, CoroutineScope {
    public final CoroutineContext c;

    public k(CoroutineContext coroutineContext, boolean z) {
        super(z);
        J((fn0) coroutineContext.get(fn0.Key));
        this.c = coroutineContext.plus(this);
    }

    @Override // defpackage.pn0
    public final void I(tp tpVar) {
        et.a(tpVar, this.c);
    }

    @Override // defpackage.pn0
    public String O() {
        return super.O();
    }

    @Override // defpackage.pn0
    public final void R(Object obj) {
        if (!(obj instanceof sp)) {
            a0(obj);
        } else {
            sp spVar = (sp) obj;
            Z(spVar.cause, qb.a.getIntVolatile(spVar, sp.a) == 1);
        }
    }

    public final void b0(tt ttVar, k kVar, Function2 function2) throws Throwable {
        Object objInvoke;
        ttVar.getClass();
        int i = st.$EnumSwitchMapping$0[ttVar.ordinal()];
        if (i == 1) {
            try {
                pz.a(w82.INSTANCE, pl0.v(pl0.d(kVar, this, function2)));
                return;
            } catch (Throwable th) {
                th = th;
                if (th instanceof nz) {
                    th = ((nz) th).a;
                }
                resumeWith(new rl1(th));
                throw th;
            }
        }
        if (i == 2) {
            function2.getClass();
            pl0.v(pl0.d(kVar, this, function2)).resumeWith(w82.INSTANCE);
            return;
        }
        if (i != 3) {
            if (i != 4) {
                throw new tp();
            }
            return;
        }
        try {
            CoroutineContext coroutineContext = this.c;
            Object objC = b22.c(coroutineContext, null);
            try {
                if (function2 instanceof je) {
                    d72.e(2, function2);
                    objInvoke = function2.invoke(kVar, this);
                } else {
                    objInvoke = pl0.L(function2, kVar, this);
                }
                b22.a(coroutineContext, objC);
                if (objInvoke != qt.COROUTINE_SUSPENDED) {
                    resumeWith(objInvoke);
                }
            } catch (Throwable th2) {
                b22.a(coroutineContext, objC);
                throw th2;
            }
        } catch (Throwable th3) {
            th = th3;
            if (th instanceof nz) {
                th = ((nz) th).a;
            }
            resumeWith(new rl1(th));
        }
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return this.c;
    }

    @Override // kotlinx.coroutines.CoroutineScope
    public final CoroutineContext getCoroutineContext() {
        return this.c;
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        Throwable thA = sl1.a(obj);
        if (thA != null) {
            obj = new sp(thA, false);
        }
        Object objN = N(obj);
        if (objN == qn0.COMPLETING_WAITING_CHILDREN) {
            return;
        }
        r(objN);
    }

    @Override // defpackage.pn0
    public final String x() {
        return getClass().getSimpleName().concat(" was cancelled");
    }

    public void a0(Object obj) {
    }

    public void Z(Throwable th, boolean z) {
    }
}
