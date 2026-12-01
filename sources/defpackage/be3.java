package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class be3 extends ra3 {
    private static final be3 zzb;
    private int zzd;
    private int zze = 0;
    private Object zzf;
    private int zzg;
    private int zzh;

    static {
        be3 be3Var = new be3();
        zzb = be3Var;
        ra3.p(be3.class, be3Var);
    }

    public static /* synthetic */ void q(be3 be3Var, jf3 jf3Var) {
        be3Var.zzf = jf3Var;
        be3Var.zze = 4;
    }

    public static /* synthetic */ void r(be3 be3Var, wf3 wf3Var) {
        be3Var.zzf = wf3Var;
        be3Var.zze = 3;
    }

    public static /* synthetic */ void s(be3 be3Var, int i) {
        be3Var.zzg = i - 1;
        be3Var.zzd |= 1;
    }

    public static zd3 t() {
        return (zd3) zzb.i();
    }

    public static void v(be3 be3Var, oe3 oe3Var) {
        be3Var.zzh = oe3Var.a;
        be3Var.zzd |= 2;
    }

    public static /* synthetic */ void w(be3 be3Var, af3 af3Var) {
        be3Var.zzf = af3Var;
        be3Var.zze = 2;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0005\u0001\u0001\u0001\u0005\u0005\u0000\u0000\u0000\u0001᠌\u0000\u0002<\u0000\u0003<\u0000\u0004<\u0000\u0005᠌\u0001", new Object[]{"zzf", "zze", "zzd", "zzg", q53.c, af3.class, wf3.class, jf3.class, "zzh", q53.e});
        }
        if (i2 == 3) {
            return new be3();
        }
        if (i2 == 4) {
            return new zd3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }

    public final jf3 u() {
        return this.zze == 4 ? (jf3) this.zzf : jf3.q();
    }
}
