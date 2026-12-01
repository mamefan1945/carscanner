package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ke3 extends ra3 {
    private static final ke3 zzb;
    private int zzd;
    private int zze;
    private int zzg;
    private int zzi;
    private String zzf = "";
    private String zzh = "";

    static {
        ke3 ke3Var = new ke3();
        zzb = ke3Var;
        ra3.p(ke3.class, ke3Var);
    }

    public static void q(ke3 ke3Var, he3 he3Var) {
        ke3Var.zzg = he3Var.a;
        ke3Var.zzd |= 4;
    }

    public static /* synthetic */ void r(ke3 ke3Var, int i) {
        ke3Var.zzd |= 1;
        ke3Var.zze = i;
    }

    public static fe3 s() {
        return (fe3) zzb.i();
    }

    public static /* synthetic */ void t(ke3 ke3Var, String str) {
        ke3Var.zzd |= 8;
        ke3Var.zzh = str;
    }

    public static /* synthetic */ void u(ke3 ke3Var, String str) {
        str.getClass();
        ke3Var.zzd |= 2;
        ke3Var.zzf = str;
    }

    public static /* synthetic */ void v(ke3 ke3Var, int i) {
        ke3Var.zzd |= 16;
        ke3Var.zzi = i;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0005\u0000\u0001\u0001\u0007\u0005\u0000\u0000\u0000\u0001င\u0000\u0002ဈ\u0001\u0004᠌\u0002\u0005ဈ\u0003\u0007င\u0004", new Object[]{"zzd", "zze", "zzf", "zzg", q53.d, "zzh", "zzi"});
        }
        if (i2 == 3) {
            return new ke3();
        }
        if (i2 == 4) {
            return new fe3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
