package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class qz extends er1 {
    public static final /* synthetic */ long d = qb.a.objectFieldOffset(qz.class.getDeclaredField("_decision$volatile"));
    private volatile /* synthetic */ int _decision$volatile;

    @Override // defpackage.er1, defpackage.pn0
    public final void p(Object obj) {
        r(obj);
    }

    @Override // defpackage.er1, defpackage.pn0
    public final void r(Object obj) {
        while (true) {
            Unsafe unsafe = qb.a;
            long j = d;
            int intVolatile = unsafe.getIntVolatile(this, j);
            if (intVolatile != 0) {
                if (intVolatile != 1) {
                    my1.k("Already resumed");
                    return;
                } else {
                    pz.a(wm3.j(obj), pl0.v(this.uCont));
                    return;
                }
            }
            qz qzVar = this;
            if (unsafe.compareAndSwapInt(qzVar, j, 0, 2)) {
                return;
            } else {
                this = qzVar;
            }
        }
    }
}
