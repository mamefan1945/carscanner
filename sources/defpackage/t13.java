package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t13 extends RuntimeException {
    public final int a;

    public t13(String str) {
        super(str);
        this.a = -1;
    }

    public t13(String str, int i) {
        super(str);
        this.a = i;
    }

    public t13(String str, Exception exc) {
        super(str, exc);
        this.a = -1;
    }

    public t13(String str, Exception exc, int i) {
        super(str, exc);
        this.a = i;
    }
}
