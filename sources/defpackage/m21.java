package defpackage;

import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class m21 extends ms1 implements k21 {
    public static final /* synthetic */ AtomicReferenceFieldUpdater i = AtomicReferenceFieldUpdater.newUpdater(m21.class, Object.class, "owner$volatile");
    public static final /* synthetic */ long j = qb.a.objectFieldOffset(m21.class.getDeclaredField("owner$volatile"));
    private volatile /* synthetic */ Object owner$volatile;

    public m21() {
        super(1);
        this.owner$volatile = uy1.b;
    }

    @Override // defpackage.k21
    public final Object a(ss ssVar) {
        m21 m21Var;
        while (true) {
            Unsafe unsafe = qb.a;
            long j2 = ms1.f;
            int intVolatile = unsafe.getIntVolatile(this, j2);
            int i2 = this.a;
            if (intVolatile > i2) {
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    long j3 = ms1.f;
                    int intVolatile2 = unsafe2.getIntVolatile(this, j3);
                    int i3 = this.a;
                    m21Var = this;
                    if (intVolatile2 <= i3 || unsafe2.compareAndSwapInt(m21Var, j3, intVolatile2, i3)) {
                        break;
                    }
                    this = m21Var;
                }
            } else {
                m21Var = this;
                if (intVolatile <= 0) {
                    gj gjVarH = aj2.h(pl0.v(ssVar));
                    try {
                        l21 l21Var = new l21(m21Var, gjVarH);
                        while (true) {
                            int andDecrement = ms1.e.getAndDecrement(m21Var);
                            if (andDecrement <= i2) {
                                if (andDecrement > 0) {
                                    l21Var.h(w82.INSTANCE, m21Var.b);
                                    break;
                                }
                                if (m21Var.b(l21Var)) {
                                    break;
                                }
                            }
                        }
                        Object objU = gjVarH.u();
                        qt qtVar = qt.COROUTINE_SUSPENDED;
                        if (objU != qtVar) {
                            objU = w82.INSTANCE;
                        }
                        return objU == qtVar ? objU : w82.INSTANCE;
                    } catch (Throwable th) {
                        gjVarH.B();
                        throw th;
                    }
                }
                if (unsafe.compareAndSwapInt(m21Var, j2, intVolatile, intVolatile - 1)) {
                    unsafe.putObjectVolatile(m21Var, j, (Object) null);
                    return w82.INSTANCE;
                }
            }
            this = m21Var;
        }
    }

    @Override // defpackage.k21
    public final void c(Object obj) {
        while (true) {
            Unsafe unsafe = qb.a;
            if (Math.max(unsafe.getIntVolatile(this, ms1.f), 0) != 0) {
                my1.k("This mutex is not locked");
                return;
            }
            long j2 = j;
            Object objectVolatile = unsafe.getObjectVolatile(this, j2);
            i02 i02Var = uy1.b;
            if (objectVolatile != i02Var) {
                if (objectVolatile != obj && obj != null) {
                    kq0.l("This mutex is locked by ", objectVolatile, ", but ", obj, " is expected");
                    return;
                }
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    m21 m21Var = this;
                    if (unsafe2.compareAndSwapObject(m21Var, j, objectVolatile, i02Var)) {
                        m21Var.d();
                        return;
                    } else {
                        if (unsafe2.getObjectVolatile(m21Var, j2) != objectVolatile) {
                            this = m21Var;
                            break;
                        }
                        this = m21Var;
                    }
                }
            }
        }
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("Mutex@");
        sb.append(gw.f(this));
        sb.append("[isLocked=");
        Unsafe unsafe = qb.a;
        sb.append(Math.max(unsafe.getIntVolatile(this, ms1.f), 0) == 0);
        sb.append(",owner=");
        sb.append(unsafe.getObjectVolatile(this, j));
        sb.append(']');
        return sb.toString();
    }
}
