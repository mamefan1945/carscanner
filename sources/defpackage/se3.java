package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class se3 extends vj3 {
    private static final se3 zzb;

    static {
        se3 se3Var = new se3();
        zzb = se3Var;
        vj3.l(se3.class, se3Var);
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0000", null);
        }
        if (i2 == 3) {
            return new se3();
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
