package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ne3 extends ra3 {
    private static final ne3 zzb;

    static {
        ne3 ne3Var = new ne3();
        zzb = ne3Var;
        ra3.p(ne3.class, ne3Var);
    }

    public static ne3 q() {
        return zzb;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0000", null);
        }
        if (i2 == 3) {
            return new ne3();
        }
        if (i2 == 4) {
            return new le3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
