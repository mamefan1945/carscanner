package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class dm0 extends am0 {
    public static final cm0 Companion = new cm0();
    public static final dm0 d = new dm0(1, 0, 1);

    @Override // defpackage.am0
    public final boolean equals(Object obj) {
        if (!(obj instanceof dm0)) {
            return false;
        }
        if (isEmpty() && ((dm0) obj).isEmpty()) {
            return true;
        }
        dm0 dm0Var = (dm0) obj;
        return this.a == dm0Var.a && this.b == dm0Var.b;
    }

    @Override // defpackage.am0
    public final int hashCode() {
        if (isEmpty()) {
            return -1;
        }
        return (this.a * 31) + this.b;
    }

    @Override // defpackage.am0
    public final boolean isEmpty() {
        return this.a > this.b;
    }

    @Override // defpackage.am0
    public final String toString() {
        return this.a + ".." + this.b;
    }
}
