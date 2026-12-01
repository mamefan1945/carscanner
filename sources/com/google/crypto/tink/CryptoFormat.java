package com.google.crypto.tink;

import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.proto.Keyset;
import defpackage.p5;
import defpackage.xt;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CryptoFormat {
    public static final int LEGACY_PREFIX_SIZE = 5;
    public static final byte LEGACY_START_BYTE = 0;
    public static final int NON_RAW_PREFIX_SIZE = 5;
    public static final byte[] RAW_PREFIX = new byte[0];
    public static final int RAW_PREFIX_SIZE = 0;
    public static final int TINK_PREFIX_SIZE = 5;
    public static final byte TINK_START_BYTE = 1;

    private CryptoFormat() {
    }

    public static byte[] getOutputPrefix(Keyset.Key key) throws GeneralSecurityException {
        int i = xt.a[key.getOutputPrefixType().ordinal()];
        if (i == 1 || i == 2) {
            return OutputPrefixUtil.getLegacyOutputPrefix(key.getKeyId()).toByteArray();
        }
        if (i == 3) {
            return OutputPrefixUtil.getTinkOutputPrefix(key.getKeyId()).toByteArray();
        }
        if (i == 4) {
            return RAW_PREFIX;
        }
        p5.j("unknown output prefix type");
        return null;
    }
}
