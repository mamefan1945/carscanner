package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hd3 extends vj3 {
    private static final hd3 zzb;
    private int zzd;
    private zc3 zze;
    private gd3 zzg;
    private xc3 zzh;
    private tc3 zzi;
    private String zzf = "";
    private yj3 zzj = tk3.e;

    static {
        hd3 hd3Var = new hd3();
        zzb = hd3Var;
        vj3.l(hd3.class, hd3Var);
    }

    public static uc3 m() {
        return (uc3) zzb.g();
    }

    public static void n(hd3 hd3Var, String str) {
        str.getClass();
        yj3 yj3VarA = hd3Var.zzj;
        if (!((dj3) yj3VarA).a) {
            int size = yj3VarA.size();
            yj3VarA = yj3VarA.a(size + size);
            hd3Var.zzj = yj3VarA;
        }
        yj3VarA.add(str);
    }

    public static /* synthetic */ void o(hd3 hd3Var, String str) {
        hd3Var.zzd |= 2;
        hd3Var.zzf = str;
    }

    public static /* synthetic */ void p(hd3 hd3Var, tc3 tc3Var) {
        hd3Var.zzi = tc3Var;
        hd3Var.zzd |= 16;
    }

    public static /* synthetic */ void q(hd3 hd3Var, xc3 xc3Var) {
        hd3Var.zzh = xc3Var;
        hd3Var.zzd |= 8;
    }

    public static /* synthetic */ void r(hd3 hd3Var, zc3 zc3Var) {
        hd3Var.zze = zc3Var;
        hd3Var.zzd |= 1;
    }

    public static /* synthetic */ void s(hd3 hd3Var, gd3 gd3Var) {
        hd3Var.zzg = gd3Var;
        hd3Var.zzd |= 4;
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0006\u0000\u0001\u0001\u0006\u0006\u0000\u0001\u0000\u0001ဉ\u0000\u0002ለ\u0001\u0003ဉ\u0002\u0004ဉ\u0003\u0005ဉ\u0004\u0006Ț", new Object[]{"zzd", "zze", "zzf", "zzg", "zzh", "zzi", "zzj"});
        }
        if (i2 == 3) {
            return new hd3();
        }
        if (i2 == 4) {
            return new uc3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
