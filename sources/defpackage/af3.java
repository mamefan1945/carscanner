package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class af3 extends ra3 {
    private static final af3 zzb;
    private int zzd;
    private int zze;

    static {
        af3 af3Var = new af3();
        zzb = af3Var;
        ra3.p(af3.class, af3Var);
    }

    public static xe3 q() {
        return (xe3) zzb.i();
    }

    public static /* synthetic */ void r(af3 af3Var, int i) {
        af3Var.zze = i - 1;
        af3Var.zzd |= 1;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0001\u0000\u0001\u0001\u0001\u0001\u0000\u0000\u0000\u0001᠌\u0000", new Object[]{"zzd", "zze", q53.g});
        }
        if (i2 == 3) {
            return new af3();
        }
        if (i2 == 4) {
            return new xe3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
