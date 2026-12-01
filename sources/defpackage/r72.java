package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class r72 implements Comparable {
    public static final q72 Companion = new q72();
    public static final byte MAX_VALUE = -1;
    public static final byte MIN_VALUE = 0;
    public static final int SIZE_BITS = 8;
    public static final int SIZE_BYTES = 1;
    public final byte a;

    public /* synthetic */ r72(byte b) {
        this.a = b;
    }

    @Override // java.lang.Comparable
    public final /* synthetic */ int compareTo(Object obj) {
        return im0.h(this.a & MAX_VALUE, ((r72) obj).a & MAX_VALUE);
    }

    public final boolean equals(Object obj) {
        if (obj instanceof r72) {
            return this.a == ((r72) obj).a;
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
