package defpackage;

import java.lang.reflect.InvocationTargetException;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ae1 extends k implements el, qs1 {
    public final ih d;

    public ae1(CoroutineContext coroutineContext, ih ihVar) {
        super(coroutineContext, true);
        this.d = ihVar;
    }

    @Override // defpackage.k
    public final void Z(Throwable th, boolean z) {
        if (this.d.d(th, false) || z) {
            return;
        }
        et.a(th, this.c);
    }

    @Override // defpackage.k
    public final void a0(Object obj) {
        this.d.b(null);
    }

    @Override // defpackage.pn0, defpackage.fn0, defpackage.el
    public final void c(CancellationException cancellationException) throws IllegalAccessException, InvocationTargetException {
        if (isCancelled()) {
            return;
        }
        if (cancellationException == null) {
            cancellationException = new gn0(x(), null, this);
        }
        u(cancellationException);
    }

    public final void c0(ht0 ht0Var) {
        Unsafe unsafe;
        Unsafe unsafe2;
        ih ihVar = this.d;
        ihVar.getClass();
        long j = ih.k;
        do {
            unsafe = qb.a;
            if (unsafe.compareAndSwapObject(ihVar, ih.k, (Object) null, ht0Var)) {
                return;
            }
        } while (unsafe.getObjectVolatile(ihVar, j) == null);
        while (true) {
            Object objectVolatile = qb.a.getObjectVolatile(ihVar, j);
            i02 i02Var = kh.o;
            if (objectVolatile != i02Var) {
                if (objectVolatile == kh.p) {
                    my1.k("Another handler was already registered and successfully invoked");
                    return;
                } else {
                    cs.j(objectVolatile, "Another handler is already registered: ");
                    return;
                }
            }
            i02 i02Var2 = kh.p;
            do {
                unsafe2 = qb.a;
                if (unsafe2.compareAndSwapObject(ihVar, ih.k, i02Var, i02Var2)) {
                    ht0Var.invoke(ihVar.o());
                    return;
                }
            } while (unsafe2.getObjectVolatile(ihVar, j) == i02Var);
        }
    }

    @Override // defpackage.el
    public final Object e() {
        return this.d.e();
    }

    @Override // defpackage.el
    public final eh iterator() {
        ih ihVar = this.d;
        ihVar.getClass();
        return new eh(ihVar);
    }

    @Override // defpackage.qs1
    public final Object j(Object obj) {
        return this.d.j(obj);
    }

    @Override // defpackage.qs1
    public final Object k(Object obj, Continuation continuation) {
        return this.d.k(obj, continuation);
    }

    @Override // defpackage.el
    public final Object n(hp hpVar) {
        ih ihVar = this.d;
        ihVar.getClass();
        return ih.C(ihVar, hpVar);
    }

    @Override // defpackage.pn0
    public final void u(CancellationException cancellationException) throws IllegalAccessException, InvocationTargetException {
        this.d.d(cancellationException, true);
        t(cancellationException);
    }
}
