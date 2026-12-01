package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class vp1 implements Continuation, rt {
    public static final /* synthetic */ long b = qb.a.objectFieldOffset(vp1.class.getDeclaredField("result"));
    public final Continuation a;
    private volatile Object result;

    public vp1(Continuation continuation, qt qtVar) {
        this.a = continuation;
        this.result = qtVar;
    }

    @Override // defpackage.rt
    public final rt b() {
        Continuation continuation = this.a;
        if (continuation instanceof rt) {
            return (rt) continuation;
        }
        return null;
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return this.a.getContext();
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        vp1 vp1Var;
        Unsafe unsafe;
        long j;
        while (true) {
            Object obj2 = this.result;
            qt qtVar = qt.UNDECIDED;
            if (obj2 == qtVar) {
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    long j2 = b;
                    vp1Var = this;
                    if (unsafe2.compareAndSwapObject(vp1Var, j2, qtVar, obj)) {
                        return;
                    }
                    if (unsafe2.getObjectVolatile(vp1Var, j2) != qtVar) {
                        break;
                    } else {
                        this = vp1Var;
                    }
                }
            } else {
                vp1Var = this;
                qt qtVar2 = qt.COROUTINE_SUSPENDED;
                if (obj2 != qtVar2) {
                    my1.k("Already resumed");
                    return;
                }
                qt qtVar3 = qt.RESUMED;
                do {
                    unsafe = qb.a;
                    j = b;
                    if (unsafe.compareAndSwapObject(vp1Var, j, qtVar2, qtVar3)) {
                        vp1Var.a.resumeWith(obj);
                        return;
                    }
                } while (unsafe.getObjectVolatile(vp1Var, j) == qtVar2);
            }
            this = vp1Var;
        }
    }

    public final String toString() {
        return "SafeContinuation for " + this.a;
    }
}
