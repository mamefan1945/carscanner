package defpackage;

/* JADX WARN: Enum visitor error
jadx.core.utils.exceptions.JadxRuntimeException: Init of enum field 'zza' uses external variables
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
public final class ca3 {
    public static final ca3[] b;
    public static final /* synthetic */ ca3[] c;
    public static final ca3 zzA;
    public static final ca3 zzB;
    public static final ca3 zzC;
    public static final ca3 zzD;
    public static final ca3 zzE;
    public static final ca3 zzF;
    public static final ca3 zzG;
    public static final ca3 zzH;
    public static final ca3 zzI;
    public static final ca3 zzJ;
    public static final ca3 zzK;
    public static final ca3 zzL;
    public static final ca3 zzM;
    public static final ca3 zzN;
    public static final ca3 zzO;
    public static final ca3 zzP;
    public static final ca3 zzQ;
    public static final ca3 zzR;
    public static final ca3 zzS;
    public static final ca3 zzT;
    public static final ca3 zzU;
    public static final ca3 zzV;
    public static final ca3 zzW;
    public static final ca3 zzX;
    public static final ca3 zzY;
    public static final ca3 zza;
    public static final ca3 zzb;
    public static final ca3 zzc;
    public static final ca3 zzd;
    public static final ca3 zze;
    public static final ca3 zzf;
    public static final ca3 zzg;
    public static final ca3 zzh;
    public static final ca3 zzi;
    public static final ca3 zzj;
    public static final ca3 zzk;
    public static final ca3 zzl;
    public static final ca3 zzm;
    public static final ca3 zzn;
    public static final ca3 zzo;
    public static final ca3 zzp;
    public static final ca3 zzq;
    public static final ca3 zzr;
    public static final ca3 zzs;
    public static final ca3 zzt;
    public static final ca3 zzu;
    public static final ca3 zzv;
    public static final ca3 zzw;
    public static final ca3 zzx;
    public static final ca3 zzy;
    public static final ca3 zzz;
    public final byte a;

    static {
        kb3 kb3Var = kb3.DOUBLE;
        ca3 ca3Var = new ca3("DOUBLE", 0, 0, 1, kb3Var);
        zza = ca3Var;
        kb3 kb3Var2 = kb3.FLOAT;
        ca3 ca3Var2 = new ca3("FLOAT", 1, 1, 1, kb3Var2);
        zzb = ca3Var2;
        kb3 kb3Var3 = kb3.LONG;
        ca3 ca3Var3 = new ca3("INT64", 2, 2, 1, kb3Var3);
        zzc = ca3Var3;
        ca3 ca3Var4 = new ca3("UINT64", 3, 3, 1, kb3Var3);
        zzd = ca3Var4;
        kb3 kb3Var4 = kb3.INT;
        ca3 ca3Var5 = new ca3("INT32", 4, 4, 1, kb3Var4);
        zze = ca3Var5;
        ca3 ca3Var6 = new ca3("FIXED64", 5, 5, 1, kb3Var3);
        zzf = ca3Var6;
        ca3 ca3Var7 = new ca3("FIXED32", 6, 6, 1, kb3Var4);
        zzg = ca3Var7;
        kb3 kb3Var5 = kb3.BOOLEAN;
        ca3 ca3Var8 = new ca3("BOOL", 7, 7, 1, kb3Var5);
        zzh = ca3Var8;
        kb3 kb3Var6 = kb3.STRING;
        ca3 ca3Var9 = new ca3("STRING", 8, 8, 1, kb3Var6);
        zzi = ca3Var9;
        kb3 kb3Var7 = kb3.MESSAGE;
        ca3 ca3Var10 = new ca3("MESSAGE", 9, 9, 1, kb3Var7);
        zzj = ca3Var10;
        kb3 kb3Var8 = kb3.BYTE_STRING;
        ca3 ca3Var11 = new ca3("BYTES", 10, 10, 1, kb3Var8);
        zzk = ca3Var11;
        ca3 ca3Var12 = new ca3("UINT32", 11, 11, 1, kb3Var4);
        zzl = ca3Var12;
        kb3 kb3Var9 = kb3.ENUM;
        ca3 ca3Var13 = new ca3("ENUM", 12, 12, 1, kb3Var9);
        zzm = ca3Var13;
        ca3 ca3Var14 = new ca3("SFIXED32", 13, 13, 1, kb3Var4);
        zzn = ca3Var14;
        ca3 ca3Var15 = new ca3("SFIXED64", 14, 14, 1, kb3Var3);
        zzo = ca3Var15;
        ca3 ca3Var16 = new ca3("SINT32", 15, 15, 1, kb3Var4);
        zzp = ca3Var16;
        ca3 ca3Var17 = new ca3("SINT64", 16, 16, 1, kb3Var3);
        zzq = ca3Var17;
        ca3 ca3Var18 = new ca3("GROUP", 17, 17, 1, kb3Var7);
        zzr = ca3Var18;
        ca3 ca3Var19 = new ca3("DOUBLE_LIST", 18, 18, 2, kb3Var);
        zzs = ca3Var19;
        ca3 ca3Var20 = new ca3("FLOAT_LIST", 19, 19, 2, kb3Var2);
        zzt = ca3Var20;
        ca3 ca3Var21 = new ca3("INT64_LIST", 20, 20, 2, kb3Var3);
        zzu = ca3Var21;
        ca3 ca3Var22 = new ca3("UINT64_LIST", 21, 21, 2, kb3Var3);
        zzv = ca3Var22;
        ca3 ca3Var23 = new ca3("INT32_LIST", 22, 22, 2, kb3Var4);
        zzw = ca3Var23;
        ca3 ca3Var24 = new ca3("FIXED64_LIST", 23, 23, 2, kb3Var3);
        zzx = ca3Var24;
        ca3 ca3Var25 = new ca3("FIXED32_LIST", 24, 24, 2, kb3Var4);
        zzy = ca3Var25;
        ca3 ca3Var26 = new ca3("BOOL_LIST", 25, 25, 2, kb3Var5);
        zzz = ca3Var26;
        ca3 ca3Var27 = new ca3("STRING_LIST", 26, 26, 2, kb3Var6);
        zzA = ca3Var27;
        ca3 ca3Var28 = new ca3("MESSAGE_LIST", 27, 27, 2, kb3Var7);
        zzB = ca3Var28;
        ca3 ca3Var29 = new ca3("BYTES_LIST", 28, 28, 2, kb3Var8);
        zzC = ca3Var29;
        ca3 ca3Var30 = new ca3("UINT32_LIST", 29, 29, 2, kb3Var4);
        zzD = ca3Var30;
        ca3 ca3Var31 = new ca3("ENUM_LIST", 30, 30, 2, kb3Var9);
        zzE = ca3Var31;
        ca3 ca3Var32 = new ca3("SFIXED32_LIST", 31, 31, 2, kb3Var4);
        zzF = ca3Var32;
        ca3 ca3Var33 = new ca3("SFIXED64_LIST", 32, 32, 2, kb3Var3);
        zzG = ca3Var33;
        ca3 ca3Var34 = new ca3("SINT32_LIST", 33, 33, 2, kb3Var4);
        zzH = ca3Var34;
        ca3 ca3Var35 = new ca3("SINT64_LIST", 34, 34, 2, kb3Var3);
        zzI = ca3Var35;
        ca3 ca3Var36 = new ca3("DOUBLE_LIST_PACKED", 35, 35, 3, kb3Var);
        zzJ = ca3Var36;
        ca3 ca3Var37 = new ca3("FLOAT_LIST_PACKED", 36, 36, 3, kb3Var2);
        zzK = ca3Var37;
        ca3 ca3Var38 = new ca3("INT64_LIST_PACKED", 37, 37, 3, kb3Var3);
        zzL = ca3Var38;
        ca3 ca3Var39 = new ca3("UINT64_LIST_PACKED", 38, 38, 3, kb3Var3);
        zzM = ca3Var39;
        ca3 ca3Var40 = new ca3("INT32_LIST_PACKED", 39, 39, 3, kb3Var4);
        zzN = ca3Var40;
        ca3 ca3Var41 = new ca3("FIXED64_LIST_PACKED", 40, 40, 3, kb3Var3);
        zzO = ca3Var41;
        ca3 ca3Var42 = new ca3("FIXED32_LIST_PACKED", 41, 41, 3, kb3Var4);
        zzP = ca3Var42;
        ca3 ca3Var43 = new ca3("BOOL_LIST_PACKED", 42, 42, 3, kb3Var5);
        zzQ = ca3Var43;
        ca3 ca3Var44 = new ca3("UINT32_LIST_PACKED", 43, 43, 3, kb3Var4);
        zzR = ca3Var44;
        ca3 ca3Var45 = new ca3("ENUM_LIST_PACKED", 44, 44, 3, kb3Var9);
        zzS = ca3Var45;
        ca3 ca3Var46 = new ca3("SFIXED32_LIST_PACKED", 45, 45, 3, kb3Var4);
        zzT = ca3Var46;
        ca3 ca3Var47 = new ca3("SFIXED64_LIST_PACKED", 46, 46, 3, kb3Var3);
        zzU = ca3Var47;
        ca3 ca3Var48 = new ca3("SINT32_LIST_PACKED", 47, 47, 3, kb3Var4);
        zzV = ca3Var48;
        ca3 ca3Var49 = new ca3("SINT64_LIST_PACKED", 48, 48, 3, kb3Var3);
        zzW = ca3Var49;
        ca3 ca3Var50 = new ca3("GROUP_LIST", 49, 49, 2, kb3Var7);
        zzX = ca3Var50;
        ca3 ca3Var51 = new ca3("MAP", 50, 50, 4, kb3.VOID);
        zzY = ca3Var51;
        c = new ca3[]{ca3Var, ca3Var2, ca3Var3, ca3Var4, ca3Var5, ca3Var6, ca3Var7, ca3Var8, ca3Var9, ca3Var10, ca3Var11, ca3Var12, ca3Var13, ca3Var14, ca3Var15, ca3Var16, ca3Var17, ca3Var18, ca3Var19, ca3Var20, ca3Var21, ca3Var22, ca3Var23, ca3Var24, ca3Var25, ca3Var26, ca3Var27, ca3Var28, ca3Var29, ca3Var30, ca3Var31, ca3Var32, ca3Var33, ca3Var34, ca3Var35, ca3Var36, ca3Var37, ca3Var38, ca3Var39, ca3Var40, ca3Var41, ca3Var42, ca3Var43, ca3Var44, ca3Var45, ca3Var46, ca3Var47, ca3Var48, ca3Var49, ca3Var50, ca3Var51};
        ca3[] ca3VarArrValues = values();
        b = new ca3[ca3VarArrValues.length];
        for (ca3 ca3Var52 : ca3VarArrValues) {
            b[ca3Var52.a] = ca3Var52;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public ca3(String str, int i, int i2, int i3, kb3 kb3Var) {
        super(str, i);
        this.a = i2;
        int i4 = i3 - 1;
        if (i4 == 1 || i4 == 3) {
            Class cls = kb3Var.a;
        }
        if (i3 == 1) {
            kb3 kb3Var2 = kb3.VOID;
            kb3Var.ordinal();
        }
    }

    public static ca3[] values() {
        return (ca3[]) c.clone();
    }
}
