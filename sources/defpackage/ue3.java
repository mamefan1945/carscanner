package defpackage;

import android.os.Build;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ue3 extends ra3 {
    private static final ue3 zzb;
    private int zzd;
    private int zzh;
    private long zzi;
    private long zzj;
    private boolean zzk;
    private int zzl;
    private int zzm;
    private long zzn;
    private int zzs;
    private String zze = "";
    private String zzf = "";
    private String zzg = "";
    private String zzo = "";
    private String zzp = "";
    private String zzq = "";
    private String zzr = "";

    static {
        ue3 ue3Var = new ue3();
        zzb = ue3Var;
        ra3.p(ue3.class, ue3Var);
    }

    public static /* synthetic */ void A(ue3 ue3Var) {
        ue3Var.zzd |= 1;
        ue3Var.zze = "8.1.0";
    }

    public static /* synthetic */ void B(ue3 ue3Var, String str) {
        ue3Var.zzd |= 2;
        ue3Var.zzf = str;
    }

    public static re3 C() {
        return (re3) zzb.i();
    }

    public static /* synthetic */ void D(ue3 ue3Var, int i) {
        ue3Var.zzd |= 128;
        ue3Var.zzl = i;
    }

    public static /* synthetic */ void E(ue3 ue3Var, int i) {
        ue3Var.zzd |= 256;
        ue3Var.zzm = i;
    }

    public static /* synthetic */ void F(ue3 ue3Var, int i) {
        ue3Var.zzd |= 8;
        ue3Var.zzh = i;
    }

    public static /* synthetic */ void q(ue3 ue3Var, long j) {
        ue3Var.zzd |= 16;
        ue3Var.zzi = j;
    }

    public static /* synthetic */ void r(ue3 ue3Var, long j) {
        ue3Var.zzd |= 32;
        ue3Var.zzj = j;
    }

    public static /* synthetic */ void s(ue3 ue3Var) {
        ue3Var.zzd |= 512;
        ue3Var.zzn = 828052417L;
    }

    public static /* synthetic */ void t(ue3 ue3Var, String str) {
        str.getClass();
        ue3Var.zzd |= 4;
        ue3Var.zzg = str;
    }

    public static /* synthetic */ void u(ue3 ue3Var) {
        String str = Build.BRAND;
        str.getClass();
        ue3Var.zzd |= 1024;
        ue3Var.zzo = str;
    }

    public static /* synthetic */ void v(ue3 ue3Var) {
        String str = Build.FINGERPRINT;
        str.getClass();
        ue3Var.zzd |= 8192;
        ue3Var.zzr = str;
    }

    public static /* synthetic */ void w(ue3 ue3Var) {
        String str = Build.MANUFACTURER;
        str.getClass();
        ue3Var.zzd |= 4096;
        ue3Var.zzq = str;
    }

    public static /* synthetic */ void x(ue3 ue3Var) {
        String str = Build.MODEL;
        str.getClass();
        ue3Var.zzd |= 2048;
        ue3Var.zzp = str;
    }

    public static /* synthetic */ void y(ue3 ue3Var, int i) {
        ue3Var.zzd |= AccessibilityNodeInfoCompat.ACTION_COPY;
        ue3Var.zzs = i;
    }

    public static /* synthetic */ void z(ue3 ue3Var, boolean z) {
        ue3Var.zzd |= 64;
        ue3Var.zzk = z;
    }

    @Override // defpackage.ra3
    public final Object h(int i) {
        int i2 = i - 1;
        if (i2 == 0) {
            return (byte) 1;
        }
        if (i2 == 2) {
            return new qc3(zzb, "\u0004\u000f\u0000\u0001\u0001\u000f\u000f\u0000\u0000\u0000\u0001ဈ\u0000\u0002ဈ\u0002\u0003င\u0003\u0004ဂ\u0004\u0005ဈ\u0001\u0006ဂ\u0005\u0007ဇ\u0006\bင\u0007\tင\b\nဂ\t\u000bဈ\n\fဈ\u000b\rဈ\f\u000eဈ\r\u000fင\u000e", new Object[]{"zzd", "zze", "zzg", "zzh", "zzi", "zzf", "zzj", "zzk", "zzl", "zzm", "zzn", "zzo", "zzp", "zzq", "zzr", "zzs"});
        }
        if (i2 == 3) {
            return new ue3();
        }
        if (i2 == 4) {
            return new re3(zzb);
        }
        if (i2 == 5) {
            return zzb;
        }
        throw null;
    }
}
