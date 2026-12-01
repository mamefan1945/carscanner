package defpackage;

import java.math.BigInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ra2 implements Comparable {
    public static final qa2 Companion = new qa2();
    public static final ra2 f;
    public final int a;
    public final int b;
    public final int c;
    public final String d;
    public final j02 e = new j02(new ee0(this, 2));

    static {
        new ra2(0, 0, 0, "");
        f = new ra2(0, 1, 0, "");
        new ra2(1, 0, 0, "");
    }

    public ra2(int i, int i2, int i3, String str) {
        this.a = i;
        this.b = i2;
        this.c = i3;
        this.d = str;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        ra2 ra2Var = (ra2) obj;
        ra2Var.getClass();
        Object value = this.e.getValue();
        value.getClass();
        Object value2 = ra2Var.e.getValue();
        value2.getClass();
        return ((BigInteger) value).compareTo((BigInteger) value2);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof ra2)) {
            return false;
        }
        ra2 ra2Var = (ra2) obj;
        return this.a == ra2Var.a && this.b == ra2Var.b && this.c == ra2Var.c;
    }

    public final int hashCode() {
        return ((((527 + this.a) * 31) + this.b) * 31) + this.c;
    }

    public final String toString() {
        String str = this.d;
        String strConcat = !ty1.x(str) ? "-".concat(str) : "";
        StringBuilder sb = new StringBuilder();
        sb.append(this.a);
        sb.append('.');
        sb.append(this.b);
        sb.append('.');
        return b2.r(sb, strConcat, this.c);
    }
}
