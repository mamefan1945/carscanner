package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ti3 extends vj3 {
    private static final ti3 zzb;
    private int zzd;
    private long zze;

    static {
        ti3 ti3Var = new ti3();
        zzb = ti3Var;
        vj3.l(ti3.class, ti3Var);
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0001\u0000\u0001\u0001\u0001\u0001\u0000\u0000\u0000\u0001ဂ\u0000", new Object[]{"zzd", "zze"});
        }
        if (i2 == 3) {
            return new ti3();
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
