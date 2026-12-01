package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class oq {
    public static final /* synthetic */ long a;
    public static final /* synthetic */ long b;
    public static final /* synthetic */ int c = 0;
    private volatile /* synthetic */ Object _next$volatile;
    private volatile /* synthetic */ Object _prev$volatile;

    static {
        Unsafe unsafe = qb.a;
        a = unsafe.objectFieldOffset(oq.class.getDeclaredField("_next$volatile"));
        b = unsafe.objectFieldOffset(oq.class.getDeclaredField("_prev$volatile"));
    }

    public oq(js1 js1Var) {
        this._prev$volatile = js1Var;
    }

    public final void b() {
        qb.a.putObjectVolatile(this, b, (Object) null);
    }

    public final oq c() {
        Object objectVolatile = qb.a.getObjectVolatile(this, a);
        if (objectVolatile == im0.a) {
            return null;
        }
        return (oq) objectVolatile;
    }

    public abstract boolean d();

    public final void e() {
        oq oqVar;
        Unsafe unsafe;
        if (c() == null) {
            return;
        }
        while (true) {
            Unsafe unsafe2 = qb.a;
            long j = b;
            oq oqVar2 = (oq) unsafe2.getObjectVolatile(this, j);
            while (oqVar2 != null && oqVar2.d()) {
                oqVar2 = (oq) qb.a.getObjectVolatile(oqVar2, j);
            }
            oq oqVarC = c();
            oqVarC.getClass();
            do {
                oqVar = oqVarC;
                if (!oqVar.d()) {
                    break;
                } else {
                    oqVarC = oqVar.c();
                }
            } while (oqVarC != null);
            while (true) {
                Object objectVolatile = qb.a.getObjectVolatile(oqVar, j);
                oq oqVar3 = ((oq) objectVolatile) == null ? null : oqVar2;
                while (true) {
                    unsafe = qb.a;
                    if (unsafe.compareAndSwapObject(oqVar, b, objectVolatile, oqVar3)) {
                        break;
                    } else if (unsafe.getObjectVolatile(oqVar, j) != objectVolatile) {
                    }
                }
            }
            if (oqVar2 != null) {
                unsafe.putObjectVolatile(oqVar2, a, oqVar);
            }
            if (!oqVar.d() || oqVar.c() == null) {
                if (oqVar2 == null || !oqVar2.d()) {
                    return;
                }
            }
        }
    }
}
