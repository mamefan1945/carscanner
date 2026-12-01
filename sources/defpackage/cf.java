package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cf {
    public static final cf BOTH;
    public static final cf LEFT;
    public static final cf NONE;
    public static final cf RIGHT;
    public static final /* synthetic */ cf[] a;

    static {
        cf cfVar = new cf("BOTH", 0);
        BOTH = cfVar;
        cf cfVar2 = new cf("LEFT", 1);
        LEFT = cfVar2;
        cf cfVar3 = new cf("RIGHT", 2);
        RIGHT = cfVar3;
        cf cfVar4 = new cf("NONE", 3);
        NONE = cfVar4;
        a = new cf[]{cfVar, cfVar2, cfVar3, cfVar4};
    }

    public static cf valueOf(String str) {
        return (cf) Enum.valueOf(cf.class, str);
    }

    public static cf[] values() {
        return (cf[]) a.clone();
    }
}
