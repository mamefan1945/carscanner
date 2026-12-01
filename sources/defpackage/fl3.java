package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fl3 extends vj3 {
    private static final fl3 zzb;
    private long zzd;
    private int zze;

    static {
        fl3 fl3Var = new fl3();
        zzb = fl3Var;
        vj3.l(fl3.class, fl3Var);
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0000\u0002\u0000\u0000\u0001\u0002\u0002\u0000\u0000\u0000\u0001\u0002\u0002\u0004", new Object[]{"zzd", "zze"});
        }
        if (i2 == 3) {
            return new fl3();
        }
        if (i2 == 4) {
            return new wi3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
