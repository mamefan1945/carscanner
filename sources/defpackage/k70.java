package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k70 {
    public final long denominator;
    public final long numerator;

    public k70(long j, long j2) {
        if (j2 == 0) {
            this.numerator = 0L;
            this.denominator = 1L;
        } else {
            this.numerator = j;
            this.denominator = j2;
        }
    }

    public static k70 a(double d) {
        long j;
        long j2;
        long j3 = 1;
        if (d >= 9.223372036854776E18d || d <= -9.223372036854776E18d) {
            return new k70(d > 0.0d ? hu0.MAX_VALUE : Long.MIN_VALUE, 1L);
        }
        double dAbs = Math.abs(d);
        long j4 = 0;
        long j5 = 1;
        double d2 = dAbs;
        long j6 = 0;
        while (true) {
            double d3 = d2 % 1.0d;
            long j7 = (long) (d2 - d3);
            j = j6 + (j7 * j3);
            j2 = (j7 * j4) + j5;
            d2 = 1.0d / d3;
            long j8 = j3;
            if (Math.abs(dAbs - (j / j2)) <= 1.0E-8d * dAbs) {
                break;
            }
            j5 = j4;
            j3 = j;
            j6 = j8;
            j4 = j2;
        }
        if (d < 0.0d) {
            j = -j;
        }
        return new k70(j, j2);
    }

    public final String toString() {
        return this.numerator + "/" + this.denominator;
    }
}
