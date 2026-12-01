package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zc3 extends vj3 {
    private static final zc3 zzb;
    private int zzd;
    private int zze;
    private String zzf = "";
    private long zzg;

    static {
        zc3 zc3Var = new zc3();
        zzb = zc3Var;
        vj3.l(zc3.class, zc3Var);
    }

    public static yc3 m() {
        return (yc3) zzb.g();
    }

    public static /* synthetic */ void n(zc3 zc3Var, String str) {
        zc3Var.zzd |= 2;
        zc3Var.zzf = str;
    }

    public static /* synthetic */ void o(zc3 zc3Var, long j) {
        zc3Var.zzd |= 4;
        zc3Var.zzg = j;
    }

    public static /* synthetic */ void p(zc3 zc3Var, int i) {
        zc3Var.zze = i - 2;
        zc3Var.zzd |= 1;
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0000\u0000\u0001ဌ\u0000\u0002ለ\u0001\u0003ဂ\u0002", new Object[]{"zzd", "zze", "zzf", "zzg"});
        }
        if (i2 == 3) {
            return new zc3();
        }
        if (i2 == 4) {
            return new yc3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
