package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class vt0 {
    public static final /* synthetic */ long a;
    public static final /* synthetic */ long b;
    public static final /* synthetic */ long c;
    private volatile /* synthetic */ Object _next$volatile = this;
    private volatile /* synthetic */ Object _prev$volatile = this;
    private volatile /* synthetic */ Object _removedRef$volatile;

    static {
        Unsafe unsafe = qb.a;
        a = unsafe.objectFieldOffset(vt0.class.getDeclaredField("_next$volatile"));
        b = unsafe.objectFieldOffset(vt0.class.getDeclaredField("_prev$volatile"));
        c = unsafe.objectFieldOffset(vt0.class.getDeclaredField("_removedRef$volatile"));
    }

    public final boolean d(vt0 vt0Var, int i) {
        vt0 vt0Var2;
        vt0 vt0Var3;
        while (true) {
            vt0 vt0VarJ = this.j();
            if (vt0VarJ instanceof qs0) {
                return (((qs0) vt0VarJ).forbiddenElementsBitmask & i) == 0 && vt0VarJ.d(vt0Var, i);
            }
            Unsafe unsafe = qb.a;
            unsafe.putObjectVolatile(vt0Var, b, vt0VarJ);
            long j = a;
            unsafe.putObjectVolatile(vt0Var, j, this);
            while (true) {
                Unsafe unsafe2 = qb.a;
                vt0Var2 = this;
                vt0Var3 = vt0Var;
                if (unsafe2.compareAndSwapObject(vt0VarJ, a, vt0Var2, vt0Var3)) {
                    vt0Var3.g(vt0Var2);
                    return true;
                }
                if (unsafe2.getObjectVolatile(vt0VarJ, j) != vt0Var2) {
                    break;
                }
                this = vt0Var2;
                vt0Var = vt0Var3;
            }
            this = vt0Var2;
            vt0Var = vt0Var3;
        }
    }

    public final vt0 f() {
        while (true) {
            Unsafe unsafe = qb.a;
            long j = b;
            vt0 vt0Var = (vt0) unsafe.getObjectVolatile(this, j);
            vt0 vt0Var2 = null;
            vt0 vt0Var3 = vt0Var;
            while (true) {
                if (vt0Var3 == null) {
                    ui2.a();
                    return null;
                }
                Unsafe unsafe2 = qb.a;
                long j2 = a;
                Object objectVolatile = unsafe2.getObjectVolatile(vt0Var3, j2);
                if (objectVolatile == this) {
                    if (vt0Var != vt0Var3) {
                        while (true) {
                            Unsafe unsafe3 = qb.a;
                            vt0 vt0Var4 = this;
                            boolean zCompareAndSwapObject = unsafe3.compareAndSwapObject(vt0Var4, b, vt0Var, vt0Var3);
                            vt0 vt0Var5 = vt0Var;
                            this = vt0Var4;
                            if (!zCompareAndSwapObject) {
                                if (unsafe3.getObjectVolatile(this, j) != vt0Var5) {
                                    break;
                                }
                                this = this;
                                vt0Var = vt0Var5;
                            }
                        }
                    }
                    return vt0Var3;
                }
                vt0Var = vt0Var;
                this = this;
                if (this.k()) {
                    return null;
                }
                if (!(objectVolatile instanceof tk1)) {
                    objectVolatile.getClass();
                    vt0Var2 = vt0Var3;
                    vt0Var3 = (vt0) objectVolatile;
                } else if (vt0Var2 != null) {
                    vt0 vt0Var6 = ((tk1) objectVolatile).ref;
                    while (true) {
                        vt0 vt0Var7 = vt0Var3;
                        Unsafe unsafe4 = qb.a;
                        boolean zCompareAndSwapObject2 = unsafe4.compareAndSwapObject(vt0Var2, a, vt0Var7, vt0Var6);
                        vt0Var3 = vt0Var7;
                        if (zCompareAndSwapObject2) {
                            vt0Var3 = vt0Var2;
                            vt0Var2 = null;
                            break;
                        }
                        if (unsafe4.getObjectVolatile(vt0Var2, j2) != vt0Var3) {
                            break;
                        }
                    }
                } else {
                    if (vt0Var3 == null) {
                        ui2.a();
                        return null;
                    }
                    vt0Var3 = (vt0) unsafe2.getObjectVolatile(vt0Var3, j);
                }
            }
            this = this;
        }
    }

    public final void g(vt0 vt0Var) {
        vt0 vt0Var2;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = b;
            vt0 vt0Var3 = (vt0) unsafe.getObjectVolatile(vt0Var, j);
            if (this.h() != vt0Var) {
                return;
            }
            while (true) {
                Unsafe unsafe2 = qb.a;
                vt0Var2 = this;
                vt0 vt0Var4 = vt0Var;
                if (unsafe2.compareAndSwapObject(vt0Var4, b, vt0Var3, vt0Var2)) {
                    if (vt0Var2.k()) {
                        vt0Var4.f();
                        return;
                    }
                    return;
                } else {
                    vt0Var = vt0Var4;
                    if (unsafe2.getObjectVolatile(vt0Var4, j) != vt0Var3) {
                        break;
                    } else {
                        this = vt0Var2;
                    }
                }
            }
            this = vt0Var2;
        }
    }

    public final Object h() {
        return qb.a.getObjectVolatile(this, a);
    }

    public final vt0 i() {
        vt0 vt0Var;
        Object objH = h();
        tk1 tk1Var = objH instanceof tk1 ? (tk1) objH : null;
        if (tk1Var != null && (vt0Var = tk1Var.ref) != null) {
            return vt0Var;
        }
        objH.getClass();
        return (vt0) objH;
    }

    public final vt0 j() {
        vt0 vt0VarF = f();
        if (vt0VarF != null) {
            return vt0VarF;
        }
        Unsafe unsafe = qb.a;
        long j = b;
        Object objectVolatile = unsafe.getObjectVolatile(this, j);
        while (true) {
            vt0 vt0Var = (vt0) objectVolatile;
            if (!vt0Var.k()) {
                return vt0Var;
            }
            objectVolatile = qb.a.getObjectVolatile(vt0Var, j);
        }
    }

    public boolean k() {
        return h() instanceof tk1;
    }

    public String toString() {
        return new ut0(this, gw.class, "classSimpleName", "getClassSimpleName(Ljava/lang/Object;)Ljava/lang/String;", 1) + '@' + gw.f(this);
    }
}
