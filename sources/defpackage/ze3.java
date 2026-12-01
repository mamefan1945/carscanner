package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ze3 extends vj3 {
    private static final ze3 zzb;
    private int zzd;
    private ye3 zze;
    private ve3 zzf;

    static {
        ze3 ze3Var = new ze3();
        zzb = ze3Var;
        vj3.l(ze3.class, ze3Var);
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001ဉ\u0000\u0002ဉ\u0001", new Object[]{"zzd", "zze", "zzf"});
        }
        if (i2 == 3) {
            return new ze3();
        }
        if (i2 == 4) {
            return new td3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
