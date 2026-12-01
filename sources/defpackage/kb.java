package defpackage;

import java.util.ConcurrentModificationException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class kb {
    public static final int ARRAY_SET_BASE_SIZE = 4;

    public static final int a(jb jbVar, Object obj, int i) {
        int i2 = jbVar.c;
        if (i2 == 0) {
            return -1;
        }
        try {
            int iA = is.a(i2, i, jbVar.a);
            if (iA < 0 || im0.c(obj, jbVar.b[iA])) {
                return iA;
            }
            int i3 = iA + 1;
            while (i3 < i2 && jbVar.a[i3] == i) {
                if (im0.c(obj, jbVar.b[i3])) {
                    return i3;
                }
                i3++;
            }
            for (int i4 = iA - 1; i4 >= 0 && jbVar.a[i4] == i; i4--) {
                if (im0.c(obj, jbVar.b[i4])) {
                    return i4;
                }
            }
            return ~i3;
        } catch (IndexOutOfBoundsException unused) {
            throw new ConcurrentModificationException();
        }
    }
}
