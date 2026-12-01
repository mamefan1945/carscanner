package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a13 {
    public static final a13 c;
    public static final a13 d;
    public final boolean a;
    public final Throwable b;

    static {
        if (p13.f) {
            d = null;
            c = null;
        } else {
            d = new a13(null, false);
            c = new a13(null, true);
        }
    }

    public a13(Throwable th, boolean z) {
        this.a = z;
        this.b = th;
    }
}
