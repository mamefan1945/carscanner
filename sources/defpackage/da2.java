package defpackage;

import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class da2 implements Comparable, Serializable {
    public static final int SIZE_BITS = 128;
    public static final int SIZE_BYTES = 16;
    public final long a;
    public final long b;
    public static final ca2 Companion = new ca2();
    public static final da2 c = new da2(0, 0);

    public da2(long j, long j2) {
        this.a = j;
        this.b = j2;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        da2 da2Var = (da2) obj;
        da2Var.getClass();
        long j = da2Var.a;
        long j2 = this.a;
        if (j2 != j) {
            return Long.compare(j2 ^ Long.MIN_VALUE, j ^ Long.MIN_VALUE);
        }
        return Long.compare(this.b ^ Long.MIN_VALUE, da2Var.b ^ Long.MIN_VALUE);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof da2)) {
            return false;
        }
        da2 da2Var = (da2) obj;
        return this.a == da2Var.a && this.b == da2Var.b;
    }

    public final int hashCode() {
        long j = this.a ^ this.b;
        return (int) (j ^ (j >>> 32));
    }

    public final String toString() {
        byte[] bArr = new byte[36];
        im0.l(this.a, bArr, 0, 0, 4);
        bArr[8] = 45;
        im0.l(this.a, bArr, 9, 4, 6);
        bArr[13] = 45;
        im0.l(this.a, bArr, 14, 6, 8);
        bArr[18] = 45;
        im0.l(this.b, bArr, 19, 0, 2);
        bArr[23] = 45;
        im0.l(this.b, bArr, 24, 2, 8);
        return new String(bArr, ul.UTF_8);
    }
}
