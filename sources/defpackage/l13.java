package defpackage;

import java.security.AccessController;
import java.security.PrivilegedActionException;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l13 extends pw2 {
    public static final Unsafe g;
    public static final long h;
    public static final long i;
    public static final long j;
    public static final long k;
    public static final long l;
    public static final /* synthetic */ int zzg = 0;

    static {
        Unsafe unsafe;
        try {
            try {
                unsafe = Unsafe.getUnsafe();
            } catch (PrivilegedActionException e) {
                oc1.g("Could not initialize intrinsics", e.getCause());
                return;
            }
        } catch (SecurityException unused) {
            unsafe = (Unsafe) AccessController.doPrivileged(new l92((byte) 1));
        }
        try {
            i = unsafe.objectFieldOffset(p13.class.getDeclaredField("c"));
            h = unsafe.objectFieldOffset(p13.class.getDeclaredField("b"));
            j = unsafe.objectFieldOffset(p13.class.getDeclaredField("a"));
            k = unsafe.objectFieldOffset(m13.class.getDeclaredField("a"));
            l = unsafe.objectFieldOffset(m13.class.getDeclaredField("b"));
            g = unsafe;
        } catch (NoSuchFieldException e2) {
            my1.m(e2);
        }
    }

    @Override // defpackage.pw2
    public final boolean A(p13 p13Var, m13 m13Var, m13 m13Var2) {
        return y23.t(g, p13Var, i, m13Var, m13Var2);
    }

    @Override // defpackage.pw2
    public final e13 s(r43 r43Var) {
        e13 e13Var;
        e13 e13Var2 = e13.d;
        do {
            e13Var = r43Var.b;
            if (e13Var2 == e13Var) {
                break;
            }
        } while (!y(r43Var, e13Var, e13Var2));
        return e13Var;
    }

    @Override // defpackage.pw2
    public final m13 u(r43 r43Var) {
        m13 m13Var;
        m13 m13Var2 = m13.c;
        do {
            m13Var = r43Var.c;
            if (m13Var2 == m13Var) {
                break;
            }
        } while (!A(r43Var, m13Var, m13Var2));
        return m13Var;
    }

    @Override // defpackage.pw2
    public final void v(m13 m13Var, m13 m13Var2) {
        g.putObject(m13Var, l, m13Var2);
    }

    @Override // defpackage.pw2
    public final void w(m13 m13Var, Thread thread) {
        g.putObject(m13Var, k, thread);
    }

    @Override // defpackage.pw2
    public final boolean y(r43 r43Var, e13 e13Var, e13 e13Var2) {
        return y23.t(g, r43Var, h, e13Var, e13Var2);
    }

    @Override // defpackage.pw2
    public final boolean z(p13 p13Var, Object obj, Object obj2) {
        return y23.t(g, p13Var, j, obj, obj2);
    }
}
