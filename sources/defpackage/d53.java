package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d53 extends ra3 {
    private static final d53 zzb;
    private int zzd;
    private p53 zze;
    private p53 zzf;
    private int zzg;

    static {
        d53 d53Var = new d53();
        zzb = d53Var;
        ra3.p(d53.class, d53Var);
    }

    public static z43 q() {
        return (z43) zzb.i();
    }

    public static /* synthetic */ void r(d53 d53Var, p53 p53Var) {
        d53Var.zze = p53Var;
        d53Var.zzd |= 1;
    }

    public static /* synthetic */ void s(d53 d53Var, p53 p53Var) {
        d53Var.zzf = p53Var;
        d53Var.zzd |= 2;
    }

    public static /* synthetic */ void t(d53 d53Var, int i) {
        d53Var.zzg = i - 1;
        d53Var.zzd |= 4;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0000\u0000\u0001ဉ\u0000\u0002ဉ\u0001\u0003᠌\u0002", new Object[]{"zzd", "zze", "zzf", "zzg", q53.b});
        }
        if (i2 == 3) {
            return new d53();
        }
        if (i2 == 4) {
            return new z43(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
