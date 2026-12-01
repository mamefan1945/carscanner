package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class jn0 extends vt0 implements b00, qk0 {
    public pn0 job;

    @Override // defpackage.qk0
    public final boolean a() {
        return true;
    }

    @Override // defpackage.qk0
    public final y61 c() {
        return null;
    }

    @Override // defpackage.b00
    public final void e() {
        jn0 jn0Var;
        Unsafe unsafe;
        long j;
        pn0 pn0VarL = l();
        while (true) {
            Object objG = pn0VarL.G();
            if (objG instanceof jn0) {
                if (objG != this) {
                    return;
                }
                do {
                    unsafe = qb.a;
                    j = pn0.b;
                    if (unsafe.compareAndSwapObject(pn0VarL, j, objG, qn0.f)) {
                        return;
                    }
                } while (unsafe.getObjectVolatile(pn0VarL, j) == objG);
            } else {
                if (!(objG instanceof qk0) || ((qk0) objG).c() == null) {
                    return;
                }
                while (true) {
                    Object objH = this.h();
                    if (objH instanceof tk1) {
                        return;
                    }
                    if (objH == this) {
                        return;
                    }
                    objH.getClass();
                    vt0 vt0Var = (vt0) objH;
                    Unsafe unsafe2 = qb.a;
                    long j2 = vt0.c;
                    tk1 tk1Var = (tk1) unsafe2.getObjectVolatile(vt0Var, j2);
                    if (tk1Var == null) {
                        tk1Var = new tk1(vt0Var);
                        unsafe2.putObjectVolatile(vt0Var, j2, tk1Var);
                    }
                    tk1 tk1Var2 = tk1Var;
                    while (true) {
                        Unsafe unsafe3 = qb.a;
                        long j3 = vt0.a;
                        jn0Var = this;
                        if (unsafe3.compareAndSwapObject(jn0Var, j3, objH, tk1Var2)) {
                            vt0Var.f();
                            return;
                        } else if (unsafe3.getObjectVolatile(jn0Var, j3) != objH) {
                            break;
                        } else {
                            this = jn0Var;
                        }
                    }
                    this = jn0Var;
                }
            }
        }
    }

    public final pn0 l() {
        pn0 pn0Var = this.job;
        if (pn0Var != null) {
            return pn0Var;
        }
        im0.v("job");
        throw null;
    }

    public boolean m() {
        return true;
    }

    public abstract void n(Throwable th);

    @Override // defpackage.vt0
    public final String toString() {
        return getClass().getSimpleName() + '@' + gw.f(this) + "[job@" + gw.f(l()) + ']';
    }
}
