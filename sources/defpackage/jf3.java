package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jf3 extends ra3 {
    private static final jf3 zzb;
    private int zzd;
    private ab3 zze = oc3.e;
    private String zzf = "";
    private boolean zzg;

    static {
        jf3 jf3Var = new jf3();
        zzb = jf3Var;
        ra3.p(jf3.class, jf3Var);
    }

    public static jf3 q() {
        return zzb;
    }

    public static /* synthetic */ void r(jf3 jf3Var, boolean z) {
        jf3Var.zzd |= 2;
        jf3Var.zzg = z;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0003\u0000\u0001\u0001\u0003\u0003\u0000\u0001\u0000\u0001\u001b\u0002ဈ\u0000\u0003ဇ\u0001", new Object[]{"zzd", "zze", if3.class, "zzf", "zzg"});
        }
        if (i2 == 3) {
            return new jf3();
        }
        if (i2 == 4) {
            return new bf3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
