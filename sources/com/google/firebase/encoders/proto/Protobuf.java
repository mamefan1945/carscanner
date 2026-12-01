package com.google.firebase.encoders.proto;

import com.google.firebase.encoders.annotations.ExtraProperty;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@ExtraProperty
public @interface Protobuf {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class IntEncoding {
        public static final IntEncoding DEFAULT;
        public static final IntEncoding FIXED;
        public static final IntEncoding SIGNED;
        public static final /* synthetic */ IntEncoding[] a;

        static {
            IntEncoding intEncoding = new IntEncoding("DEFAULT", 0);
            DEFAULT = intEncoding;
            IntEncoding intEncoding2 = new IntEncoding("SIGNED", 1);
            SIGNED = intEncoding2;
            IntEncoding intEncoding3 = new IntEncoding("FIXED", 2);
            FIXED = intEncoding3;
            a = new IntEncoding[]{intEncoding, intEncoding2, intEncoding3};
        }

        public static IntEncoding valueOf(String str) {
            return (IntEncoding) Enum.valueOf(IntEncoding.class, str);
        }

        public static IntEncoding[] values() {
            return (IntEncoding[]) a.clone();
        }
    }

    IntEncoding intEncoding() default IntEncoding.DEFAULT;

    int tag();
}
