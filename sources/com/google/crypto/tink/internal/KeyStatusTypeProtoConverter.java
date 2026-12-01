package com.google.crypto.tink.internal;

import com.google.crypto.tink.proto.KeyStatusType;
import com.google.crypto.tink.tinkkey.KeyHandle;
import defpackage.dq0;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KeyStatusTypeProtoConverter {
    private KeyStatusTypeProtoConverter() {
    }

    public static KeyHandle.KeyStatusType fromProto(KeyStatusType keyStatusType) {
        int i = dq0.a[keyStatusType.ordinal()];
        if (i == 1) {
            return KeyHandle.KeyStatusType.ENABLED;
        }
        if (i == 2) {
            return KeyHandle.KeyStatusType.DISABLED;
        }
        if (i == 3) {
            return KeyHandle.KeyStatusType.DESTROYED;
        }
        jj1.h("Unknown key status type.");
        return null;
    }

    public static KeyStatusType toProto(KeyHandle.KeyStatusType keyStatusType) {
        int i = dq0.b[keyStatusType.ordinal()];
        if (i == 1) {
            return KeyStatusType.ENABLED;
        }
        if (i == 2) {
            return KeyStatusType.DISABLED;
        }
        if (i == 3) {
            return KeyStatusType.DESTROYED;
        }
        jj1.h("Unknown key status type.");
        return null;
    }
}
