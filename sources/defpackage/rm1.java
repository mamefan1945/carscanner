package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rm1 {
    public static rm1 b;
    public static final sm1 c = new sm1(0, false, false, 0, 0);
    public sm1 a;

    public static synchronized rm1 a() {
        rm1 rm1Var;
        rm1Var = b;
        if (rm1Var == null) {
            rm1Var = new rm1();
            b = rm1Var;
        }
        return rm1Var;
    }
}
