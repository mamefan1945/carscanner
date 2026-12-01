package defpackage;

import com.google.crypto.tink.proto.OutputPrefixType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class hr0 {
    public static final /* synthetic */ int[] a;

    static {
        int[] iArr = new int[OutputPrefixType.values().length];
        a = iArr;
        try {
            iArr[OutputPrefixType.RAW.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            a[OutputPrefixType.LEGACY.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            a[OutputPrefixType.CRUNCHY.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
        try {
            a[OutputPrefixType.TINK.ordinal()] = 4;
        } catch (NoSuchFieldError unused4) {
        }
    }
}
