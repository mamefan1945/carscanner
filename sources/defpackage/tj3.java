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
public final class tj3 {
    public static final tj3[] b;
    public static final /* synthetic */ tj3[] c;
    public static final tj3 zzA;
    public static final tj3 zzB;
    public static final tj3 zzC;
    public static final tj3 zzD;
    public static final tj3 zzE;
    public static final tj3 zzF;
    public static final tj3 zzG;
    public static final tj3 zzH;
    public static final tj3 zzI;
    public static final tj3 zzJ;
    public static final tj3 zzK;
    public static final tj3 zzL;
    public static final tj3 zzM;
    public static final tj3 zzN;
    public static final tj3 zzO;
    public static final tj3 zzP;
    public static final tj3 zzQ;
    public static final tj3 zzR;
    public static final tj3 zzS;
    public static final tj3 zzT;
    public static final tj3 zzU;
    public static final tj3 zzV;
    public static final tj3 zzW;
    public static final tj3 zzX;
    public static final tj3 zzY;
    public static final tj3 zza;
    public static final tj3 zzb;
    public static final tj3 zzc;
    public static final tj3 zzd;
    public static final tj3 zze;
    public static final tj3 zzf;
    public static final tj3 zzg;
    public static final tj3 zzh;
    public static final tj3 zzi;
    public static final tj3 zzj;
    public static final tj3 zzk;
    public static final tj3 zzl;
    public static final tj3 zzm;
    public static final tj3 zzn;
    public static final tj3 zzo;
    public static final tj3 zzp;
    public static final tj3 zzq;
    public static final tj3 zzr;
    public static final tj3 zzs;
    public static final tj3 zzt;
    public static final tj3 zzu;
    public static final tj3 zzv;
    public static final tj3 zzw;
    public static final tj3 zzx;
    public static final tj3 zzy;
    public static final tj3 zzz;
    public final byte a;

