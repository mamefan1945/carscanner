package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class hn0 extends pn0 {
    public final boolean c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hn0(fn0 fn0Var) {
        super(true);
        boolean z = true;
        J(fn0Var);
        Unsafe unsafe = qb.a;
        long j = pn0.a;
        yl ylVar = (yl) unsafe.getObjectVolatile(this, j);
        zl zlVar = ylVar instanceof zl ? (zl) ylVar : null;
        if (zlVar == null) {
            z = false;
            break;
        }
        pn0 pn0VarL = zlVar.l();
        while (!pn0VarL.D()) {
            yl ylVar2 = (yl) qb.a.getObjectVolatile(pn0VarL, j);
            zl zlVar2 = ylVar2 instanceof zl ? (zl) ylVar2 : null;
            if (zlVar2 == null) {
                z = false;
                break;
            }
            pn0VarL = zlVar2.l();
        }
        this.c = z;
    }

    @Override // defpackage.pn0
    public final boolean D() {
        return this.c;
    }

    @Override // defpackage.pn0
    public final boolean E() {
        return true;
    }
}
