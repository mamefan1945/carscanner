package defpackage;

/* JADX WARN: Enum visitor error
jadx.core.utils.exceptions.JadxRuntimeException: Init of enum field 'zzc' uses external variables
	at jadx.core.dex.visitors.EnumVisitor.createEnumFieldByConstructor(EnumVisitor.java:485)
	at jadx.core.dex.visitors.EnumVisitor.processEnumFieldByRegister(EnumVisitor.java:422)
	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromFilledArray(EnumVisitor.java:351)
	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromInsn(EnumVisitor.java:284)
	at jadx.core.dex.visitors.EnumVisitor.convertToEnum(EnumVisitor.java:153)
	at jadx.core.dex.visitors.EnumVisitor.visit(EnumVisitor.java:102)
 */
/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ll3 {
    public static final /* synthetic */ ll3[] c;
    public static final ll3 zza;
    public static final ll3 zzb;
    public static final ll3 zzc;
    public static final ll3 zzd;
    public static final ll3 zze;
    public static final ll3 zzf;
    public static final ll3 zzg;
    public static final ll3 zzh;
    public static final ll3 zzi;
    public static final ll3 zzj;
    public static final ll3 zzk;
    public static final ll3 zzl;
    public static final ll3 zzm;
    public static final ll3 zzn;
    public static final ll3 zzo;
    public static final ll3 zzp;
    public static final ll3 zzq;
    public static final ll3 zzr;
    public final vl3 a;
    public final byte b;

    static {
        ll3 ll3Var = new ll3("DOUBLE", 0, vl3.zzd, 1);
        zza = ll3Var;
        ll3 ll3Var2 = new ll3("FLOAT", 1, vl3.zzc, 5);
        zzb = ll3Var2;
        vl3 vl3Var = vl3.zzb;
        ll3 ll3Var3 = new ll3("INT64", 2, vl3Var, 0);
        zzc = ll3Var3;
        ll3 ll3Var4 = new ll3("UINT64", 3, vl3Var, 0);
        zzd = ll3Var4;
        vl3 vl3Var2 = vl3.zza;
        ll3 ll3Var5 = new ll3("INT32", 4, vl3Var2, 0);
        zze = ll3Var5;
        ll3 ll3Var6 = new ll3("FIXED64", 5, vl3Var, 1);
        zzf = ll3Var6;
        ll3 ll3Var7 = new ll3("FIXED32", 6, vl3Var2, 5);
        zzg = ll3Var7;
        ll3 ll3Var8 = new ll3("BOOL", 7, vl3.zze, 0);
        zzh = ll3Var8;
        ll3 ll3Var9 = new ll3("STRING", 8, vl3.zzf, 2);
        zzi = ll3Var9;
        vl3 vl3Var3 = vl3.zzi;
        ll3 ll3Var10 = new ll3("GROUP", 9, vl3Var3, 3);
        zzj = ll3Var10;
        ll3 ll3Var11 = new ll3("MESSAGE", 10, vl3Var3, 2);
        zzk = ll3Var11;
        ll3 ll3Var12 = new ll3("BYTES", 11, vl3.zzg, 2);
        zzl = ll3Var12;
        ll3 ll3Var13 = new ll3("UINT32", 12, vl3Var2, 0);
        zzm = ll3Var13;
        ll3 ll3Var14 = new ll3("ENUM", 13, vl3.zzh, 0);
        zzn = ll3Var14;
        ll3 ll3Var15 = new ll3("SFIXED32", 14, vl3Var2, 5);
        zzo = ll3Var15;
        ll3 ll3Var16 = new ll3("SFIXED64", 15, vl3Var, 1);
        zzp = ll3Var16;
        ll3 ll3Var17 = new ll3("SINT32", 16, vl3Var2, 0);
        zzq = ll3Var17;
        ll3 ll3Var18 = new ll3("SINT64", 17, vl3Var, 0);
        zzr = ll3Var18;
        c = new ll3[]{ll3Var, ll3Var2, ll3Var3, ll3Var4, ll3Var5, ll3Var6, ll3Var7, ll3Var8, ll3Var9, ll3Var10, ll3Var11, ll3Var12, ll3Var13, ll3Var14, ll3Var15, ll3Var16, ll3Var17, ll3Var18};
    }

    /* JADX WARN: Multi-variable type inference failed */
    public ll3(String str, int i, vl3 vl3Var, int i2) {
        super(str, i);
        this.a = vl3Var;
        this.b = i2;
    }

    public static ll3[] values() {
        return (ll3[]) c.clone();
    }
}