    static {
        ak3 ak3Var = ak3.DOUBLE;
        tj3 tj3Var = new tj3("DOUBLE", 0, 0, 1, ak3Var);
        zza = tj3Var;
        ak3 ak3Var2 = ak3.FLOAT;
        tj3 tj3Var2 = new tj3("FLOAT", 1, 1, 1, ak3Var2);
        zzb = tj3Var2;
        ak3 ak3Var3 = ak3.LONG;
        tj3 tj3Var3 = new tj3("INT64", 2, 2, 1, ak3Var3);
        zzc = tj3Var3;
        tj3 tj3Var4 = new tj3("UINT64", 3, 3, 1, ak3Var3);
        zzd = tj3Var4;
        ak3 ak3Var4 = ak3.INT;
        tj3 tj3Var5 = new tj3("INT32", 4, 4, 1, ak3Var4);
        zze = tj3Var5;
        tj3 tj3Var6 = new tj3("FIXED64", 5, 5, 1, ak3Var3);
        zzf = tj3Var6;
        tj3 tj3Var7 = new tj3("FIXED32", 6, 6, 1, ak3Var4);
        zzg = tj3Var7;
        ak3 ak3Var5 = ak3.BOOLEAN;
        tj3 tj3Var8 = new tj3("BOOL", 7, 7, 1, ak3Var5);
        zzh = tj3Var8;
        ak3 ak3Var6 = ak3.STRING;
        tj3 tj3Var9 = new tj3("STRING", 8, 8, 1, ak3Var6);
        zzi = tj3Var9;
        ak3 ak3Var7 = ak3.MESSAGE;
        tj3 tj3Var10 = new tj3("MESSAGE", 9, 9, 1, ak3Var7);
        zzj = tj3Var10;
        ak3 ak3Var8 = ak3.BYTE_STRING;
        tj3 tj3Var11 = new tj3("BYTES", 10, 10, 1, ak3Var8);
        zzk = tj3Var11;
        tj3 tj3Var12 = new tj3("UINT32", 11, 11, 1, ak3Var4);
        zzl = tj3Var12;
        ak3 ak3Var9 = ak3.ENUM;
        tj3 tj3Var13 = new tj3("ENUM", 12, 12, 1, ak3Var9);
        zzm = tj3Var13;
        tj3 tj3Var14 = new tj3("SFIXED32", 13, 13, 1, ak3Var4);
        zzn = tj3Var14;
        tj3 tj3Var15 = new tj3("SFIXED64", 14, 14, 1, ak3Var3);
        zzo = tj3Var15;
        tj3 tj3Var16 = new tj3("SINT32", 15, 15, 1, ak3Var4);
        zzp = tj3Var16;
        tj3 tj3Var17 = new tj3("SINT64", 16, 16, 1, ak3Var3);
        zzq = tj3Var17;
        tj3 tj3Var18 = new tj3("GROUP", 17, 17, 1, ak3Var7);
        zzr = tj3Var18;
        tj3 tj3Var19 = new tj3("DOUBLE_LIST", 18, 18, 2, ak3Var);
        zzs = tj3Var19;
        tj3 tj3Var20 = new tj3("FLOAT_LIST", 19, 19, 2, ak3Var2);
        zzt = tj3Var20;
        tj3 tj3Var21 = new tj3("INT64_LIST", 20, 20, 2, ak3Var3);
        zzu = tj3Var21;
        tj3 tj3Var22 = new tj3("UINT64_LIST", 21, 21, 2, ak3Var3);
        zzv = tj3Var22;
        tj3 tj3Var23 = new tj3("INT32_LIST", 22, 22, 2, ak3Var4);
        zzw = tj3Var23;
        tj3 tj3Var24 = new tj3("FIXED64_LIST", 23, 23, 2, ak3Var3);
        zzx = tj3Var24;
        tj3 tj3Var25 = new tj3("FIXED32_LIST", 24, 24, 2, ak3Var4);
        zzy = tj3Var25;
        tj3 tj3Var26 = new tj3("BOOL_LIST", 25, 25, 2, ak3Var5);
        zzz = tj3Var26;
        tj3 tj3Var27 = new tj3("STRING_LIST", 26, 26, 2, ak3Var6);
        zzA = tj3Var27;
        tj3 tj3Var28 = new tj3("MESSAGE_LIST", 27, 27, 2, ak3Var7);
        zzB = tj3Var28;
        tj3 tj3Var29 = new tj3("BYTES_LIST", 28, 28, 2, ak3Var8);
        zzC = tj3Var29;
        tj3 tj3Var30 = new tj3("UINT32_LIST", 29, 29, 2, ak3Var4);
        zzD = tj3Var30;
        tj3 tj3Var31 = new tj3("ENUM_LIST", 30, 30, 2, ak3Var9);
        zzE = tj3Var31;
        tj3 tj3Var32 = new tj3("SFIXED32_LIST", 31, 31, 2, ak3Var4);
        zzF = tj3Var32;
        tj3 tj3Var33 = new tj3("SFIXED64_LIST", 32, 32, 2, ak3Var3);
        zzG = tj3Var33;
        tj3 tj3Var34 = new tj3("SINT32_LIST", 33, 33, 2, ak3Var4);
        zzH = tj3Var34;
        tj3 tj3Var35 = new tj3("SINT64_LIST", 34, 34, 2, ak3Var3);
        zzI = tj3Var35;
        tj3 tj3Var36 = new tj3("DOUBLE_LIST_PACKED", 35, 35, 3, ak3Var);
        zzJ = tj3Var36;
        tj3 tj3Var37 = new tj3("FLOAT_LIST_PACKED", 36, 36, 3, ak3Var2);
        zzK = tj3Var37;
        tj3 tj3Var38 = new tj3("INT64_LIST_PACKED", 37, 37, 3, ak3Var3);
        zzL = tj3Var38;
        tj3 tj3Var39 = new tj3("UINT64_LIST_PACKED", 38, 38, 3, ak3Var3);
        zzM = tj3Var39;
        tj3 tj3Var40 = new tj3("INT32_LIST_PACKED", 39, 39, 3, ak3Var4);
        zzN = tj3Var40;
        tj3 tj3Var41 = new tj3("FIXED64_LIST_PACKED", 40, 40, 3, ak3Var3);
        zzO = tj3Var41;
        tj3 tj3Var42 = new tj3("FIXED32_LIST_PACKED", 41, 41, 3, ak3Var4);
        zzP = tj3Var42;
        tj3 tj3Var43 = new tj3("BOOL_LIST_PACKED", 42, 42, 3, ak3Var5);
        zzQ = tj3Var43;
        tj3 tj3Var44 = new tj3("UINT32_LIST_PACKED", 43, 43, 3, ak3Var4);
        zzR = tj3Var44;
        tj3 tj3Var45 = new tj3("ENUM_LIST_PACKED", 44, 44, 3, ak3Var9);
        zzS = tj3Var45;
        tj3 tj3Var46 = new tj3("SFIXED32_LIST_PACKED", 45, 45, 3, ak3Var4);
        zzT = tj3Var46;
        tj3 tj3Var47 = new tj3("SFIXED64_LIST_PACKED", 46, 46, 3, ak3Var3);
        zzU = tj3Var47;
        tj3 tj3Var48 = new tj3("SINT32_LIST_PACKED", 47, 47, 3, ak3Var4);
        zzV = tj3Var48;
        tj3 tj3Var49 = new tj3("SINT64_LIST_PACKED", 48, 48, 3, ak3Var3);
        zzW = tj3Var49;
        tj3 tj3Var50 = new tj3("GROUP_LIST", 49, 49, 2, ak3Var7);
        zzX = tj3Var50;
        tj3 tj3Var51 = new tj3("MAP", 50, 50, 4, ak3.VOID);
        zzY = tj3Var51;
        c = new tj3[]{tj3Var, tj3Var2, tj3Var3, tj3Var4, tj3Var5, tj3Var6, tj3Var7, tj3Var8, tj3Var9, tj3Var10, tj3Var11, tj3Var12, tj3Var13, tj3Var14, tj3Var15, tj3Var16, tj3Var17, tj3Var18, tj3Var19, tj3Var20, tj3Var21, tj3Var22, tj3Var23, tj3Var24, tj3Var25, tj3Var26, tj3Var27, tj3Var28, tj3Var29, tj3Var30, tj3Var31, tj3Var32, tj3Var33, tj3Var34, tj3Var35, tj3Var36, tj3Var37, tj3Var38, tj3Var39, tj3Var40, tj3Var41, tj3Var42, tj3Var43, tj3Var44, tj3Var45, tj3Var46, tj3Var47, tj3Var48, tj3Var49, tj3Var50, tj3Var51};
        tj3[] tj3VarArrValues = values();
        b = new tj3[tj3VarArrValues.length];
        for (tj3 tj3Var52 : tj3VarArrValues) {
            b[tj3Var52.a] = tj3Var52;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public tj3(String str, int i, int i2, int i3, ak3 ak3Var) {
        super(str, i);
        this.a = i2;
        int i4 = i3 - 1;
        if (i4 == 1 || i4 == 3) {
            Class cls = ak3Var.a;
        }
        if (i3 == 1) {
            ak3 ak3Var2 = ak3.VOID;
            ak3Var.ordinal();
        }
    }

    public static tj3[] values() {
        return (tj3[]) c.clone();
    }
}
