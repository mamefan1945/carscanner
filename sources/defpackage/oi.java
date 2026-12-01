package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oi {
    public static final oi ARRAY;
    public static final oi KEY;
    public static final oi NUMBER;
    public static final oi OBJECT;
    public static final oi STRING;
    public static final oi TOKEN;
    public static final oi UNKNOWN;
    public static final /* synthetic */ oi[] a;

    static {
        oi oiVar = new oi("UNKNOWN", 0);
        UNKNOWN = oiVar;
        oi oiVar2 = new oi("OBJECT", 1);
        OBJECT = oiVar2;
        oi oiVar3 = new oi("ARRAY", 2);
        ARRAY = oiVar3;
        oi oiVar4 = new oi("NUMBER", 3);
        NUMBER = oiVar4;
        oi oiVar5 = new oi("STRING", 4);
        STRING = oiVar5;
        oi oiVar6 = new oi("KEY", 5);
        KEY = oiVar6;
        oi oiVar7 = new oi("TOKEN", 6);
        TOKEN = oiVar7;
        a = new oi[]{oiVar, oiVar2, oiVar3, oiVar4, oiVar5, oiVar6, oiVar7};
    }

    public static oi valueOf(String str) {
        return (oi) Enum.valueOf(oi.class, str);
    }

    public static oi[] values() {
        return (oi[]) a.clone();
    }
}
