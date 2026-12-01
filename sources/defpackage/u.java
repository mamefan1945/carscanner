package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class u {
    public static void a(int i, int i2) {
        if (i < 0 || i >= i2) {
            v20.h(b2.l(i, "index: ", ", size: ", i2));
        }
    }

    public static void b(int i, int i2) {
        if (i < 0 || i > i2) {
            v20.h(b2.l(i, "index: ", ", size: ", i2));
        }
    }

    public static void c(int i, int i2, int i3) {
        if (i >= 0 && i2 <= i3) {
            if (i <= i2) {
                return;
            }
            jj1.h(b2.l(i, "fromIndex: ", " > toIndex: ", i2));
        } else {
            throw new IndexOutOfBoundsException("fromIndex: " + i + ", toIndex: " + i2 + ", size: " + i3);
        }
    }

    public static int d(int i, int i2) {
        int i3 = i + (i >> 1);
        if (i3 - i2 < 0) {
            i3 = i2;
        }
        if (i3 - 2147483639 > 0) {
            return i2 > 2147483639 ? Integer.MAX_VALUE : 2147483639;
        }
        return i3;
    }
}
