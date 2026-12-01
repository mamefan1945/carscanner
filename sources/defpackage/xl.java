package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class xl extends jn0 {
    public final gj child;

    public xl(gj gjVar) {
        this.child = gjVar;
    }

    @Override // defpackage.jn0
    public final void n(Throwable th) {
        Unsafe unsafe;
        Unsafe unsafe2;
        gj gjVar = this.child;
        Throwable thT = gjVar.t(l());
        if (gjVar.y()) {
            oz ozVar = (oz) gjVar.a;
            long j = oz.a;
            loop0: while (true) {
                Object objectVolatile = qb.a.getObjectVolatile(ozVar, j);
                i02 i02Var = pz.REUSABLE_CLAIMED;
                if (im0.c(objectVolatile, i02Var)) {
                    do {
                        unsafe = qb.a;
                        if (unsafe.compareAndSwapObject(ozVar, oz.a, i02Var, thT)) {
                            return;
                        }
                    } while (unsafe.getObjectVolatile(ozVar, j) == i02Var);
                } else {
                    if (objectVolatile instanceof Throwable) {
                        return;
                    }
                    do {
                        unsafe2 = qb.a;
                        if (unsafe2.compareAndSwapObject(ozVar, oz.a, objectVolatile, (Object) null)) {
                            break loop0;
                        }
                    } while (unsafe2.getObjectVolatile(ozVar, j) == objectVolatile);
                }
            }
        }
        gjVar.q(thT);
        if (gjVar.y()) {
            return;
        }
        gjVar.r();
    }
}
