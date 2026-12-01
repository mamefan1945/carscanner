package defpackage;

import android.text.TextUtils;
import java.lang.reflect.Field;
import java.util.Locale;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class o92 implements m12 {
    public final Object a;

    public abstract void a(long j, byte[] bArr, long j2, long j3);

    public abstract void b(byte[] bArr, long j, long j2, long j3);

    public boolean c() {
        return TextUtils.getLayoutDirectionFromLocale(Locale.getDefault()) == 1;
    }

    public boolean d(long j, Object obj) {
        return ((Unsafe) this.a).getBoolean(obj, j);
    }

    public byte e(long j) {
        return ((Unsafe) this.a).getByte(j);
    }

    public byte f(long j, Object obj) {
        return ((Unsafe) this.a).getByte(obj, j);
    }

    public double g(long j, Object obj) {
        return ((Unsafe) this.a).getDouble(obj, j);
    }

    public float h(long j, Object obj) {
        return ((Unsafe) this.a).getFloat(obj, j);
    }

    public long i(long j) {
        return ((Unsafe) this.a).getLong(j);
    }

    public boolean j(CharSequence charSequence, int i) {
        if (charSequence == null || i < 0 || charSequence.length() - i < 0) {
            p5.g();
            return false;
        }
        n12 n12Var = (n12) this.a;
        if (n12Var == null) {
            return c();
        }
        int iA = n12Var.a(charSequence, i);
        if (iA == 0) {
            return true;
        }
        if (iA != 1) {
            return c();
        }
        return false;
    }

    public void k(Object obj, long j, boolean z) {
        ((Unsafe) this.a).putBoolean(obj, j, z);
    }

    public void l(long j, byte b) {
        ((Unsafe) this.a).putByte(j, b);
    }

    public void m(Object obj, long j, byte b) {
        ((Unsafe) this.a).putByte(obj, j, b);
    }

    public void n(Object obj, long j, double d) {
        ((Unsafe) this.a).putDouble(obj, j, d);
    }

    public void o(Object obj, long j, float f) {
        ((Unsafe) this.a).putFloat(obj, j, f);
    }

    public boolean p() {
        Unsafe unsafe = (Unsafe) this.a;
        if (unsafe == null) {
            return false;
        }
        try {
            Class<?> cls = unsafe.getClass();
            cls.getMethod("objectFieldOffset", Field.class);
            cls.getMethod("arrayBaseOffset", Class.class);
            cls.getMethod("arrayIndexScale", Class.class);
            Class<?> cls2 = Long.TYPE;
            cls.getMethod("getInt", Object.class, cls2);
            cls.getMethod("putInt", Object.class, cls2, Integer.TYPE);
            cls.getMethod("getLong", Object.class, cls2);
            cls.getMethod("putLong", Object.class, cls2, cls2);
            cls.getMethod("getObject", Object.class, cls2);
            cls.getMethod("putObject", Object.class, cls2, Object.class);
            return true;
        } catch (Throwable th) {
            p92.m(th);
            return false;
        }
    }

    public abstract boolean q();

    public abstract double r(long j, Object obj);

    public abstract float s(long j, Object obj);

    public abstract void t(Object obj, long j, boolean z);

    public abstract void u(Object obj, long j, byte b);

    public abstract void v(Object obj, long j, double d);

    public abstract void w(Object obj, long j, float f);

    public abstract boolean x(long j, Object obj);
}
