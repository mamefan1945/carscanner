package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oa3 extends vj3 {
    private static final oa3 zzb;

    static {
        oa3 oa3Var = new oa3();
        zzb = oa3Var;
        vj3.l(oa3.class, oa3Var);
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
            return new oa3();
        }
        if (i2 == 4) {
            return new i83(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
