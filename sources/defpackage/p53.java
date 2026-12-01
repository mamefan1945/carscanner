package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p53 extends ra3 {
    private static final p53 zzb;
    private int zzd;
    private String zze = "";

    static {
        p53 p53Var = new p53();
        zzb = p53Var;
        ra3.p(p53.class, p53Var);
    }

    public static m53 q() {
        return (m53) zzb.i();
    }

    public static /* synthetic */ void r(p53 p53Var, String str) {
        p53Var.zzd |= 1;
        p53Var.zze = str;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u0001\u0000\u0001\u0001\u0001\u0001\u0000\u0000\u0000\u0001ဈ\u0000", new Object[]{"zzd", "zze"});
        }
        if (i2 == 3) {
            return new p53();
        }
        if (i2 == 4) {
            return new m53(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
