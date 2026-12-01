package com.google.crypto.tink.shaded.protobuf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class t3 {
    public static final /* synthetic */ int[] a;

    static {
        int[] iArr = new int[WireFormat.FieldType.values().length];
        a = iArr;
        try {
            iArr[WireFormat.FieldType.DOUBLE.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            a[WireFormat.FieldType.FLOAT.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            a[WireFormat.FieldType.INT64.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
        try {
            a[WireFormat.FieldType.UINT64.ordinal()] = 4;
        } catch (NoSuchFieldError unused4) {
        }
        try {
            a[WireFormat.FieldType.INT32.ordinal()] = 5;
        } catch (NoSuchFieldError unused5) {
        }
        try {
            a[WireFormat.FieldType.FIXED64.ordinal()] = 6;
        } catch (NoSuchFieldError unused6) {
        }
        try {
            a[WireFormat.FieldType.FIXED32.ordinal()] = 7;
        } catch (NoSuchFieldError unused7) {
        }
        try {
            a[WireFormat.FieldType.BOOL.ordinal()] = 8;
        } catch (NoSuchFieldError unused8) {
        }
        try {
            a[WireFormat.FieldType.BYTES.ordinal()] = 9;
        } catch (NoSuchFieldError unused9) {
        }
        try {
            a[WireFormat.FieldType.UINT32.ordinal()] = 10;
        } catch (NoSuchFieldError unused10) {
        }
        try {
            a[WireFormat.FieldType.SFIXED32.ordinal()] = 11;
        } catch (NoSuchFieldError unused11) {
        }
        try {
            a[WireFormat.FieldType.SFIXED64.ordinal()] = 12;
        } catch (NoSuchFieldError unused12) {
        }
        try {
            a[WireFormat.FieldType.SINT32.ordinal()] = 13;
        } catch (NoSuchFieldError unused13) {
        }
        try {
            a[WireFormat.FieldType.SINT64.ordinal()] = 14;
        } catch (NoSuchFieldError unused14) {
        }
        try {
            a[WireFormat.FieldType.STRING.ordinal()] = 15;
        } catch (NoSuchFieldError unused15) {
        }
        try {
            a[WireFormat.FieldType.GROUP.ordinal()] = 16;
        } catch (NoSuchFieldError unused16) {
        }
        try {
            a[WireFormat.FieldType.MESSAGE.ordinal()] = 17;
        } catch (NoSuchFieldError unused17) {
        }
        try {
            a[WireFormat.FieldType.ENUM.ordinal()] = 18;
        } catch (NoSuchFieldError unused18) {
        }
    }
}
