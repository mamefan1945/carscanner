package com.google.gson;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements ReflectionAccessFilter {
    @Override // com.google.gson.ReflectionAccessFilter
    public final ReflectionAccessFilter.FilterResult a(Class cls) {
        String name = cls.getName();
        return (name.startsWith("java.") || name.startsWith("javax.")) ? ReflectionAccessFilter.FilterResult.BLOCK_INACCESSIBLE : ReflectionAccessFilter.FilterResult.INDECISIVE;
    }

    public final String toString() {
        return "ReflectionAccessFilter#BLOCK_INACCESSIBLE_JAVA";
    }
}
