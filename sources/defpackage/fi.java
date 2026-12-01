package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class fi {
    public static final ThreadLocal a = new ThreadLocal();
    public static final Class b;
    public static final long c;

    /* JADX WARN: Code duplicated, block: B:12:0x0028  */
    static {
        Class<?> cls;
        long jObjectFieldOffset;
        try {
            cls = Class.forName("java.io.FileOutputStream");
        } catch (ClassNotFoundException unused) {
            cls = null;
        }
        b = cls;
        if (cls != null) {
            try {
                if (p92.e) {
                    jObjectFieldOffset = ((Unsafe) p92.c.a).objectFieldOffset(cls.getDeclaredField("channel"));
                } else {
                    jObjectFieldOffset = -1;
                }
            } catch (Throwable unused2) {
            }
        } else {
            jObjectFieldOffset = -1;
        }
        c = jObjectFieldOffset;
    }
}
