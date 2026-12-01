package defpackage;

import java.lang.reflect.Field;
import java.nio.Buffer;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.security.AccessController;
import java.util.logging.Level;
import java.util.logging.Logger;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class p92 {
    public static final Unsafe a;
    public static final Class b;
    public static final o92 c;
    public static final boolean d;
    public static final boolean e;
    public static final long f;
    public static final long g;
    public static final boolean h;

    static {
        Unsafe unsafe;
        o92 n92Var = null;
        try {
            unsafe = (Unsafe) AccessController.doPrivileged(new l92((byte) 0));
        } catch (Throwable unused) {
            unsafe = null;
        }
        a = unsafe;
        b = m6.a;
        boolean zF = f(Long.TYPE);
        boolean zF2 = f(Integer.TYPE);
        if (unsafe != null) {
            if (!m6.a()) {
                n92Var = new n92(unsafe);
            } else if (zF) {
                n92Var = new m92(unsafe, (byte) 1);
            } else if (zF2) {
                n92Var = new m92(unsafe, (byte) 0);
            }
        }
        c = n92Var;
        d = n92Var == null ? false : n92Var.q();
        e = n92Var == null ? false : n92Var.p();
        f = b(byte[].class);
        b(boolean[].class);
        c(boolean[].class);
        b(int[].class);
        c(int[].class);
        b(long[].class);
        c(long[].class);
        b(float[].class);
        c(float[].class);
        b(double[].class);
        c(double[].class);
        b(Object[].class);
        c(Object[].class);
        Field fieldD = d();
        g = (fieldD == null || n92Var == null) ? -1L : ((Unsafe) n92Var.a).objectFieldOffset(fieldD);
        h = ByteOrder.nativeOrder() == ByteOrder.BIG_ENDIAN;
    }

    public static long a(ByteBuffer byteBuffer) {
        return ((Unsafe) c.a).getLong(byteBuffer, g);
    }

    public static int b(Class cls) {
        if (e) {
            return ((Unsafe) c.a).arrayBaseOffset(cls);
        }
        return -1;
    }

    public static void c(Class cls) {
        if (e) {
            ((Unsafe) c.a).arrayIndexScale(cls);
        }
    }

    public static Field d() {
        Field declaredField;
        Field declaredField2;
        if (m6.a()) {
            try {
                declaredField2 = Buffer.class.getDeclaredField("effectiveDirectAddress");
            } catch (Throwable unused) {
                declaredField2 = null;
            }
            if (declaredField2 != null) {
                return declaredField2;
            }
        }
        try {
            declaredField = Buffer.class.getDeclaredField("address");
        } catch (Throwable unused2) {
            declaredField = null;
        }
        if (declaredField == null || declaredField.getType() != Long.TYPE) {
            return null;
        }
        return declaredField;
    }

    public static void e(long j, byte[] bArr, long j2, long j3) {
        c.a(j, bArr, j2, j3);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static boolean f(Class cls) {
        if (!m6.a()) {
            return false;
        }
        try {
            Class cls2 = b;
            Class cls3 = Boolean.TYPE;
            cls2.getMethod("peekLong", cls, cls3);
            cls2.getMethod("pokeLong", cls, Long.TYPE, cls3);
            Class cls4 = Integer.TYPE;
            cls2.getMethod("pokeInt", cls, cls4, cls3);
            cls2.getMethod("peekInt", cls, cls3);
            cls2.getMethod("pokeByte", cls, Byte.TYPE);
            cls2.getMethod("peekByte", cls);
            cls2.getMethod("pokeByteArray", cls, byte[].class, cls4, cls4);
            cls2.getMethod("peekByteArray", cls, byte[].class, cls4, cls4);
            return true;
        } catch (Throwable unused) {
            return false;
        }
    }

    public static byte g(byte[] bArr, long j) {
        return c.f(f + j, bArr);
    }

    public static byte h(long j, Object obj) {
        return (byte) ((j((-4) & j, obj) >>> ((int) (((~j) & 3) << 3))) & p11.ACTION_MASK);
    }

    public static byte i(long j, Object obj) {
        return (byte) ((j((-4) & j, obj) >>> ((int) ((j & 3) << 3))) & p11.ACTION_MASK);
    }

    public static int j(long j, Object obj) {
        return ((Unsafe) c.a).getInt(obj, j);
    }

    public static long k(long j, Object obj) {
        return ((Unsafe) c.a).getLong(obj, j);
    }

    public static Object l(long j, Object obj) {
        return ((Unsafe) c.a).getObject(obj, j);
    }

    public static void m(Throwable th) {
        Logger.getLogger(p92.class.getName()).log(Level.WARNING, "platform method missing - proto runtime falling back to safer methods: " + th);
    }

    public static void n(long j, byte b2) {
        c.l(j, b2);
    }

    public static void o(byte[] bArr, long j, byte b2) {
        c.m(bArr, f + j, b2);
    }

    public static void p(Object obj, long j, byte b2) {
        long j2 = (-4) & j;
        int iJ = j(j2, obj);
        int i = ((~((int) j)) & 3) << 3;
        r(obj, j2, ((255 & b2) << i) | (iJ & (~(p11.ACTION_MASK << i))));
    }

    public static void q(Object obj, long j, byte b2) {
        long j2 = (-4) & j;
        int i = (((int) j) & 3) << 3;
        r(obj, j2, ((255 & b2) << i) | (j(j2, obj) & (~(p11.ACTION_MASK << i))));
    }

    public static void r(Object obj, long j, int i) {
        ((Unsafe) c.a).putInt(obj, j, i);
    }

    public static void s(Object obj, long j, long j2) {
        ((Unsafe) c.a).putLong(obj, j, j2);
    }

    public static void t(long j, Object obj, Object obj2) {
        ((Unsafe) c.a).putObject(obj, j, obj2);
    }
}
