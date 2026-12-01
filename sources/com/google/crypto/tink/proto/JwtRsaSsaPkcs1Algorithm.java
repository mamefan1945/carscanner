package com.google.crypto.tink.proto;

import com.google.crypto.tink.shaded.protobuf.Internal;
import defpackage.ep0;
import defpackage.fp0;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public enum JwtRsaSsaPkcs1Algorithm implements Internal.EnumLite {
    RS_UNKNOWN(0),
    RS256(1),
    RS384(2),
    RS512(3),
    UNRECOGNIZED(-1);

    public static final int RS256_VALUE = 1;
    public static final int RS384_VALUE = 2;
    public static final int RS512_VALUE = 3;
    public static final int RS_UNKNOWN_VALUE = 0;
    public static final ep0 b = new ep0();
    public final int a;

    JwtRsaSsaPkcs1Algorithm(int i) {
        this.a = i;
    }

    public static JwtRsaSsaPkcs1Algorithm forNumber(int i) {
        if (i == 0) {
            return RS_UNKNOWN;
        }
        if (i == 1) {
            return RS256;
        }
        if (i == 2) {
            return RS384;
        }
        if (i != 3) {
            return null;
        }
        return RS512;
    }

    public static Internal.EnumLiteMap<JwtRsaSsaPkcs1Algorithm> internalGetValueMap() {
        return b;
    }

    public static Internal.EnumVerifier internalGetVerifier() {
        return fp0.a;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLite
    public final int getNumber() {
        if (this != UNRECOGNIZED) {
            return this.a;
        }
        jj1.h("Can't get the number of an unknown enum value.");
        return 0;
    }

    @Deprecated
    public static JwtRsaSsaPkcs1Algorithm valueOf(int i) {
        return forNumber(i);
    }
}
