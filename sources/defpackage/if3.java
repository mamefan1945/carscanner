package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class if3 extends ra3 {
    private static final if3 zzb;
    private int zzd;
    private int zze;
    private String zzf = "";

    static {
        if3 if3Var = new if3();
        zzb = if3Var;
        ra3.p(if3.class, if3Var);
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0002\u0000\u0001\u0001\u0002\u0002\u0000\u0000\u0000\u0001᠌\u0000\u0002ဈ\u0001", new Object[]{"zzd", "zze", q53.h, "zzf"});
        }
        if (i2 == 3) {
            return new if3();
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
