package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nl3 {
    public static final /* synthetic */ nl3[] a;
    public static final nl3 zza;
    public static final nl3 zzb;
    public static final nl3 zzc;
    public static final nl3 zzd;

    static {
        nl3 nl3Var = new nl3("SUCCESS", 0);
        zza = nl3Var;
        nl3 nl3Var2 = new nl3("PERMANENT_FAILURE", 1);
        zzb = nl3Var2;
        nl3 nl3Var3 = new nl3("RETRIABLE_FAILURE", 2);
        zzc = nl3Var3;
        nl3 nl3Var4 = new nl3("BUFFERED", 3);
        zzd = nl3Var4;
        a = new nl3[]{nl3Var, nl3Var2, nl3Var3, nl3Var4};
    }

    public static nl3[] values() {
        return (nl3[]) a.clone();
    }
}
