package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zg3 extends vj3 {
    private static final zg3 zzb;
    private int zzd;
    private lk3 zzh = lk3.b;
    private String zze = "";
    private String zzf = "";
    private String zzg = "";

    static {
        zg3 zg3Var = new zg3();
        zzb = zg3Var;
        vj3.l(zg3.class, zg3Var);
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0004\u0000\u0001\u0001\u0004\u0004\u0001\u0000\u0000\u0001ဈ\u0000\u0002ဈ\u0001\u0003ဈ\u0002\u00042", new Object[]{"zzd", "zze", "zzf", "zzg", "zzh", yg3.a});
        }
        if (i2 == 3) {
            return new zg3();
        }
        if (i2 == 4) {
            return new xg3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
