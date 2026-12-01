package defpackage;

import com.google.crypto.tink.proto.JwtEcdsaAlgorithm;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class po0 {
    public static final /* synthetic */ int[] a;

    static {
        int[] iArr = new int[JwtEcdsaAlgorithm.values().length];
        a = iArr;
        try {
            iArr[JwtEcdsaAlgorithm.ES256.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            a[JwtEcdsaAlgorithm.ES384.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            a[JwtEcdsaAlgorithm.ES512.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
    }
}
