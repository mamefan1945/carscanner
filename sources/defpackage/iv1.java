package defpackage;

import com.google.crypto.tink.proto.EcdsaSignatureEncoding;
import com.google.crypto.tink.proto.EllipticCurveType;
import com.google.crypto.tink.proto.HashType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class iv1 {
    public static final /* synthetic */ int[] a;
    public static final /* synthetic */ int[] b;
    public static final /* synthetic */ int[] c;

    static {
        int[] iArr = new int[EcdsaSignatureEncoding.values().length];
        c = iArr;
        try {
            iArr[EcdsaSignatureEncoding.IEEE_P1363.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            c[EcdsaSignatureEncoding.DER.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        int[] iArr2 = new int[EllipticCurveType.values().length];
        b = iArr2;
        try {
            iArr2[EllipticCurveType.NIST_P256.ordinal()] = 1;
        } catch (NoSuchFieldError unused3) {
        }
        try {
            b[EllipticCurveType.NIST_P384.ordinal()] = 2;
        } catch (NoSuchFieldError unused4) {
        }
        try {
            b[EllipticCurveType.NIST_P521.ordinal()] = 3;
        } catch (NoSuchFieldError unused5) {
        }
        int[] iArr3 = new int[HashType.values().length];
        a = iArr3;
        try {
            iArr3[HashType.SHA256.ordinal()] = 1;
        } catch (NoSuchFieldError unused6) {
        }
        try {
            a[HashType.SHA384.ordinal()] = 2;
        } catch (NoSuchFieldError unused7) {
        }
        try {
            a[HashType.SHA512.ordinal()] = 3;
        } catch (NoSuchFieldError unused8) {
        }
    }
}
