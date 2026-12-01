package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class me3 extends vj3 {
    private static final me3 zzb;
    private int zzd;
    private int zze = 0;
    private Object zzf;
    private long zzg;
    private int zzh;

    static {
        me3 me3Var = new me3();
        zzb = me3Var;
        vj3.l(me3.class, me3Var);
    }

    public static je3 m() {
        return (je3) zzb.g();
    }

    public static /* synthetic */ void n(me3 me3Var, hd3 hd3Var) {
        me3Var.zzf = hd3Var;
        me3Var.zze = 38;
    }

    public static /* synthetic */ void o(me3 me3Var, long j) {
        me3Var.zzd |= 1;
        me3Var.zzg = j;
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0019\u0001\u0001\b&\u0019\u0000\u0000\u0000\b<\u0000\tဂ\u0000\u000b<\u0000\f<\u0000\r<\u0000\u000f<\u0000\u0011<\u0000\u0012<\u0000\u0013<\u0000\u0014<\u0000\u0015<\u0000\u0016<\u0000\u0019<\u0000\u001a<\u0000\u001b<\u0000\u001dင\u0001\u001e<\u0000\u001f<\u0000 <\u0000!<\u0000\"<\u0000#<\u0000$<\u0000%<\u0000&<\u0000", new Object[]{"zzf", "zze", "zzd", wg3.class, "zzg", ih3.class, ze3.class, ja3.class, dg3.class, ib3.class, ie3.class, sa3.class, fc3.class, mf3.class, sf3.class, hi3.class, dh3.class, vi3.class, "zzh", ui3.class, qh3.class, pc3.class, di3.class, wh3.class, mb3.class, xi3.class, ii3.class, hd3.class});
        }
        if (i2 == 3) {
            return new me3();
        }
        if (i2 == 4) {
            return new je3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
