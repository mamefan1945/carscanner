package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tc3 extends vj3 {
    private static final tc3 zzb;
    private int zzd;
    private String zze = "";
    private String zzf = "";

    static {
        tc3 tc3Var = new tc3();
        zzb = tc3Var;
        vj3.l(tc3.class, tc3Var);
    }

    public static rc3 m() {
        return (rc3) zzb.g();
    }

    public static /* synthetic */ void n(tc3 tc3Var, String str) {
        str.getClass();
        tc3Var.zzd |= 1;
        tc3Var.zze = str;
    }

    public static /* synthetic */ void o(tc3 tc3Var, String str) {
        str.getClass();
        tc3Var.zzd |= 2;
        tc3Var.zzf = str;
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001ለ\u0000\u0002ለ\u0001", new Object[]{"zzd", "zze", "zzf"});
        }
        if (i2 == 3) {
            return new tc3();
        }
        if (i2 == 4) {
            return new rc3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
