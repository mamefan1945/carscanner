package com.google.gson;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface ReflectionAccessFilter {
    public static final ReflectionAccessFilter BLOCK_INACCESSIBLE_JAVA = new a();
    public static final ReflectionAccessFilter BLOCK_ALL_JAVA = new b();
    public static final ReflectionAccessFilter BLOCK_ALL_ANDROID = new c();
    public static final ReflectionAccessFilter BLOCK_ALL_PLATFORM = new d();

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    /* JADX INFO: loaded from: classes2.dex */
    public static final class FilterResult {
        public static final FilterResult ALLOW;
        public static final FilterResult BLOCK_ALL;
        public static final FilterResult BLOCK_INACCESSIBLE;
        public static final FilterResult INDECISIVE;
        public static final /* synthetic */ FilterResult[] a;

        static {
            FilterResult filterResult = new FilterResult("ALLOW", 0);
            ALLOW = filterResult;
            FilterResult filterResult2 = new FilterResult("INDECISIVE", 1);
            INDECISIVE = filterResult2;
            FilterResult filterResult3 = new FilterResult("BLOCK_INACCESSIBLE", 2);
            BLOCK_INACCESSIBLE = filterResult3;
            FilterResult filterResult4 = new FilterResult("BLOCK_ALL", 3);
            BLOCK_ALL = filterResult4;
            a = new FilterResult[]{filterResult, filterResult2, filterResult3, filterResult4};
        }

        public static FilterResult valueOf(String str) {
            return (FilterResult) Enum.valueOf(FilterResult.class, str);
        }

        public static FilterResult[] values() {
            return (FilterResult[]) a.clone();
        }
    }

    FilterResult a(Class cls);
}
