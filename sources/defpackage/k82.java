package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class k82 implements Comparable {
    public static final j82 Companion = new j82();
    public static final short MAX_VALUE = -1;
    public static final short MIN_VALUE = 0;
    public static final int SIZE_BITS = 16;
    public static final int SIZE_BYTES = 2;
    public final short a;

    public /* synthetic */ k82(short s) {
        this.a = s;
    }

    @Override // java.lang.Comparable
    public final /* synthetic */ int compareTo(Object obj) {
        return im0.h(this.a & MAX_VALUE, ((k82) obj).a & MAX_VALUE);
    }

    public final boolean equals(Object obj) {
        if (obj instanceof k82) {
            return this.a == ((k82) obj).a;
        }
        return false;
    }

    public final int hashCode() {
        return this.a;
    }

    public final String toString() {
        return String.valueOf(this.a & MAX_VALUE);
    }
}
