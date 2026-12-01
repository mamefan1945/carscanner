package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qf3 extends ra3 {
    private static final qf3 zzb;
    private int zzd;
    private ke3 zze;
    private long zzf;

    static {
        qf3 qf3Var = new qf3();
        zzb = qf3Var;
        ra3.p(qf3.class, qf3Var);
    }

    public static pf3 q() {
        return (pf3) zzb.i();
    }

    public static /* synthetic */ void r(qf3 qf3Var, ke3 ke3Var) {
        qf3Var.zze = ke3Var;
        qf3Var.zzd |= 1;
    }

    public static /* synthetic */ void s(qf3 qf3Var, long j) {
        qf3Var.zzd |= 2;
        qf3Var.zzf = j;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001ဉ\u0000\u0002ဂ\u0001", new Object[]{"zzd", "zze", "zzf"});
        }
        if (i2 == 3) {
            return new qf3();
        }
        if (i2 == 4) {
            return new pf3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
