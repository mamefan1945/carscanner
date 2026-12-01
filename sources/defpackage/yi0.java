package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class yi0 {
    protected final String name;
    protected final int value;

    public yi0(String str, int i) {
        this.name = str;
        this.value = i;
    }

    public final String toString() {
        return String.format("%s(0x%04x)", this.name, Integer.valueOf(this.value));
    }
}
