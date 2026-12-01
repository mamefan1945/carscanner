package defpackage;

import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class nc1 {
    public static void a(boolean z, String str) {
        if (z) {
            return;
        }
        jj1.h(str);
    }

    public static void b(boolean z, String str, Object... objArr) {
        if (!z) {
            throw new IllegalArgumentException(String.format(str, objArr));
        }
    }

    public static void c(int i, int i2, String str) {
        if (i < 0) {
            Locale locale = Locale.US;
            throw new IllegalArgumentException(str + " is out of range of [0, " + i2 + "] (too low)");
        }
        if (i <= i2) {
            return;
        }
        Locale locale2 = Locale.US;
        throw new IllegalArgumentException(str + " is out of range of [0, " + i2 + "] (too high)");
    }

    public static void d(int i) {
        if (i >= 0) {
            return;
        }
        p5.g();
    }

    public static void e(int i, String str) {
        if (i >= 0) {
            return;
        }
        jj1.h(str);
    }

    public static void f(Object obj, String str) {
        if (obj != null) {
            return;
        }
        cs.h(str);
    }

    public static void g(String str, boolean z) {
        if (z) {
            return;
        }
        my1.k(str);
    }
}
