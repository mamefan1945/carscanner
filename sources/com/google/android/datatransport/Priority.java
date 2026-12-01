package com.google.android.datatransport;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Priority {
    public static final Priority DEFAULT;
    public static final Priority HIGHEST;
    public static final Priority VERY_LOW;
    public static final /* synthetic */ Priority[] a;

    static {
        Priority priority = new Priority("DEFAULT", 0);
        DEFAULT = priority;
        Priority priority2 = new Priority("VERY_LOW", 1);
        VERY_LOW = priority2;
        Priority priority3 = new Priority("HIGHEST", 2);
        HIGHEST = priority3;
        a = new Priority[]{priority, priority2, priority3};
    }

    public static Priority valueOf(String str) {
        return (Priority) Enum.valueOf(Priority.class, str);
    }

    public static Priority[] values() {
        return (Priority[]) a.clone();
    }
}
