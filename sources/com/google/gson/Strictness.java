package com.google.gson;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class Strictness {
    public static final Strictness LEGACY_STRICT;
    public static final Strictness LENIENT;
    public static final Strictness STRICT;
    public static final /* synthetic */ Strictness[] a;

    static {
        Strictness strictness = new Strictness("LENIENT", 0);
        LENIENT = strictness;
        Strictness strictness2 = new Strictness("LEGACY_STRICT", 1);
        LEGACY_STRICT = strictness2;
        Strictness strictness3 = new Strictness("STRICT", 2);
        STRICT = strictness3;
        a = new Strictness[]{strictness, strictness2, strictness3};
    }

    public static Strictness valueOf(String str) {
        return (Strictness) Enum.valueOf(Strictness.class, str);
    }

    public static Strictness[] values() {
        return (Strictness[]) a.clone();
    }
}
