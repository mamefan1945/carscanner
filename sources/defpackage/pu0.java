package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class pu0 extends mu0 {
    public static final ou0 Companion = new ou0();

    public final boolean equals(Object obj) {
        if (!(obj instanceof pu0)) {
            return false;
        }
        if (isEmpty() && ((pu0) obj).isEmpty()) {
            return true;
        }
        pu0 pu0Var = (pu0) obj;
        return this.a == pu0Var.a && this.b == pu0Var.b;
    }

    public final int hashCode() {
        if (isEmpty()) {
            return -1;
        }
        long j = this.a;
        int i = ((int) (j ^ (j >>> 32))) * 31;
        long j2 = this.b;
        return i + ((int) ((j2 >>> 32) ^ j2));
    }

    public final boolean isEmpty() {
        return this.a > this.b;
    }

    public final String toString() {
        return this.a + ".." + this.b;
    }
}
