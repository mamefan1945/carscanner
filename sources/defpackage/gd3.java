package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gd3 extends vj3 {
    private static final gd3 zzb;
    private int zzd;
    private String zze = "";

    static {
        gd3 gd3Var = new gd3();
        zzb = gd3Var;
        vj3.l(gd3.class, gd3Var);
    }

    public static ad3 m() {
        return (ad3) zzb.g();
    }

    public static /* synthetic */ void n(gd3 gd3Var) {
        gd3Var.zzd |= 1;
        gd3Var.zze = "4.0.0";
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0001\u0000\u0001\u0001\u0001\u0001\u0000\u0000\u0000\u0001ለ\u0000", new Object[]{"zzd", "zze"});
        }
        if (i2 == 3) {
            return new gd3();
        }
        if (i2 == 4) {
            return new ad3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
