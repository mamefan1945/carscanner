package defpackage;

import java.lang.reflect.Field;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n92 extends o92 {
    @Override // defpackage.o92
    public final void a(long j, byte[] bArr, long j2, long j3) {
        ((Unsafe) this.a).copyMemory((Object) null, j, bArr, p92.f + j2, j3);
    }

    @Override // defpackage.o92
    public final void b(byte[] bArr, long j, long j2, long j3) {
        ((Unsafe) this.a).copyMemory(bArr, p92.f + j, (Object) null, j2, j3);
    }

    @Override // defpackage.o92
    public final boolean p() {
        if (!super.p()) {
            return false;
        }
        try {
            Class<?> cls = ((Unsafe) this.a).getClass();
            Class<?> cls2 = Long.TYPE;
            cls.getMethod("getByte", Object.class, cls2);
            cls.getMethod("putByte", Object.class, cls2, Byte.TYPE);
            cls.getMethod("getBoolean", Object.class, cls2);
            cls.getMethod("putBoolean", Object.class, cls2, Boolean.TYPE);
            cls.getMethod("getFloat", Object.class, cls2);
            cls.getMethod("putFloat", Object.class, cls2, Float.TYPE);
            cls.getMethod("getDouble", Object.class, cls2);
            cls.getMethod("putDouble", Object.class, cls2, Double.TYPE);
            return true;
        } catch (Throwable th) {
            p92.m(th);
            return false;
        }
    }

    @Override // defpackage.o92
    public final boolean q() {
        Unsafe unsafe = (Unsafe) this.a;
        if (unsafe != null) {
            try {
                Class<?> cls = unsafe.getClass();
                cls.getMethod("objectFieldOffset", Field.class);
                Class<?> cls2 = Long.TYPE;
                cls.getMethod("getLong", Object.class, cls2);
                if (p92.d() != null) {
                    try {
                        Class<?> cls3 = unsafe.getClass();
                        cls3.getMethod("getByte", cls2);
                        cls3.getMethod("putByte", cls2, Byte.TYPE);
                        cls3.getMethod("getInt", cls2);
                        cls3.getMethod("putInt", cls2, Integer.TYPE);
                        cls3.getMethod("getLong", cls2);
                        cls3.getMethod("putLong", cls2, cls2);
                        cls3.getMethod("copyMemory", cls2, cls2, cls2);
                        cls3.getMethod("copyMemory", Object.class, cls2, Object.class, cls2, cls2);
                        return true;
                    } catch (Throwable th) {
                        p92.m(th);
                        return false;
                    }
                }
            } catch (Throwable th2) {
                p92.m(th2);
            }
        }
        return false;
    }
}
