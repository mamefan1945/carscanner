package defpackage;

import android.os.Build;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xc3 extends vj3 {
    private static final xc3 zzb;
    private int zzd;
    private int zze;
    private String zzf = "";
    private String zzg = "";
    private int zzh;

    static {
        xc3 xc3Var = new xc3();
        zzb = xc3Var;
        vj3.l(xc3.class, xc3Var);
    }

    public static wc3 m() {
        return (wc3) zzb.g();
    }

    public static /* synthetic */ void n(xc3 xc3Var, int i) {
        xc3Var.zzd |= 8;
        xc3Var.zzh = i;
    }

    public static /* synthetic */ void o(xc3 xc3Var) {
        String str = Build.MODEL;
        str.getClass();
        xc3Var.zzd |= 4;
        xc3Var.zzg = str;
    }

    public static /* synthetic */ void p(xc3 xc3Var) {
        String str = Build.VERSION.RELEASE;
        str.getClass();
        xc3Var.zzd |= 2;
        xc3Var.zzf = str;
    }

    public static /* synthetic */ void q(xc3 xc3Var) {
        xc3Var.zze = 1;
        xc3Var.zzd = 1 | xc3Var.zzd;
    }

    @Override // defpackage.vj3
    public final Object f(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new uk3(zzb, "\u0004\u0004\u0000\u0001\u0001\u0004\u0004\u0000\u0000\u0000\u0001ဌ\u0000\u0002ለ\u0001\u0003ለ\u0002\u0004င\u0003", new Object[]{"zzd", "zze", "zzf", "zzg", "zzh"});
        }
        if (i2 == 3) {
            return new xc3();
        }
        if (i2 == 4) {
            return new wc3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
