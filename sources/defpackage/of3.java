package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class of3 extends ra3 {
    private static final of3 zzb;
    private int zzd;
    private int zzf;
    private ab3 zze = oc3.e;
    private String zzg = "";

    static {
        of3 of3Var = new of3();
        zzb = of3Var;
        ra3.p(of3.class, of3Var);
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0001\u0000\u0001\u001a\u0002င\u0000\u0003ဈ\u0001", new Object[]{"zzd", "zze", "zzf", "zzg"});
        }
        if (i2 == 3) {
            return new of3();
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
