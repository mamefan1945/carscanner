package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pi {
    public static final pi FALSE;
    public static final pi NULL;
    public static final pi TRUE;
    public static final pi UNKNOWN;
    public static final /* synthetic */ pi[] a;

    static {
        pi piVar = new pi("UNKNOWN", 0);
        UNKNOWN = piVar;
        pi piVar2 = new pi("TRUE", 1);
        TRUE = piVar2;
        pi piVar3 = new pi("FALSE", 2);
        FALSE = piVar3;
        pi piVar4 = new pi("NULL", 3);
        NULL = piVar4;
        a = new pi[]{piVar, piVar2, piVar3, piVar4};
    }

    public static pi valueOf(String str) {
        return (pi) Enum.valueOf(pi.class, str);
    }

    public static pi[] values() {
        return (pi[]) a.clone();
    }
}
