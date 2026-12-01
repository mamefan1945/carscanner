package defpackage;

import java.util.ArrayList;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class on0 implements qk0 {
    public static final /* synthetic */ long b;
    public static final /* synthetic */ long c;
    public static final /* synthetic */ long d;
    private volatile /* synthetic */ Object _exceptionsHolder$volatile;
    private volatile /* synthetic */ int _isCompleting$volatile = 0;
    private volatile /* synthetic */ Object _rootCause$volatile;
    public final y61 a;

    static {
        Unsafe unsafe = qb.a;
        c = unsafe.objectFieldOffset(on0.class.getDeclaredField("_isCompleting$volatile"));
        d = unsafe.objectFieldOffset(on0.class.getDeclaredField("_rootCause$volatile"));
        b = unsafe.objectFieldOffset(on0.class.getDeclaredField("_exceptionsHolder$volatile"));
    }

    public on0(y61 y61Var, Throwable th) {
        this.a = y61Var;
        this._rootCause$volatile = th;
    }

    @Override // defpackage.qk0
    public final boolean a() {
        return d() == null;
    }

    public final void b(Throwable th) {
        Throwable thD = d();
        if (thD == null) {
            qb.a.putObjectVolatile(this, d, th);
            return;
        }
        if (th == thD) {
            return;
        }
        Unsafe unsafe = qb.a;
        long j = b;
        Object objectVolatile = unsafe.getObjectVolatile(this, j);
        if (objectVolatile == null) {
            unsafe.putObjectVolatile(this, j, th);
            return;
        }
        if (!(objectVolatile instanceof Throwable)) {
            if (objectVolatile instanceof ArrayList) {
                ((ArrayList) objectVolatile).add(th);
                return;
            } else {
                cs.j(objectVolatile, "State is ");
                return;
            }
        }
        if (th == objectVolatile) {
            return;
        }
        ArrayList arrayList = new ArrayList(4);
        arrayList.add(objectVolatile);
        arrayList.add(th);
        unsafe.putObjectVolatile(this, j, arrayList);
    }

    @Override // defpackage.qk0
    public final y61 c() {
        return this.a;
    }

    public final Throwable d() {
        return (Throwable) qb.a.getObjectVolatile(this, d);
    }

    public final boolean e() {
        return d() != null;
    }

    public final boolean f() {
        return qb.a.getIntVolatile(this, c) == 1;
    }

    public final ArrayList g(Throwable th) {
        ArrayList arrayList;
        Unsafe unsafe = qb.a;
        long j = b;
        Object objectVolatile = unsafe.getObjectVolatile(this, j);
        if (objectVolatile == null) {
            arrayList = new ArrayList(4);
        } else if (objectVolatile instanceof Throwable) {
            ArrayList arrayList2 = new ArrayList(4);
            arrayList2.add(objectVolatile);
            arrayList = arrayList2;
        } else {
            if (!(objectVolatile instanceof ArrayList)) {
                cs.j(objectVolatile, "State is ");
                return null;
            }
            arrayList = (ArrayList) objectVolatile;
        }
        Throwable thD = d();
        if (thD != null) {
            arrayList.add(0, thD);
        }
        if (th != null && !th.equals(thD)) {
            arrayList.add(th);
        }
        unsafe.putObjectVolatile(this, j, qn0.d);
        return arrayList;
    }

    public final String toString() {
        return "Finishing[cancelling=" + e() + ", completing=" + f() + ", rootCause=" + d() + ", exceptions=" + qb.a.getObjectVolatile(this, b) + ", list=" + this.a + ']';
    }
}
