package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nf3 extends ra3 {
    private static final nf3 zzb;
    private int zzd;
    private int zze = 0;
    private Object zzf;
    private ue3 zzg;
    private we3 zzh;

    static {
        nf3 nf3Var = new nf3();
        zzb = nf3Var;
        ra3.p(nf3.class, nf3Var);
    }

    public static /* synthetic */ void q(nf3 nf3Var, ue3 ue3Var) {
        ue3Var.getClass();
        nf3Var.zzg = ue3Var;
        nf3Var.zzd |= 1;
    }

    public static /* synthetic */ void r(nf3 nf3Var, qf3 qf3Var) {
        nf3Var.zzf = qf3Var;
        nf3Var.zze = 8;
    }

    public static /* synthetic */ void s(nf3 nf3Var, tf3 tf3Var) {
        nf3Var.zzf = tf3Var;
        nf3Var.zze = 4;
    }

    public static lf3 t() {
        return (lf3) zzb.i();
    }

    public static /* synthetic */ void u(nf3 nf3Var, xd3 xd3Var) {
        nf3Var.zzf = xd3Var;
        nf3Var.zze = 2;
    }

    public static /* synthetic */ void v(nf3 nf3Var, be3 be3Var) {
        nf3Var.zzf = be3Var;
        nf3Var.zze = 3;
    }

    public static /* synthetic */ void w(nf3 nf3Var, ne3 ne3Var) {
        ne3Var.getClass();
        nf3Var.zzf = ne3Var;
        nf3Var.zze = 7;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\b\u0001\u0001\u0001\b\b\u0000\u0000\u0000\u0001ဉ\u0000\u0002<\u0000\u0003<\u0000\u0004<\u0000\u0005<\u0000\u0006ဉ\u0001\u0007<\u0000\b<\u0000", new Object[]{"zzf", "zze", "zzd", "zzg", xd3.class, be3.class, tf3.class, qe3.class, "zzh", ne3.class, qf3.class});
        }
        if (i2 == 3) {
            return new nf3();
        }
        if (i2 == 4) {
            return new lf3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
