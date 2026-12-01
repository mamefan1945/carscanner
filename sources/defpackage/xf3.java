package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xf3 extends vj3 {
    private static final xf3 zzb;

    static {
        xf3 xf3Var = new xf3();
        zzb = xf3Var;
        vj3.l(xf3.class, xf3Var);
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
            return new xf3();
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
