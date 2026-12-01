package defpackage;

import com.google.crypto.tink.proto.JwtHmacAlgorithm;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class xo0 {
    public static final /* synthetic */ int[] a;

    static {
        int[] iArr = new int[JwtHmacAlgorithm.values().length];
        a = iArr;
        try {
            iArr[JwtHmacAlgorithm.HS256.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            a[JwtHmacAlgorithm.HS384.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            a[JwtHmacAlgorithm.HS512.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
    }
}
