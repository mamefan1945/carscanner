package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wf3 extends ra3 {
    private static final wf3 zzb;
    private int zzd;
    private int zze;
    private boolean zzf;
    private long zzg;
    private boolean zzh;
    private int zzi;

    static {
        wf3 wf3Var = new wf3();
        zzb = wf3Var;
        ra3.p(wf3.class, wf3Var);
    }

    public static /* synthetic */ void q(wf3 wf3Var) {
        wf3Var.zzd |= 2;
        wf3Var.zzf = true;
    }

    public static uf3 r() {
        return (uf3) zzb.i();
    }

    public static /* synthetic */ void s(wf3 wf3Var, boolean z) {
        wf3Var.zzd |= 8;
        wf3Var.zzh = z;
    }

    public static /* synthetic */ void t(wf3 wf3Var, int i) {
        wf3Var.zzd |= 16;
        wf3Var.zzi = i;
    }

    public static /* synthetic */ void u(wf3 wf3Var, long j) {
        wf3Var.zzd |= 4;
        wf3Var.zzg = j;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0005\u0000\u0001\u0001\u0005\u0005\u0000\u0000\u0000\u0001င\u0000\u0002ဇ\u0001\u0003ဂ\u0002\u0004ဇ\u0003\u0005င\u0004", new Object[]{"zzd", "zze", "zzf", "zzg", "zzh", "zzi"});
        }
        if (i2 == 3) {
            return new wf3();
        }
        if (i2 == 4) {
            return new uf3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
