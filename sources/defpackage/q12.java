package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class q12 {
    public static final m12 ANYRTL_LTR;
    public static final m12 FIRSTSTRONG_LTR;
    public static final m12 FIRSTSTRONG_RTL;
    public static final m12 LOCALE;
    public static final m12 LTR = new o12(null, false);
    public static final m12 RTL = new o12(null, true);

    static {
        bh0 bh0Var = bh0.c;
        FIRSTSTRONG_LTR = new o12(bh0Var, false);
        FIRSTSTRONG_RTL = new o12(bh0Var, true);
        ANYRTL_LTR = new o12(jg0.b, false);
        LOCALE = p12.b;
    }
}
