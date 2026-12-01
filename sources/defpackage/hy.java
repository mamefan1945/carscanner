package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hy {
    public static final hy BASELINE;
    public static final hy BOTTOM;
    public static final hy HORIZONTAL_DIMENSION;
    public static final hy LEFT;
    public static final hy RIGHT;
    public static final hy TOP;
    public static final hy UNKNOWN;
    public static final hy VERTICAL_DIMENSION;
    public static final /* synthetic */ hy[] a;

    static {
        hy hyVar = new hy("UNKNOWN", 0);
        UNKNOWN = hyVar;
        hy hyVar2 = new hy("HORIZONTAL_DIMENSION", 1);
        HORIZONTAL_DIMENSION = hyVar2;
        hy hyVar3 = new hy("VERTICAL_DIMENSION", 2);
        VERTICAL_DIMENSION = hyVar3;
        hy hyVar4 = new hy("LEFT", 3);
        LEFT = hyVar4;
        hy hyVar5 = new hy("RIGHT", 4);
        RIGHT = hyVar5;
        hy hyVar6 = new hy("TOP", 5);
        TOP = hyVar6;
        hy hyVar7 = new hy("BOTTOM", 6);
        BOTTOM = hyVar7;
        hy hyVar8 = new hy("BASELINE", 7);
        BASELINE = hyVar8;
        a = new hy[]{hyVar, hyVar2, hyVar3, hyVar4, hyVar5, hyVar6, hyVar7, hyVar8};
    }

    public static hy valueOf(String str) {
        return (hy) Enum.valueOf(hy.class, str);
    }

    public static hy[] values() {
        return (hy[]) a.clone();
    }
}
