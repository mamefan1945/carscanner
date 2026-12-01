package com.google.crypto.tink;

import com.google.crypto.tink.proto.OutputPrefixType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class a {
    public static final /* synthetic */ int[] a;
    public static final /* synthetic */ int[] b;

    static {
        int[] iArr = new int[KeyTemplate.OutputPrefixType.values().length];
        b = iArr;
        try {
            iArr[KeyTemplate.OutputPrefixType.TINK.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            b[KeyTemplate.OutputPrefixType.LEGACY.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            b[KeyTemplate.OutputPrefixType.RAW.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
        try {
            b[KeyTemplate.OutputPrefixType.CRUNCHY.ordinal()] = 4;
        } catch (NoSuchFieldError unused4) {
        }
        int[] iArr2 = new int[OutputPrefixType.values().length];
        a = iArr2;
        try {
            iArr2[OutputPrefixType.TINK.ordinal()] = 1;
        } catch (NoSuchFieldError unused5) {
        }
        try {
            a[OutputPrefixType.LEGACY.ordinal()] = 2;
        } catch (NoSuchFieldError unused6) {
        }
        try {
            a[OutputPrefixType.RAW.ordinal()] = 3;
        } catch (NoSuchFieldError unused7) {
        }
        try {
            a[OutputPrefixType.CRUNCHY.ordinal()] = 4;
        } catch (NoSuchFieldError unused8) {
        }
    }
}
